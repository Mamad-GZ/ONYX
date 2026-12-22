using System;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
			string text = req?.Act;
			char c;
			int frames;
			if (text != null)
			{
				frames = text.Length;
				switch (frames)
				{
				case 4:
					break;
				case 7:
					goto IL_02cb;
				case 3:
					goto IL_03c6;
				default:
					goto IL_0561;
				case 6:
					goto IL_056d;
				case 5:
					goto IL_0667;
				}
				c = text[0];
				if (c != 'i')
				{
					if (c != 'p')
					{
						if (c == 's' && text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK())
						{
							goto IL_01e5;
						}
					}
					else if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF())
					{
						if (_stage == null)
						{
							err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mN();
						}
						else if (req.Seq != _stageSeq)
						{
							err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mn();
						}
						else
						{
							byte[] data = req.Data;
							if (data != null)
							{
								frames = data.Length;
								if (frames > 0 && frames <= 196608 && _stageLen + data.Length <= _stage.Length)
								{
									Buffer.BlockCopy(data, 0, _stage, _stageLen, data.Length);
									_stageLen += data.Length;
									_stageSeq++;
									_stageAt = _now();
									goto IL_0363;
								}
							}
							err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
						}
						goto IL_0363;
					}
				}
				else if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp())
				{
					if (!Busy)
					{
						long? snapAt = _snapAt;
						if (snapAt.HasValue)
						{
							long valueOrDefault = snapAt.GetValueOrDefault();
							if (_now() - valueOrDefault <= 3000)
							{
								goto IL_0363;
							}
						}
						Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nj(), null, -1, delegate
						{
						});
					}
					goto IL_0363;
				}
			}
			goto IL_0561;
			IL_07a3:
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk())
			{
				goto IL_01e5;
			}
			goto IL_0561;
			IL_0363:
			dto = Snapshot();
			return err == null;
			IL_07b8:
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg())
			{
				frames = req.Value;
				if (frames < 0 || frames > 100)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR();
				}
				else if (Busy)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
				}
				else
				{
					int v = req.Value;
					Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(), null, -1, delegate(RyujinLcdSession s)
					{
						Fail(s.SetBacklight(v) ? null : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nG());
					});
				}
				goto IL_0363;
			}
			goto IL_0561;
			IL_03c6:
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo())
			{
				frames = req.Value;
				if (frames < 0 || frames > 1)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR();
				}
				else
				{
					List<RgbLcdSysItemDto> items3 = req.Items;
					if (items3 != null)
					{
						frames = items3.Count;
						if (frames >= 1 && frames <= 4 && !items3.Any((RgbLcdSysItemDto x) => x == null || !RyujinLcdProtocol.SysTextOk(x.Label, x.Value)))
						{
							if (Busy)
							{
								err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
							}
							else
							{
								int theme = req.Value;
								List<(string, string)> items2 = items3.Select((RgbLcdSysItemDto x) => (Label: x.Label, Value: x.Value)).ToList();
								string key = theme + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), items2.Select(((string, string) x) => x.Item1));
								bool enter = req.Seq == 1 || key != _sysKey;
								Start(enter ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nn() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(), null, -1, delegate(RyujinLcdSession s)
								{
									if (!s.Sys(theme, items2, enter))
									{
										throw new JobFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nG());
									}
									lock (_gate)
									{
										_sysKey = key;
									}
								});
							}
							goto IL_0363;
						}
					}
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NN();
				}
				goto IL_0363;
			}
			goto IL_0561;
			IL_0597:
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf())
			{
				string reason;
				if (_stage == null)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mN();
				}
				else if (_stageLen != _stage.Length)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
				}
				else if (!RyujinLcdProtocol.Validate(_stage, _stageType, out frames, out reason))
				{
					err = reason;
					DropStage();
				}
				else if (Busy)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
				}
				else
				{
					byte[] file = _stage;
					byte type = _stageType;
					DropStage();
					Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), TypeName(type), -1, delegate(RyujinLcdSession s)
					{
						Upload(s, type, file);
					});
				}
				goto IL_0363;
			}
			goto IL_0561;
			IL_02cb:
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS())
			{
				frames = req.Value;
				if (frames < 0 || frames > 100)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR();
				}
				else
				{
					RyujinModel model = _model;
					if ((object)model != null && model.Gen != 2)
					{
						err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.os();
					}
					else if (Busy || _stage != null)
					{
						err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
					}
					else
					{
						int standby = req.Value;
						Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS(), null, -1, delegate(RyujinLcdSession s)
						{
							Fail(s.SetStandbyBacklight(standby));
						});
					}
				}
				goto IL_0363;
			}
			goto IL_0561;
			IL_0561:
			err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mr();
			goto IL_0363;
			IL_0667:
			c = text[0];
			if (c != 'b')
			{
				if (c == 'p' && text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())
				{
					frames = req.Value;
					if (frames < 0 || frames > 100)
					{
						err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR();
					}
					else if (Busy || _stage != null)
					{
						err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
					}
					else
					{
						int power = req.Value;
						_sysKey = (_sysErr = null);
						Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), null, -1, delegate(RyujinLcdSession s)
						{
							Fail(s.SetBacklight(power) ? null : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nG());
							byte[] array = s.ReadStatus();
							Fail((array != null && array.Length > 7 && array[7] == power) ? null : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Od());
						});
					}
					goto IL_0363;
				}
			}
			else if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me())
			{
				if (!TypeOf(req.Type, out var t3))
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nm();
				}
				else if (req.Size < 32 || req.Size > 16777216)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
				}
				else
				{
					_stage = new byte[req.Size];
					_stageType = t3;
					_stageLen = 0;
					_stageSeq = 0;
					_stageAt = _now();
				}
				goto IL_0363;
			}
			goto IL_0561;
			IL_01e5:
			if (!TypeOf(req.Type, out var t2))
			{
				err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nm();
			}
			else if (req.Slot < 0 || req.Slot >= (_model?.Slots ?? 16))
			{
				err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM();
			}
			else if (Busy)
			{
				err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
			}
			else
			{
				byte slot = (byte)req.Slot;
				if (req.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK())
				{
					Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(), req.Type, slot, delegate(RyujinLcdSession s)
					{
						Fail(s.Show(t2, slot) ? null : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nG());
					});
				}
				else
				{
					Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(), req.Type, slot, delegate(RyujinLcdSession s)
					{
						Fail(s.Delete(t2, slot));
					});
				}
			}
			goto IL_0363;
			IL_056d:
			switch (text[0])
			{
			case 'p':
				break;
			default:
				goto IL_0561;
			case 'c':
				goto IL_0597;
			case 'd':
				goto IL_07a3;
			case 'b':
				goto IL_07b8;
			}
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL())
			{
				if (Busy)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
				}
				else
				{
					Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL(), null, -1, delegate(RyujinLcdSession s)
					{
						Fail(s.ShowPreset() ? null : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nG());
					});
				}
				goto IL_0363;
			}
			goto IL_0561;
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
		RyujinLcdProtocol.Disk disk = s.ReadDisk() ?? throw new JobFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oT());
		int num = RyujinLcdProtocol.FreeSlot((type == 2) ? disk.GifMap : disk.JpgMap, s.Model.Slots);
		if (num < 0 || RyujinLcdProtocol.FileCount(disk.JpgMap, disk.GifMap) >= 7)
		{
			throw new JobFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ot());
		}
		if ((file.Length + 1023) / 1024 > disk.FreeKb)
		{
			throw new JobFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OJ());
		}
		lock (_gate)
		{
			_job.Slot = num;
		}
		long num2 = _now();
		string text = s.Write(type, (byte)num, file, delegate(int n, int total)
		{
			lock (_gate)
			{
				_job.Pct = ((total <= 0) ? 100 : (n * 100 / total));
			}
		});
		RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oU() + file.Length + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ou() + (_now() - num2) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oV() + s.LongestAckMs + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ov() + s.Foreign + ((s.Detail == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW() + s.Detail)));
		if (text != null)
		{
			throw new JobFailed(text);
		}
		if (!s.Show(type, (byte)num))
		{
			throw new JobFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ow());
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
		if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nj())
		{
			_refreshing = true;
		}
		else if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo() || ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nn()) ? true : false))
		{
			_sysRunning = true;
		}
		else
		{
			_job = job;
		}
		_run(delegate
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
			err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO();
			snap = new RgbLcdDto
			{
				State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(),
				Why = ex.GetType().Name
			};
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oX() + ex.GetType().Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ox() + job.Act + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oY() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
		}
		Finish(job, snap, err);
	}

	private RgbLcdDto RunOnDevice(string act, Action<RyujinLcdSession> work, out string? err)
	{
		err = null;
		bool flag = ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nn()) ? true : false);
		bool flag2 = flag;
		RyujinOpen ryujinOpen = ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO()) ? _open() : _openHid());
		RgbLcdDto result;
		if (ryujinOpen.Link == null)
		{
			result = new RgbLcdDto
			{
				State = ryujinOpen.State,
				Why = (string.IsNullOrEmpty(ryujinOpen.Why) ? null : ryujinOpen.Why)
			};
			string text = ((!(ryujinOpen.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw())) ? ((ryujinOpen.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nx()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MX());
			err = text;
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
				err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ol();
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oZ() + ex.Message);
			}
			flag = flag2;
			if (!flag)
			{
				flag = ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS()) ? true : false);
			}
			if (flag)
			{
				byte[] array = ((!(act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())) ? ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS()) ? ryujinLcdSession.StandbyStatus : null) : ryujinLcdSession.ReadStatus());
				lock (_gate)
				{
					RgbLcdDto obj = new RgbLcdDto
					{
						State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
						TotalKb = _snap.TotalKb,
						FreeKb = _snap.FreeKb,
						Jpg = _snap.Jpg,
						Gif = _snap.Gif
					};
					int backlight = ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS()) ? (RyujinLcdProtocol.ValidStandbyStatus(array) ? array[7] : (-1)) : ((!(act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())) ? _snap.Backlight : ((array != null && array.Length > 7) ? Math.Min(100, (int)array[7]) : (-1))));
					obj.Backlight = backlight;
					RgbLcdDto rgbLcdDto = obj;
					int num = ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS()) ? 1 : 0);
					RgbLcdDto rgbLcdDto2 = rgbLcdDto;
					int standbyBacklight = ((num == 0) ? _snap.StandbyBacklight : ((ryujinLcdSession.Model.Gen == 2 && RyujinLcdProtocol.ValidStandbyStatus(array)) ? array[12] : (-1)));
					rgbLcdDto2.StandbyBacklight = standbyBacklight;
					return obj;
				}
			}
			RyujinLcdProtocol.Disk disk = ryujinLcdSession.ReadDisk();
			byte[] array2 = ryujinLcdSession.ReadStatus();
			result = (((object)disk == null) ? new RgbLcdDto
			{
				State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(),
				Why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oT()
			} : new RgbLcdDto
			{
				State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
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
		if ((!(act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nj()) && (!(act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo()) || 1 == 0)) || (err != null && _sysErr == null))
		{
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oZ() + job.Act + ((job.Type == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + job.Type)) + ((job.Slot >= 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oz() + job.Slot) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + ((err == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oh() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oH() + err + (string.IsNullOrEmpty(snap.Why) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + snap.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh())))));
		}
		lock (_gate)
		{
			_snap = snap;
			_snapAt = _now();
			job.Running = false;
			if (job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nj())
			{
				_refreshing = false;
			}
			act = job.Act;
			if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo() || ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nn()) ? true : false))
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
				act = job.Act;
				if ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL() || ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO()) ? true : false)) && err == null)
				{
					_sysKey = null;
				}
			}
			job.Ok = err == null;
			job.Err = err;
			if (err == null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO())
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
			Sys = (_sysErr ?? ((_sysKey == null) ? null : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())),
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
		byte b = (byte)((s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK()) ? 1u : ((s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA()) ? 2u : 0u));
		t = b;
		return t != 0;
	}

	private static string TypeName(byte t)
	{
		if (t != 2)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA();
	}
}
