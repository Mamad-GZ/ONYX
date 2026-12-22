using System;
using System.Collections.Generic;
using System.Security.Cryptography;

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

	private RgbLcdDto _snap = Empty("unknown");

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
			if (req?.Act == "info")
			{
				if (!_busy)
				{
					long? at = _at;
					if (!at.HasValue || _now() - _at > 3000)
					{
						Start("refresh", null);
					}
				}
			}
			else if (_busy)
			{
				err = "job_busy";
			}
			else
			{
				switch (req?.Act)
				{
				case "begin":
					if (MediaSlot(req.Type, req.Slot, out err))
					{
						if (req.Size < 32 || req.Size > ((req.Type == "avi") ? 16777216 : 60000))
						{
							err = "bad_size";
							break;
						}
						_stage = new byte[req.Size];
						_length = (_part = 0);
						_stageAt = _now();
						_stageType = req.Type;
						_stageSlot = req.Slot;
						ClearSys();
					}
					break;
				case "part":
				{
					if (_stage == null)
					{
						err = "no_stage";
						break;
					}
					if (req.Seq != _part)
					{
						err = "bad_seq";
						break;
					}
					byte[] data = req.Data;
					if (data == null || data.Length <= 0 || data.Length > 196608 || data.Length > _stage.Length - _length)
					{
						err = "bad_size";
						break;
					}
					Buffer.BlockCopy(data, 0, _stage, _length, data.Length);
					_length += data.Length;
					_part++;
					_stageAt = _now();
					break;
				}
				case "commit":
				{
					if (_stage == null)
					{
						err = "no_stage";
						break;
					}
					if (req.Slot != _stageSlot)
					{
						err = "bad_slot";
						break;
					}
					if (req.Type != _stageType && (req.Type != null || !(_stageType == "jpg")))
					{
						err = "bad_type";
						break;
					}
					if (_length != _stage.Length)
					{
						err = "bad_size";
						break;
					}
					if (!((_stageType == "avi") ? Lc3Avi.Validate(_stage, out Lc3Avi.Info _, out err) : Lc3LcdProtocol.ValidateJpeg(_stage, out err)))
					{
						DropStage();
						break;
					}
					err = null;
					byte[] stage = _stage;
					string stageType = _stageType;
					DropStage();
					Start("upload", stage, 0, stageType);
					break;
				}
				case "show":
				case "delete":
					if (MediaSlot(req.Type, req.Slot, out err))
					{
						Start(req.Act, null, 0, req.Type);
					}
					break;
				case "bright":
				{
					int seq = req.Value;
					if ((seq < 0 || seq > 100) ? true : false)
					{
						err = "bad_value";
					}
					else
					{
						Start("bright", null, req.Value);
					}
					break;
				}
				case "power":
				{
					int seq = req.Value;
					if ((seq < 0 || seq > 100) ? true : false)
					{
						err = "bad_value";
					}
					else if (_stage != null)
					{
						err = "job_busy";
					}
					else
					{
						Start("power", null, req.Value);
					}
					break;
				}
				case "preset":
					Start("preset", null);
					break;
				case "sys":
				{
					if (_stage != null)
					{
						err = "job_busy";
						break;
					}
					if (req.Value != 0)
					{
						err = "bad_value";
						break;
					}
					int seq = req.Seq;
					if (seq != 0 && seq != 1)
					{
						err = "bad_seq";
						break;
					}
					List<RgbLcdSysItemDto> items = req.Items;
					if (items != null && items.Count == 1)
					{
						RgbLcdSysItemDto rgbLcdSysItemDto = items[0];
						if (rgbLcdSysItemDto != null && Lc3LcdProtocol.SysTextOk(rgbLcdSysItemDto.Label, rgbLcdSysItemDto.Value))
						{
							Start((req.Seq == 1 || _sysLabel != rgbLcdSysItemDto.Label) ? "sys_enter" : "sys", null, 0, null, rgbLcdSysItemDto.Label, rgbLcdSysItemDto.Value);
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
			}
			dto = Snapshot();
			return err == null;
		}
	}

	private static bool MediaSlot(string? type, int slot, out string? error)
	{
		bool flag = ((type == "jpg" || type == "avi") ? true : false);
		object obj;
		if (flag)
		{
			obj = ((slot != ((type == "avi") ? 5 : 9)) ? "bad_slot" : null);
		}
		else
		{
			obj = "bad_type";
		}
		error = (string?)obj;
		return error == null;
	}

	private void Start(string act, byte[]? media, int value = 0, string? type = null, string? label = null, string? reading = null)
	{
		_busy = true;
		bool sysPending = ((act == "sys" || act == "sys_enter") ? true : false);
		bool flag = (_sysPending = sysPending);
		switch (act)
		{
		case "upload":
		case "show":
		case "delete":
		case "preset":
		case "power":
			sysPending = true;
			break;
		default:
			sysPending = false;
			break;
		}
		if (sysPending)
		{
			ClearSys();
		}
		RgbLcdJobDto rgbLcdJobDto = new RgbLcdJobDto();
		rgbLcdJobDto.Act = act;
		rgbLcdJobDto.Id = ++_seq;
		rgbLcdJobDto.Running = true;
		RgbLcdJobDto rgbLcdJobDto2 = rgbLcdJobDto;
		switch (act)
		{
		case "upload":
		case "show":
		case "delete":
			sysPending = true;
			break;
		default:
			sysPending = false;
			break;
		}
		rgbLcdJobDto2.Type = (sysPending ? type : null);
		RgbLcdJobDto rgbLcdJobDto3 = rgbLcdJobDto;
		bool flag2;
		switch (act)
		{
		case "upload":
		case "show":
		case "delete":
			flag2 = true;
			break;
		default:
			flag2 = false;
			break;
		}
		RgbLcdJobDto rgbLcdJobDto4 = rgbLcdJobDto3;
		int slot;
		if (flag2)
		{
			slot = ((type == "avi") ? 5 : 9);
		}
		else
		{
			slot = -1;
		}
		rgbLcdJobDto4.Slot = slot;
		RgbLcdJobDto job = rgbLcdJobDto;
		if (act != "refresh" && !flag)
		{
			_job = job;
		}
		try
		{
			_run(() =>
			{
				Run(job, media, value, label, reading);
			});
		}
		catch (Exception ex)
		{
			_busy = false;
			job.Running = false;
			job.Err = "internal";
			ClearSys();
			if (flag)
			{
				_sysErr = "internal";
			}
			_snap = Empty("error", ex.GetType().Name);
			_at = _now();
			RgbLog.Info("lcd lc3 dispatch failed " + ex.GetType().Name);
		}
	}

	private void Run(RgbLcdJobDto job, byte[]? media, int value, string? label, string? reading)
	{
		long num = _now();
		RgbLcdDto rgbLcdDto = Empty("error");
		string act = job.Act;
		bool flag = ((act == "sys" || act == "sys_enter") ? true : false);
		bool flag2 = flag;
		bool flag3 = job.Act == "sys_enter";
		string text = null;
		string text2 = null;
		try
		{
			Lc3Open opened = ((job.Act == "upload") ? _open() : _openHid());
			if (opened.Link == null)
			{
				rgbLcdDto = Empty(opened.State, opened.Detail);
				text2 = OpenError(opened, job.Act == "upload");
			}
			else
			{
				using IRyujinLink io = opened.Link;
				Lc3LcdSession lc3LcdSession = new Lc3LcdSession(io, _now);
				Lc3LcdProtocol.Identity identity = lc3LcdSession.ReadIdentity();
				if ((object)identity == null)
				{
					text2 = (rgbLcdDto.Why = lc3LcdSession.Error ?? "no_identity");
				}
				else
				{
					rgbLcdDto.Model = identity.Model;
					rgbLcdDto.Fw = identity.MainFirmware;
					bool compatible = identity.Compatible;
					RgbLog.Once("lcd:lc3:identity:" + identity.Model + ":" + identity.MainFirmware, "lcd lc3 identity model=" + identity.Model + " firmware=" + identity.MainFirmware + " secondary=" + identity.SecondaryFirmware + " vendor=" + identity.Vendor + " profile=" + (compatible ? "AXLC2" : "mismatch") + " source=9a0b896");
					if (!compatible)
					{
						text2 = "identity_mismatch";
						rgbLcdDto.State = "unsupported";
						rgbLcdDto.Why = text2;
					}
					else
					{
						byte[] array = lc3LcdSession.ReadConfig();
						if (array == null)
						{
							text2 = (rgbLcdDto.Why = lc3LcdSession.Error ?? "no_config");
						}
						else
						{
							rgbLcdDto.State = "ok";
							rgbLcdDto.Backlight = array[2];
							rgbLcdDto.Rotation = array[0];
							if (flag2 || job.Act == "power")
							{
								rgbLcdDto.TotalKb = _snap.TotalKb;
								rgbLcdDto.FreeKb = _snap.FreeKb;
							}
							if (flag2)
							{
								text = identity.Model + "|" + identity.MainFirmware + "|" + identity.SecondaryFirmware;
								flag3 |= text != _sysIdentity;
							}
							RgbLog.Once("lcd:lc3:config:" + Convert.ToHexString(array), "lcd lc3 config=" + Convert.ToHexString(array) + " storage_bitmap=unknown hardware_validation=pending");
							switch (job.Act)
							{
							case "refresh":
								flag = true;
								break;
							case "bright":
								flag = lc3LcdSession.SetBacklight(value);
								break;
							case "power":
								flag = lc3LcdSession.SetPower(value);
								break;
							case "preset":
								flag = lc3LcdSession.ShowPreset();
								break;
							case "show":
								flag = ((job.Type == "avi") ? lc3LcdSession.ShowAnimation(job.Slot) : lc3LcdSession.ShowJpeg(job.Slot));
								break;
							case "delete":
								flag = ((job.Type == "avi") ? lc3LcdSession.DeleteAnimation(job.Slot) : lc3LcdSession.DeleteJpeg(job.Slot));
								break;
							case "upload":
								flag = Upload(lc3LcdSession, media, job);
								break;
							case "sys":
							case "sys_enter":
								flag = lc3LcdSession.Sys(label, reading, flag3);
								break;
							default:
								flag = false;
								break;
							}
							bool flag4 = flag;
							flag = job.Type == "avi";
							if (flag)
							{
								act = job.Act;
								bool flag5 = ((act == "upload" || act == "show") ? true : false);
								flag = flag5;
							}
							if (flag)
							{
								RgbLog.Info("lcd lc3 animation commands act=" + job.Act + " slot=" + job.Slot + " flash_commit_ms=" + lc3LcdSession.FlashCommitMs + " stage_command_ms=" + lc3LcdSession.AnimationStageMs + " play_command_ms=" + lc3LcdSession.AnimationPlayMs + " completion=" + (flag4 ? "command_ack" : "failed") + " rendering=unverified");
								if (flag4)
								{
									Lc3LcdSession.AnimationReadback animationReadback = lc3LcdSession.ProbeAnimation(job.Slot);
									RgbLog.Info("lcd lc3 animation readback slot=" + job.Slot + " d0=" + animationReadback.D0 + " d0_result=" + animationReadback.D0Result + " d0_scene_lag=possible dd=" + animationReadback.Dd + " dd_result=" + animationReadback.DdResult + " expected_stage_match=" + ((!animationReadback.ExpectedStageMatch.HasValue) ? "unknown" : (animationReadback.ExpectedStageMatch.Value ? "true" : "false")) + " elapsed_ms=" + animationReadback.ElapsedMs + " rendering=unverified");
								}
							}
							if (!flag4)
							{
								text2 = job.Err ?? lc3LcdSession.Error ?? "no_reply";
								if (!flag2 || text2 != _sysErr)
								{
									RgbLog.Info("lcd lc3 failure act=" + job.Act + " type=" + (job.Type ?? "none") + " slot=" + job.Slot + " stage=" + lc3LcdSession.Stage + " stage_ms=" + lc3LcdSession.StageElapsedMs + " acknowledged_bytes=" + lc3LcdSession.BytesTransferred + " cause=" + (lc3LcdSession.Error ?? text2));
								}
							}
							flag = flag4;
							if (flag)
							{
								act = job.Act;
								bool flag5 = ((act == "bright" || act == "power") ? true : false);
								flag = flag5;
							}
							if (flag)
							{
								rgbLcdDto.Backlight = value;
							}
							if (!flag2 && job.Act != "power")
							{
								Lc3LcdProtocol.Disk disk = lc3LcdSession.ReadDisk();
								if ((object)disk != null)
								{
									rgbLcdDto.TotalKb = disk.TotalKb;
									rgbLcdDto.FreeKb = disk.FreeKb;
								}
								else
								{
									RgbLog.Info("lcd lc3 quota unavailable " + (lc3LcdSession.Error ?? "no_reply"));
								}
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			text2 = "internal";
			rgbLcdDto.State = "error";
			rgbLcdDto.Why = ex.GetType().Name;
			if (!flag2 || _sysErr != "internal")
			{
				RgbLog.Info("lcd lc3 " + job.Act + " exception=" + ex.GetType().Name);
			}
		}
		bool num2;
		if (!flag2)
		{
			if (!(job.Act != "refresh"))
			{
				num2 = text2 != null;
				goto IL_0911;
			}
		}
		else if (!flag3 || text2 != null)
		{
			if (text2 != null)
			{
				num2 = text2 != _sysErr;
				goto IL_0911;
			}
			goto IL_0a6e;
		}
		goto IL_0916;
		IL_0a6e:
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
			if (job.Ok && job.Act == "upload")
			{
				job.Pct = 100;
			}
			return;
		}
		IL_0916:
		act = job.Act;
		string text5 = job.Type ?? "none";
		string text6 = (media?.Length ?? 0).ToString();
		string text7 = job.Slot.ToString();
		string text8 = text2 ?? "ok";
		flag = job.Type == "avi";
		if (flag)
		{
			string act2 = job.Act;
			bool flag5 = ((act2 == "upload" || act2 == "show") ? true : false);
			flag = flag5;
		}
		RgbLog.Info("lcd lc3 act=" + act + " type=" + text5 + " bytes=" + text6 + " slot=" + text7 + " result=" + text8 + (flag ? (" completion=" + ((text2 == null) ? "command_ack" : "failed") + " rendering=unverified") : "") + " elapsed_ms=" + (_now() - num) + ((rgbLcdDto.Why == null) ? "" : (" detail=" + rgbLcdDto.Why)));
		goto IL_0a6e;
		IL_0911:
		if (num2)
		{
			goto IL_0916;
		}
		goto IL_0a6e;
	}

	private static RgbLcdDto Empty(string state, string? why = null)
	{
		return new RgbLcdDto
		{
			Family = "lc3",
			State = state,
			Why = why,
			Model = "ROG STRIX LC III LCD",
			Width = 480,
			Height = 480,
			StorageMapKnown = false,
			SysMax = 1
		};
	}

	private bool Upload(Lc3LcdSession session, byte[] media, RgbLcdJobDto job)
	{
		bool flag = job.Type == "avi";
		Lc3Avi.Info info = null;
		if (flag && !Lc3Avi.Validate(media, out info, out string reason))
		{
			lock (_gate)
			{
				job.Err = reason;
			}
			return false;
		}
		RgbLog.Info("lcd lc3 upload type=" + job.Type + " bytes=" + media.Length + " slot=" + job.Slot + " pool=" + (flag ? "animation" : "jpeg") + (((object)info == null) ? "" : (" frames=" + info.Frames + " fps=" + info.Fps + " duration_ms=" + (long)(info.DurationSeconds * 1000.0) + " avi_profile=" + info.Profile + " largest_frame_bytes=" + info.LargestFrameBytes)) + " payload_sha256=" + Convert.ToHexString(SHA256.HashData(media)));
		if (!(flag ? session.UploadAnimation(media, job.Slot, Progress) : session.UploadJpeg(media, job.Slot, Progress)))
		{
			return false;
		}
		if (flag ? session.ShowAnimation(job.Slot) : session.ShowJpeg(job.Slot))
		{
			return true;
		}
		RgbLog.Info("lcd lc3 media committed but display selection failed type=" + job.Type + " slot=" + job.Slot + " cause=" + session.Error);
		lock (_gate)
		{
			job.Err = "uploaded_not_shown";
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
		switch (opened.State)
		{
		case "none":
			return "no_device";
		case "busy":
			return "device_busy";
		case "ambiguous":
			return "ambiguous_device";
		case "unsupported":
			if (opened.Detail.Contains("stage=hid_selection", StringComparison.Ordinal))
			{
				return "identity_mismatch";
			}
			if (upload && opened.Detail.Contains("stage=no_bulk_interface", StringComparison.Ordinal))
			{
				return "bulk_no_driver";
			}
			if (upload)
			{
				return "bulk_unavailable";
			}
			break;
		}
		return "open_failed";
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
		rgbLcdDto.Sys = (_sysPending ? "pending" : (_sysErr ?? ((_sysLabel == null) ? null : "ok")));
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
