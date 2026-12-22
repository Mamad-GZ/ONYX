using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class Lc3LcdService
{
	public const int PhotoSlot = 9;

	public const int MaxPhotoBytes = 60000;

	public const int AnimationSlot = 5;

	public const int MaxAnimationBytes = 16777216;

	private readonly Func<Lc3Open> _open;

	private readonly Func<Lc3Open> _openHid;

	private readonly Func<long> _now;

	private readonly Action<Action> _run;

	private readonly object _gate = new object();

	private RgbLcdDto _snap = Empty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP());

	private RgbLcdJobDto? _job;

	private bool _busy;

	private bool _sysPending;

	private string? _sysLabel;

	private string? _sysIdentity;

	private string? _sysErr;

	private long? _at;

	private int _seq;

	private byte[]? _stage;

	private int _length;

	private int _part;

	private string? _stageType;

	private int _stageSlot = -1;

	private long _stageAt;

	public Lc3LcdService(Func<Lc3Open> open, Func<long> nowMs, Action<Action> run, Func<Lc3Open>? openHid = null)
	{
		_open = open;
		_openHid = openHid ?? open;
		_now = nowMs;
		_run = run;
	}

	public bool Handle(RgbLcdRequestDto? req, out RgbLcdDto dto, out string? err)
	{
		lock (_gate)
		{
			err = null;
			if (_stage != null && _now() - _stageAt > 120000)
			{
				DropStage();
			}
			string text;
			char c;
			if (req?.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp())
			{
				if (!_busy)
				{
					long? at = _at;
					if (!at.HasValue || _now() - _at > 3000)
					{
						Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nj(), null);
					}
				}
			}
			else
			{
				if (!_busy)
				{
					text = req?.Act;
					if (text != null)
					{
						switch (text.Length)
						{
						case 5:
							break;
						case 4:
							goto IL_0262;
						case 3:
							goto IL_03c5;
						case 6:
							goto IL_049e;
						default:
							goto IL_0615;
						}
						c = text[0];
						if (c != 'b')
						{
							if (c == 'p' && text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())
							{
								int value = req.Value;
								if (value < 0 || value > 100)
								{
									err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR();
								}
								else if (_stage != null)
								{
									err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
								}
								else
								{
									Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), null, req.Value);
								}
								goto IL_038f;
							}
						}
						else if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me())
						{
							if (MediaSlot(req.Type, req.Slot, out err))
							{
								if (req.Size < 32 || req.Size > ((req.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl()) ? 16777216 : 60000))
								{
									err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
								}
								else
								{
									_stage = new byte[req.Size];
									_length = (_part = 0);
									_stageAt = _now();
									_stageType = req.Type;
									_stageSlot = req.Slot;
									ClearSys();
								}
							}
							goto IL_038f;
						}
					}
					goto IL_0615;
				}
				err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
			}
			goto IL_038f;
			IL_05c9:
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg())
			{
				int value = req.Value;
				if (value < 0 || value > 100)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR();
				}
				else
				{
					Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(), null, req.Value);
				}
				goto IL_038f;
			}
			goto IL_0615;
			IL_03c5:
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo())
			{
				if (_stage != null)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
				}
				else if (req.Value != 0)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR();
				}
				else
				{
					int value = req.Seq;
					if (value != 0 && value != 1)
					{
						err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mn();
					}
					else
					{
						List<RgbLcdSysItemDto> items = req.Items;
						if (items != null && items.Count == 1)
						{
							RgbLcdSysItemDto rgbLcdSysItemDto = items[0];
							if (rgbLcdSysItemDto != null && Lc3LcdProtocol.SysTextOk(rgbLcdSysItemDto.Label, rgbLcdSysItemDto.Value))
							{
								Start((req.Seq == 1 || _sysLabel != rgbLcdSysItemDto.Label) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nn() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(), null, 0, null, rgbLcdSysItemDto.Label, rgbLcdSysItemDto.Value);
								goto IL_038f;
							}
						}
						err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NN();
					}
				}
				goto IL_038f;
			}
			goto IL_0615;
			IL_04cb:
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf())
			{
				Lc3Avi.Info info;
				if (_stage == null)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mN();
				}
				else if (req.Slot != _stageSlot)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM();
				}
				else if (req.Type != _stageType && (req.Type != null || !(_stageType == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK())))
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nm();
				}
				else if (_length != _stage.Length)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
				}
				else if (!((_stageType == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl()) ? Lc3Avi.Validate(_stage, out info, out err) : Lc3LcdProtocol.ValidateJpeg(_stage, out err)))
				{
					DropStage();
				}
				else
				{
					err = null;
					byte[] stage = _stage;
					string stageType = _stageType;
					DropStage();
					Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), stage, 0, stageType);
				}
				goto IL_038f;
			}
			goto IL_0615;
			IL_0351:
			if (MediaSlot(req.Type, req.Slot, out err))
			{
				Start(req.Act, null, 0, req.Type);
			}
			goto IL_038f;
			IL_0262:
			c = text[0];
			if (c != 'p')
			{
				if (c == 's' && text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK())
				{
					goto IL_0351;
				}
			}
			else if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF())
			{
				if (_stage == null)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mN();
				}
				else if (req.Seq != _part)
				{
					err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mn();
				}
				else
				{
					byte[] data = req.Data;
					if (data == null || data.Length == 0 || data.Length > 196608 || data.Length > _stage.Length - _length)
					{
						err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
					}
					else
					{
						Buffer.BlockCopy(data, 0, _stage, _length, data.Length);
						_length += data.Length;
						_part++;
						_stageAt = _now();
					}
				}
				goto IL_038f;
			}
			goto IL_0615;
			IL_038f:
			dto = Snapshot();
			return err == null;
			IL_03a3:
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL())
			{
				Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL(), null);
				goto IL_038f;
			}
			goto IL_0615;
			IL_049e:
			switch (text[0])
			{
			case 'd':
				break;
			case 'p':
				goto IL_03a3;
			case 'c':
				goto IL_04cb;
			case 'b':
				goto IL_05c9;
			default:
				goto IL_0615;
			}
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk())
			{
				goto IL_0351;
			}
			goto IL_0615;
			IL_0615:
			err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mr();
			goto IL_038f;
		}
	}

	private static bool MediaSlot(string? type, int slot, out string? error)
	{
		object obj = ((!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK()) && (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl()) || 1 == 0)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nm() : ((slot != ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl()) ? 5 : 9)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM() : null));
		error = (string)obj;
		return error == null;
	}

	private void Start(string act, byte[]? media, int value = 0, string? type = null, string? label = null, string? reading = null)
	{
		byte[] media2 = media;
		string label2 = label;
		string reading2 = reading;
		_busy = true;
		bool sysPending = ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nn()) ? true : false);
		bool flag = (_sysPending = sysPending);
		if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL() || ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()) ? true : false))
		{
			ClearSys();
		}
		RgbLcdJobDto rgbLcdJobDto = new RgbLcdJobDto();
		rgbLcdJobDto.Act = act;
		rgbLcdJobDto.Id = ++_seq;
		rgbLcdJobDto.Running = true;
		rgbLcdJobDto.Type = ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() || ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk()) ? true : false)) ? type : null);
		RgbLcdJobDto rgbLcdJobDto2 = rgbLcdJobDto;
		int num = ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk()) ? 1 : 0);
		RgbLcdJobDto rgbLcdJobDto3 = rgbLcdJobDto2;
		int slot = ((num == 0) ? (-1) : ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl()) ? 5 : 9));
		rgbLcdJobDto3.Slot = slot;
		RgbLcdJobDto job = rgbLcdJobDto;
		if (act != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nj() && !flag)
		{
			_job = job;
		}
		try
		{
			_run(delegate
			{
				Run(job, media2, value, label2, reading2);
			});
		}
		catch (Exception ex)
		{
			_busy = false;
			job.Running = false;
			job.Err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO();
			ClearSys();
			if (flag)
			{
				_sysErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO();
			}
			_snap = Empty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), ex.GetType().Name);
			_at = _now();
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.No() + ex.GetType().Name);
		}
	}

	private void Run(RgbLcdJobDto job, byte[]? media, int value, string? label, string? reading)
	{
		long num = _now();
		RgbLcdDto rgbLcdDto = Empty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My());
		string act = job.Act;
		bool flag = ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nn()) ? true : false);
		bool flag2 = flag;
		bool flag3 = job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nn();
		string text = null;
		string text2 = null;
		try
		{
			Lc3Open opened = ((job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO()) ? _open() : _openHid());
			if (opened.Link == null)
			{
				rgbLcdDto = Empty(opened.State, opened.Detail);
				text2 = OpenError(opened, job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO());
			}
			else
			{
				using IRyujinLink io = opened.Link;
				Lc3LcdSession lc3LcdSession = new Lc3LcdSession(io, _now);
				Lc3LcdProtocol.Identity identity = lc3LcdSession.ReadIdentity();
				if ((object)identity == null)
				{
					RgbLcdDto rgbLcdDto2 = rgbLcdDto;
					string? obj = lc3LcdSession.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NP();
					string text3 = obj;
					rgbLcdDto2.Why = obj;
					text2 = text3;
				}
				else
				{
					rgbLcdDto.Model = identity.Model;
					rgbLcdDto.Fw = identity.MainFirmware;
					bool compatible = identity.Compatible;
					RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Np() + identity.Model + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + identity.MainFirmware, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NQ() + identity.Model + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nq() + identity.MainFirmware + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NR() + identity.SecondaryFirmware + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nr() + identity.Vendor + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NS() + (compatible ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ns()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nt());
					if (!compatible)
					{
						text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NU();
						rgbLcdDto.State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu();
						rgbLcdDto.Why = text2;
					}
					else
					{
						byte[] array = lc3LcdSession.ReadConfig();
						if (array != null)
						{
							rgbLcdDto.State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
							rgbLcdDto.Backlight = array[2];
							rgbLcdDto.Rotation = array[0];
							if (flag2 || job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())
							{
								rgbLcdDto.TotalKb = _snap.TotalKb;
								rgbLcdDto.FreeKb = _snap.FreeKb;
							}
							if (flag2)
							{
								text = identity.Model + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + identity.MainFirmware + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + identity.SecondaryFirmware;
								flag3 |= text != _sysIdentity;
							}
							RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nv() + Convert.ToHexString(array), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NW() + Convert.ToHexString(array) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nw());
							act = job.Act;
							if (act != null)
							{
								switch (act.Length)
								{
								case 3:
									if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo())
									{
										goto IL_032f;
									}
									goto IL_07c0;
								case 9:
									if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nn())
									{
										goto IL_032f;
									}
									goto IL_07c0;
								case 6:
									break;
								case 5:
									if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())
									{
										flag = lc3LcdSession.SetPower(value);
										goto IL_0427;
									}
									goto IL_07c0;
								default:
									goto IL_07c0;
								case 7:
									if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nj())
									{
										flag = true;
										goto IL_0427;
									}
									goto IL_07c0;
								case 4:
									{
										if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK())
										{
											flag = ((job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl()) ? lc3LcdSession.ShowAnimation(job.Slot) : lc3LcdSession.ShowJpeg(job.Slot));
											goto IL_0427;
										}
										goto IL_07c0;
									}
									IL_032f:
									flag = lc3LcdSession.Sys(label, reading, flag3);
									goto IL_0427;
								}
								char c = act[0];
								if ((uint)c <= 100u)
								{
									if (c != 'b')
									{
										if (c == 'd' && act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk())
										{
											flag = ((job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl()) ? lc3LcdSession.DeleteAnimation(job.Slot) : lc3LcdSession.DeleteJpeg(job.Slot));
											goto IL_0427;
										}
									}
									else if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg())
									{
										flag = lc3LcdSession.SetBacklight(value);
										goto IL_0427;
									}
								}
								else if (c != 'p')
								{
									if (c == 'u' && act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO())
									{
										flag = Upload(lc3LcdSession, media, job);
										goto IL_0427;
									}
								}
								else if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL())
								{
									flag = lc3LcdSession.ShowPreset();
									goto IL_0427;
								}
							}
							goto IL_07c0;
						}
						string text3 = (rgbLcdDto.Why = lc3LcdSession.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NV());
						text2 = text3;
					}
				}
				goto end_IL_00c9;
				IL_0427:
				bool flag4 = flag;
				flag = job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl();
				if (flag)
				{
					act = job.Act;
					flag = ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK()) ? true : false);
				}
				if (flag)
				{
					RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NX() + job.Act + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nx() + job.Slot + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NY() + lc3LcdSession.FlashCommitMs + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ny() + lc3LcdSession.AnimationStageMs + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NZ() + lc3LcdSession.AnimationPlayMs + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nz() + (flag4 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.na() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nB());
					if (flag4)
					{
						Lc3LcdSession.AnimationReadback animationReadback = lc3LcdSession.ProbeAnimation(job.Slot);
						RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nb() + job.Slot + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nC() + animationReadback.D0 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nc() + animationReadback.D0Result + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nD() + animationReadback.Dd + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nd() + animationReadback.DdResult + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nE() + ((!animationReadback.ExpectedStageMatch.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP() : (animationReadback.ExpectedStageMatch.Value ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ne())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nf() + animationReadback.ElapsedMs + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nB());
					}
				}
				if (!flag4)
				{
					text2 = job.Err ?? lc3LcdSession.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nG();
					if (!flag2 || text2 != _sysErr)
					{
						RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ng() + job.Act + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nH() + (job.Type ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nx() + job.Slot + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nh() + lc3LcdSession.Stage + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nI() + lc3LcdSession.StageElapsedMs + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ni() + lc3LcdSession.BytesTransferred + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nJ() + (lc3LcdSession.Error ?? text2));
					}
				}
				flag = flag4;
				if (flag)
				{
					act = job.Act;
					flag = ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()) ? true : false);
				}
				if (flag)
				{
					rgbLcdDto.Backlight = value;
				}
				if (!flag2 && job.Act != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())
				{
					Lc3LcdProtocol.Disk disk = lc3LcdSession.ReadDisk();
					if ((object)disk != null)
					{
						rgbLcdDto.TotalKb = disk.TotalKb;
						rgbLcdDto.FreeKb = disk.FreeKb;
					}
					else
					{
						RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nj() + (lc3LcdSession.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nG()));
					}
				}
				goto end_IL_00c9;
				IL_07c0:
				flag = false;
				goto IL_0427;
				end_IL_00c9:;
			}
		}
		catch (Exception ex)
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO();
			rgbLcdDto.State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My();
			rgbLcdDto.Why = ex.GetType().Name;
			if (!flag2 || _sysErr != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO())
			{
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nK() + job.Act + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nk() + ex.GetType().Name);
			}
		}
		bool flag5;
		if (!flag2)
		{
			if (job.Act != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nj())
			{
				goto IL_099a;
			}
			flag5 = text2 != null;
		}
		else
		{
			if (flag3 && text2 == null)
			{
				goto IL_099a;
			}
			if (text2 == null)
			{
				goto IL_08d8;
			}
			flag5 = text2 != _sysErr;
		}
		if (!flag5)
		{
			goto IL_08d8;
		}
		goto IL_099a;
		IL_099a:
		act = job.Act;
		string text5 = job.Type ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
		string text6 = ((media != null) ? media.Length : 0).ToString();
		string text7 = job.Slot.ToString();
		string text8 = text2 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		flag = job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl();
		if (flag)
		{
			string act2 = job.Act;
			flag = ((act2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() || act2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK()) ? true : false);
		}
		RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nL() + act + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nH() + text5 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nl() + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nx() + text7 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kk() + text8 + (flag ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nz() + ((text2 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.na() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nB()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nf() + (_now() - num) + ((rgbLcdDto.Why == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nM() + rgbLcdDto.Why)));
		goto IL_08d8;
		IL_08d8:
		lock (_gate)
		{
			_snap = rgbLcdDto;
			_at = _now();
			_busy = false;
			if (flag2)
			{
				_sysPending = false;
				_sysErr = text2;
				_sysLabel = ((text2 == null) ? label : null);
				_sysIdentity = ((text2 == null) ? text : null);
			}
			else if (text2 != null)
			{
				ClearSys();
			}
			job.Running = false;
			job.Ok = text2 == null;
			job.Err = text2;
			if (job.Ok && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO())
			{
				job.Pct = 100;
			}
		}
	}

	private static RgbLcdDto Empty(string state, string? why = null)
	{
		return new RgbLcdDto
		{
			Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm(),
			State = state,
			Why = why,
			Model = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nN(),
			Width = 480,
			Height = 480,
			StorageMapKnown = false,
			SysMax = 1
		};
	}

	private bool Upload(Lc3LcdSession session, byte[] media, RgbLcdJobDto job)
	{
		bool flag = job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl();
		Lc3Avi.Info info = null;
		if (flag && !Lc3Avi.Validate(media, out info, out string reason))
		{
			lock (_gate)
			{
				job.Err = reason;
			}
			return false;
		}
		RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nn() + job.Type + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nl() + media.Length + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nx() + job.Slot + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nO() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.no()) + (((object)info == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.np() + info.Frames + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nQ() + info.Fps + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nq() + (long)(info.DurationSeconds * 1000.0) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nR() + info.Profile + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nr() + info.LargestFrameBytes)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nS() + Convert.ToHexString(SHA256.HashData(media)));
		if (!(flag ? session.UploadAnimation(media, job.Slot, Progress) : session.UploadJpeg(media, job.Slot, Progress)))
		{
			return false;
		}
		if (flag ? session.ShowAnimation(job.Slot) : session.ShowJpeg(job.Slot))
		{
			return true;
		}
		RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ns() + job.Type + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nx() + job.Slot + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nJ() + session.Error);
		lock (_gate)
		{
			job.Err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nT();
		}
		return false;
		void Progress(int pct)
		{
			lock (_gate)
			{
				job.Pct = Math.Clamp(pct, 0, 99);
			}
		}
	}

	private static string OpenError(Lc3Open opened, bool upload)
	{
		string state = opened.State;
		if (!(state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()))
		{
			if (!(state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt()))
			{
				if (!(state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nU()))
				{
					if (state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu())
					{
						if (opened.Detail.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nv(), StringComparison.Ordinal))
						{
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NU();
						}
						if (upload && opened.Detail.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nW(), StringComparison.Ordinal))
						{
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nw();
						}
						if (upload)
						{
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nX();
						}
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nx();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nV();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nu();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MX();
	}

	private RgbLcdDto Snapshot()
	{
		RgbLcdDto rgbLcdDto = Empty(_snap.State, _snap.Why);
		rgbLcdDto.Model = _snap.Model;
		rgbLcdDto.Fw = _snap.Fw;
		rgbLcdDto.Backlight = _snap.Backlight;
		rgbLcdDto.Rotation = _snap.Rotation;
		rgbLcdDto.TotalKb = _snap.TotalKb;
		rgbLcdDto.FreeKb = _snap.FreeKb;
		rgbLcdDto.Staged = _length;
		rgbLcdDto.Sys = (_sysPending ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY() : (_sysErr ?? ((_sysLabel == null) ? null : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())));
		RgbLcdJobDto job = _job;
		if (job != null)
		{
			rgbLcdDto.Job = new RgbLcdJobDto
			{
				Act = job.Act,
				Id = job.Id,
				Running = job.Running,
				Ok = job.Ok,
				Err = job.Err,
				Pct = job.Pct,
				Type = job.Type,
				Slot = job.Slot
			};
		}
		return rgbLcdDto;
	}

	private void DropStage()
	{
		_stage = null;
		_length = (_part = 0);
		_stageType = null;
		_stageSlot = -1;
	}

	private void ClearSys()
	{
		_sysPending = false;
		_sysLabel = (_sysIdentity = (_sysErr = null));
	}
}
