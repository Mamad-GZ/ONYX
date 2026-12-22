using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.Rgb;

public sealed class Lc3LcdSession
{
	public sealed record AnimationReadback(string D0, string Dd, bool? ExpectedStageMatch, string D0Result, string DdResult, long ElapsedMs);

	public const int CommandWaitMs = 1500;

	public const int NotificationWaitMs = 5000;

	public const int AnimationChunkWaitMs = 10000;

	public const int AnimationCommitWaitMs = 15000;

	private const int MaxFrames = 128;

	private const int MaxPendingNotifications = 16;

	private readonly IRyujinLink _io;

	private readonly Func<long> _now;

	private readonly Queue<byte[]> _pending = new Queue<byte[]>();

	private long _stageBegan;

	public string? Error { get; private set; }

	public int ForeignFrames { get; private set; }

	public string Stage { get; private set; } = "idle";

	public long StageElapsedMs => Math.Max(0L, _now() - _stageBegan);

	public int BytesTransferred { get; private set; }

	public long FlashCommitMs { get; private set; } = -1L;

	public long AnimationStageMs { get; private set; } = -1L;

	public long AnimationPlayMs { get; private set; } = -1L;

	public Lc3LcdSession(IRyujinLink io, Func<long> nowMs)
	{
		_io = io;
		_now = nowMs;
	}

	public AnimationReadback ProbeAnimation(int slot)
	{
		string error = Error;
		long num = _now();
		byte[] array = null;
		byte[] array2 = null;
		string result = "not_read";
		string result2 = "not_read";
		try
		{
			array = Probe(208, 10, out result);
			array2 = Probe(221, 7, out result2);
			bool? expectedStageMatch = ((array2 == null || !ValidAnimationSlot(slot)) ? ((bool?)null) : new bool?(array2.SequenceEqual(Lc3LcdProtocol.StageAnimation(slot).Skip(3).Take(7))));
			return new AnimationReadback((array == null) ? "unavailable" : Convert.ToHexString(array), (array2 == null) ? "unavailable" : Convert.ToHexString(array2), expectedStageMatch, result, result2, Math.Max(0L, _now() - num));
		}
		finally
		{
			Error = error;
		}
		byte[]? Probe(byte command, int length, out string reference)
		{
			try
			{
				Error = null;
				byte[] array3 = Exchange(Lc3LcdProtocol.Read(command), requireDataStatus: true);
				if (array3 == null)
				{
					reference = Error ?? "no_reply";
					return null;
				}
				if (array3.Length < length + 3)
				{
					reference = "malformed";
					return null;
				}
				reference = "data";
				return array3.Skip(3).Take(length).ToArray();
			}
			catch (Exception ex)
			{
				reference = "exception_" + ex.GetType().Name;
				return null;
			}
		}
	}

	public Lc3LcdProtocol.Identity? ReadIdentity()
	{
		Error = null;
		string text = ReadString(134);
		if (text == null)
		{
			return null;
		}
		string text2 = ReadString(130);
		if (text2 == null)
		{
			return null;
		}
		string text3 = ReadString(129);
		if (text3 == null)
		{
			return null;
		}
		string text4 = ReadString(133);
		if (text4 != null)
		{
			return new Lc3LcdProtocol.Identity(text, text2, text3, text4);
		}
		return null;
	}

	private string? ReadString(byte command)
	{
		string? text = Lc3LcdProtocol.ParseString(Exchange(Lc3LcdProtocol.Read(command)), command);
		if (text == null && Error == null)
		{
			string text2 = (Error = $"identity_{command:X2}_malformed");
		}
		return text;
	}

	public byte[]? ReadConfig()
	{
		Error = null;
		byte[]? array = Lc3LcdProtocol.ParseConfig(Exchange(Lc3LcdProtocol.Status()));
		if (array == null && Error == null)
		{
			string text = (Error = "config_malformed");
		}
		return array;
	}

