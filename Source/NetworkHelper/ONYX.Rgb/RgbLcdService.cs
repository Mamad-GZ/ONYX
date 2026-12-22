using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.Rgb;

public sealed class RgbLcdService
{
	private sealed class JobFailed : Exception
	{
		public JobFailed(string why)
			: base(why)
		{
		}
	}

	public const int PartMax = 196608;

	public const int StageIdleMs = 120000;

	public const int FreshMs = 3000;

	private readonly Func<RyujinOpen> _open;

	private readonly Func<RyujinOpen> _openHid;

	private readonly Func<long> _now;

	private readonly Action<Action> _run;

	private readonly object _gate = new object();

	private RgbLcdDto _snap = new RgbLcdDto();

	private long? _snapAt;

	private RgbLcdJobDto? _job;

	private bool _refreshing;

	private int _jobSeq;

	private RyujinModel? _model;

	private bool _sysRunning;

	private string? _sysKey;

	private string? _sysErr;

	private byte[]? _stage;

	private byte _stageType;

	private int _stageLen;

	private int _stageSeq;

	private long _stageAt;

	private bool Busy
	{
		get
		{
			if (!_refreshing && !_sysRunning)
			{
				return _job?.Running ?? false;
			}
			return true;
		}
	}

	public RgbLcdService(Func<RyujinOpen> open, Func<long> nowMs, Action<Action> run, Func<RyujinOpen>? openHid = null)
	{
		_open = open;
		_openHid = openHid ?? open;
		_now = nowMs;
		_run = run;
	}

