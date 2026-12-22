using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class GigabyteFusion2UsbFamily : IHidFamily, IRgbFamilyInfo
{
	public const int RaceRetryMs = 50;

	public RgbFamily Family => RgbFamily.Fusion2Usb;

	public bool MatchesIds(ushort vid, ushort pid)
	{
		Fusion2Chip chip;
		if (vid == 1165)
		{
			return Fusion2Chips.TryFromPid(pid, out chip);
		}
		return false;
	}

	public bool AcceptsCollection(in HidCandidate c)
	{
		if (MatchesIds(c.Vid, c.Pid) && c.UsagePage == 65417 && c.Usage == 204)
		{
			if (c.Interface == 0 || c.Interface == -1 || (c.Pid == 22274 && c.Interface == 1))
			{
				goto IL_0075;
			}
			if (c.Pid == 22289)
			{
				int num = c.Interface;
				if (num >= 0 && num <= 255)
				{
					goto IL_0075;
				}
			}
		}
		goto IL_0090;
		IL_0075:
		if (c.FeatureLen >= 64)
		{
			return c.FeatureLen <= 1024;
		}
		goto IL_0090;
		IL_0090:
		return false;
	}

	public HidReportPolicy IdentityPolicy(in HidCandidate c)
	{
		return new GigabyteFusion2UsbIdentityPolicy(c.Pid == 22289, c.FeatureLen);
	}

	public IRgbDevice? Identify(HidPort port, in HidCandidate c, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		string text = c.Vid.ToString("X4") + ":" + c.Pid.ToString("X4");
		if (port == null || ctx == null || !AcceptsCollection(in c) || !Fusion2Chips.TryFromPid(c.Pid, out var chip))
		{
			return Reject(text, "collection");
		}
		if ((facts?.Smbios?.BoardManufacturer ?? "").IndexOf("gigabyte", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return Reject(text, "smbios_not_gigabyte");
		}
		int num = Math.Clamp(c.FeatureLen, 64, 1024);
		Fusion2ConfigTable table = null;
		string reason = "";
		for (int i = 0; i < 2; i++)
		{
			if (table != null)
			{
				break;
			}
			if (i > 0)
			{
				ctx.Clock.Sleep(50);
			}
			TxResult txResult = ReadBlock(port, Fusion2Packets.Identity60(), num, out byte[] reply, out int count);
			if (txResult != TxResult.Ok)
			{
				return Reject(text, "config_" + txResult);
			}
			if (!Fusion2ConfigTable.TryParse(reply, count, out table, out reason))
			{
				table = null;
			}
		}
		if (table == null)
		{
			return Reject(text, "config_" + reason);
		}
		uint[] words = null;
		if (chip == Fusion2Chip.It5711)
		{
			TxResult txResult2 = ReadBlock(port, Fusion2Packets.Identity61(), num, out byte[] reply2, out int count2);
			if (txResult2 != TxResult.Ok)
			{
				return Reject(text, "cal2_" + txResult2);
			}
			if (!Fusion2CalBlock2.TryParse(reply2, count2, out words, out string reason2))
			{
				words = null;
				RgbLog.Once("fusion2:cal2:" + text, "fusion2 " + text + ": calibration block 2 unreadable (" + reason2 + "), channels 0x62-0x65 use GRB");
			}
		}
		Fusion2Layout layout = Fusion2Layout.ForBoard(chip, table.DeviceNum, table.FwId, table.FwRev, facts?.Smbios?.BoardProduct).WithHeaderLeds((int h, int max) => ctx?.ArgbLedsFor(port.DeviceId, h, max) ?? Math.Min(60, max));
		GigabyteFusion2UsbActivePolicy gigabyteFusion2UsbActivePolicy = new GigabyteFusion2UsbActivePolicy(layout, table.HasLampArray, num, table);
		port.Promote(gigabyteFusion2UsbActivePolicy, GigabyteFusion2UsbDevice.CapsFor());
		return new GigabyteFusion2UsbDevice(port, gigabyteFusion2UsbActivePolicy, table, words, layout, in c, ctx);
	}

	private static TxResult ReadBlock(HidPort port, byte[] request, int len, out byte[] reply, out int count)
	{
		reply = new byte[len];
		count = 0;
		TxResult txResult = port.Send(HidReportKind.FeatureSet, Fusion2Packets.Fit(request, len));
		if (txResult != TxResult.Ok)
		{
			return txResult;
		}
		reply[0] = 204;
		return port.GetFeature(reply, out count);
	}

	private static IRgbDevice? Reject(string tag, string reason)
	{
		RgbLog.Once("fusion2:reject:" + tag + ":" + reason, "fusion2 " + tag + ": not identified (" + reason + ")");
		return null;
	}

	bool IHidFamily.AcceptsCollection(in HidCandidate c)
	{
		return AcceptsCollection(in c);
	}

	HidReportPolicy IHidFamily.IdentityPolicy(in HidCandidate c)
	{
		return IdentityPolicy(in c);
	}

	IRgbDevice? IHidFamily.Identify(HidPort port, in HidCandidate c, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		return Identify(port, in c, facts, ctx);
	}
}
