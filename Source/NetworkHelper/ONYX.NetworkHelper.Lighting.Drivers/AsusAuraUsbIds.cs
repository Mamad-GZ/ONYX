using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public static class AsusAuraUsbIds
{
	public const ushort Vid = 2821;

	public const ushort LightingUsagePage = 65394;

	public const ushort LightingUsage = 161;

	public const int ReportLength = 65;

	public const int MaxCapsLength = 1024;

	private static readonly (ushort Pid, AuraUsbGen Gen)[] Pids = new (ushort, AuraUsbGen)[9]
	{
		(6247, AuraUsbGen.A),
		(6258, AuraUsbGen.A),
		(6307, AuraUsbGen.A),
		(6309, AuraUsbGen.A),
		(6387, AuraUsbGen.B),
		(6457, AuraUsbGen.B),
		(6575, AuraUsbGen.B),
		(6822, AuraUsbGen.B),
		(7149, AuraUsbGen.B)
	};

	public static readonly ushort[] ExcludedPids = new ushort[3] { 6281, 6279, 6318 };

	public static IReadOnlyList<ushort> AllowedPids { get; } = Pids.Select(((ushort Pid, AuraUsbGen Gen) p) => p.Pid).ToArray();

	public static IReadOnlyList<AuraUsbOverride> Overrides { get; } = new AuraUsbOverride[6]
	{
		new AuraUsbOverride(IsFirmwareKey: true, "AULA3-AR32-0207", 3, 1, 4, 3),
		new AuraUsbOverride(IsFirmwareKey: true, "AULA3-AR32-0213", 2, 1, 3, 3),
		new AuraUsbOverride(IsFirmwareKey: true, "AULA3-AR32-0218", 5, 1, 6, 3),
		new AuraUsbOverride(IsFirmwareKey: false, "Asus ROG MAXIMUS Z690 EXTREME GLACIAL", 7, 1, 8, 4),
		new AuraUsbOverride(IsFirmwareKey: false, "TUF GAMING X570-PRO (WI-FI)", 3, 2, 5, 1),
		new AuraUsbOverride(IsFirmwareKey: false, "PRIME Z790-A Wifi", 3, 1, 4, 3)
	};

	public static bool TryGen(ushort vid, ushort pid, out AuraUsbGen gen)
	{
		gen = AuraUsbGen.A;
		if (vid != 2821)
		{
			return false;
		}
		(ushort, AuraUsbGen)[] pids = Pids;
		for (int i = 0; i < pids.Length; i++)
		{
			var (num, auraUsbGen) = pids[i];
			if (num == pid)
			{
				gen = auraUsbGen;
				return true;
			}
		}
		return false;
	}

	public static bool CapsOk(in HidCandidate c)
	{
		if (c.OutputLen >= 65 && c.InputLen >= 65 && c.OutputLen <= 1024)
		{
			return c.InputLen <= 1024;
		}
		return false;
	}

	public static string? CollectionRule(in HidCandidate c)
	{
		if (c.Vid != 2821 || !TryGen(c.Vid, c.Pid, out var _))
		{
			return null;
		}
		if (c.UsagePage == 65394 && c.Usage == 161)
		{
			return "primary";
		}
		if (c.UsagePage >= 65280)
		{
			if (c.Interface == 2)
			{
				return "fallback-mi02";
			}
			if (c.Interface == -1)
			{
				return "fallback-nomi";
			}
		}
		return null;
	}
}
