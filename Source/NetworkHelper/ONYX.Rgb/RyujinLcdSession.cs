using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.Rgb;

public sealed class RyujinLcdSession
{
	public const int CmdWaitMs = 5000;

	public const int ChunkWaitMs = 30000;

	public const int EndWaitMs = 5000;

	private readonly IRyujinLink _io;

	private readonly Func<long> _now;

	private byte[]? _last;

	public RyujinModel Model { get; }

	private bool Gen3 => Model.Gen == 3;

	public byte[]? StandbyStatus { get; private set; }

	public string? Detail { get; private set; }

	public long LongestAckMs { get; private set; }

	public int Foreign { get; private set; }

	public RyujinLcdSession(IRyujinLink io, Func<long> nowMs, RyujinModel? model = null)
	{
		_io = io;
		_now = nowMs;
		Model = model ?? RyujinModel.II;
	}

	public RyujinLcdProtocol.Disk? ReadDisk()
	{
		Send(RyujinLcdProtocol.Refresh());
		Expect(238, 18, 5000);
		Send(RyujinLcdProtocol.DiskInfo());
		return RyujinLcdProtocol.ParseDisk(Expect(236, 113, 5000, 1), Model);
	}

	public byte[]? ReadStatus()
	{
		Send(RyujinLcdProtocol.Status());
		return Expect(236, 92, 5000);
	}

	public bool SetBacklight(int value)
	{
		byte[] array = ReadStatus();
		if (array == null)
		{
			return false;
		}
		Send(RyujinLcdProtocol.WriteBacklight(array, value));
		return Expect(236, 92, 5000) != null;
	}

	public string? SetStandbyBacklight(int value)
	{
		if (Model.Gen != 2 || Model.Pid != RyujinModel.II.Pid)
		{
			return "standby_unsupported";
		}
		if ((value < 0 || value > 100) ? true : false)
		{
			return "bad_value";
		}
		byte[] status = (StandbyStatus = ReadFreshStandbyStatus());
		if (!RyujinLcdProtocol.ValidStandbyStatus(status))
		{
			return "no_status";
		}
		byte[] expected = RyujinLcdProtocol.WriteStandbyBacklight(status, value);
		StandbyStatus = null;
		if (!Send(expected))
		{
			StandbyStatus = ReadFreshStandbyStatus();
			return "write_failed";
		}
		if (ExpectOnce(236, 92, 5000, -1) == null)
		{
			StandbyStatus = ReadFreshStandbyStatus();
			return "no_reply";
		}
		byte[] actual = ReadFreshStandbyStatus();
		StandbyStatus = actual;
		if (!RyujinLcdProtocol.ValidStandbyStatus(actual) || Enumerable.Range(0, 64).Any((int i) => i != 2 && actual[i] != expected[i]))
		{
			return "config_readback_mismatch";
		}
		return null;
	}

	private byte[]? ReadFreshStandbyStatus()
	{
		for (int i = 0; i < 64; i++)
		{
			if (_io.Read(1) == null)
			{
				if (!Send(RyujinLcdProtocol.Status()))
				{
					return null;
				}
				return ExpectOnce(236, 92, 5000, -1);
			}
		}
		return null;
	}

	public bool Show(byte type, byte slot)
	{
		if (Gen3 && type == 1)
		{
			Send(RyujinLcdProtocol.Wallpaper3(slot));
			byte[]? array = Expect(236, 96, 5000);
			Send(RyujinLcdProtocol.Slideshow3());
			if (array != null)
			{
				return Expect(236, 81, 5000) != null;
			}
			return false;
		}
		byte kind = RyujinLcdProtocol.KindOf(type);
		Send(RyujinLcdProtocol.Playlist(kind, slot));
		byte[]? array2 = Expect(236, 93, 5000);
		Send(RyujinLcdProtocol.Play(kind, slot));
		if (array2 != null)
		{
			return Expect(236, 81, 5000) != null;
		}
		return false;
	}

	public bool Sys(int theme, IReadOnlyList<(string Label, string Value)> items, bool enter)
	{
		if (Gen3)
		{
			return Sys3(items.Take(Model.SysMax).ToList(), enter);
		}
		if (enter)
		{
			byte[] array = ReadStatus();
			if (array != null)
			{
				Send(RyujinLcdProtocol.WriteBacklight(array, array[7]));
				Expect(236, 92, 5000);
			}
		}
		for (int i = 0; i < items.Count; i++)
		{
			Send(RyujinLcdProtocol.SysItem(i, items[i].Label, items[i].Value));
			if (Expect(236, 83, 5000) == null)
			{
				return false;
			}
		}
		Send(RyujinLcdProtocol.SysConfig(theme, items.Count));
		if (Expect(236, 82, 5000) == null)
		{
			return false;
		}
		if (!enter)
		{
			return true;
		}
		Send(RyujinLcdProtocol.SysShow());
		return Expect(236, 81, 5000) != null;
	}

	private bool Sys3(IReadOnlyList<(string Label, string Value)> items, bool enter)
	{
		if (enter)
		{
			Send(RyujinLcdProtocol.Sys3Begin(items.Count));
			if (Expect(236, 82, 5000) == null)
			{
				return false;
			}
		}
		for (int i = 0; i < items.Count; i++)
		{
			Send(RyujinLcdProtocol.Sys3Item(i, items[i].Label, items[i].Value));
			if (Expect(236, 83, 5000) == null)
			{
				return false;
			}
		}
		if (!enter)
		{
			return true;
		}
		Send(RyujinLcdProtocol.Sys3Commit(items.Count));
		if (Expect(236, 82, 5000) == null)
		{
			return false;
		}
		Send(RyujinLcdProtocol.SysShow());
		return Expect(236, 81, 5000) != null;
	}

