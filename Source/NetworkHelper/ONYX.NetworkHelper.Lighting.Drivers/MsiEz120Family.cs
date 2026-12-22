using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class MsiEz120Family : IHidFamily, IRgbFamilyInfo
{
	public RgbFamily Family => RgbFamily.MsiEz120;

	public bool MatchesIds(ushort vid, ushort pid)
	{
		if (vid == 3504)
		{
			return pid == 7966;
		}
		return false;
	}

	public bool AcceptsCollection(in HidCandidate c)
	{
		if (MatchesIds(c.Vid, c.Pid) && c.Interface == 1 && c.UsagePage == 65394 && c.Usage == 161 && c.FeatureLen == 32 && c.InputLen >= 2)
		{
			return c.InputLen <= 65;
		}
		return false;
	}

	public HidReportPolicy IdentityPolicy(in HidCandidate c)
	{
		return MsiEz120IdentityPolicy.Instance;
	}

	public IRgbDevice? Identify(HidPort port, in HidCandidate c, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		string deviceId = port.DeviceId;
		if (!AcceptsCollection(in c))
		{
			return Reject(deviceId, "collection");
		}
		try
		{
			byte[] array = MsiEz120Packets.StatusRequest(c.InputLen);
			TxResult inputReport = port.GetInputReport(array, out var count);
			if (inputReport != TxResult.Ok)
			{
				return Reject(deviceId, "status_" + inputReport);
			}
			if (count < 2 || array[0] != 9 || array[1] != 241)
			{
				return Reject(deviceId, "status_" + array[0].ToString("x2") + array[1].ToString("x2"));
			}
			port.Promote(MsiEz120ActivePolicy.Instance, MsiEz120Device.DeviceCaps);
			string fieldLine = "ez120 id=" + deviceId + " status=09f1 feature_len=" + c.FeatureLen + " input_len=" + c.InputLen + " min_change_ms=" + 350;
			return new MsiEz120Device(port, ctx, deviceId, fieldLine);
		}
		catch (InvalidOperationException ex)
		{
			return Reject(deviceId, "promote " + ex.GetType().Name);
		}
	}

	private static IRgbDevice? Reject(string id, string reason)
	{
		RgbLog.Once("ez120:reject:" + id + ":" + reason, "ez120 reject " + id + ": " + reason);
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