	public Lc3LcdProtocol.Disk? ReadDisk()
	{
		Error = null;
		Lc3LcdProtocol.Disk? disk = Lc3LcdProtocol.ParseDisk(Exchange(Lc3LcdProtocol.DiskInfo()));
		if ((object)disk == null && Error == null)
		{
			string text = (Error = "quota_malformed");
		}
		return disk;
	}

	public bool SetBacklight(int percent)
	{
		Error = null;
		if ((percent < 0 || percent > 100) ? true : false)
		{
			return Fail("bad_value");
		}
		byte[] array = ReadConfig();
		if (array != null)
		{
			return ApplyConfig(Lc3LcdProtocol.WriteBacklight(array, percent));
		}
		return false;
	}

	public bool SetRotation(int degrees)
	{
		Error = null;
		if (degrees != 0 && degrees != 15)
		{
			return Fail("rotation_not_verified");
		}
		byte[] array = ReadConfig();
		if (array != null)
		{
			return ApplyConfig(Lc3LcdProtocol.WriteRotation(array, degrees));
		}
		return false;
	}

	public bool SetPower(int percent)
	{
		Error = null;
		if ((percent < 0 || percent > 100) ? true : false)
		{
			return Fail("bad_value");
		}
		if (percent == 0)
		{
			SetStage("power_backlight");
			if (!SetBacklight(0))
			{
				return false;
			}
			SetStage("power_blank");
			return Exchange(Lc3LcdProtocol.Blank()) != null;
		}
		SetStage("power_scene");
		if (!ShowPreset())
		{
			return false;
		}
		SetStage("power_backlight");
		return SetBacklight(percent);
	}

	private bool ApplyConfig(byte[] report)
	{
		if (Exchange(report) == null)
		{
			return false;
		}
		byte[] array = ReadConfig();
		if (array == null)
		{
			return false;
		}
		if (!array.SequenceEqual(report.Skip(3).Take(14)))
		{
			return Fail("config_readback_mismatch");
		}
		return true;
	}

	public bool ShowPreset()
	{
		Error = null;
		return Exchange(Lc3LcdProtocol.Preset()) != null;
	}

	public bool Sys(string label, string value, bool enter)
	{
		Error = null;
		if (!Lc3LcdProtocol.SysTextOk(label, value))
		{
			return Fail("bad_items");
		}
		if (enter)
		{
			SetStage("sys_config");
			if (Exchange(Lc3LcdProtocol.SysConfig()) == null)
			{
				return false;
			}
			SetStage("sys_stage");
			if (Exchange(Lc3LcdProtocol.StageSys()) == null)
			{
				return false;
			}
			SetStage("sys_commit");
			if (Exchange(Lc3LcdProtocol.CommitSys()) == null)
			{
				return false;
			}
		}
		SetStage("sys_value");
		return Exchange(Lc3LcdProtocol.SysValue(label, value)) != null;
	}

	public bool ShowJpeg(int slot)
	{
		Error = null;
		if (!ValidSlot(slot))
		{
			return Fail("bad_slot");
		}
		if (Exchange(Lc3LcdProtocol.StageJpeg(slot)) != null)
		{
			return Exchange(Lc3LcdProtocol.PlayJpeg(slot)) != null;
		}
		return false;
	}

	public bool ShowAnimation(int slot)
	{
		Error = null;
		long animationStageMs = (AnimationPlayMs = -1L);
		AnimationStageMs = animationStageMs;
		SetStage("animation_stage");
		if (!ValidAnimationSlot(slot))
		{
			return Fail("bad_slot");
		}
		long num2 = _now();
		bool flag = Exchange(Lc3LcdProtocol.StageAnimation(slot)) != null;
		AnimationStageMs = Math.Max(0L, _now() - num2);
		if (!flag)
		{
			return false;
		}
		SetStage("animation_play");
		long num3 = _now();
		bool result = Exchange(Lc3LcdProtocol.PlayAnimation(slot)) != null;
		AnimationPlayMs = Math.Max(0L, _now() - num3);
		return result;
	}

