using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace ONYX.App.Services;

/// <summary>
/// Who currently owns the GPU fans. Normal is the only state in which the
/// Fan Control engine may write to a GPU fan.
/// </summary>
public enum GpuFanOwner
{
	Normal,
	TemporarilySuspended,
	SmartFanCurve
}

/// <summary>
/// Identifies one GPU. Fan model names come from LHM ("NVIDIA GeForce RTX
/// 4090"), the tuning target comes from GpuInfo, so matching is deliberately
/// tolerant but never crosses vendors.
/// </summary>
public readonly record struct GpuFanTarget(string Vendor, string Model)
{
	public static GpuFanTarget Primary => new(VendorName(GpuInfo.Primary), GpuInfo.PrimaryDescription ?? string.Empty);

	public static GpuFanTarget OfFan(string group, string gpuModel)
	{
		group = group ?? string.Empty;
		string vendor = group.Contains("GpuNvidia", StringComparison.Ordinal) ? "nvidia"
			: group.Contains("GpuAmd", StringComparison.Ordinal) ? "amd"
			: group.Contains("GpuIntel", StringComparison.Ordinal) ? "intel"
			: string.Empty;
		return new GpuFanTarget(vendor, gpuModel ?? string.Empty);
	}

	public bool IsGpu => Vendor.Length > 0;

	public bool Matches(GpuFanTarget other)
	{
		if (!Vendor.Equals(other.Vendor, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string a = Normalize(Model);
		string b = Normalize(other.Model);
		if (a.Length == 0 || b.Length == 0)
		{
			return true;
		}
		if (a.Contains(b, StringComparison.Ordinal) || b.Contains(a, StringComparison.Ordinal))
		{
			return true;
		}
		HashSet<string> na = Numbers(a);
		HashSet<string> nb = Numbers(b);
		if (na.Count > 0 && nb.Count > 0)
		{
			return na.Overlaps(nb);
		}
		return true;
	}

	public string Key => Vendor + "|" + Normalize(Model);

	public override string ToString()
	{
		return Vendor + ":" + Model;
	}

	private static string Normalize(string? s)
	{
		string text = (s ?? string.Empty).ToLowerInvariant();
		foreach (string noise in new[] { "nvidia", "amd", "intel", "geforce", "radeon", "graphics", "corporation", "gpu" })
		{
			text = text.Replace(noise, " ");
		}
		return string.Join(' ', text.Split(' ', StringSplitOptions.RemoveEmptyEntries));
	}

	private static HashSet<string> Numbers(string s)
	{
		HashSet<string> set = new HashSet<string>(StringComparer.Ordinal);
		foreach (string token in s.Split(' ', StringSplitOptions.RemoveEmptyEntries))
		{
			string digits = new string(token.Where(char.IsDigit).ToArray());
			if (digits.Length >= 3)
			{
				set.Add(digits);
			}
		}
		return set;
	}

	private static string VendorName(GpuVendor vendor)
	{
		return vendor switch
		{
			GpuVendor.Nvidia => "nvidia", 
			GpuVendor.Amd => "amd", 
			GpuVendor.Intel => "intel", 
			_ => string.Empty, 
		};
	}
}

/// <summary>
/// Single source of truth for GPU fan ownership. Consumers take leases; the
/// effective owner of a fan is derived from all matching leases with a fixed
/// priority: a tuning scan (TemporarilySuspended) outranks Smart Fan Curve,
/// which outranks Normal. Transitions are reference-counted and idempotent.
/// </summary>
public sealed class GpuFanOwnership
{
	private sealed class Entry
	{
		public GpuFanTarget Target;
		public int Scans;
		public int Smart;
		public string Reason = string.Empty;

		public GpuFanOwner Effective => (Scans > 0) ? GpuFanOwner.TemporarilySuspended : ((Smart > 0) ? GpuFanOwner.SmartFanCurve : GpuFanOwner.Normal);
	}

	private sealed class Lease : IDisposable
	{
		private readonly GpuFanOwnership _owner;
		private readonly GpuFanTarget _target;
		private readonly GpuFanOwner _kind;
		private int _disposed;

		public Lease(GpuFanOwnership owner, GpuFanTarget target, GpuFanOwner kind)
		{
			_owner = owner;
			_target = target;
			_kind = kind;
		}

		public void Dispose()
		{
			if (Interlocked.Exchange(ref _disposed, 1) == 0)
			{
				_owner.Release(_target, _kind);
			}
		}
	}

	public static GpuFanOwnership Shared { get; } = new GpuFanOwnership();

	private readonly object _gate = new object();
	private readonly List<Entry> _entries = new List<Entry>();

	public event Action? Changed;

	public IDisposable Acquire(GpuFanTarget target, GpuFanOwner kind, string reason)
	{
		if (kind == GpuFanOwner.Normal)
		{
			throw new ArgumentOutOfRangeException(nameof(kind));
		}
		if (!target.IsGpu)
		{
			return new Lease(this, target, kind);
		}
		lock (_gate)
		{
			Entry entry = _entries.FirstOrDefault((Entry e) => e.Target.Matches(target));
			if (entry == null)
			{
				entry = new Entry { Target = target };
				_entries.Add(entry);
			}
			if (kind == GpuFanOwner.TemporarilySuspended)
			{
				entry.Scans++;
			}
			else
			{
				entry.Smart++;
			}
			entry.Reason = reason ?? string.Empty;
		}
		Changed?.Invoke();
		return new Lease(this, target, kind);
	}

	private void Release(GpuFanTarget target, GpuFanOwner kind)
	{
		if (!target.IsGpu)
		{
			return;
		}
		lock (_gate)
		{
			Entry entry = _entries.FirstOrDefault((Entry e) => e.Target.Matches(target));
			if (entry == null)
			{
				return;
			}
			if (kind == GpuFanOwner.TemporarilySuspended)
			{
				entry.Scans = Math.Max(0, entry.Scans - 1);
			}
			else if (kind == GpuFanOwner.SmartFanCurve)
			{
				entry.Smart = Math.Max(0, entry.Smart - 1);
			}
			if (entry.Scans == 0 && entry.Smart == 0)
			{
				_entries.Remove(entry);
			}
		}
		Changed?.Invoke();
	}

	public GpuFanOwner OwnerFor(GpuFanTarget fan, out string reason)
	{
		lock (_gate)
		{
			GpuFanOwner owner = GpuFanOwner.Normal;
			string text = string.Empty;
			foreach (Entry entry in _entries)
			{
				if (!entry.Target.Matches(fan))
				{
					continue;
				}
				GpuFanOwner effective = entry.Effective;
				if (effective == GpuFanOwner.TemporarilySuspended)
				{
					reason = entry.Reason;
					return GpuFanOwner.TemporarilySuspended;
				}
				if (effective == GpuFanOwner.SmartFanCurve)
				{
					owner = GpuFanOwner.SmartFanCurve;
					text = entry.Reason;
				}
			}
			reason = text;
			return owner;
		}
	}

	public GpuFanOwner OwnerFor(GpuFanTarget fan)
	{
		return OwnerFor(fan, out _);
	}

	public bool AnyActive
	{
		get
		{
			lock (_gate)
			{
				return _entries.Count > 0;
			}
		}
	}
}
