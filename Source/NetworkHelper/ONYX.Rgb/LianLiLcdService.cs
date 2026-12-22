using System;
using System.Collections.Generic;
using System.Threading;

namespace ONYX.Rgb;

public sealed class LianLiLcdService
{
	private sealed record Content(string Kind, IReadOnlyList<byte[]> Frames, IReadOnlyList<int> Delays, int Seq, int JobId);

	public const int PollMs = 2000;

	public const int AvailMs = 10000;

	public const int ReopenMs = 3000;

	public const int SettleMs = 10000;

	public const int InfoHoldMs = 15000;

	public const int FwTries = 3;

	public const int ForeignEveryMs = 1000;

	public const int IdleWaitMs = 1000;

	public const int ActiveWaitMs = 200;

	private readonly Func<LianLiOpen> _open;

	private readonly Func<long> _now;

	private readonly Func<bool> _foreignCheck;

	private readonly Action<Action> _startLoop;

	private readonly object _gate = new object();

	private bool _loopStarted;

	private Content? _content;

	private int _contentSeq;

	private int _bright = 100;

	private bool _brightSet;

	private int _brightJob;

	private int _powerJob;

	private int _powerValue;

	private int _appliedBright = -1;

	private bool _powerOff;

	private bool _powerTracking;

	private long _infoUntil;

	private RgbLcdJobDto? _job;

	private int _jobSeq;

	private byte[]? _stage;

	private string _stageType = "";

	private int _stageLen;

	private int _stageSeq;

	private long _stageAt;

	private string _state = "unknown";

	private string? _why;

	private LianLiModel? _model;

	private string? _fw;

	private LianLiHandshake? _hs;

	private bool _foreign;

	private ILianLiLink? _link;

	private LianLiLcdDevice? _dev;

	private bool _inited;

	private bool _absentSeen;

	private bool _modeSet;

	private int _fwTries;

	private int _sentSeq = -1;

	private int _brightSent = -1;

	private int _animIdx;

	private int _unready;

	private long _nextOpenAt;

	private long _settleUntil;

	private long _nextFrameAt;

	private long _lastPoll;

	private long _lastAvail;

	private long? _foreignAt;

	private bool _foreignHeld;

	private long? _foreignAbsentAt;

	public LianLiLcdService(Func<LianLiOpen> open, Func<long> nowMs, Action<Action> startLoop, Func<bool>? foreign = null)
	{
		_open = open;
		_now = nowMs;
		_startLoop = startLoop;
		_foreignCheck = foreign ?? ((Func<bool>)(() => false));
	}

	public static void RunForever(LianLiLcdService s)
	{
		while (true)
		{
			int value;
			try
			{
				value = s.Pump();
			}
			catch (Exception ex)
			{
				RgbLog.Once("lianli:pump:" + ex.GetType().Name, "lianli lcd pump threw " + ex.GetType().Name + ": " + ex.Message);
				s.DropAfterCrash();
				value = 1000;
			}
			Thread.Sleep(Math.Clamp(value, 1, 1000));
		}
	}

