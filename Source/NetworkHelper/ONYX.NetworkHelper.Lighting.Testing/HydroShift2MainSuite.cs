using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using ONYX.HydroShift2LcdLab;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class HydroShift2MainSuite : IRgbSelftestSuite
{
	private sealed class FakeClock : IServiceWaiter
	{
		public long ElapsedMilliseconds { get; private set; }

		public void Wait(int milliseconds, CancellationToken token)
		{
			token.ThrowIfCancellationRequested();
			ElapsedMilliseconds += milliseconds;
		}
	}

	private sealed class Lease : IServiceRecoveryLease, IServiceJournalStore, IDisposable
	{
		public bool Completed;

		public bool WatchdogHealthy { get; set; } = true;

		public void Save(ServiceJournal journal)
		{
		}

		public void Complete()
		{
			Completed = true;
		}

		public void Dispose()
		{
		}
	}

	private sealed class Rig : IManagedServiceControl, IServiceProcessProbe, IHardwareTransport, IDisposable
	{
		public readonly HydroShift2Upload Host;

		public readonly Lease Reservation = new Lease();

		public readonly FakeClock Clock = new FakeClock();

		public readonly List<string> Events = new List<string>();

		public readonly List<H2Command> Writes = new List<H2Command>();

		public readonly Dictionary<string, string> Status = ServicePolicy.Names.ToDictionary((string n) => n, (string _) => "Running");

		private readonly Queue<byte[]> _replies = new Queue<byte[]>();

		public H2Command VersionAt = H2Command.GetVersion;

		public H2Command? FailAt;

		public Action<H2Command>? OnWrite;

		public int DrainDelay;

		public bool OtherWriter;

		public bool StartFailure;

		public bool QuarantineAfterWrite;

		public string Target = "one";

		public string Detail => "fake USB";

		public Rig()
		{
			Host = new HydroShift2Upload
			{
				Scan = Scan,
				Control = () => this,
				Reserve = () => Reservation,
				ReadPlaybackWriters = (CandidateDevice _) => Scan(),
				Clock = () => Clock,
				Pending = () => Array.Empty<ServiceRecoveryPending>(),
				CheckNative = () =>
				{
					if (QuarantineAfterWrite && Writes.Count > 0)
					{
						throw new LabTransportException("native_completion_unconfirmed", "fake");
					}
				},
				Execute = (byte[] jpeg, LabEvidence evidence, string selector, CancellationToken token) =>
				{
					H2Experiment.Execute(jpeg, evidence, selector, token, Scan, (CandidateDevice device, Action<InventoryReport> observe) =>
					{
						observe(Scan());
						DeviceSelector.RequireNoWriters(Scan());
						return this;
					}, Clock);
				},
				ExecutePower = (int value, LabEvidence evidence, string selector, CancellationToken token) =>
				{
					H2Experiment.SetBrightness(value, evidence, selector, token, Scan, (CandidateDevice device, Action<InventoryReport> observe) =>
					{
						observe(Scan());
						DeviceSelector.RequireNoWriters(Scan());
						return this;
					}, Clock);
				}
			};
		}

		public InventoryReport Scan()
		{
			InventoryReport inventoryReport = new InventoryReport
			{
				DiscoveryComplete = true,
				ConflictScanComplete = true
			};
			inventoryReport.Candidates.Add(new CandidateDevice
			{
				Identity = "1CBE:A021",
				Selector = Target,
				CanOpenWinUsb = true,
				EligibleWinUsbPathCount = 1
			});
			string[] names = ServicePolicy.Names;
			foreach (string text in names)
			{
				inventoryReport.Services.Add(new ServiceRecord
				{
					Name = text,
					Status = Status[text],
					BlocksUpload = (Status[text] == "Running")
				});
				if (Status[text] == "Running" || IsProcessPresent(text))
				{
					inventoryReport.Processes.Add(new ProcessRecord
					{
						Name = ServicePolicy.ProcessNameForService(text),
						Id = Array.IndexOf(ServicePolicy.Names, text) + 100,
						CreationTime = 1L,
						BlocksUpload = true
					});
				}
			}
			if (OtherWriter)
			{
				inventoryReport.Processes.Add(new ProcessRecord
				{
					Name = "Other",
					BlocksUpload = true
				});
			}
			return inventoryReport;
		}

		public ServiceSnapshot Query(string name)
		{
			return new ServiceSnapshot
			{
				Name = name,
				Exists = true,
				Status = Status[name],
				CanStop = true,
				StartMode = 2
			};
		}

		public void Stop(string name)
		{
			Events.Add("stop:" + name);
			Status[name] = "Stopped";
		}

		public void Start(string name)
		{
			if (IsProcessPresent(name))
			{
				Events.Add("premature-start");
			}
			if (StartFailure)
			{
				throw new ServiceControlException("fake_start_failed");
			}
			Events.Add("start:" + name);
			Status[name] = "Running";
		}

		public bool IsProcessPresent(string name)
		{
			if (Status[name] == "Stopped")
			{
				return Clock.ElapsedMilliseconds < DrainDelay;
			}
			return false;
		}

		public void WriteExact(byte[] data)
		{
			HydroShift2Protocol.TryClassify(data, out var command, out var _);
			if (!HydroShift2Protocol.Allowed(data))
			{
				throw new Exception("guard");
			}
			Writes.Add(command);
			if (FailAt == command)
			{
				throw new LabTransportException("fake_write_failed", "fake");
			}
			if (command != H2Command.Jpeg && command != H2Command.QueryBufferLevel)
			{
				_replies.Enqueue(Array.Empty<byte>());
			}
			if (command == VersionAt)
			{
				byte[] array = new byte[512];
				array[0] = 10;
				Encoding.ASCII.GetBytes("lianlih2_0006_0020").CopyTo(array, 8);
				_replies.Enqueue(array);
			}
			if (command != H2Command.GetVersion)
			{
				byte[] array2 = new byte[512];
				array2[0] = (byte)command;
				_replies.Enqueue(array2);
			}
			OnWrite?.Invoke(command);
		}

		public byte[] ReadBounded(int length, int timeoutMs = 2000)
		{
			if (_replies.Count != 0)
			{
				return _replies.Dequeue();
			}
			return Array.Empty<byte>();
		}

		public void Dispose()
		{
			Events.Add("dispose");
		}
	}

	public string Name => "hydroshift2-main";

	public int Order => 65;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		byte[] jpeg = SampleImage.Create("MAIN01");
		H2Command[] array = new H2Command[4]
		{
			H2Command.GetVersion,
			H2Command.StopClock,
			H2Command.TransparentOverlay,
			H2Command.Jpeg
		};
		for (int i = 0; i < array.Length; i++)
		{
			H2Command versionAt = array[i];
			Rig rig = new Rig
			{
				VersionAt = versionAt,
				DrainDelay = 750
			};
			HydroShift2Result hydroShift2Result = rig.Host.Upload("one", jpeg, CancellationToken.None);
			t.Check("journey/" + versionAt, hydroShift2Result.Error == null && hydroShift2Result.Firmware == "lianlih2_0006_0020" && !hydroShift2Result.PendingRecovery && hydroShift2Result.ServiceState == "Restored" && rig.Events.IndexOf("dispose") < rig.Events.IndexOf("start:SignalRgb.Service") && Enumerable.Count(rig.Events, (string e) => e.StartsWith("stop:")) == 3 && Enumerable.Count(rig.Events, (string e) => e.StartsWith("start:")) == 3);
			t.Check("sequence/" + versionAt, rig.Writes.SequenceEqual(new H2Command[5]
			{
				H2Command.StopPlay,
				H2Command.GetVersion,
				H2Command.StopClock,
				H2Command.TransparentOverlay,
				H2Command.Jpeg
			}) && rig.Host.LastEvidence?.OverlayCleanup == "transparent_png_usb_write_completed" && rig.Host.LastEvidence.Rendering == "unverified" && rig.Reservation.Completed);
			string row = "drain/" + versionAt;
			ServiceDrainResult serviceDrainResult = rig.Host.LastEvidence?.ServiceProcessDrain;
			t.Check(row, serviceDrainResult != null && serviceDrainResult.Success && serviceDrainResult.Scans == 4);
		}
		array = new H2Command[5]
		{
			H2Command.StopPlay,
			H2Command.GetVersion,
			H2Command.StopClock,
			H2Command.TransparentOverlay,
			H2Command.Jpeg
		};
		for (int i = 0; i < array.Length; i++)
		{
			H2Command h2Command = array[i];
			Rig rig2 = new Rig
			{
				FailAt = h2Command
			};
			HydroShift2Result hydroShift2Result2 = rig2.Host.Upload("one", jpeg, CancellationToken.None);
			t.Check("failure-restores/" + h2Command, hydroShift2Result2.Error == "fake_write_failed" && !hydroShift2Result2.PendingRecovery && Enumerable.Count(rig2.Events, (string e) => e.StartsWith("start:")) == 3 && rig2.Events.IndexOf("dispose") < rig2.Events.IndexOf("start:SignalRgb.Service"));
			if (h2Command == H2Command.TransparentOverlay)
			{
				t.Check("failed-overlay-no-jpeg", !rig2.Writes.Contains(H2Command.Jpeg));
			}
		}
		Rig rig3 = new Rig();
		t.Check("invalid-media-zero-effects", rig3.Host.Upload("one", new byte[50], CancellationToken.None).Error == "invalid_sample" && rig3.Events.Count == 0 && rig3.Writes.Count == 0);
		Rig rig4 = new Rig
		{
			OtherWriter = true
		};
		t.Check("foreign-writer-zero-controls", rig4.Host.Upload("one", jpeg, CancellationToken.None).Error == "other_lcd_writer" && rig4.Events.Count == 0);
		Rig rig5 = new Rig
		{
			Target = "other"
		};
		t.Check("physical-selection-pinned", rig5.Host.Upload("one", jpeg, CancellationToken.None).Error == "lcd_absent" && rig5.Events.Count == 0);
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		cancellationTokenSource.Cancel();
		Rig rig6 = new Rig();
		t.Check("cancel-before-stop", rig6.Host.Upload("one", jpeg, cancellationTokenSource.Token).Error == "cancelled" && rig6.Events.Count == 0);
		Rig rig7 = new Rig();
		CancellationTokenSource duringToken = new CancellationTokenSource();
		rig7.OnWrite = (H2Command command) =>
		{
			if (command == H2Command.TransparentOverlay)
			{
				duringToken.Cancel();
			}
		};
		HydroShift2Result hydroShift2Result3 = rig7.Host.Upload("one", jpeg, duringToken.Token);
		t.Check("cancel-overlay-restores-no-jpeg", hydroShift2Result3.Error == "cancelled" && !rig7.Writes.Contains(H2Command.Jpeg) && !hydroShift2Result3.PendingRecovery && Enumerable.Count(rig7.Events, (string e) => e.StartsWith("start:")) == 3);
		Rig rig8 = new Rig
		{
			DrainDelay = 40000
		};
		HydroShift2Result hydroShift2Result4 = rig8.Host.Upload("one", jpeg, CancellationToken.None);
		t.Check("signal-exit-timeout-no-usb", hydroShift2Result4.Error == "service_process_exit_timeout" && rig8.Writes.Count == 0);
		t.Check("signal-exit-timeout-safe-recovery", !hydroShift2Result4.PendingRecovery && !rig8.Events.Contains("premature-start"));
		Rig rig9 = new Rig
		{
			StartFailure = true
		};
		HydroShift2Result hydroShift2Result5 = rig9.Host.Upload("one", jpeg, CancellationToken.None);
		t.Check("restore-failure-visible", hydroShift2Result5.Error == null && hydroShift2Result5.PendingRecovery && hydroShift2Result5.RecoveryError != null && !rig9.Reservation.Completed);
		rig9.StartFailure = false;
		HydroShift2Result hydroShift2Result6 = rig9.Host.Restore();
		t.Check("explicit-recovery-retry", (object)hydroShift2Result6 != null && hydroShift2Result6.Error == null && !hydroShift2Result6.PendingRecovery && rig9.Reservation.Completed);
		Rig rig10 = new Rig
		{
			QuarantineAfterWrite = true
		};
		HydroShift2Result hydroShift2Result7 = rig10.Host.Upload("one", jpeg, CancellationToken.None);
		t.Check("native-quarantine-no-restart", hydroShift2Result7.PendingRecovery && hydroShift2Result7.RecoveryError == "native_completion_unconfirmed" && !rig10.Events.Any((string e) => e.StartsWith("start:")) && !rig10.Reservation.Completed);
		Rig rig11 = new Rig();
		rig11.Reservation.WatchdogHealthy = false;
		t.Check("watchdog-loss-no-usb", rig11.Host.Upload("one", jpeg, CancellationToken.None).Error == "recovery_watchdog_exited" && rig11.Writes.Count == 0 && Enumerable.Count(rig11.Events, (string e) => e.StartsWith("start:")) == 3);
		Rig rig12 = new Rig();
		rig12.Status[ServicePolicy.Names[1]] = "Stopped";
		t.Check("initially-stopped-remains-stopped", rig12.Host.Upload("one", jpeg, CancellationToken.None).Error == null && !rig12.Events.Contains("start:LConnectService") && !rig12.Events.Contains("stop:LConnectService"));
		Staging(t, jpeg);
		ServiceRecoveryRecord serviceRecoveryRecord = new ServiceRecoveryRecord
		{
			SessionId = Guid.NewGuid().ToString("N"),
			OwnerProcessId = 1,
			OwnerStartUtcTicks = 1L
		};
		t.Check("net8-journal-roundtrip", ServiceRecovery.ParseRecord(ServiceRecovery.SerializeRecord(serviceRecoveryRecord), serviceRecoveryRecord.SessionId).SessionId == serviceRecoveryRecord.SessionId);
		HydroShift2Worker.Reply reply = HydroShift2Worker.SendCore(new HydroShift2Worker.Request("one", jpeg, Offline: true), CancellationToken.None);
		t.Check("real-worker-pipe-success", reply.Result.Error == null && reply.Result.Firmware == "lianlih2_0006_0020" && reply.Evidence?.OverlayCleanup == "transparent_png_usb_write_completed" && !reply.Result.PendingRecovery);
		using CancellationTokenSource cancellationTokenSource2 = new CancellationTokenSource(200);
		HydroShift2Worker.Reply reply2 = HydroShift2Worker.SendCore(new HydroShift2Worker.Request("one", jpeg, Offline: true, 10000), cancellationTokenSource2.Token);
		t.Check("real-worker-cancellation", reply2.Result.Error == "cancelled" && !reply2.Result.PendingRecovery);
		HydroShift2Worker.Reply reply3 = HydroShift2Worker.SendCore(new HydroShift2Worker.Request("one", jpeg, Offline: true, 10000), CancellationToken.None, closeInputAfterPayload: true);
		t.Check("parent-pipe-eof-aborts-worker", reply3.Result.Error == "cancelled" && !reply3.Result.PendingRecovery);
	}

	internal static HydroShift2Worker.Reply RunOfflineWorker(CancellationToken token, bool animation = false, Action? ready = null, int power = -1)
	{
		Rig fixture = new Rig();
		byte[] array = SampleImage.Create("PIPE01");
		if (animation)
		{
			fixture.Host.Play = (IReadOnlyList<byte[]> frames, IReadOnlyList<int> delays, LabEvidence evidence, string selector, CancellationToken cancel, Action started, Action guard) =>
			{
				H2Experiment.Play(frames, delays, evidence, selector, cancel, started, guard, fixture.Scan, (CandidateDevice device, Action<InventoryReport> observe) =>
				{
					observe(fixture.Scan());
					return fixture;
				}, fixture.Clock);
			};
		}
		HydroShift2Result result;
		if (power >= 0)
		{
			result = fixture.Host.Upload("one", new byte[1] { (byte)power }, token, "power", null);
		}
		else
		{
			result = (animation ? fixture.Host.Upload("one", LianLiLcdProtocol.Pack(new byte[2][] { array, array }, new int[2] { 67, 133 }), token, "pack", ready) : fixture.Host.Upload("one", array, token));
		}
		return new HydroShift2Worker.Reply(result, fixture.Host.LastEvidence);
	}

	private static void Staging(RgbTest t, byte[] jpeg)
	{
		long now = 0L;
		Queue<Action> queue = new Queue<Action>();
		int uploads = 0;
		HydroShift2LcdService hydroShift2LcdService = new HydroShift2LcdService(() => new RgbLcdDto
		{
			State = "ok",
			TargetKey = "one"
		}, (string selector, byte[] bytes, CancellationToken token) =>
		{
			uploads++;
			token.ThrowIfCancellationRequested();
			return new HydroShift2Result(null, "fw", "Restored");
		}, () => new HydroShift2Result(null, null, "Restored"), (Action a) =>
		{
			queue.Enqueue(a);
		}, () => now);
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto, out string error);
		queue.Dequeue()();
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = jpeg.Length
		}, out dto, out string error2);
		t.Check("consent-default-denied", error2 == "consent_required" && uploads == 0);
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "pack",
			Size = jpeg.Length,
			TemporaryServiceConsent = true
		}, out dto, out error2);
		t.Check("static-only", error2 == "bad_format");
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = jpeg.Length,
			TemporaryServiceConsent = true
		}, out dto, out error2);
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 1,
			Data = jpeg
		}, out dto, out string error3);
		t.Check("part-sequence", error3 == "bad_seq" && error2 == null && hydroShift2LcdService.OwnsRequest);
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "part",
			Data = jpeg
		}, out dto, out error);
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "commit"
		}, out RgbLcdDto dto2, out error);
		RgbLcdJobDto? job = dto2.Job;
		t.Check("async-admission", job != null && job.Running && uploads == 0);
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = jpeg.Length,
			TemporaryServiceConsent = true
		}, out dto, out error2);
		t.Check("concurrent-upload-denied", error2 == "job_busy");
		queue.Dequeue()();
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto3, out error);
		RgbLcdJobDto job2 = dto3.Job;
		t.Check("job-result", job2 != null && !job2.Running && job2.Ok && dto3.ServiceState == "Restored" && uploads == 1);
		queue.Dequeue()();
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = jpeg.Length
		}, out dto, out error2);
		t.Check("consent-never-reused", error2 == "consent_required");
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = jpeg.Length,
			TemporaryServiceConsent = true
		}, out dto, out error);
		now += 120000L;
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "commit"
		}, out dto, out error2);
		t.Check("expired-stage-loses-consent", error2 == "no_stage");
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "sys"
		}, out dto, out error2);
		t.Check("telemetry-denied", error2 == "system_info_unsupported");
		string detected = "hydroshift2";
		RgbLcdRouter rgbLcdRouter = new RgbLcdRouter(new RgbLcdService(() => new RyujinOpen(null, "none", ""), () => now, (Action _) =>
		{
		}), new LianLiLcdService(() => new LianLiOpen(null, "none", ""), () => now, (Action _) =>
		{
		}), () => detected, () => now, null, null, hydroShift2LcdService);
		rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = jpeg.Length,
			TemporaryServiceConsent = true,
			ExpectedFamily = "hydroshift2"
		}, out dto, out error2);
		detected = "ryujin";
		now += 6000L;
		rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = "part",
			Data = jpeg,
			ExpectedFamily = "hydroshift2"
		}, out RgbLcdDto dto4, out error2);
		t.Check("router-pins-staged-family", error2 == null && dto4.Family == "hydroshift2");
		rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = "stop",
			ExpectedFamily = "hydroshift2"
		}, out dto, out error);
		rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = jpeg.Length,
			TemporaryServiceConsent = true,
			ExpectedFamily = "hydroshift2"
		}, out dto, out error2);
		t.Check("router-refuses-changed-family", error2 == "device_changed");
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = jpeg.Length,
			TemporaryServiceConsent = true
		}, out dto, out error);
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "restore_services"
		}, out dto, out error);
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "commit"
		}, out dto, out error2);
		t.Check("restore-invalidates-stage", error2 == "job_busy");
		queue.Dequeue()();
		hydroShift2LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "commit"
		}, out dto, out error2);
		t.Check("restoration-does-not-retain-consent", error2 == "no_stage");
	}
}