	public bool Handle(RgbLcdRequestDto? req, out RgbLcdDto dto, out string? err)
	{
		err = null;
		lock (_gate)
		{
			ExpireStage();
			switch (req?.Act)
			{
			case "info":
			{
				if (Busy)
				{
					break;
				}
				long? snapAt = _snapAt;
				if (snapAt.HasValue)
				{
					long valueOrDefault = snapAt.GetValueOrDefault();
					if (_now() - valueOrDefault <= 3000)
					{
						break;
					}
				}
				Start("refresh", null, -1, (RyujinLcdSession _) =>
				{
				});
				break;
			}
			case "begin":
			{
				if (!TypeOf(req.Type, out var t))
				{
					err = "bad_type";
					break;
				}
				if (req.Size < 32 || req.Size > 16777216)
				{
					err = "bad_size";
					break;
				}
				_stage = new byte[req.Size];
				_stageType = t;
				_stageLen = 0;
				_stageSeq = 0;
				_stageAt = _now();
				break;
			}
			case "part":
			{
				if (_stage == null)
				{
					err = "no_stage";
					break;
				}
				if (req.Seq != _stageSeq)
				{
					err = "bad_seq";
					break;
				}
				byte[] data = req.Data;
				if (data != null)
				{
					int value = data.Length;
					if (value > 0 && value <= 196608 && _stageLen + data.Length <= _stage.Length)
					{
						Buffer.BlockCopy(data, 0, _stage, _stageLen, data.Length);
						_stageLen += data.Length;
						_stageSeq++;
						_stageAt = _now();
						break;
					}
				}
				err = "bad_size";
				break;
			}
			case "commit":
			{
				if (_stage == null)
				{
					err = "no_stage";
					break;
				}
				if (_stageLen != _stage.Length)
				{
					err = "bad_size";
					break;
				}
				if (!RyujinLcdProtocol.Validate(_stage, _stageType, out int _, out string reason))
				{
					err = reason;
					DropStage();
					break;
				}
				if (Busy)
				{
					err = "job_busy";
					break;
				}
				byte[] file = _stage;
				byte type = _stageType;
				DropStage();
				Start("upload", TypeName(type), -1, (RyujinLcdSession s) =>
				{
					Upload(s, type, file);
				});
				break;
			}
			case "show":
			case "delete":
			{
				if (!TypeOf(req.Type, out var t2))
				{
					err = "bad_type";
					break;
				}
				if (req.Slot < 0 || req.Slot >= (_model?.Slots ?? 16))
				{
					err = "bad_slot";
					break;
				}
				if (Busy)
				{
					err = "job_busy";
					break;
				}
				byte slot = (byte)req.Slot;
				if (req.Act == "show")
				{
					Start("show", req.Type, slot, (RyujinLcdSession s) =>
					{
						Fail(s.Show(t2, slot) ? null : "no_reply");
					});
				}
				else
				{
					Start("delete", req.Type, slot, (RyujinLcdSession s) =>
					{
						Fail(s.Delete(t2, slot));
					});
				}
				break;
			}
			case "preset":
				if (Busy)
				{
					err = "job_busy";
					break;
				}
				Start("preset", null, -1, (RyujinLcdSession s) =>
				{
					Fail(s.ShowPreset() ? null : "no_reply");
				});
				break;
			case "bright":
			{
				int value = req.Value;
				if ((value < 0 || value > 100) ? true : false)
				{
					err = "bad_value";
					break;
				}
				if (Busy)
				{
					err = "job_busy";
					break;
				}
				int v = req.Value;
				Start("bright", null, -1, (RyujinLcdSession s) =>
				{
					Fail(s.SetBacklight(v) ? null : "no_reply");
				});
				break;
			}
			case "power":
			{
				int value = req.Value;
				if ((value < 0 || value > 100) ? true : false)
				{
					err = "bad_value";
					break;
				}
				if (Busy || _stage != null)
				{
					err = "job_busy";
					break;
				}
				int power = req.Value;
				_sysKey = (_sysErr = null);
				Start("power", null, -1, (RyujinLcdSession s) =>
				{
					Fail(s.SetBacklight(power) ? null : "no_reply");
					byte[] array = s.ReadStatus();
					Fail((array != null && array.Length > 7 && array[7] == power) ? null : "config_readback_mismatch");
				});
				break;
			}
			case "standby":
			{
				int value = req.Value;
				if ((value < 0 || value > 100) ? true : false)
				{
					err = "bad_value";
					break;
				}
				RyujinModel model = _model;
				if ((object)model != null && model.Gen != 2)
				{
					err = "standby_unsupported";
					break;
				}
				if (Busy || _stage != null)
				{
					err = "job_busy";
					break;
				}
				int standby = req.Value;
				Start("standby", null, -1, (RyujinLcdSession s) =>
				{
					Fail(s.SetStandbyBacklight(standby));
				});
				break;
			}
			case "sys":
			{
				int value = req.Value;
				if ((value < 0 || value > 1) ? true : false)
				{
					err = "bad_value";
					break;
				}
				List<RgbLcdSysItemDto> items = req.Items;
				if (items != null)
				{
					value = items.Count;
					if (value >= 1 && value <= 4 && !items.Any((RgbLcdSysItemDto x) => x == null || !RyujinLcdProtocol.SysTextOk(x.Label, x.Value)))
					{
						if (Busy)
						{
							err = "job_busy";
							break;
						}
						int theme = req.Value;
						List<(string, string)> items2 = items.Select((RgbLcdSysItemDto x) => (x.Label, x.Value)).ToList();
						string key = theme + "|" + string.Join("|", items2.Select(((string, string) x) => x.Item1));
						bool enter = req.Seq == 1 || key != _sysKey;
						Start(enter ? "sys_enter" : "sys", null, -1, (RyujinLcdSession s) =>
						{
							if (!s.Sys(theme, items2, enter))
							{
								throw new JobFailed("no_reply");
							}
							lock (_gate)
							{
								_sysKey = key;
							}
						});
						break;
					}
				}
				err = "bad_items";
				break;
			}
			default:
				err = "bad_request";
				break;
			}
			dto = Snapshot();
			return err == null;
		}
	}

	private static void Fail(string? why)
	{
		if (why != null)
		{
			throw new JobFailed(why);
		}
	}

	private void Upload(RyujinLcdSession s, byte type, byte[] file)
	{
		RyujinLcdProtocol.Disk disk = s.ReadDisk() ?? throw new JobFailed("no_disk");
		int num = RyujinLcdProtocol.FreeSlot((type == 2) ? disk.GifMap : disk.JpgMap, s.Model.Slots);
		if (num < 0 || RyujinLcdProtocol.FileCount(disk.JpgMap, disk.GifMap) >= 7)
		{
			throw new JobFailed("no_free_slot");
		}
		if ((file.Length + 1023) / 1024 > disk.FreeKb)
		{
			throw new JobFailed("no_space");
		}
		lock (_gate)
		{
			_job.Slot = num;
		}
		long num2 = _now();
		string text = s.Write(type, (byte)num, file, (int n, int total) =>
		{
			lock (_gate)
			{
				_job.Pct = ((total <= 0) ? 100 : (n * 100 / total));
			}
		});
		RgbLog.Info("lcd upload " + file.Length + " bytes in " + (_now() - num2) + "ms, longest ack " + s.LongestAckMs + "ms, foreign reports " + s.Foreign + ((s.Detail == null) ? "" : (", " + s.Detail)));
		if (text != null)
		{
			throw new JobFailed(text);
		}
		if (!s.Show(type, (byte)num))
		{
			throw new JobFailed("no_show");
		}
	}

