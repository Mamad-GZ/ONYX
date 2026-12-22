using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class LianLiLcdService
{
	private sealed record Content(string Kind, IReadOnlyList<byte[]> Frames, IReadOnlyList<int> Delays, int Seq, int JobId)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUJ());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ll());
			builder.Append((object?)Kind);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyV());
			builder.Append(Frames);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUj());
			builder.Append(Delays);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUK());
			builder.Append(Seq.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUk());
			builder.Append(JobId.ToString());
			return true;
		}
	}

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

	private string _stageType = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private int _stageLen;

	private int _stageSeq;

	private long _stageAt;

	private string _state = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();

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
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oB() + ex.GetType().Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ob() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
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
				_startLoop(delegate
				{
					RunForever(this);
				});
			}
			long num = _now();
			if (_stage != null && num - _stageAt > 120000)
			{
				_stage = null;
			}
			if (_powerJob > 0 && req?.Act != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp())
			{
				err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
				dto = Snapshot();
				return false;
			}
			bool flag = _powerOff;
			string text;
			if (flag)
			{
				text = req?.Act;
				flag = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC()) ? true : false);
			}
			if (flag)
			{
				err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
				dto = Snapshot();
				return false;
			}
			text = req?.Act;
			if (text == null)
			{
				goto IL_0355;
			}
			switch (text.Length)
			{
			case 4:
				break;
			default:
				goto IL_0355;
			case 5:
				goto IL_0370;
			case 6:
				goto IL_0566;
			}
			char c = text[0];
			if (c != 'i')
			{
				if (c != 'p')
				{
					if (c != 's' || !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq()))
					{
						goto IL_0355;
					}
					if ((object)_content != null)
					{
						RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.of() + _content.Kind + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					}
					_content = null;
				}
				else
				{
					if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF()))
					{
						goto IL_0355;
					}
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
							int num2 = data.Length;
							if (num2 > 0 && num2 <= 196608 && _stageLen + data.Length <= _stage.Length)
							{
								Buffer.BlockCopy(data, 0, _stage, _stageLen, data.Length);
								_stageLen += data.Length;
								_stageSeq++;
								_stageAt = num;
								goto IL_035c;
							}
						}
						err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
					}
				}
			}
			else
			{
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()))
				{
					goto IL_0355;
				}
				_infoUntil = num + 15000;
			}
			goto IL_035c;
			IL_035c:
			dto = Snapshot();
			return err == null;
			IL_0291:
			string stageType;
			_job = new RgbLcdJobDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(),
				Running = true,
				Type = stageType,
				Id = ++_jobSeq
			};
			List<byte[]> frames;
			List<int> delays;
			SetContent((frames.Count == 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mp(), frames, delays, _job.Id);
			byte[] stage;
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oD() + stageType + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + frames.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.od() + stage.Length + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oE());
			goto IL_035c;
			IL_0355:
			err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mr();
			goto IL_035c;
			IL_0566:
			c = text[0];
			if (c != 'b')
			{
				if (c != 'c' || !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf()))
				{
					goto IL_0355;
				}
				if (_stage == null)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mN();
				}
				else if (_stageLen != _stage.Length)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
				}
				else
				{
					stage = _stage;
					stageType = _stageType;
					_stage = null;
					if (stageType == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK())
					{
						if (LianLiLcdProtocol.ValidateJpeg(stage, out var reason))
						{
							frames = new List<byte[]> { stage };
							delays = new List<int> { 0 };
							goto IL_0291;
						}
						err = reason;
					}
					else
					{
						if (LianLiLcdProtocol.ParsePack(stage, out frames, out delays, out var reason2))
						{
							goto IL_0291;
						}
						err = reason2;
					}
				}
			}
			else
			{
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg()))
				{
					goto IL_0355;
				}
				int value = req.Value;
				if (value < 0 || value > 100)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR();
				}
				else
				{
					_bright = req.Value;
					_brightSet = true;
					_job = new RgbLcdJobDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
						Running = ((object)_content != null && !_powerOff),
						Ok = ((object)_content == null || _powerOff),
						Id = ++_jobSeq
					};
					_brightJob = (((object)_content != null && !_powerOff) ? _job.Id : 0);
				}
			}
			goto IL_035c;
			IL_0370:
			c = text[0];
			if (c != 'b')
			{
				if (c != 'f')
				{
					if (c != 'p' || !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()))
					{
						goto IL_0355;
					}
					int value2 = req.Value;
					if (value2 < 0 || value2 > 100)
					{
						err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR();
					}
					else
					{
						if (_stage == null)
						{
							RgbLcdJobDto job = _job;
							if (job == null || !job.Running)
							{
								_powerValue = req.Value;
								_powerTracking = true;
								_job = new RgbLcdJobDto
								{
									Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
									Running = true,
									Id = ++_jobSeq
								};
								_powerJob = _job.Id;
								goto IL_035c;
							}
						}
						err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
					}
				}
				else
				{
					if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC()))
					{
						goto IL_0355;
					}
					if (!LianLiLcdProtocol.ValidateJpeg(req.Data, out var reason3))
					{
						err = reason3;
					}
					else
					{
						SetContent((req.Seq == 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oe(), new List<byte[]> { req.Data }, new List<int> { 0 }, 0);
					}
				}
			}
			else
			{
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me()))
				{
					goto IL_0355;
				}
				string type = req.Type;
				if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK()) && !(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()))
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nm();
				}
				else if (req.Size < 32 || req.Size > ((req.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK()) ? 153600 : 25165824))
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
				}
				else
				{
					_stage = new byte[req.Size];
					_stageType = req.Type;
					_stageLen = 0;
					_stageSeq = 0;
					_stageAt = num;
				}
			}
			goto IL_035c;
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
				job.Err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oG();
			}
		}
		_content = new Content(kind, frames, delays, ++_contentSeq, jobId);
	}

	private RgbLcdDto Snapshot()
	{
		RgbLcdJobDto job = _job;
		LianLiHandshake? hs = _hs;
		RgbLcdDto obj = new RgbLcdDto
		{
			Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb(),
			State = _state,
			Why = _why,
			Model = _model?.Name,
			Fw = _fw,
			Backlight = (_powerTracking ? _appliedBright : (_brightSet ? _bright : (-1))),
			SysMax = 4,
			Content = (_content?.Kind ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()),
			Foreign = _foreign
		};
		int coolant;
		if (hs.HasValue)
		{
			LianLiHandshake valueOrDefault = hs.GetValueOrDefault();
			if (valueOrDefault.TempValid && valueOrDefault.CoolantC > 0f && (valueOrDefault.CoolantC != 1f || valueOrDefault.FanRpm != 0 || valueOrDefault.PumpRpm != 0))
			{
				coolant = (int)MathF.Round(valueOrDefault.CoolantC * 10f);
				goto IL_0115;
			}
		}
		coolant = -1;
		goto IL_0115;
		IL_0115:
		obj.Coolant = coolant;
		obj.PumpRpm = hs?.PumpRpm ?? (-1);
		obj.FanRpm = hs?.FanRpm ?? (-1);
		obj.Staged = ((_stage != null) ? _stageLen : 0);
		obj.Job = ((job == null) ? null : new RgbLcdJobDto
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
		return obj;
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
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.og() + job.Act + ((err == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oh() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oH() + err)));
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
				goto IL_018f;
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
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oi() + ex.GetType().Name);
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
		goto IL_018f;
		IL_018f:
		if (_foreignHeld)
		{
			Close();
			SetState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oJ());
			FailPending(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nu());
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
				string err = ((!(lianLiOpen.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw())) ? ((lianLiOpen.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nx()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MX());
				FailPending(err);
				if (lianLiOpen.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw())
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
				_state = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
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
					RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.og() + (_model?.Name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oK() + text);
				}
				var (flag3, lianLiHandshake) = dev.Handshake(1000, _now);
				if (!flag3)
				{
					return Drop(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mw());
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
					return Drop(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mw());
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
							return Drop(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mw());
						}
						_sentSeq = content.Seq;
						if (content.JobId > 0)
						{
							FinishJob(content.JobId, null);
						}
						if (content.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oF())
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
							return Drop(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mw());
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
					goto IL_0745;
				}
			}
			num5 = 0;
			goto IL_0745;
			IL_0745:
			bool flag4 = (byte)num5 != 0;
			if (num4 - _lastPoll >= 2000)
			{
				_lastPoll = num4;
				var (flag5, lianLiHandshake2) = dev.Handshake(flag4 ? 60 : 300, _now);
				if (!flag5)
				{
					return Drop(num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mw());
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
					return Drop(num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mw());
				}
				if (flag7 == false && ++_unready >= 3)
				{
					RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ok());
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
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.og() + ex2.Message);
			lock (_gate)
			{
				_content = null;
			}
			FailPending(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ol());
			Close();
			SetState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ol());
			_nextOpenAt = num + 3000;
			return 1000;
		}
		if ((object)content != null)
		{
			IReadOnlyList<byte[]> frames2 = content.Frames;
			if (frames2 != null && frames2.Count > 1)
			{
				return (int)Math.Clamp(_nextFrameAt - _now(), 1L, 200L);
			}
		}
		return 200;
	}

	private int Drop(long now, string why)
	{
		RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oM() + why, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.om() + why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oN());
		Close();
		_absentSeen = true;
		_nextOpenAt = now + 3000;
		SetState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), why);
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
			FinishJob(powerJob, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO());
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
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.on(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oO() + ex.GetType().Name);
			}
			_link = null;
			_dev = null;
			_inited = false;
		}
	}
}
