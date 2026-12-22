using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public static class RgbRamProbeRunner
{
	public const int MutexTimeoutMs = 250;

	public const int GapMs = 10;

	public static List<string> Run(ISmbusBackend backend, ISmbusMutex mutex, SmbusProbePlan plan, Action<int> sleep, out int transactions)
	{
		List<string> list = new List<string>();
		transactions = 0;
		bool flag = true;
		foreach (SmbusProbeTarget target in plan.Targets)
		{
			if (!flag)
			{
				sleep(10);
			}
			flag = false;
			string text = target.Window + " 0x" + target.Addr.ToString("X2");
			TxResult? txResult = ReadOne(backend, mutex, target.Addr, target.First, out var value, ref transactions);
			if (!txResult.HasValue)
			{
				list.Add(text + " busy (smbus mutex timeout)");
				continue;
			}
			if (txResult == TxResult.Nack)
			{
				list.Add(text + " absent");
				continue;
			}
			if (txResult != TxResult.Ok)
			{
				TxResult? txResult2 = txResult;
				list.Add(text + " error " + txResult2.ToString());
				continue;
			}
			Dictionary<byte, byte> dictionary = new Dictionary<byte, byte> { [target.First] = value };
			List<string> list2 = new List<string>();
			foreach (byte item in target.Follow)
			{
				TxResult? txResult3 = ReadOne(backend, mutex, target.Addr, item, out var value2, ref transactions);
				if (txResult3 == TxResult.Ok)
				{
					dictionary[item] = value2;
				}
				else
				{
					list2.Add(item.ToString("X2") + ":" + (txResult3?.ToString() ?? "busy"));
				}
			}
			list.Add(text + " " + Dump(target, dictionary) + " verdict=" + Verdict(target, dictionary) + ((list2.Count > 0) ? (" failed=" + string.Join(",", list2)) : ""));
		}
		return list;
	}

	private static TxResult? ReadOne(ISmbusBackend backend, ISmbusMutex mutex, byte addr, byte reg, out byte value, ref int transactions)
	{
		value = 0;
		SmbusMutexWait smbusMutexWait = mutex.Acquire(250);
		if ((uint)smbusMutexWait > 1u)
		{
			return null;
		}
		try
		{
			Span<byte> readInto = stackalloc byte[1];
			transactions++;
			TxResult txResult = backend.Xfer(addr, SmbusOp.ReadByteData(reg), readInto, out var readLen);
			if (txResult == TxResult.Ok && readLen == 1)
			{
				value = readInto[0];
			}
			return (txResult == TxResult.Ok && readLen != 1) ? TxResult.ProgrammingError : txResult;
		}
		finally
		{
			mutex.Release();
		}
	}

	private static string Dump(SmbusProbeTarget t, Dictionary<byte, byte> v)
	{
		if (t.Window == "ene")
		{
			return "A0-AF=" + Range(v, 160, 175) + " 90-9F=" + Range(v, 144, 159);
		}
		return string.Join(" ", from r in t.Follow.Prepend(t.First)
			select r.ToString("X2") + "=" + (v.TryGetValue(r, out var value) ? value.ToString("X2") : "--"));
	}

	private static string Range(Dictionary<byte, byte> v, int from, int to)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = from; i <= to; i++)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append(v.TryGetValue((byte)i, out var value) ? value.ToString("X2") : "--");
		}
		return stringBuilder.ToString();
	}

	public static string Verdict(SmbusProbeTarget t, IReadOnlyDictionary<byte, byte> v)
	{
		if (t.Window == "ene")
		{
			if (Seq(v, 160, 0, 16))
			{
				return "ene-std";
			}
			if (Seq(v, 144, 16, 16) && v.TryGetValue(160, out var value) && value == 32)
			{
				return "ene-xtreem";
			}
			return "other";
		}
		if (!v.TryGetValue(67, out var value2) || value2 != 27)
		{
			return "other";
		}
		return "corsair-signature";
	}

	private static bool Seq(IReadOnlyDictionary<byte, byte> v, int reg0, int val0, int n)
	{
		for (int i = 0; i < n; i++)
		{
			if (!v.TryGetValue((byte)(reg0 + i), out var value) || value != (byte)(val0 + i))
			{
				return false;
			}
		}
		return true;
	}
}