	public bool DeleteJpeg(int slot)
	{
		Error = null;
		if (!ValidSlot(slot))
		{
			return Fail("bad_slot");
		}
		if (Exchange(Lc3LcdProtocol.SelectJpeg(slot), requireDataStatus: true) != null && Exchange(Lc3LcdProtocol.DeleteSlot(), requireDataStatus: true) != null)
		{
			return Notification(19, 3);
		}
		return false;
	}

	public bool DeleteAnimation(int slot)
	{
		Error = null;
		SetStage("animation_delete_select");
		if (!ValidAnimationSlot(slot))
		{
			return Fail("bad_slot");
		}
		if (Exchange(Lc3LcdProtocol.SelectAnimation(slot), requireDataStatus: true) == null)
		{
			return false;
		}
		SetStage("animation_delete");
		if (Exchange(Lc3LcdProtocol.DeleteSlot(), requireDataStatus: true) != null)
		{
			return Notification(19, 3);
		}
		return false;
	}

	public bool UploadJpeg(byte[] jpeg, int slot, Action<int>? progress = null)
	{
		Error = null;
		if (!ValidSlot(slot))
		{
			return Fail("bad_slot");
		}
		if (!Lc3LcdProtocol.ValidateJpeg(jpeg, out string reason))
		{
			return Fail(reason);
		}
		return Upload(jpeg, slot, animation: false, progress);
	}

	public bool UploadAnimation(byte[] avi, int slot, Action<int>? progress = null)
	{
		Error = null;
		SetStage("animation_validate");
		if (!ValidAnimationSlot(slot))
		{
			return Fail("bad_slot");
		}
		if (!Lc3Avi.Validate(avi, out Lc3Avi.Info _, out string reason))
		{
			return Fail(reason);
		}
		return Upload(avi, slot, animation: true, progress);
	}

	private bool Upload(byte[] file, int slot, bool animation, Action<int>? progress)
	{
		BytesTransferred = 0;
		FlashCommitMs = -1L;
		SetStage("quota");
		Lc3LcdProtocol.Disk disk = ReadDisk();
		if ((object)disk == null)
		{
			return false;
		}
		if ((long)disk.FreeKb * 1024L < file.Length)
		{
			return Fail("no_space");
		}
		progress?.Invoke(0);
		SetStage("session_begin");
		if (Exchange(Lc3LcdProtocol.BeginUpload()) == null || !Notification(18))
		{
			return false;
		}
		SetStage("slot_select");
		if (Exchange(animation ? Lc3LcdProtocol.SelectAnimation(slot) : Lc3LcdProtocol.SelectJpeg(slot), requireDataStatus: true) == null)
		{
			return false;
		}
		SetStage("slot_open");
		if (Exchange(Lc3LcdProtocol.OpenSlot(), requireDataStatus: true) == null || !Notification(19, 1))
		{
			return false;
		}
		SetStage("length_declare");
		byte[] array = Exchange(animation ? Lc3LcdProtocol.AnimationLength(file.Length) : Lc3LcdProtocol.JpegLength(file.Length), requireDataStatus: true);
		if (array == null)
		{
			return false;
		}
		if (array.Length < 5)
		{
			return Fail("chunk_size_missing");
		}
		int num = array[3] | (array[4] << 8);
		bool flag = ((num <= 0 || num > 4096) ? true : false);
		if (flag)
		{
			return Fail("chunk_size_unsupported");
		}
		int num2 = 0;
		foreach (byte[] item in Lc3LcdProtocol.Chunks(file, num))
		{
			SetStage("bulk_chunk");
			if (!Drain())
			{
				flag = false;
			}
			else if (!_io.Bulk(item))
			{
				flag = Fail("bulk_write_failed");
			}
			else
			{
				if (Notification(20, -1, item.Length, animation ? 10000 : 5000))
				{
					num2 = (BytesTransferred = num2 + item.Length);
					progress?.Invoke((int)((long)num2 * 99L / file.Length));
					continue;
				}
				flag = false;
			}
			goto IL_0271;
		}
		SetStage("flash_commit");
		long num4 = _now();
		bool num5 = Exchange(Lc3LcdProtocol.CommitUpload(), requireDataStatus: true) != null && Notification(19, 255, -1, animation ? 15000 : 5000);
		FlashCommitMs = Math.Max(0L, _now() - num4);
		if (!num5)
		{
			return false;
		}
		progress?.Invoke(100);
		return true;
		IL_0271:
		return flag;
	}