	public bool ShowPreset()
	{
		Send(RyujinLcdProtocol.PresetList());
		byte[]? array = Expect(236, 93, 5000);
		Send(RyujinLcdProtocol.PresetPlay());
		if (array != null)
		{
			return Expect(236, 81, 5000) != null;
		}
		return false;
	}

	public string? Delete(byte type, byte slot)
	{
		string text = DeleteOnce(type, slot);
		if (text == "shown")
		{
			ShowPreset();
			text = DeleteOnce(type, slot);
		}
		if (text == null && StillThere(type, slot))
		{
			ShowPreset();
			text = DeleteOnce(type, slot);
			if (text == null && StillThere(type, slot))
			{
				text = "still_there";
			}
		}
		return text;
	}

	private bool StillThere(byte type, byte slot)
	{
		RyujinLcdProtocol.Disk disk = ReadDisk();
		if ((object)disk != null)
		{
			return (((type == 2) ? disk.GifMap : disk.JpgMap) & (1 << (int)slot)) != 0;
		}
		return false;
	}

	private string? DeleteOnce(byte type, byte slot)
	{
		Send(RyujinLcdProtocol.Select(type, slot));
		if (Expect(236, 114, 5000) == null)
		{
			return "no_select";
		}
		Send(RyujinLcdProtocol.Delete());
		byte[] array = Expect(238, 19, 5000);
		if (array == null)
		{
			return "no_event";
		}
		if (array[2] == 0 && array[3] == 3)
		{
			return null;
		}
		if (array[2] != 16)
		{
			return "refused";
		}
		return "shown";
	}

	public string? Write(byte type, byte slot, byte[] file, Action<int, int>? progress)
	{
		Send(RyujinLcdProtocol.Refresh());
		if (Expect(238, 18, 5000) == null)
		{
			return "no_refresh";
		}
		Send(RyujinLcdProtocol.Select(type, slot));
		if (Expect(236, 114, 5000) == null)
		{
			return "no_select";
		}
		Send(RyujinLcdProtocol.WriteBegin());
		byte[] array = Expect(238, 19, 5000);
		if (array == null)
		{
			EndWrite();
			Send(RyujinLcdProtocol.Select(type, slot));
			Expect(236, 114, 5000);
			Send(RyujinLcdProtocol.WriteBegin());
			array = Expect(238, 19, 5000);
		}
		if (array == null || array[3] != 1)
		{
			return "no_begin";
		}
		if (array[2] != 0)
		{
			EndWrite();
			return "begin_refused";
		}
		Send(RyujinLcdProtocol.Size(file.Length));
		if (Expect(236, 127, 5000) == null)
		{
			EndWrite();
			return "no_size";
		}
		int arg = (file.Length + 4096 - 1) / 4096;
		int num = 0;
		foreach (byte[] item in RyujinLcdProtocol.Chunks(file))
		{
			if (!_io.Bulk(item))
			{
				EndWrite();
				return "bulk_failed";
			}
			long num2 = _now();
			if (Expect(238, 20, 30000) == null)
			{
				Detail = "chunk " + num + "/" + arg + " no ack after " + (_now() - num2) + "ms";
				EndWrite();
				return "no_chunk_ack";
			}
			long num3 = _now() - num2;
			if (num3 > LongestAckMs)
			{
				LongestAckMs = num3;
			}
			progress?.Invoke(++num, arg);
		}
		if (!EndWrite())
		{
			return "no_end";
		}
		return null;
	}

	private bool EndWrite()
	{
		Send(RyujinLcdProtocol.WriteEnd());
		byte[] array = Expect(238, 19, 5000);
		if (array != null)
		{
			return array[3] == byte.MaxValue;
		}
		return false;
	}

	private bool Send(byte[] r)
	{
		if (!RyujinLcdProtocol.Allowed(Model, r))
		{
			throw new InvalidOperationException("ryujin guard: " + BitConverter.ToString(r, 0, 8));
		}
		_last = r;
		return _io.Send(r);
	}

	private byte[]? Expect(byte a, byte b, int timeoutMs, int byte3 = -1)
	{
		byte[] array = ExpectOnce(a, b, timeoutMs, byte3);
		if (array != null || a != 236 || _last == null)
		{
			return array;
		}
		_io.Send(_last);
		return ExpectOnce(a, b, timeoutMs, byte3);
	}

	private byte[]? ExpectOnce(byte a, byte b, int timeoutMs, int byte3)
	{
		long num = _now() + timeoutMs;
		byte[] array;
		while (true)
		{
			long num2 = num - _now();
			if (num2 <= 0)
			{
				return null;
			}
			array = _io.Read((int)num2);
			if (array != null)
			{
				if (array.Length > 3 && array[0] == a && array[1] == b && (byte3 < 0 || array[3] == byte3))
				{
					break;
				}
				bool flag = array.Length > 1 && array[0] == 236;
				if (flag)
				{
					byte b2 = array[1];
					bool flag2 = ((b2 == 2 || (uint)(b2 - 25) <= 1u || (uint)(b2 - 32) <= 1u) ? true : false);
					flag = flag2;
				}
				if (flag)
				{
					Foreign++;
				}
			}
		}
		return array;
	}
}
