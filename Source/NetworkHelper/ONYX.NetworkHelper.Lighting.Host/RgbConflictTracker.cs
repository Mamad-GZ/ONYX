using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed class RgbConflictTracker
{
	private sealed class Entry
	{
		public RgbConflictDevice Dev;

		public string? Source;

		public long? AbsentSinceMs;

		public Entry(RgbConflictDevice dev)
		{
			Dev = dev;
		}
	}

	private readonly IRgbClock _clock;

	private readonly object _gate = new object();

	private readonly Dictionary<string, Entry> _byId = new Dictionary<string, Entry>(StringComparer.Ordinal);

	private IReadOnlyList<string> _present = Array.Empty<string>();

	private RgbConflictDto? _banner;

	public IReadOnlyList<string> PresentSources
	{
		get
		{
			lock (_gate)
			{
				return _present;
			}
		}
	}

	public RgbConflictDto? Banner
	{
		get
		{
			lock (_gate)
			{
				return (_banner == null) ? null : new RgbConflictDto
				{
					Src = _banner.Src,
					Name = _banner.Name,
					CloseId = _banner.CloseId,
					Devices = new List<string>(_banner.Devices ?? new List<string>())
				};
			}
		}
	}

	internal long NextReownAt
	{
		get
		{
			lock (_gate)
			{
				return (from e in _byId.Values
					where e.Source != null && e.AbsentSinceMs.HasValue
					select e.AbsentSinceMs.Value + 3000).DefaultIfEmpty(long.MaxValue).Min();
			}
		}
	}

	public RgbConflictTracker(IRgbClock clock)
	{
		_clock = clock ?? throw new ArgumentNullException("clock");
	}

	public static bool ScanAllowed(RgbPolicy policy)
	{
		return policy != RgbPolicy.HoldGame;
	}

	public bool IsYielded(string deviceId)
	{
		return YieldedTo(deviceId) != null;
	}

	public string? YieldedTo(string deviceId)
	{
		lock (_gate)
		{
			Entry value;
			return _byId.TryGetValue(deviceId, out value) ? value.Source : null;
		}
	}

	public IReadOnlyList<RgbConflictChange> Update(RgbConflictSnapshot snap, IReadOnlyList<RgbConflictDevice> devices, bool fresh = true)
	{
		if ((object)snap == null)
		{
			throw new ArgumentNullException("snap");
		}
		List<RgbConflictChange> list = new List<RgbConflictChange>();
		lock (_gate)
		{
			long nowMs = _clock.NowMs;
			IReadOnlyList<string> readOnlyList = RgbConflictTable.PresentFrom(snap.Processes, snap.RunningServices, snap.OpenRgbPort);
			HashSet<string> presentSources = new HashSet<string>(readOnlyList, StringComparer.Ordinal);
			HashSet<string> live = new HashSet<string>(StringComparer.Ordinal);
			foreach (RgbConflictDevice device in devices)
			{
				if ((object)device == null || string.IsNullOrEmpty(device.DeviceId) || !live.Add(device.DeviceId))
				{
					continue;
				}
				if (!_byId.TryGetValue(device.DeviceId, out Entry value))
				{
					value = new Entry(device);
					_byId[device.DeviceId] = value;
				}
				value.Dev = device;
				RgbConflictSourceDef rgbConflictSourceDef = RgbConflictTable.YieldSource(device.Brand, device.Family, presentSources);
				if ((object)rgbConflictSourceDef != null)
				{
					value.AbsentSinceMs = null;
					if (value.Source == null)
					{
						value.Source = rgbConflictSourceDef.Id;
						list.Add(new RgbConflictChange(device.DeviceId, Yielded: true, rgbConflictSourceDef.Id));
						RgbLog.Info("conflict: " + device.DeviceId + " yields to " + rgbConflictSourceDef.Id);
					}
					else
					{
						value.Source = rgbConflictSourceDef.Id;
					}
				}
				else if ((value.Source != null) & fresh)
				{
					Entry entry = value;
					long valueOrDefault = entry.AbsentSinceMs.GetValueOrDefault();
					if (!entry.AbsentSinceMs.HasValue)
					{
						valueOrDefault = nowMs;
						entry.AbsentSinceMs = valueOrDefault;
					}
					if (nowMs - value.AbsentSinceMs.Value >= 3000)
					{
						string source = value.Source;
						value.Source = null;
						value.AbsentSinceMs = null;
						list.Add(new RgbConflictChange(device.DeviceId, Yielded: false, source));
						RgbLog.Info("conflict: " + device.DeviceId + " re-owned after " + source + " left");
					}
				}
			}
			foreach (string item in _byId.Keys.Where((string k) => !live.Contains(k)).ToList())
			{
				_byId.Remove(item);
			}
			_present = readOnlyList;
			_banner = BuildBanner();
			return list;
		}
	}

	private RgbConflictDto? BuildBanner()
	{
		List<string> order = RgbConflictTable.BannerOrder().ToList();
		string text = null;
		int num = 0;
		foreach (IGrouping<string, Entry> item in _byId.Values.Where((Entry e) => e.Source != null).GroupBy((Entry e) => e.Source, StringComparer.Ordinal))
		{
			int num2 = item.Count();
			if (text == null || num2 > num || (num2 == num && Rank(order, item.Key) < Rank(order, text)))
			{
				text = item.Key;
				num = num2;
			}
		}
		if (text == null)
		{
			return null;
		}
		RgbConflictSourceDef rgbConflictSourceDef = RgbConflictTable.ById(text);
		if ((object)rgbConflictSourceDef == null)
		{
			return null;
		}
		SortedSet<RgbGroup> sortedSet = new SortedSet<RgbGroup>();
		foreach (Entry value in _byId.Values)
		{
			if (!string.Equals(value.Source, text, StringComparison.Ordinal))
			{
				continue;
			}
			foreach (RgbGroup group in value.Dev.Groups)
			{
				sortedSet.Add(group);
			}
		}
		return new RgbConflictDto
		{
			Src = rgbConflictSourceDef.Id,
			Name = rgbConflictSourceDef.BannerName,
			CloseId = (RgbConflictTable.IsValidCloseId(rgbConflictSourceDef.CloseId) ? rgbConflictSourceDef.CloseId : 0),
			Devices = sortedSet.Select(RgbWireNames.Group).ToList()
		};
	}

	private static int Rank(List<string> order, string id)
	{
		int num = order.IndexOf(id);
		if (num >= 0)
		{
			return num;
		}
		return int.MaxValue;
	}
}