	private static bool ValidSlot(int slot)
	{
		if (slot >= 0)
		{
			return slot < 10;
		}
		return false;
	}

	private static bool ValidAnimationSlot(int slot)
	{
		if (slot >= 0)
		{
			return slot < 6;
		}
		return false;
	}

	private void SetStage(string stage)
	{
		Stage = stage;
		_stageBegan = _now();
	}

	private bool Fail(string error)
	{
		Error = error;
		return false;
	}

	private byte[]? Exchange(byte[] request, bool requireDataStatus = false)
	{
		if (!Lc3LcdProtocol.Allowed(request))
		{
			throw new InvalidOperationException("lc3_command_guard");
		}
		if (!Drain())
		{
			return null;
		}
		if (!_io.Send(request))
		{
			Fail($"hid_{request[1]:X2}_write_failed");
			return null;
		}
		long num = _now() + 1500;
		for (int i = 0; i < 128; i++)
		{
			long num2 = num - _now();
			if (num2 <= 0)
			{
				break;
			}
			byte[] array = _io.Read((int)Math.Min(num2, 1500L));
			if (array == null)
			{
				continue;
			}
			if (Lc3LcdProtocol.IsResponse(array, request[1]))
			{
				if (array[2] == 0 || (!requireDataStatus && array[2] == 1))
				{
					return array;
				}
				Fail($"hid_{request[1]:X2}_status_{array[2]:X2}");
				return null;
			}
			int num3 = array.Length;
			if (num3 >= 3 && num3 <= 65 && array[0] == 238)
			{
				if (_pending.Count >= 16)
				{
					Fail("notification_overflow");
					return null;
				}
				_pending.Enqueue(array);
			}
			else
			{
				ForeignFrames++;
			}
		}
		Fail($"hid_{request[1]:X2}_timeout");
		return null;
	}

	private bool Notification(byte subcode, int operation = -1, int chunkLength = -1, int timeoutMs = 5000)
	{
		long num = _now() + timeoutMs;
		for (int i = 0; i < 128; i++)
		{
			long num2 = num - _now();
			if (num2 <= 0)
			{
				break;
			}
			byte[] array = ((_pending.Count > 0) ? _pending.Dequeue() : _io.Read((int)Math.Min(num2, timeoutMs)));
			if (array == null)
			{
				continue;
			}
			int num3 = array.Length;
			bool flag = ((num3 < 3 || num3 > 65) ? true : false);
			if (flag || array[0] != 238 || array[1] != subcode)
			{
				ForeignFrames++;
				continue;
			}
			if (array[2] != 0)
			{
				return Fail($"notification_{subcode:X2}_status_{array[2]:X2}");
			}
			if (operation >= 0 && (array.Length < 4 || array[3] != operation))
			{
				return Fail($"notification_{subcode:X2}_operation_mismatch");
			}
			if (chunkLength >= 0 && (array.Length < 5 || (array[3] | (array[4] << 8)) != chunkLength))
			{
				return Fail("chunk_ack_length_mismatch");
			}
			return true;
		}
		return Fail($"notification_{subcode:X2}_timeout");
	}

	private bool Drain()
	{
		_pending.Clear();
		for (int i = 0; i < 16; i++)
		{
			if (_io.Read(1) == null)
			{
				return true;
			}
			ForeignFrames++;
		}
		return Fail("input_not_quiet");
	}
}
