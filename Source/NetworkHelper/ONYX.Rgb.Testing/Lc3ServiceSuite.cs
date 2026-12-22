using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ONYX.Rgb.Testing;

public sealed class Lc3ServiceSuite : IRgbSelftestSuite
{
	internal sealed class Probe : IRyujinLink, IDisposable
	{
		public long Now;

		public string Model = "ROG STRIX LC III LCD";

		public string Firmware = "AXLC2-S5F9-0104";

		public bool RejectConfigWrite;

		public bool IgnoreConfigWrite;

		public bool RejectJpegPlay;

		public bool RejectAnimationPlay;

		public bool BadChunkAck;

		public bool ThrowReadback;

		public byte RejectCommand;

		public byte OmitCommand;

		public byte[] Config = new byte[14]
		{
			0, 0, 65, 86, 0, 0, 65, 0, 0, 0,
			162, 0, 65, 0
		};

		public readonly List<byte[]> Sent = new List<byte[]>();

		public readonly List<byte[]> BulkBytes = new List<byte[]>();

		private readonly Queue<byte[]> _replies = new Queue<byte[]>();

		public bool Send(byte[] r)
		{
			Sent.Add((byte[])r.Clone());
			if (r[1] == OmitCommand)
			{
				return true;
			}
			bool flag = ThrowReadback;
			if (flag)
			{
				byte b = r[1];
				bool flag2 = ((b == 208 || b == 221) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				throw new IOException();
			}
			byte[] array = new byte[65];
			array[0] = 236;
			array[1] = (byte)(r[1] & 0x7F);
			if (r[1] == RejectCommand)
			{
				array[2] = 2;
				_replies.Enqueue(array);
				return true;
			}
			byte[] array2 = Array.Empty<byte>();
			byte[] array3 = null;
			switch (r[1])
			{
			case 129:
				array2 = Encoding.ASCII.GetBytes("ABLD4-S5F9-0101");
				break;
			case 130:
				array2 = Encoding.ASCII.GetBytes(Firmware);
				break;
			case 133:
				array2 = Encoding.ASCII.GetBytes("ASUS");
				break;
			case 134:
				array2 = Encoding.ASCII.GetBytes(Model);
				break;
			case 220:
				array2 = Config;
				break;
			case 241:
				array2 = new byte[9] { 1, 0, 128, 0, 0, 0, 64, 0, 0 };
				break;
			case 92:
				if (RejectConfigWrite)
				{
					array[2] = 2;
				}
				else if (!IgnoreConfigWrite)
				{
					Config = r.Skip(3).Take(14).ToArray();
				}
				break;
			case 81:
				array[2] = (byte)(((!RejectJpegPlay || r[2] != 17) && (!RejectAnimationPlay || r[2] != 20 || r[3] != 1)) ? 1 : 2);
				break;
			case 113:
				array3 = new byte[3] { 238, 18, 0 };
				break;
			case 115:
				array3 = new byte[4]
				{
					238,
					19,
					0,
					r[2]
				};
				break;
			case 127:
				array2 = new byte[2] { 0, 16 };
				break;
			default:
				array[2] = 2;
				break;
			case 93:
			case 94:
			case 95:
			case 114:
				break;
			}
			Array.Copy(array2, 0, array, 3, array2.Length);
			_replies.Enqueue(array);
			if (array3 != null)
			{
				_replies.Enqueue(array3);
			}
			return true;
		}

		public byte[]? Read(int timeoutMs)
		{
			Now += ((_replies.Count != 0) ? 1 : timeoutMs);
			if (_replies.Count != 0)
			{
				return _replies.Dequeue();
			}
			return null;
		}

		public bool Bulk(byte[] chunk)
		{
			BulkBytes.Add((byte[])chunk.Clone());
			int num = chunk.Length - (BadChunkAck ? 1 : 0);
			_replies.Enqueue(new byte[5]
			{
				238,
				20,
				0,
				(byte)num,
				(byte)(num >> 8)
			});
			return true;
		}

		public void Dispose()
		{
		}
	}

	public string Name => "lc3-service";

