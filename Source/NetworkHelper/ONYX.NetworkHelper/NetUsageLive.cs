using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.NetworkHelper;

internal sealed class NetUsageLive
{
	private sealed class Prev
	{
		public long Up;

		public long Down;

		public long LoUp;

		public long LoDown;
	}

	private sealed class Slot
	{
		public readonly Dictionary<string, (long Up, long Down)> By = new Dictionary<string, (long, long)>(StringComparer.Ordinal);
	}

	internal sealed record Row(string Key, string Name, string Exe, string Publisher, string Via, long Up10, long Down10, long Up60, long Down60, long[] Spark);

	public const int SlotSeconds = 1;

	public const int Slots = 60;

	public const int RateSlots = 1;

	private readonly Slot[] _ring = new Slot[60];

	private int _head = -1;

	private readonly object _gate = new object();

	private readonly Dictionary<string, Prev> _prev = new Dictionary<string, Prev>(StringComparer.Ordinal);

	private readonly Dictionary<string, (string Name, string Exe, string Publisher, string Via)> _meta = new Dictionary<string, (string, string, string, string)>(StringComparer.Ordinal);

	public NetUsageLive()
	{
		for (int i = 0; i < _ring.Length; i++)
		{
			_ring[i] = new Slot();
		}
	}

	public void Tick(ConcurrentDictionary<string, NetUsageTracker.Acc> acc, NetUsageTracker.ResolveMemory memory)
	{
		List<NetUsageTracker.Acc> list = new List<NetUsageTracker.Acc>();
		HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, NetUsageTracker.Acc> item in acc)
		{
			NetUsageTracker.Acc value = item.Value;
			seen.Add(item.Key);
			Prev prev = (_prev.TryGetValue(item.Key, out Prev value2) ? value2 : null);
			NetUsageTracker.Acc acc2 = new NetUsageTracker.Acc
			{
				Id = value.Id,
				Via = value.Via,
				Up = D(value.Up, prev?.Up ?? 0),
				Down = D(value.Down, prev?.Down ?? 0),
				LoUp = D(value.LoUp, prev?.LoUp ?? 0),
				LoDown = D(value.LoDown, prev?.LoDown ?? 0)
			};
			_prev[item.Key] = new Prev
			{
				Up = value.Up,
				Down = value.Down,
				LoUp = value.LoUp,
				LoDown = value.LoDown
			};
			if (acc2.Up > 0 || acc2.Down > 0 || acc2.LoUp > 0 || acc2.LoDown > 0)
			{
				list.Add(acc2);
			}
		}
		foreach (string item2 in _prev.Keys.Where((string k) => !seen.Contains(k)).ToList())
		{
			_prev.Remove(item2);
		}
		List<NetUsageStore.Sample> list2 = NetUsageTracker.Resolve(list, CopyOf(memory));
		lock (_gate)
		{
			_head = (_head + 1) % 60;
			Slot slot = _ring[_head];
			slot.By.Clear();
			foreach (NetUsageStore.Sample item3 in list2)
			{
				if (item3.Up > 0 || item3.Down > 0)
				{
					slot.By.TryGetValue(item3.AppKey, out (long, long) value3);
					slot.By[item3.AppKey] = (value3.Item1 + item3.Up, value3.Item2 + item3.Down);
					_meta[item3.AppKey] = (item3.Name, item3.Exe, item3.Publisher, item3.Via);
				}
			}
		}
		static long D(long cur, long was)
		{
			if (cur < was)
			{
				return cur;
			}
			return cur - was;
		}
	}

	private static NetUsageTracker.ResolveMemory CopyOf(NetUsageTracker.ResolveMemory src)
	{
		NetUsageTracker.ResolveMemory resolveMemory = new NetUsageTracker.ResolveMemory();
		lock (src)
		{
			foreach (KeyValuePair<string, long> proxySeenM in src.ProxySeenMs)
			{
				resolveMemory.ProxySeenMs[proxySeenM.Key] = proxySeenM.Value;
			}
			foreach (KeyValuePair<string, string> item in src.Parent)
			{
				resolveMemory.Parent[item.Key] = item.Value;
			}
			foreach (KeyValuePair<string, (string, long)> item2 in src.TunnelCarrier)
			{
				resolveMemory.TunnelCarrier[item2.Key] = item2.Value;
			}
			return resolveMemory;
		}
	}

	public List<Row> Snapshot()
	{
		lock (_gate)
		{
			Dictionary<string, (long, long, long, long, long[])> dictionary = new Dictionary<string, (long, long, long, long, long[])>(StringComparer.Ordinal);
			if (_head < 0)
			{
				return new List<Row>();
			}
			for (int i = 0; i < 60; i++)
			{
				int num = (_head + 1 + i) % 60;
				int num2 = 59 - i;
				foreach (KeyValuePair<string, (long, long)> item in _ring[num].By)
				{
					if (!dictionary.TryGetValue(item.Key, out var value))
					{
						value = (0L, 0L, 0L, 0L, new long[60]);
					}
					value.Item3 += item.Value.Item1;
					value.Item4 += item.Value.Item2;
					if (num2 < 1)
					{
						value.Item1 += item.Value.Item1;
						value.Item2 += item.Value.Item2;
					}
					value.Item5[i] = item.Value.Item1 + item.Value.Item2;
					dictionary[item.Key] = value;
				}
			}
			return dictionary.Select((KeyValuePair<string, (long U10, long D10, long U60, long D60, long[] Sp)> kv) =>
			{
				(string, string, string, string) tuple = (_meta.TryGetValue(kv.Key, out (string, string, string, string) value2) ? value2 : ("", "", "", ""));
				return new Row(kv.Key, tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4, kv.Value.U10, kv.Value.D10, kv.Value.U60, kv.Value.D60, kv.Value.Sp);
			}).ToList();
		}
	}
}