	private void Start(string act, string? type, int slot, Action<RyujinLcdSession> work)
	{
		RgbLcdJobDto job = new RgbLcdJobDto
		{
			Act = act,
			Running = true,
			Type = type,
			Slot = slot,
			Id = ++_jobSeq
		};
		bool flag;
		switch (act)
		{
		case "refresh":
			_refreshing = true;
			break;
		case "sys":
		case "sys_enter":
			flag = true;
			goto IL_0089;
		default:
			{
				flag = false;
				goto IL_0089;
			}
			IL_0089:
			if (flag)
			{
				_sysRunning = true;
			}
			else
			{
				_job = job;
			}
			break;
		}
		_run(() =>
		{
			RunJob(job, work);
		});
	}

	private void RunJob(RgbLcdJobDto job, Action<RyujinLcdSession> work)
	{
		RgbLcdDto snap;
		string err;
		try
		{
			snap = RunOnDevice(job.Act, work, out err);
		}
		catch (Exception ex)
		{
			err = "internal";
			snap = new RgbLcdDto
			{
				State = "error",
				Why = ex.GetType().Name
			};
			RgbLog.Once("lcd:internal:" + ex.GetType().Name, "lcd job " + job.Act + " threw " + ex.GetType().Name + ": " + ex.Message);
		}
		Finish(job, snap, err);
	}

	private RgbLcdDto RunOnDevice(string act, Action<RyujinLcdSession> work, out string? err)
	{
		err = null;
		bool flag = ((act == "sys" || act == "sys_enter") ? true : false);
		bool flag2 = flag;
		RyujinOpen ryujinOpen = ((act == "upload") ? _open() : _openHid());
		RgbLcdDto result;
		if (ryujinOpen.Link == null)
		{
			result = new RgbLcdDto
			{
				State = ryujinOpen.State,
				Why = (string.IsNullOrEmpty(ryujinOpen.Why) ? null : ryujinOpen.Why)
			};
			ref string? reference = ref err;
			string text;
			if (ryujinOpen.State == "none")
			{
				text = "no_device";
			}
			else
			{
				text = ((ryujinOpen.State == "busy") ? "device_busy" : "open_failed");
			}
			reference = text;
		}
		else
		{
			using IRyujinLink io = ryujinOpen.Link;
			RyujinLcdSession ryujinLcdSession = new RyujinLcdSession(io, _now, ryujinOpen.Model);
			lock (_gate)
			{
				_model = ryujinOpen.Model ?? RyujinModel.II;
			}
			try
			{
				work(ryujinLcdSession);
			}
			catch (JobFailed jobFailed)
			{
				err = jobFailed.Message;
			}
			catch (InvalidOperationException ex)
			{
				err = "guard";
				RgbLog.Once("lcd:guard", "lcd " + ex.Message);
			}
			flag = flag2;
			if (!flag)
			{
				bool flag3 = ((act == "power" || act == "standby") ? true : false);
				flag = flag3;
			}
			if (flag)
			{
				byte[] array;
				if (act == "power")
				{
					array = ryujinLcdSession.ReadStatus();
				}
				else
				{
					array = ((act == "standby") ? ryujinLcdSession.StandbyStatus : null);
				}
				lock (_gate)
				{
					RgbLcdDto rgbLcdDto = new RgbLcdDto();
					rgbLcdDto.State = "ok";
					rgbLcdDto.TotalKb = _snap.TotalKb;
					rgbLcdDto.FreeKb = _snap.FreeKb;
					rgbLcdDto.Jpg = _snap.Jpg;
					rgbLcdDto.Gif = _snap.Gif;
					RgbLcdDto rgbLcdDto2 = rgbLcdDto;
					int backlight;
					if (act == "standby")
					{
						backlight = (RyujinLcdProtocol.ValidStandbyStatus(array) ? array[7] : (-1));
					}
					else if (act == "power")
					{
						backlight = ((array != null && array.Length > 7) ? Math.Min(100, (int)array[7]) : (-1));
					}
					else
					{
						backlight = _snap.Backlight;
					}
					rgbLcdDto2.Backlight = backlight;
					RgbLcdDto rgbLcdDto3 = rgbLcdDto;
					bool flag3 = ((act == "power" || act == "standby") ? true : false);
					RgbLcdDto rgbLcdDto4 = rgbLcdDto3;
					int standbyBacklight;
					if (flag3)
					{
						standbyBacklight = ((ryujinLcdSession.Model.Gen == 2 && RyujinLcdProtocol.ValidStandbyStatus(array)) ? array[12] : (-1));
					}
					else
					{
						standbyBacklight = _snap.StandbyBacklight;
					}
					rgbLcdDto4.StandbyBacklight = standbyBacklight;
					return rgbLcdDto;
				}
			}
			RyujinLcdProtocol.Disk disk = ryujinLcdSession.ReadDisk();
			byte[] array2 = ryujinLcdSession.ReadStatus();
			result = (((object)disk == null) ? new RgbLcdDto
			{
				State = "error",
				Why = "no_disk"
			} : new RgbLcdDto
			{
				State = "ok",
				TotalKb = disk.TotalKb,
				FreeKb = disk.FreeKb,
				Jpg = disk.JpgMap,
				Gif = disk.GifMap,
				Backlight = ((array2 != null && array2.Length > 7) ? Math.Min(100, (int)array2[7]) : (-1)),
				StandbyBacklight = ((ryujinLcdSession.Model.Gen == 2 && RyujinLcdProtocol.ValidStandbyStatus(array2)) ? array2[12] : (-1))
			});
		}
		return result;
	}

