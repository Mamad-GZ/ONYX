using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ONYX.HydroShift2LcdLab;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class HydroShift2Upload
{
	internal Func<InventoryReport> Scan = InventoryScanner.Scan;

	internal Func<InventoryReport> ReadDevices = InventoryScanner.ScanDevicesOnly;

	internal Func<IManagedServiceControl> Control = () => new NativeServiceControl();

	internal Func<IServiceRecoveryLease> Reserve = () =>
	{
		if (!ServiceRecovery.TryBegin(out ServiceRecoveryLease lease, out string code))
		{
			throw new ServiceControlException(code);
		}
		return lease;
	};

	internal Func<IServiceWaiter?> Clock = () => (IServiceWaiter?)null;

	internal Func<long> PlaybackNow = () => Environment.TickCount64;

	internal Func<CandidateDevice, InventoryReport> ReadPlaybackWriters = InventoryScanner.ScanWritersForOpenTarget;

	internal Action<byte[], LabEvidence, string, CancellationToken> Execute = (byte[] image, LabEvidence evidence, string selector, CancellationToken token) =>
	{
		H2Experiment.Execute(image, evidence, selector, token);
	};

	internal Action<int, LabEvidence, string, CancellationToken> ExecutePower = (int value, LabEvidence evidence, string selector, CancellationToken token) =>
	{
		H2Experiment.SetBrightness(value, evidence, selector, token);
	};

	internal Action<IReadOnlyList<byte[]>, IReadOnlyList<int>, LabEvidence, string, CancellationToken, Action, Action> Play = (IReadOnlyList<byte[]> frames, IReadOnlyList<int> delays, LabEvidence evidence, string selector, CancellationToken token, Action ready, Action guard) =>
	{
		H2Experiment.Play(frames, delays, evidence, selector, token, ready, guard);
	};

	internal Action CheckNative = WinUsbTransport.RequireNativeCompletionConfirmed;

	internal Func<ServiceRecoveryPending[]> Pending = ServiceRecovery.GetPending;

	internal Func<string, ServiceOperationResult> RestoreOrphan = ServiceRecovery.RestorePending;

	private IServiceRecoveryLease? _lease;

	private ServiceSession? _session;

	private string? _firmware;

	private string? _primaryError;

	internal LabEvidence? LastEvidence { get; private set; }

	internal RgbLcdDto Inventory()
	{
		InventoryReport inventoryReport = ReadDevices();
		CandidateDevice[] array = inventoryReport.Candidates.Where((CandidateDevice c) => c.Identity == "1CBE:A021" && !c.DiagnosticOnly).ToArray();
		ServiceSession? session = _session;
		bool flag = (session != null && session.Journal.PendingRecovery) || Pending().Length != 0;
		RgbLcdDto rgbLcdDto = new RgbLcdDto
		{
			Family = "hydroshift2",
			StorageMapKnown = false,
			Width = 480,
			Height = 480,
			Model = "LIAN LI HydroShift II LCD-C 360CL",
			Fw = _firmware,
			PendingRecovery = flag,
			ServiceState = (flag ? "RestorePending" : "Restored")
		};
		if (!inventoryReport.DiscoveryComplete)
		{
			rgbLcdDto.State = "error";
			rgbLcdDto.Why = "inventory_incomplete";
		}
		else if (array.Length == 0)
		{
			rgbLcdDto.State = "none";
			rgbLcdDto.Why = "device_not_found";
		}
		else if (array.Length != 1)
		{
			rgbLcdDto.State = "ambiguous";
			rgbLcdDto.Why = "multiple_devices";
		}
		else if (!array[0].CanOpenWinUsb)
		{
			rgbLcdDto.State = "error";
			rgbLcdDto.Why = "installed_winusb_required";
		}
		else
		{
			rgbLcdDto.State = "ok";
			rgbLcdDto.TargetKey = array[0].Selector;
		}
		return rgbLcdDto;
	}

	internal HydroShift2Result Upload(string selector, byte[] jpeg, CancellationToken token)
	{
		return Upload(selector, jpeg, token, "jpg", null);
	}

	internal HydroShift2Result Upload(string selector, byte[] media, CancellationToken token, string type, Action? ready)
	{
		_primaryError = null;
		LabEvidence labEvidence = new LabEvidence
		{
			UserConfirmedBaseline = true,
			UserConfirmedIndependentCooling = true,
			UserConfirmedTemporaryServiceStop = true
		};
		LabEvidence labEvidence2 = labEvidence;
		LastEvidence = labEvidence;
		LabEvidence labEvidence3 = labEvidence2;
		try
		{
			List<byte[]> frames = null;
			List<int> delays = null;
			switch (type)
			{
			case "pack":
			{
				if (!LianLiLcdProtocol.ParsePack(media, out frames, out delays, out string reason))
				{
					throw new H2SessionException(reason, "Invalid animation package.");
				}
				foreach (byte[] item in frames)
				{
					token.ThrowIfCancellationRequested();
					H2Session.ValidateSample(item);
				}
				break;
			}
			case "jpg":
				H2Session.ValidateSample(media);
				break;
			case "power":
				if (media.Length == 1 && media[0] <= 100)
				{
					break;
				}
				goto default;
			default:
				throw new H2SessionException("bad_format", "Unsupported media format.");
			}
			if (type != "power")
			{
				H2Session.ValidateOverlay();
			}
			token.ThrowIfCancellationRequested();
			CheckNative();
			if (_lease != null || Pending().Length != 0)
			{
				throw new ServiceControlException("service_recovery_pending");
			}
			InventoryReport inventoryReport = Scan();
			CandidateDevice selected = DeviceSelector.Select(inventoryReport, selector);
			ServiceRecord[] eligible = inventoryReport.Services.Where((ServiceRecord s) => s.BlocksUpload).ToArray();
			if (!inventoryReport.DiscoveryComplete || !inventoryReport.ConflictScanComplete || eligible.Any((ServiceRecord s) => !ServicePolicy.IsAllowed(s.Name) || s.Status != "Running") || inventoryReport.Processes.Any((ProcessRecord p) => p.BlocksUpload && !eligible.Any((ServiceRecord s) => ServicePolicy.ProcessNameForService(s.Name).Equals(p.Name, StringComparison.OrdinalIgnoreCase))))
			{
				throw new ServiceControlException("other_lcd_writer");
			}
			_lease = Reserve();
			_session = new ServiceSession(Control(), _lease, null, Clock());
			ServiceOperationResult serviceOperationResult = _session.StopWithConsent(consent: true, token);
			if (!serviceOperationResult.Success)
			{
				throw new ServiceControlException(serviceOperationResult.Code);
			}
			ServiceDrainResult serviceDrainResult = (labEvidence3.ServiceProcessDrain = ServiceWriterDrain.Wait(inventoryReport, _session.Journal, selector, token, Scan, Clock()));
			if (!serviceDrainResult.Success)
			{
				throw new ServiceControlException(serviceDrainResult.Code);
			}
			if (!_lease.WatchdogHealthy)
			{
				throw new ServiceControlException("recovery_watchdog_exited");
			}
			token.ThrowIfCancellationRequested();
			long checkedAt;
			if (type == "power")
			{
				ExecutePower(media[0], labEvidence3, selector, token);
			}
			else if (frames == null)
			{
				Execute(media, labEvidence3, selector, token);
			}
			else
			{
				checkedAt = PlaybackNow() - 2000;
				Play(frames, delays, labEvidence3, selector, token, ready ?? ((Action)(() =>
				{
				})), Guard);
			}
			_firmware = labEvidence3.FirmwareReadback;
			void Guard()
			{
				token.ThrowIfCancellationRequested();
				if (!_lease.WatchdogHealthy)
				{
					throw new ServiceControlException("recovery_watchdog_exited");
				}
				long num = PlaybackNow();
				if (num - checkedAt >= 2000)
				{
					checkedAt = num;
					DeviceSelector.RequireNoWriters(ReadPlaybackWriters(selected));
				}
			}
		}
		catch (Exception ex)
		{
			_primaryError = Code(ex);
		}
		_firmware = labEvidence3.FirmwareReadback ?? _firmware;
		ServiceJournal serviceJournal = _session?.Journal;
		HydroShift2Result hydroShift2Result = RestoreOwned();
		labEvidence3.ErrorCode = _primaryError;
		labEvidence3.ServiceJournal = serviceJournal;
		labEvidence3.ServiceState = hydroShift2Result.ServiceState;
		labEvidence3.ServiceRecoveryCode = hydroShift2Result.RecoveryError ?? "services_restored";
		RgbLog.Info("hydroshift2 upload error=" + (_primaryError ?? "none") + " recovery=" + (hydroShift2Result.RecoveryError ?? "restored") + " firmware=" + (_firmware ?? "unavailable") + " overlay=" + labEvidence3.OverlayCleanup);
		if (!(type == "power") || _primaryError != null || hydroShift2Result.RecoveryError != null || hydroShift2Result.PendingRecovery)
		{
			return hydroShift2Result;
		}
		return hydroShift2Result with
		{
			Backlight = media[0]
		};
	}

	internal HydroShift2Result Restore()
	{
		if (_lease != null)
		{
			return RestoreOwned() with
			{
				Error = null
			};
		}
		string text = null;
		ServiceRecoveryPending[] array = Pending();
		foreach (ServiceRecoveryPending serviceRecoveryPending in array)
		{
			if (serviceRecoveryPending.OwnerAlive || serviceRecoveryPending.SessionId == null)
			{
				text = serviceRecoveryPending.Code;
				continue;
			}
			ServiceOperationResult serviceOperationResult = RestoreOrphan(serviceRecoveryPending.SessionId);
			if (!serviceOperationResult.Success)
			{
				text = serviceOperationResult.Code;
			}
		}
		return new HydroShift2Result(null, _firmware, (text == null) ? "Restored" : "RestorePending", text, text != null);
	}

	private HydroShift2Result RestoreOwned()
	{
		if (_lease == null)
		{
			if (!(_primaryError == "service_recovery_pending"))
			{
				return new HydroShift2Result(_primaryError, _firmware, "Restored");
			}
			return new HydroShift2Result(_primaryError, _firmware, "RestorePending", _primaryError, PendingRecovery: true);
		}
		try
		{
			CheckNative();
			if (_session != null)
			{
				ServiceOperationResult serviceOperationResult = _session.Restore();
				if (!serviceOperationResult.Success || _session.Journal.PendingRecovery)
				{
					return new HydroShift2Result(_primaryError, _firmware, "RestorePending", serviceOperationResult.Code, PendingRecovery: true);
				}
			}
			_lease.Complete();
			_lease.Dispose();
			_lease = null;
			_session = null;
			return new HydroShift2Result(_primaryError, _firmware, "Restored");
		}
		catch (Exception ex)
		{
			return new HydroShift2Result(_primaryError, _firmware, "RestorePending", Code(ex), PendingRecovery: true);
		}
	}

	private static string Code(Exception ex)
	{
		if (!(ex is H2SessionException ex2))
		{
			if (!(ex is LabTransportException ex3))
			{
				if (!(ex is ServiceControlException ex4))
				{
					if (ex is OperationCanceledException)
					{
						return "cancelled";
					}
					return "unexpected_error";
				}
				return ex4.Code;
			}
			return ex3.Code;
		}
		return ex2.Code;
	}

	internal static HydroShift2LcdService Create()
	{
		HydroShift2Upload hydroShift2Upload = new HydroShift2Upload();
		return new HydroShift2LcdService(hydroShift2Upload.Inventory, HydroShift2Worker.Send, hydroShift2Upload.Restore, (Action work) =>
		{
			Task.Run(work);
		}, () => Environment.TickCount64, HydroShift2Worker.Play, HydroShift2Worker.Power);
	}
}
