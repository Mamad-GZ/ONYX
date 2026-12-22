using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class GpuRecoveryState
{
	public string CardKey { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string Vendor { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public bool Pending { get; set; }

	public bool VramRestorePending { get; set; }

	public string VramCardKey { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string VramVendor { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public int Failures { get; set; }

	public DateTime RetryUtc { get; set; }

	public bool OutcomeUnknown { get; set; }

	public int? CoreOffsetKhz { get; set; }

	public int? AttemptedCoreOffsetKhz { get; set; }

	public int? PowerCapPcm { get; set; }

	public int? AttemptedPowerCapPcm { get; set; }

	public int? MemoryOffsetKhz { get; set; }

	public int? AttemptedMemoryOffsetKhz { get; set; }

	internal bool Matches(string cardKey, string vendor, bool identityKnown)
	{
		bool flag = identityKnown && CardKeyValid(CardKey) && CardKeyValid(cardKey) && string.Equals(CardKey, cardKey, StringComparison.OrdinalIgnoreCase);
		if (flag)
		{
			string vendor2 = Vendor;
			flag = ((vendor2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfO() || vendor2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dx()) ? true : false);
		}
		if (flag && string.Equals(Vendor, vendor, StringComparison.OrdinalIgnoreCase))
		{
			if (!(Vendor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfO()))
			{
				return cardKey.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOR(), StringComparison.OrdinalIgnoreCase);
			}
			return cardKey.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGZ(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal bool OwnsOffset(int rawKhz)
	{
		int? coreOffsetKhz = CoreOffsetKhz;
		if (coreOffsetKhz.HasValue)
		{
			int valueOrDefault = coreOffsetKhz.GetValueOrDefault();
			if (Math.Abs((long)rawKhz - (long)valueOrDefault) <= 1000)
			{
				return true;
			}
		}
		coreOffsetKhz = AttemptedCoreOffsetKhz;
		if (coreOffsetKhz.HasValue)
		{
			int valueOrDefault2 = coreOffsetKhz.GetValueOrDefault();
			return Math.Abs((long)rawKhz - (long)valueOrDefault2) <= 1000;
		}
		return false;
	}

	internal bool OwnsPower(int rawPcm)
	{
		int? powerCapPcm = PowerCapPcm;
		if (powerCapPcm.HasValue)
		{
			int valueOrDefault = powerCapPcm.GetValueOrDefault();
			if (Math.Abs((long)rawPcm - (long)valueOrDefault) <= 1000)
			{
				return true;
			}
		}
		powerCapPcm = AttemptedPowerCapPcm;
		if (powerCapPcm.HasValue)
		{
			int valueOrDefault2 = powerCapPcm.GetValueOrDefault();
			return Math.Abs((long)rawPcm - (long)valueOrDefault2) <= 1000;
		}
		return false;
	}

	internal bool OwnsMemory(int rawKhz)
	{
		int? memoryOffsetKhz = MemoryOffsetKhz;
		if (memoryOffsetKhz.HasValue)
		{
			int valueOrDefault = memoryOffsetKhz.GetValueOrDefault();
			if (Math.Abs((long)rawKhz - (long)valueOrDefault) <= 2000)
			{
				return true;
			}
		}
		memoryOffsetKhz = AttemptedMemoryOffsetKhz;
		if (memoryOffsetKhz.HasValue)
		{
			int valueOrDefault2 = memoryOffsetKhz.GetValueOrDefault();
			return Math.Abs((long)rawKhz - (long)valueOrDefault2) <= 2000;
		}
		return false;
	}

	internal static bool CardKeyValid(string? key)
	{
		if (key == null || key.Length != 19)
		{
			return false;
		}
		for (int i = 0; i < key.Length; i++)
		{
			if ((i == 4 || i == 9 || i == 14) ? (key[i] != ':') : (!Uri.IsHexDigit(key[i])))
			{
				return false;
			}
		}
		return !key.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGz(), StringComparison.Ordinal);
	}

	internal void Begin()
	{
		if (!Pending)
		{
			Pending = true;
			Failures = 0;
			RetryUtc = DateTime.MinValue;
		}
	}

	internal bool Due(DateTime nowUtc)
	{
		if (Pending)
		{
			if (!(nowUtc >= RetryUtc))
			{
				return RetryUtc - nowUtc > TimeSpan.FromMinutes(5.0);
			}
			return true;
		}
		return false;
	}

	internal void Failed(DateTime nowUtc)
	{
		Pending = true;
		Failures = Math.Min(3, Math.Max(0, Failures) + 1);
		TimeSpan value = ((Failures >= 3) ? TimeSpan.FromMinutes(5.0) : TimeSpan.FromSeconds(10.0));
		RetryUtc = ((nowUtc.Ticks > DateTime.MaxValue.Ticks - value.Ticks) ? DateTime.SpecifyKind(DateTime.MaxValue, DateTimeKind.Utc) : nowUtc.Add(value));
	}

	internal void Settled()
	{
		Pending = false;
		Failures = 0;
		RetryUtc = DateTime.MinValue;
		OutcomeUnknown = false;
		CoreOffsetKhz = null;
		AttemptedCoreOffsetKhz = null;
		int? num2 = (AttemptedPowerCapPcm = null);
		int? powerCapPcm = num2;
		PowerCapPcm = powerCapPcm;
		num2 = (AttemptedMemoryOffsetKhz = null);
		powerCapPcm = num2;
		MemoryOffsetKhz = powerCapPcm;
		CardKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		Vendor = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}
}