	private void Finish(RgbLcdJobDto job, RgbLcdDto snap, string? err)
	{
		string act = job.Act;
		bool flag = ((act == "refresh" || act == "sys") ? true : false);
		if (!flag || (err != null && _sysErr == null))
		{
			RgbLog.Info("lcd " + job.Act + ((job.Type == null) ? "" : (" " + job.Type)) + ((job.Slot >= 0) ? (" slot " + job.Slot) : "") + ((err == null) ? " ok" : (" failed: " + err + (string.IsNullOrEmpty(snap.Why) ? "" : (" (" + snap.Why + ")")))));
		}
		lock (_gate)
		{
			_snap = snap;
			_snapAt = _now();
			job.Running = false;
			if (job.Act == "refresh")
			{
				_refreshing = false;
			}
			act = job.Act;
			if ((act == "sys" || act == "sys_enter") ? true : false)
			{
				_sysRunning = false;
				_sysErr = err;
				if (err != null)
				{
					_sysKey = null;
				}
			}
			else
			{
				bool flag2;
				switch (job.Act)
				{
				case "show":
				case "preset":
				case "upload":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				if (flag2 && err == null)
				{
					_sysKey = null;
				}
			}
			job.Ok = err == null;
			job.Err = err;
			if (err == null && job.Act == "upload")
			{
				job.Pct = 100;
			}
		}
	}

	private RgbLcdDto Snapshot()
	{
		RgbLcdJobDto job = _job;
		return new RgbLcdDto
		{
			State = _snap.State,
			Why = _snap.Why,
			TotalKb = _snap.TotalKb,
			FreeKb = _snap.FreeKb,
			Jpg = _snap.Jpg,
			Gif = _snap.Gif,
			Backlight = _snap.Backlight,
			StandbyBacklight = _snap.StandbyBacklight,
			Staged = ((_stage != null) ? _stageLen : 0),
			Sys = (_sysErr ?? ((_sysKey == null) ? null : "ok")),
			Model = _model?.Name,
			Gen = (_model?.Gen ?? 0),
			SysMax = (_model?.SysMax ?? 0),
			Job = ((job == null) ? null : new RgbLcdJobDto
			{
				Act = job.Act,
				Running = job.Running,
				Ok = job.Ok,
				Err = job.Err,
				Pct = job.Pct,
				Type = job.Type,
				Slot = job.Slot,
				Id = job.Id
			})
		};
	}

	private void ExpireStage()
	{
		if (_stage != null && _now() - _stageAt > 120000)
		{
			DropStage();
		}
	}

	private void DropStage()
	{
		_stage = null;
		_stageLen = 0;
		_stageSeq = 0;
	}

	private static bool TypeOf(string? s, out byte t)
	{
		byte b = (byte)((s == "jpg") ? 1 : ((s == "gif") ? 2 : 0));
		t = b;
		return t != 0;
	}

	private static string TypeName(byte t)
	{
		if (t != 2)
		{
			return "jpg";
		}
		return "gif";
	}
}