	public bool Handle(RgbLcdRequestDto? req, out RgbLcdDto dto, out string? err)
	{
		err = null;
		lock (_gate)
		{
			if (!_loopStarted)
			{
				_loopStarted = true;
				_startLoop(() =>
				{
					RunForever(this);
				});
			}
			long num = _now();
			if (_stage != null && num - _stageAt > 120000)
			{
				_stage = null;
			}
			if (_powerJob > 0 && req?.Act != "info")
			{
				err = "job_busy";
				dto = Snapshot();
				return false;
			}
			bool flag = _powerOff;
			if (flag)
			{
				bool flag2;
				switch (req?.Act)
				{
				case "begin":
				case "part":
				case "commit":
				case "frame":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			if (flag)
			{
				err = "job_busy";
				dto = Snapshot();
				return false;
			}
			switch (req?.Act)
			{
			case "info":
				_infoUntil = num + 15000;
				break;
			case "begin":
			{
				string type = req.Type;
				if ((!(type == "jpg") && !(type == "pack")) || 1 == 0)
				{
					err = "bad_type";
					break;
				}
				if (req.Size < 32 || req.Size > ((req.Type == "jpg") ? 153600 : 25165824))
				{
					err = "bad_size";
					break;
				}
				_stage = new byte[req.Size];
				_stageType = req.Type;
				_stageLen = 0;
				_stageSeq = 0;
				_stageAt = num;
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
						_stageAt = num;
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
				byte[] stage = _stage;
				string stageType = _stageType;
				_stage = null;
				List<byte[]> frames;
				List<int> delays;
				string reason3;
				if (stageType == "jpg")
				{
					if (!LianLiLcdProtocol.ValidateJpeg(stage, out string reason2))
					{
						err = reason2;
						break;
					}
					frames = new List<byte[]> { stage };
					delays = new List<int> { 0 };
				}
				else if (!LianLiLcdProtocol.ParsePack(stage, out frames, out delays, out reason3))
				{
					err = reason3;
					break;
				}
				_job = new RgbLcdJobDto
				{
					Act = "upload",
					Running = true,
					Type = stageType,
					Id = ++_jobSeq
				};
				SetContent((frames.Count == 1) ? "image" : "anim", frames, delays, _job.Id);
				RgbLog.Info("lianli lcd content " + stageType + " " + frames.Count + " frame(s), " + stage.Length + " bytes");
				break;
			}
			case "frame":
			{
				if (!LianLiLcdProtocol.ValidateJpeg(req.Data, out string reason))
				{
					err = reason;
					break;
				}
				SetContent((req.Seq == 1) ? "final" : "live", new List<byte[]> { req.Data }, new List<int> { 0 }, 0);
				break;
			}
			case "bright":
			{
				int value = req.Value;
				if ((value < 0 || value > 100) ? true : false)
				{
					err = "bad_value";
					break;
				}
				_bright = req.Value;
				_brightSet = true;
				_job = new RgbLcdJobDto
				{
					Act = "bright",
					Running = ((object)_content != null && !_powerOff),
					Ok = ((object)_content == null || _powerOff),
					Id = ++_jobSeq
				};
				_brightJob = (((object)_content != null && !_powerOff) ? _job.Id : 0);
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
				if (_stage == null)
				{
					RgbLcdJobDto job = _job;
					if (job == null || !job.Running)
					{
						_powerValue = req.Value;
						_powerTracking = true;
						_job = new RgbLcdJobDto
						{
							Act = "power",
							Running = true,
							Id = ++_jobSeq
						};
						_powerJob = _job.Id;
						break;
					}
				}
				err = "job_busy";
				break;
			}
			case "stop":
				if ((object)_content != null)
				{
					RgbLog.Info("lianli lcd stopped (" + _content.Kind + ")");
				}
				_content = null;
				break;
			default:
				err = "bad_request";
				break;
			}
			dto = Snapshot();
			return err == null;
		}
	}

	private void SetContent(string kind, IReadOnlyList<byte[]> frames, IReadOnlyList<int> delays, int jobId)
	{
		Content content = _content;
		if ((object)content != null && content.JobId > 0)
		{
			RgbLcdJobDto job = _job;
			if (job != null && job.Running && job.Id == content.JobId && job.Id != jobId)
			{
				job.Running = false;
				job.Err = "replaced";
			}
		}
		_content = new Content(kind, frames, delays, ++_contentSeq, jobId);
	}

	private RgbLcdDto Snapshot()
	{
		RgbLcdJobDto job = _job;
		LianLiHandshake? hs = _hs;
		RgbLcdDto rgbLcdDto = new RgbLcdDto
		{
			Family = "lianli",
			State = _state,
			Why = _why,
			Model = _model?.Name,
			Fw = _fw,
			Backlight = (_powerTracking ? _appliedBright : (_brightSet ? _bright : (-1))),
			SysMax = 4,
			Content = (_content?.Kind ?? "none"),
			Foreign = _foreign
		};
		int coolant;
		if (hs.HasValue)
		{
			LianLiHandshake valueOrDefault = hs.GetValueOrDefault();
			if (valueOrDefault.TempValid && valueOrDefault.CoolantC > 0f && (valueOrDefault.CoolantC != 1f || valueOrDefault.FanRpm != 0 || valueOrDefault.PumpRpm != 0))
			{
				coolant = (int)MathF.Round(valueOrDefault.CoolantC * 10f);
				goto IL_0114;
			}
		}
		coolant = -1;
		goto IL_0114;
		IL_0114:
		rgbLcdDto.Coolant = coolant;
		rgbLcdDto.PumpRpm = hs?.PumpRpm ?? (-1);
		rgbLcdDto.FanRpm = hs?.FanRpm ?? (-1);
		rgbLcdDto.Staged = ((_stage != null) ? _stageLen : 0);
		rgbLcdDto.Job = ((job == null) ? null : new RgbLcdJobDto
		{
			Act = job.Act,
			Running = job.Running,
			Ok = job.Ok,
			Err = job.Err,
			Type = job.Type,
			Slot = -1,
			Id = job.Id,
			Pct = ((!job.Running) ? 100 : 0)
		});
		return rgbLcdDto;
	}

	private void FinishJob(int id, string? err)
	{
		lock (_gate)
		{
			RgbLcdJobDto job = _job;
			if (job != null && job.Running && job.Id == id)
			{
				job.Running = false;
				job.Ok = err == null;
				job.Err = err;
				if (_powerJob == id)
				{
					_powerJob = 0;
				}
				RgbLog.Info("lianli lcd " + job.Act + ((err == null) ? " ok" : (" failed: " + err)));
			}
		}
	}

	private void FailPending(string err)
	{
		int id;
		lock (_gate)
		{
			RgbLcdJobDto job = _job;
			if (job == null || !job.Running)
			{
				return;
			}
			id = job.Id;
		}
		FinishJob(id, err);
	}

	private void SetState(string state, string? why)
	{
		lock (_gate)
		{
			_state = state;
			_why = (string.IsNullOrEmpty(why) ? null : why);
		}
	}

	public int Pump()
	{
		long num = _now();
		Content content;
		int powerJob;
		int num2;
		bool flag;
		lock (_gate)
		{
			content = (_powerOff ? null : _content);
			powerJob = _powerJob;
			num2 = ((powerJob > 0) ? _powerValue : _bright);
			flag = (object)_content != null || num < _infoUntil || (_job?.Running ?? false);
		}
		if (!flag)
		{
			Close();
			return 1000;
		}
		long? foreignAt = _foreignAt;
		if (foreignAt.HasValue)
		{
			long valueOrDefault = foreignAt.GetValueOrDefault();
			if (num - valueOrDefault < 1000)
			{
				goto IL_0193;
			}
		}
		_foreignAt = num;
		bool flag2;
		try
		{
			flag2 = _foreignCheck();
		}
		catch (Exception ex)
		{
			flag2 = true;
			RgbLog.Once("lianli:foreign-check", "lianli lcd conflict check failed " + ex.GetType().Name);
		}
		lock (_gate)
		{
			_foreign = flag2;
		}
		if (flag2)
		{
			_foreignHeld = true;
			_foreignAbsentAt = null;
		}
		else if (_foreignHeld)
		{
			long valueOrDefault2 = _foreignAbsentAt.GetValueOrDefault();
			if (!_foreignAbsentAt.HasValue)
			{
				valueOrDefault2 = num;
				_foreignAbsentAt = valueOrDefault2;
			}
			if (num - _foreignAbsentAt.Value >= 3000)
			{
				_foreignHeld = false;
			}
		}
		goto IL_0193;
		IL_0193:
		if (_foreignHeld)
		{
			Close();
			SetState("busy", "lconnect");
			FailPending("device_busy");
			return 1000;
		}
		if (_link == null)
		{
			if (num < _nextOpenAt)
			{
				return (int)Math.Min(1000L, _nextOpenAt - num);
			}
			LianLiOpen lianLiOpen = _open();
			if (lianLiOpen.Link == null)
			{
				SetState(lianLiOpen.State, lianLiOpen.Why);
				LianLiLcdService lianLiLcdService = this;
				string err;
				if (lianLiOpen.State == "none")
				{
					err = "no_device";
				}
				else
				{
					err = ((lianLiOpen.State == "busy") ? "device_busy" : "open_failed");
				}
				lianLiLcdService.FailPending(err);
				if (lianLiOpen.State == "none")
				{
					_absentSeen = true;
				}
				_nextOpenAt = num + 3000;
				return 1000;
			}
			_link = lianLiOpen.Link;
			_dev = new LianLiLcdDevice(lianLiOpen.Link);
			lock (_gate)
			{
				_model = lianLiOpen.Model;
				_state = "ok";
				_why = null;
			}
			_inited = false;
			_fwTries = 0;
			_sentSeq = -1;
			if (_absentSeen)
			{
				_absentSeen = false;
				_settleUntil = num + 10000;
			}
		}
		if (num < _settleUntil)
		{
			return (int)Math.Min(500L, _settleUntil - num);
		}
		LianLiLcdDevice dev = _dev;
		try
		{
			if (!_inited)
			{
				if (_fw == null && _fwTries < 3)
				{
					_fwTries++;
					string text = dev.ReadFirmware(1000, _now);
					if (text == null)
					{
						return 500;
					}
					lock (_gate)
					{
						_fw = text;
					}
					RgbLog.Info("lianli lcd " + (_model?.Name ?? "?") + " firmware " + text);
				}
				var (flag3, lianLiHandshake) = dev.Handshake(1000, _now);
				if (!flag3)
				{
					return Drop(num, "write");
				}
				if (lianLiHandshake.HasValue)
				{
					LianLiHandshake valueOrDefault3 = lianLiHandshake.GetValueOrDefault();
					lock (_gate)
					{
						_hs = valueOrDefault3;
					}
				}
				_inited = true;
				_modeSet = false;
				_unready = 0;
				_lastPoll = (_lastAvail = _now());
			}
			if (powerJob > 0 || ((object)content != null && (!_modeSet || _brightSent != num2)))
			{
				if (!dev.Control(num2))
				{
					return Drop(num, "write");
				}
				_modeSet = true;
				_brightSent = num2;
				lock (_gate)
				{
					_appliedBright = num2;
					if (powerJob > 0 && _powerJob == powerJob)
					{
						_bright = num2;
						_brightSet = true;
						_powerOff = num2 == 0;
						content = (_powerOff ? null : _content);
					}
				}
				if (powerJob > 0)
				{
					FinishJob(powerJob, null);
				}
			}
			int brightJob;
			lock (_gate)
			{
				brightJob = _brightJob;
				_brightJob = 0;
			}
			if (brightJob > 0)
			{
				FinishJob(brightJob, null);
			}
			if ((object)content != null)
			{
				if (content.Frames.Count == 1)
				{
					if (_sentSeq != content.Seq)
					{
						if (!dev.Frame(content.Frames[0]))
						{
							return Drop(num, "write");
						}
						_sentSeq = content.Seq;
						if (content.JobId > 0)
						{
							FinishJob(content.JobId, null);
						}
						if (content.Kind == "final")
						{
							lock (_gate)
							{
								if ((object)_content == content)
								{
									_content = null;
								}
							}
						}
					}
				}
				else
				{
					if (_sentSeq != content.Seq)
					{
						_sentSeq = content.Seq;
						_animIdx = 0;
						_nextFrameAt = num;
					}
					if (num >= _nextFrameAt)
					{
						if (!dev.Frame(content.Frames[_animIdx]))
						{
							return Drop(num, "write");
						}
						if (_animIdx == 0 && content.JobId > 0)
						{
							FinishJob(content.JobId, null);
						}
						int num3 = content.Delays[_animIdx];
						_nextFrameAt += num3;
						if (_nextFrameAt <= num)
						{
							_nextFrameAt = num + num3;
						}
						_animIdx = (_animIdx + 1) % content.Frames.Count;
					}
				}
			}
			long num4 = _now();
			int num5;
			if ((object)content != null)
			{
				IReadOnlyList<byte[]> frames = content.Frames;
				if (frames != null)
				{
					num5 = ((frames.Count > 1) ? 1 : 0);
					goto IL_073f;
				}
			}
			num5 = 0;
			goto IL_073f;
			IL_073f:
			bool flag4 = (byte)num5 != 0;
			if (num4 - _lastPoll >= 2000)
			{
				_lastPoll = num4;
				var (flag5, lianLiHandshake2) = dev.Handshake(flag4 ? 60 : 300, _now);
				if (!flag5)
				{
					return Drop(num4, "write");
				}
				if (lianLiHandshake2.HasValue)
				{
					LianLiHandshake valueOrDefault4 = lianLiHandshake2.GetValueOrDefault();
					lock (_gate)
					{
						_hs = valueOrDefault4;
					}
				}
			}
			if ((object)content != null && num4 - _lastAvail >= 10000)
			{
				_lastAvail = num4;
				var (flag6, flag7) = dev.Available(flag4 ? 60 : 300, _now);
				if (!flag6)
				{
					return Drop(num4, "write");
				}
				if (flag7 == false && ++_unready >= 3)
				{
					RgbLog.Info("lianli lcd reported not ready 3 times, re-initialising");
					_inited = false;
					_sentSeq = -1;
				}
				else if (flag7 != false)
				{
					_unready = 0;
				}
			}
		}
		catch (InvalidOperationException ex2)
		{
			RgbLog.Once("lianli:guard", "lianli lcd " + ex2.Message);
			lock (_gate)
			{
				_content = null;
			}
			FailPending("guard");
			Close();
			SetState("error", "guard");
			_nextOpenAt = num + 3000;
			return 1000;
		}
		if ((object)content != null)
		{
			IReadOnlyList<byte[]> frames = content.Frames;
			if (frames != null && frames.Count > 1)
			{
				return (int)Math.Clamp(_nextFrameAt - _now(), 1L, 200L);
			}
		}
		return 200;
	}

	private int Drop(long now, string why)
	{
		RgbLog.Once("lianli:drop:" + why, "lianli lcd link dropped (" + why + "), reopening");
		Close();
		_absentSeen = true;
		_nextOpenAt = now + 3000;
		SetState("error", why);
		int powerJob;
		lock (_gate)
		{
			powerJob = _powerJob;
		}
		if (powerJob > 0)
		{
			FinishJob(powerJob, why);
		}
		return 1000;
	}

	private void DropAfterCrash()
	{
		int powerJob;
		lock (_gate)
		{
			powerJob = _powerJob;
		}
		if (powerJob > 0)
		{
			FinishJob(powerJob, "internal");
		}
		Close();
		_nextOpenAt = _now() + 3000;
	}

	private void Close()
	{
		if (_link != null)
		{
			_modeSet = false;
			try
			{
				_link.Dispose();
			}
			catch (Exception ex)
			{
				RgbLog.Once("lianli:close", "lianli lcd close threw " + ex.GetType().Name);
			}
			_link = null;
			_dev = null;
			_inited = false;
		}
	}
}