	public int Order => 64;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Probe probe = new Probe();
		Lc3LcdService lc3LcdService = Service(probe);
		bool flag = lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto, out string err);
		t.Check("info/read-only-identity-config-quota", flag && err == null && dto.State == "ok" && dto.Family == "lc3" && dto.Model == "ROG STRIX LC III LCD" && dto.Fw == "AXLC2-S5F9-0104" && dto.Width == 480 && dto.Height == 480 && !dto.StorageMapKnown && dto.Jpg == 0 && dto.Gif == 0 && dto.SysMax == 1 && dto.Sys == null && probe.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])));
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "bright",
			Value = 44
		}, out RgbLcdDto dto2, out err);
		int ok;
		RgbLcdJobDto job;
		if (err == null)
		{
			job = dto2.Job;
			if (job != null && job.Ok && !job.Running && dto2.Backlight == 44 && probe.Config[2] == 44 && probe.Config[6] == 44)
			{
				ok = ((probe.Config[12] == 44) ? 1 : 0);
				goto IL_0186;
			}
		}
		ok = 0;
		goto IL_0186;
		IL_0186:
		t.Check("bright/ack-and-readback-completes", (byte)ok != 0);
		t.Check("bright/unknown-config-fields-preserved", probe.Config[3] == 86 && probe.Config[10] == 162);
		Probe probe2 = new Probe
		{
			Model = "ROG RYUJIN III"
		};
		Service(probe2).Handle(new RgbLcdRequestDto
		{
			Act = "bright",
			Value = 50
		}, out RgbLcdDto dto3, out string err2);
		t.Check("identity/wrong-model-blocks-all-writes", dto3.State == "unsupported" && dto3.Job?.Err == "identity_mismatch" && probe2.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])));
		Probe probe3 = new Probe
		{
			Firmware = "AURGB-0104"
		};
		Service(probe3).Handle(new RgbLcdRequestDto
		{
			Act = "preset"
		}, out dto3, out err2);
		t.Check("identity/wrong-family-blocks-preset", dto3.Job?.Err == "identity_mismatch" && probe3.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])));
		Service(new Probe
		{
			RejectConfigWrite = true
		}).Handle(new RgbLcdRequestDto
		{
			Act = "bright",
			Value = 90
		}, out dto3, out err2);
		job = dto3.Job;
		t.Check("bright/rejected-ack-never-success", job != null && !job.Running && !job.Ok && dto3.Job.Err != null);
		Service(new Probe
		{
			IgnoreConfigWrite = true
		}).Handle(new RgbLcdRequestDto
		{
			Act = "bright",
			Value = 90
		}, out dto3, out err2);
		job = dto3.Job;
		t.Check("bright/unchanged-readback-never-success", job != null && !job.Running && !job.Ok);
		Queue<Action> queue = new Queue<Action>();
		Probe probe4 = new Probe();
		Lc3LcdService lc3LcdService2 = Service(probe4, queue.Enqueue);
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto4, out err2);
		bool flag2 = lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = "preset"
		}, out RgbLcdDto dto5, out err);
		t.Check("jobs/info-does-not-block-pipe", dto4.State == "unknown" && probe4.Sent.Count == 0 && queue.Count == 1);
		t.Check("jobs/concurrent-write-rejected", !flag2 && err == "job_busy");
		queue.Dequeue()();
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = "preset"
		}, out RgbLcdDto dto6, out err2);
		queue.Dequeue()();
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto7, out err2);
		job = dto6.Job;
		int ok2;
		if (job != null && job.Running)
		{
			job = dto7.Job;
			ok2 = ((job != null && !job.Running && job.Ok && job.Act == "preset") ? 1 : 0);
		}
		else
		{
			ok2 = 0;
		}
		t.Check("jobs/poll-retains-user-job", (byte)ok2 != 0);
		new Lc3LcdService(() =>
		{
			throw new IOException();
		}, () => 0L, (Action action) =>
		{
			action();
		}).Handle(new RgbLcdRequestDto
		{
			Act = "preset"
		}, out RgbLcdDto dto8, out err2);
		job = dto8.Job;
		t.Check("jobs/open-exception-completes", job != null && !job.Running && !job.Ok && job.Err == "internal");
		t.Check("media/no-guessed-free-slot", !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = 100
		}, out dto5, out err) && err == "bad_slot");
		t.Check("media/gif-rejected", !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "gif",
			Size = 100,
			Slot = 9
		}, out dto5, out err) && err == "bad_type");
		t.Check("media/oversize-rejected", !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = 60001,
			Slot = 9
		}, out dto5, out err) && err == "bad_size");
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = 100,
			Slot = 9
		}, out dto5, out err2);
		t.Check("media/sequence-enforced", !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 1,
			Data = new byte[100]
		}, out dto5, out err) && err == "bad_seq");
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 0,
			Data = new byte[100]
		}, out dto5, out err2);
		t.Check("media/invalid-jpeg-clears-stage", !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "commit",
			Slot = 9
		}, out RgbLcdDto dto9, out err) && err == "bad_format" && dto9.Staged == 0);
		t.Check("media/foreign-slot-delete-rejected", !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "delete",
			Type = "jpg",
			Slot = 8
		}, out dto5, out err) && err == "bad_slot");
		t.Check("sensor/empty-items-rejected", !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "sys",
			Items = new List<RgbLcdSysItemDto>()
		}, out dto5, out err) && err == "bad_items");
		UploadJobs(t);
		AnimationJobs(t);
		MonitoringJobs(t);
		PowerJobs(t);
		new RgbLcdRouter(new RgbLcdService(() => new RyujinOpen(null, "none", ""), () => 0L, (Action a) =>
		{
			a();
		}), new LianLiLcdService(() => new LianLiOpen(null, "none", ""), () => 0L, (Action a) =>
		{
			a();
		}), () => "lc3", () => 0L, null, lc3LcdService).Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto10, out err2);
		t.Check("router/independent-lc3-backend", dto10.Family == "lc3" && dto10.Width == 480);
	}

	private static void UploadJobs(RgbTest t)
	{
		byte[] array = Jpeg();
		Queue<Action> queue = new Queue<Action>();
		Probe probe = new Probe();
		Lc3LcdService lc3LcdService = Service(probe, queue.Enqueue);
		bool flag = Stage(lc3LcdService, array, out RgbLcdDto dto, out string error);
		int ok;
		if (flag && error == null && dto.Staged == 0)
		{
			RgbLcdJobDto job = dto.Job;
			if (job != null && job.Act == "upload" && job.Type == "jpg" && job.Slot == 9 && job.Running && !job.Ok && job.Pct == 0 && queue.Count == 1 && probe.Sent.Count == 0)
			{
				ok = ((probe.BulkBytes.Count == 0) ? 1 : 0);
				goto IL_00db;
			}
		}
		ok = 0;
		goto IL_00db;
		IL_0558:
		int ok2;
		t.Check("media/flash-commit-with-rejected-display-is-not-success", (byte)ok2 != 0);
		return;
		IL_0407:
		int ok3;
		t.Check("media/missing-bulk-driver-still-allows-hid-info", (byte)ok3 != 0);
		Probe probe2 = new Probe
		{
			RejectJpegPlay = true
		};
		bool flag2 = Stage(Service(probe2), array, out RgbLcdDto dto2, out string error2);
		if (flag2 && error2 == null)
		{
			RgbLcdJobDto job = dto2.Job;
			if (job != null && job.Act == "upload" && job.Slot == 9 && !job.Running && !job.Ok && job.Err == "uploaded_not_shown" && job.Pct == 99 && dto2.Staged == 0 && probe2.BulkBytes.SelectMany((byte[] b) => b).SequenceEqual(array) && probe2.Sent.Any((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue))
			{
				ok2 = (probe2.Sent.Any((byte[] r) => r[1] == 81 && r[2] == 17 && r[4] == 9) ? 1 : 0);
				goto IL_0558;
			}
		}
		ok2 = 0;
		goto IL_0558;
		IL_0265:
		int ok4;
		t.Check("media/upload-then-show-completes-job", (byte)ok4 != 0);
		Probe hid = new Probe();
		Lc3LcdService lc3LcdService2 = new Lc3LcdService(() => new Lc3Open(null, "unsupported", "pid=1b4f stage=no_bulk_interface error=0 registered_guids=0 same_device_candidates=0"), () => hid.Now, (Action action) =>
		{
			action();
		}, () => new Lc3Open(hid, "ok", "fixture-hid"));
		bool flag3 = Stage(lc3LcdService2, array, out RgbLcdDto dto3, out string error3);
		hid.Now += 3001L;
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto4, out string err);
		if (flag3 && error3 == null)
		{
			RgbLcdJobDto job = dto3.Job;
			if (job != null && job.Act == "upload" && !job.Running && !job.Ok && job.Err == "bulk_no_driver" && err == null && dto4.State == "ok" && dto4.Fw == "AXLC2-S5F9-0104" && hid.Sent.Count > 0 && hid.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])))
			{
				ok3 = ((hid.BulkBytes.Count == 0) ? 1 : 0);
				goto IL_0407;
			}
		}
		ok3 = 0;
		goto IL_0407;
		IL_00db:
		t.Check("media/valid-jpeg-commit-accepted-and-queued", (byte)ok != 0);
		queue.Dequeue()();
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto5, out error);
		if (error == null)
		{
			RgbLcdJobDto job = dto5.Job;
			if (job != null && job.Act == "upload" && job.Slot == 9 && !job.Running && job.Ok && job.Err == null && job.Pct == 100 && probe.BulkBytes.SelectMany((byte[] b) => b).SequenceEqual(array) && probe.Sent.FindIndex((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue) >= 0 && probe.Sent.FindIndex((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue) < probe.Sent.FindIndex((byte[] r) => r[1] == 93 && r[4] == 17))
			{
				ok4 = (probe.Sent.Any((byte[] r) => r[1] == 81 && r[2] == 17 && r[3] == 1 && r[4] == 9) ? 1 : 0);
				goto IL_0265;
			}
		}
		ok4 = 0;
		goto IL_0265;
	}

	private static void AnimationJobs(RgbTest t)
	{
		byte[] array = Lc3AviSuite.Fixture(3);
		Queue<Action> queue = new Queue<Action>();
		Probe probe = new Probe();
		Lc3LcdService lc3LcdService = Service(probe, queue.Enqueue);
		bool flag = Stage(lc3LcdService, array, out RgbLcdDto dto, out string error, "avi", 5);
		int ok;
		RgbLcdJobDto job;
		if (flag && error == null && dto.Staged == 0)
		{
			job = dto.Job;
			if (job != null && job.Act == "upload" && job.Type == "avi" && job.Slot == 5 && job.Running && job.Pct == 0 && queue.Count == 1 && probe.Sent.Count == 0)
			{
				ok = ((probe.BulkBytes.Count == 0) ? 1 : 0);
				goto IL_00c8;
			}
		}
		ok = 0;
		goto IL_00c8;
		IL_00c8:
		t.Check("animation/validated-job-queued-before-device-io", (byte)ok != 0);
		bool flag2 = lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "delete",
			Type = "avi",
			Slot = 5
		}, out RgbLcdDto dto2, out error);
		t.Check("animation/concurrent-delete-cannot-change-active-pool", !flag2 && error == "job_busy" && probe.Sent.Count == 0);
		queue.Dequeue()();
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto3, out error);
		int ok2;
		if (error == null)
		{
			job = dto3.Job;
			if (job != null && job.Act == "upload" && job.Type == "avi" && job.Slot == 5 && !job.Running && job.Ok && job.Err == null && job.Pct == 100 && probe.BulkBytes.SelectMany((byte[] b) => b).SequenceEqual(array) && probe.Sent.FindIndex((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue) < probe.Sent.FindIndex((byte[] r) => r[1] == 93) && probe.Sent.Any((byte[] r) => r[1] == 81 && r[2] == 20 && r[3] == 1 && r[4] == 5))
			{
				ok2 = ((!probe.Sent.Any((byte[] r) => r[1] == 114 && r[3] == 1)) ? 1 : 0);
				goto IL_02c7;
			}
		}
		ok2 = 0;
		goto IL_02c7;
		IL_0431:
		int ok3;
		t.Check("animation/reference-profile-upload-and-optional-readback-failure", (byte)ok3 != 0);
		Probe probe2 = new Probe
		{
			RejectAnimationPlay = true
		};
		Lc3LcdService lc3LcdService2 = Service(probe2);
		Stage(lc3LcdService2, array, out RgbLcdDto dto4, out string error2, "avi", 5);
		job = dto4.Job;
		t.Check("animation/committed-but-not-shown-retains-recovery-job", job != null && job.Act == "upload" && job.Type == "avi" && job.Slot == 5 && !job.Running && !job.Ok && job.Err == "uploaded_not_shown" && job.Pct == 99 && probe2.Sent.Any((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue));
		probe2.RejectAnimationPlay = false;
		probe2.Sent.Clear();
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = "show",
			Type = "avi",
			Slot = 5
		}, out RgbLcdDto dto5, out error2);
		job = dto5.Job;
		t.Check("animation/show-recovery-never-reuploads-or-deletes", job != null && job.Type == "avi" && job.Slot == 5 && job.Ok && job.Act == "show" && probe2.Sent.Any((byte[] r) => r[1] == 81 && r[2] == 20 && r[4] == 5) && !probe2.Sent.Any((byte[] r) =>
		{
			byte b = r[1];
			return ((uint)(b - 113) <= 2u || b == 127) ? true : false;
		}));
		probe2.Sent.Clear();
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = "delete",
			Type = "avi",
			Slot = 5
		}, out RgbLcdDto dto6, out error2);
		job = dto6.Job;
		t.Check("animation/explicit-delete-selects-only-animation-slot", job != null && job.Type == "avi" && job.Slot == 5 && job.Act == "delete" && job.Ok && probe2.Sent.Any((byte[] r) => r[1] == 114 && r[3] == 0 && r[4] == 5) && !probe2.Sent.Any((byte[] r) => r[1] == 114 && r[3] == 1));
		Probe probe3 = new Probe
		{
			BadChunkAck = true
		};
		Stage(Service(probe3), array, out RgbLcdDto dto7, out error2, "avi", 5);
		job = dto7.Job;
		t.Check("animation/bad-transfer-never-shows-or-succeeds", job != null && job.Type == "avi" && job.Slot == 5 && !job.Running && !job.Ok && job.Err == "chunk_ack_length_mismatch" && job.Pct == 0 && !probe3.Sent.Any((byte[] r) =>
		{
			byte b = r[1];
			return ((b == 81 || b == 93) ? true : false) || (r[1] == 115 && r[2] == byte.MaxValue);
		}));
		Probe probe4 = new Probe();
		Lc3LcdService lc3LcdService3 = Service(probe4);
		t.Check("animation/size-bound-and-cross-pool-selectors-rejected", !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "avi",
			Size = 16777217,
			Slot = 5
		}, out dto2, out error) && error == "bad_size" && !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "avi",
			Size = array.Length,
			Slot = 9
		}, out dto2, out error) && error == "bad_slot" && !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "show",
			Type = "jpg",
			Slot = 5
		}, out dto2, out error) && !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "delete",
			Type = "avi",
			Slot = 9
		}, out dto2, out error) && probe4.Sent.Count == 0);
		lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "avi",
			Size = array.Length,
			Slot = 5
		}, out dto2, out error2);
		lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 0,
			Data = array
		}, out dto2, out error2);
		t.Check("animation/commit-cannot-change-stage-pool", !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "commit",
			Type = "jpg",
			Slot = 5
		}, out RgbLcdDto dto8, out error) && error == "bad_type" && dto8.Staged == array.Length && !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "commit",
			Type = "avi",
			Slot = 9
		}, out dto2, out error) && error == "bad_slot" && !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "commit",
			Slot = 5
		}, out dto2, out error) && error == "bad_type" && probe4.Sent.Count == 0);
		lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "commit",
			Type = "avi",
			Slot = 5
		}, out RgbLcdDto dto9, out error2);
		job = dto9.Job;
		t.Check("animation/matching-commit-survives-rejected-cross-pool-request", job != null && job.Type == "avi" && job.Slot == 5 && job.Ok);
		probe4.Sent.Clear();
		byte[] array2 = (byte[])array.Clone();
		array2[112] = 72;
		bool flag3 = Stage(lc3LcdService3, array2, out RgbLcdDto dto10, out error, "avi", 5);
		t.Check("animation/invalid-avi-clears-stage-before-device-io", !flag3 && error == "bad_format" && dto10.Staged == 0 && probe4.Sent.Count == 0);
		return;
		IL_02c7:
		t.Check("animation/committed-before-play-and-job-completes", (byte)ok2 != 0);
		Probe probe5 = new Probe
		{
			ThrowReadback = true
		};
		Lc3LcdService service = Service(probe5);
		byte[] array3 = Lc3AviSuite.ReferenceFixture();
		bool flag4 = Stage(service, array3, out RgbLcdDto dto11, out error, "avi", 5);
		if (flag4 && error == null)
		{
			job = dto11.Job;
			if (job != null && job.Type == "avi" && !job.Running && job.Ok && job.Err == null && job.Pct == 100 && probe5.BulkBytes.SelectMany((byte[] b) => b).SequenceEqual(array3) && Enumerable.Count(probe5.Sent, (byte[] r) => r[1] == 208) == 1 && Enumerable.Count(probe5.Sent, (byte[] r) => r[1] == 221) == 1)
			{
				ok3 = ((!probe5.Sent.Any((byte[] r) =>
				{
					byte b = r[1];
					return ((b == 16 || b == 32) ? true : false) || (r[1] == 115 && r[2] == 3);
				})) ? 1 : 0);
				goto IL_0431;
			}
		}
		ok3 = 0;
		goto IL_0431;
	}

	private static RgbLcdRequestDto SysRequest(string label = "CPU TEMP C", string value = "52.4", int seq = 0)
	{
		return new RgbLcdRequestDto
		{
			Act = "sys",
			Value = 0,
			Seq = seq,
			Items = new List<RgbLcdSysItemDto>
			{
				new RgbLcdSysItemDto
				{
					Label = label,
					Value = value
				}
			}
		};
	}

	private static void PowerJobs(RgbTest t)
	{
		Probe probe = new Probe();
		Queue<Action> queue = new Queue<Action>();
		Lc3LcdService lc3LcdService = Service(probe, queue.Enqueue);
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto, out string err);
		queue.Dequeue()();
		lc3LcdService.Handle(SysRequest(), out dto, out err);
		queue.Dequeue()();
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto2, out err);
		probe.Sent.Clear();
		bool flag = lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 0
		}, out RgbLcdDto dto3, out string err2);
		int ok;
		RgbLcdJobDto job;
		if (flag && err2 == null)
		{
			job = dto3.Job;
			if (job != null && job.Act == "power" && job.Running && !job.Ok && dto3.Sys == null && dto3.Backlight == 65 && probe.Sent.Count == 0)
			{
				ok = ((queue.Count == 1) ? 1 : 0);
				goto IL_011e;
			}
		}
		ok = 0;
		goto IL_011e;
		IL_069c:
		int ok2;
		t.Check("power/async-blank-rejection-remains-failed-despite-zero-brightness", (byte)ok2 != 0);
		return;
		IL_011e:
		t.Check("power/queued-without-early-success-and-sys-invalidated", (byte)ok != 0);
		bool flag2 = lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 60
		}, out dto, out err2);
		t.Check("power/concurrent-power-is-rejected", !flag2 && err2 == "job_busy" && queue.Count == 1);
		queue.Dequeue()();
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto4, out err);
		job = dto4.Job;
		t.Check("power/off-completes-only-after-config-and-blank-with-quota-preserved", job != null && job.Act == "power" && !job.Running && job.Ok && job.Err == null && dto4.Backlight == 0 && dto4.TotalKb == dto2.TotalKb && dto4.FreeKb == dto2.FreeKb && dto4.Sys == null && probe.Sent.Any((byte[] r) => r.SequenceEqual(Lc3LcdProtocol.Blank())) && probe.Sent.All(Lc3LcdProtocol.Allowed) && probe.Sent.All((byte[] r) => r[1] != 241) && probe.BulkBytes.Count == 0);
		probe.Sent.Clear();
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 63
		}, out dto, out err);
		queue.Dequeue()();
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto5, out err);
		job = dto5.Job;
		t.Check("power/on-wakes-preset-without-touching-media-storage", job != null && job.Act == "power" && job.Ok && !job.Running && dto5.Backlight == 63 && probe.Sent.Any((byte[] r) => r.SequenceEqual(Lc3LcdProtocol.Preset())) && !probe.Sent.Any((byte[] r) =>
		{
			byte b = r[1];
			return ((uint)(b - 113) <= 2u || b == 127 || b == 241) ? true : false;
		}) && probe.BulkBytes.Count == 0);
		probe.Sent.Clear();
		lc3LcdService.Handle(SysRequest(), out dto, out err);
		queue.Dequeue()();
		t.Check("power/monitoring-reenters-after-power-transition", Enumerable.Count(probe.Sent, (byte[] r) => r[1] == 94) == 1);
		Lc3LcdService lc3LcdService2 = Service(new Probe());
		t.Check("power/range-rejected-before-device-io", !lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = "power",
			Value = -1
		}, out dto, out err2) && err2 == "bad_value" && !lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 101
		}, out dto, out err2) && err2 == "bad_value");
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = 100,
			Slot = 9
		}, out dto, out err);
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 0,
			Data = new byte[50]
		}, out dto, out err);
		t.Check("power/media-staging-is-preserved-and-blocks-power", !lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 0
		}, out RgbLcdDto dto6, out err2) && err2 == "job_busy" && dto6.Staged == 50);
		Probe probe2 = new Probe
		{
			RejectCommand = 81
		};
		queue.Clear();
		Lc3LcdService lc3LcdService3 = Service(probe2, queue.Enqueue);
		lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 0
		}, out RgbLcdDto dto7, out err);
		queue.Dequeue()();
		lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto8, out err);
		job = dto7.Job;
		if (job != null && job.Running && !job.Ok)
		{
			job = dto8.Job;
			if (job != null && job.Act == "power" && !job.Running && !job.Ok && job.Err == "hid_51_status_02" && probe2.Config[2] == 0)
			{
				ok2 = ((Enumerable.Count(probe2.Sent, (byte[] r) => r[1] == 81) == 1) ? 1 : 0);
				goto IL_069c;
			}
		}
		ok2 = 0;
		goto IL_069c;
	}

	private static void MonitoringJobs(RgbTest t)
	{
		Probe probe = new Probe();
		Lc3LcdService lc3LcdService = Service(probe);
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto, out string err);
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = "preset"
		}, out RgbLcdDto dto2, out err);
		probe.Sent.Clear();
		bool flag = lc3LcdService.Handle(SysRequest(), out RgbLcdDto dto3, out string err2);
		t.Check("sys/one-widget-hid-identity-config-then-native-enter", flag && err2 == null && dto3.SysMax == 1 && dto3.Sys == "ok" && dto3.State == "ok" && probe.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[9] { 134, 130, 129, 133, 220, 94, 93, 81, 95 }) && probe.Sent.All(Lc3LcdProtocol.Allowed) && probe.BulkBytes.Count == 0);
		int ok;
		if (dto3.Job?.Id == dto2.Job?.Id)
		{
			RgbLcdJobDto job = dto3.Job;
			if (job != null && job.Act == "preset" && job.Ok && !job.Running && dto3.TotalKb == dto.TotalKb)
			{
				ok = ((dto3.FreeKb == dto.FreeKb) ? 1 : 0);
				goto IL_0203;
			}
		}
		ok = 0;
		goto IL_0203;
		IL_0947:
		int ok2;
		t.Check("sys/upload-invalidates-native-entry-and-keeps-result", (byte)ok2 != 0);
		Probe probe2 = new Probe();
		Lc3LcdService lc3LcdService2 = Service(probe2);
		lc3LcdService2.Handle(SysRequest(), out RgbLcdDto dto4, out err);
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Slot = 9,
			Size = 100
		}, out RgbLcdDto dto5, out err);
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 0,
			Data = new byte[40]
		}, out dto4, out err);
		probe2.Sent.Clear();
		t.Check("sys/pending-media-stage-blocks-all-monitoring-io", dto5.Sys == null && !lc3LcdService2.Handle(SysRequest("CPU TEMP C", "52.4", 1), out RgbLcdDto dto6, out err2) && err2 == "job_busy" && dto6.Staged == 40 && probe2.Sent.Count == 0);
		probe2.Now += 120001L;
		lc3LcdService2.Handle(SysRequest(), out RgbLcdDto dto7, out err);
		t.Check("sys/expired-stage-allows-fresh-entry", dto7.Staged == 0 && dto7.Sys == "ok" && Enumerable.Count(probe2.Sent, (byte[] r) => r[1] == 94) == 1);
		Queue<Action> queue = new Queue<Action>();
		Probe probe3 = new Probe();
		Lc3LcdService lc3LcdService3 = Service(probe3, queue.Enqueue);
		lc3LcdService3.Handle(SysRequest(), out RgbLcdDto dto8, out err);
		lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto9, out err);
		t.Check("sys/asynchronous-acceptance-is-pending-not-confirmed", dto8.Sys == "pending" && dto9.Sys == "pending" && dto8.Job == null && probe3.Sent.Count == 0 && queue.Count == 1);
		t.Check("sys/native-pending-blocks-media-commands", !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "show",
			Type = "jpg",
			Slot = 9
		}, out dto4, out err2) && err2 == "job_busy" && queue.Count == 1);
		queue.Dequeue()();
		lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto10, out err);
		t.Check("sys/asynchronous-completion-confirms-status", dto10.Sys == "ok" && dto10.Job == null);
		Probe probe4 = new Probe();
		Lc3LcdService lc3LcdService4 = Service(probe4);
		lc3LcdService4.Handle(new RgbLcdRequestDto
		{
			Act = "preset"
		}, out RgbLcdDto dto11, out err);
		lc3LcdService4.Handle(SysRequest(), out dto4, out err);
		probe4.RejectCommand = 95;
		probe4.Sent.Clear();
		lc3LcdService4.Handle(SysRequest(), out RgbLcdDto dto12, out err);
		int ok3;
		if (dto12.Sys == "hid_5F_status_02" && dto12.Job?.Id == dto11.Job?.Id)
		{
			RgbLcdJobDto job = dto12.Job;
			if (job != null && job.Ok && job.Act == "preset" && Enumerable.Count(probe4.Sent, (byte[] r) => r[1] == 95) == 1)
			{
				ok3 = ((!probe4.Sent.Any((byte[] r) => r[1] == 94)) ? 1 : 0);
				goto IL_0dcd;
			}
		}
		ok3 = 0;
		goto IL_0dcd;
		IL_0dcd:
		t.Check("sys/native-update-status-is-visible-and-preserves-media-job", (byte)ok3 != 0);
		probe4.RejectCommand = 0;
		probe4.Sent.Clear();
		lc3LcdService4.Handle(SysRequest(), out RgbLcdDto dto13, out err);
		t.Check("sys/failure-invalidates-cache-next-explicit-call-reenters", dto13.Sys == "ok" && Enumerable.Count(probe4.Sent, (byte[] r) => r[1] == 94) == 1 && Enumerable.Count(probe4.Sent, (byte[] r) => r[1] == 95) == 1);
		Probe probe5 = new Probe
		{
			Model = "ROG RYUJIN II"
		};
		Service(probe5).Handle(SysRequest(), out RgbLcdDto dto14, out err);
		t.Check("sys/wrong-device-blocks-all-native-monitoring-writes", dto14.Sys == "identity_mismatch" && dto14.State == "unsupported" && probe5.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])));
		Probe probe6 = new Probe
		{
			OmitCommand = 220
		};
		Service(probe6).Handle(SysRequest(), out RgbLcdDto dto15, out err);
		t.Check("sys/config-timeout-never-enters-or-retries", dto15.Sys == "hid_DC_timeout" && probe6.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])) && Enumerable.Count(probe6.Sent, (byte[] r) => r[1] == 220) == 1);
		Probe hid = new Probe();
		int bulkOpens = 0;
		new Lc3LcdService(() =>
		{
			bulkOpens++;
			return new Lc3Open(null, "unsupported", "no bulk");
		}, () => hid.Now, (Action a) =>
		{
			a();
		}, () => new Lc3Open(hid, "ok", "hid-only")).Handle(SysRequest(), out RgbLcdDto dto16, out err);
		t.Check("sys/no-bulk-driver-needed", dto16.Sys == "ok" && bulkOpens == 0 && hid.BulkBytes.Count == 0);
		return;
		IL_0203:
		t.Check("sys/prior-user-job-and-quota-preserved", (byte)ok != 0);
		probe.Sent.Clear();
		lc3LcdService.Handle(SysRequest("CPU TEMP C", "--"), out RgbLcdDto dto17, out err);
		t.Check("sys/continuous-update-rechecks-identity-config-without-quota-or-reentry", dto17.Sys == "ok" && probe.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[6] { 134, 130, 129, 133, 220, 95 }) && dto17.Job?.Id == dto2.Job?.Id && dto17.FreeKb == dto.FreeKb);
		probe.Sent.Clear();
		lc3LcdService.Handle(SysRequest("CPU TEMP C", "52.4", 1), out RgbLcdDto dto18, out err);
		t.Check("sys/seq-one-forces-scene-reentry", dto18.Sys == "ok" && Enumerable.Count(probe.Sent, (byte[] r) => r[1] == 94) == 1 && Enumerable.Count(probe.Sent, (byte[] r) => r[1] == 95) == 1);
		probe.Sent.Clear();
		lc3LcdService.Handle(SysRequest("GPU TEMP C", "48"), out dto4, out err);
		t.Check("sys/label-change-reenters", Enumerable.Count(probe.Sent, (byte[] r) => r[1] == 94) == 1);
		probe.Sent.Clear();
		probe.Firmware = "AXLC2-S5F9-0105";
		lc3LcdService.Handle(SysRequest("GPU TEMP C", "49"), out RgbLcdDto dto19, out err);
		t.Check("sys/new-firmware-identity-invalidates-entry-cache", dto19.Sys == "ok" && Enumerable.Count(probe.Sent, (byte[] r) => r[1] == 94) == 1 && dto19.Fw == "AXLC2-S5F9-0105");
		Probe probe7 = new Probe();
		Lc3LcdService lc3LcdService5 = Service(probe7);
		RgbLcdRequestDto rgbLcdRequestDto = SysRequest();
		rgbLcdRequestDto.Items.Add(new RgbLcdSysItemDto
		{
			Label = "GPU TEMP C",
			Value = "49"
		});
		t.Check("sys/exactly-one-item-second-sensor-rejected", !lc3LcdService5.Handle(rgbLcdRequestDto, out dto4, out err2) && err2 == "bad_items" && probe7.Sent.Count == 0);
		RgbLcdRequestDto rgbLcdRequestDto2 = SysRequest();
		rgbLcdRequestDto2.Value = 1;
		t.Check("sys/unsupported-background-rejected", !lc3LcdService5.Handle(rgbLcdRequestDto2, out dto4, out err2) && err2 == "bad_value" && probe7.Sent.Count == 0);
		t.Check("sys/unsupported-sequence-rejected", !lc3LcdService5.Handle(SysRequest("CPU TEMP C", "52.4", 2), out dto4, out err2) && err2 == "bad_seq" && probe7.Sent.Count == 0);
		t.Check("sys/unsafe-label-and-nonnumeric-reading-rejected", !lc3LcdService5.Handle(SysRequest("CPU °C"), out dto4, out err2) && err2 == "bad_items" && !lc3LcdService5.Handle(SysRequest("CPU TEMP C", "52 C"), out dto4, out err2) && err2 == "bad_items" && probe7.Sent.Count == 0);
		string[] array = new string[3] { "preset", "show", "delete" };
		foreach (string text in array)
		{
			Probe probe8 = new Probe();
			Lc3LcdService lc3LcdService6 = Service(probe8);
			lc3LcdService6.Handle(SysRequest(), out dto4, out err);
			lc3LcdService6.Handle(new RgbLcdRequestDto
			{
				Act = text,
				Type = "jpg",
				Slot = 9
			}, out RgbLcdDto dto20, out err);
			probe8.Sent.Clear();
			lc3LcdService6.Handle(SysRequest(), out RgbLcdDto dto21, out err);
			t.Check("sys/" + text + "-invalidates-native-entry", dto20.Sys == null && dto21.Sys == "ok" && Enumerable.Count(probe8.Sent, (byte[] r) => r[1] == 94) == 1 && dto21.Job?.Id == dto20.Job?.Id);
		}
		Probe probe9 = new Probe();
		Lc3LcdService lc3LcdService7 = Service(probe9);
		lc3LcdService7.Handle(SysRequest(), out dto4, out err);
		Stage(lc3LcdService7, Jpeg(), out RgbLcdDto dto22, out err);
		probe9.Sent.Clear();
		lc3LcdService7.Handle(SysRequest(), out RgbLcdDto dto23, out err);
		if (dto22.Sys == null)
		{
			RgbLcdJobDto job = dto22.Job;
			if (job != null && job.Act == "upload" && job.Ok && dto23.Sys == "ok" && dto23.Job?.Id == dto22.Job?.Id)
			{
				ok2 = ((Enumerable.Count(probe9.Sent, (byte[] r) => r[1] == 94) == 1) ? 1 : 0);
				goto IL_0947;
			}
		}
		ok2 = 0;
		goto IL_0947;
	}

	private static bool Stage(Lc3LcdService service, byte[] jpeg, out RgbLcdDto dto, out string? error, string type = "jpg", int slot = 9)
	{
		if (!service.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = type,
			Slot = slot,
			Size = jpeg.Length
		}, out dto, out error) || error != null)
		{
			return false;
		}
		if (!service.Handle(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 0,
			Data = jpeg.Take(512).ToArray()
		}, out dto, out error) || error != null)
		{
			return false;
		}
		if (!service.Handle(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 1,
			Data = jpeg.Skip(512).ToArray()
		}, out dto, out error) || error != null)
		{
			return false;
		}
		if (service.Handle(new RgbLcdRequestDto
		{
			Act = "commit",
			Type = ((type == "jpg") ? null : type),
			Slot = slot
		}, out dto, out error))
		{
			return error == null;
		}
		return false;
	}

	private static byte[] Jpeg()
	{
		byte[] array = Convert.FromBase64String("/9j/4AAQSkZJRgABAQAAAQABAAD/2wBDAAgGBgcGBQgHBwcJCQgKDBQNDAsLDBkSEw8UHRofHh0aHBwgJC4nICIsIxwcKDcpLDAxNDQ0Hyc5PTgyPC4zNDL/2wBDAQkJCQwLDBgNDRgyIRwhMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjL/wAARCAHgAeADASIAAhEBAxEB/8QAFQABAQAAAAAAAAAAAAAAAAAAAAb/xAAUEAEAAAAAAAAAAAAAAAAAAAAA/8QAFQEBAQAAAAAAAAAAAAAAAAAAAAX/xAAUEQEAAAAAAAAAAAAAAAAAAAAA/9oADAMBAAIRAxEAPwCWAXE=");
		byte[] array2 = new byte[1636];
		Array.Copy(array, array2, array.Length);
		array2[array.Length] = 24;
		array2[^3] = 31;
		array2[^2] = byte.MaxValue;
		array2[^1] = 217;
		return array2;
	}

	internal static Lc3LcdService Service(Probe sim, Action<Action>? run = null)
	{
		return new Lc3LcdService(() => new Lc3Open(sim, "ok", "fixture"), () => sim.Now, run ?? ((Action<Action>)((Action a) =>
		{
			a();
		})));
	}
}
