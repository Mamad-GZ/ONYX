using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class LianLiWiredFamily : IHidFamily, IRgbFamilyInfo
{
	public RgbFamily Family => RgbFamily.LianLiWired;

	public bool MatchesIds(ushort vid, ushort pid)
	{
		if (vid == 3314)
		{
			if (!LianLiWiredProtocol.KnownPid(pid))
			{
				return pid == 41472;
			}
			return true;
		}
		return false;
	}

	public bool AcceptsCollection(in HidCandidate c)
	{
		if (c.Pid != 41472)
		{
			return LianLiWiredProtocol.Collection(in c);
		}
		return LianLiStrimerWiredProtocol.Collection(in c);
	}

	public HidReportPolicy IdentityPolicy(in HidCandidate c)
	{
		if (c.Pid != 41472)
		{
			return new LianLiWiredPolicy(in c);
		}
		return new LianLiStrimerWiredPolicy(c);
	}

	public IRgbDevice? Identify(HidPort port, in HidCandidate c, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		if (!AcceptsCollection(in c))
		{
			return Reject(port, "collection");
		}
		TxResult txResult = port.TryReadProductString(out string product);
		if (c.Pid == 41472)
		{
			if (txResult != TxResult.Ok || !LianLiStrimerWiredProtocol.Product(product))
			{
				return Reject(port, "strimer_product_" + txResult);
			}
			LianLiStrimerWiredDevice lianLiStrimerWiredDevice = new LianLiStrimerWiredDevice(port, ctx, product);
			port.Promote(new LianLiStrimerWiredPolicy(c, active: true), lianLiStrimerWiredDevice.Caps);
			return lianLiStrimerWiredDevice;
		}
		if (txResult != TxResult.Ok || !LianLiWiredProtocol.Product(c.Pid, product, out string version))
		{
			return Reject(port, "product_" + txResult);
		}
		bool flag = LianLiWiredProtocol.IsSl(c.Pid);
		string name;
		if (flag)
		{
			name = "Lian Li UNI FAN SL v1.8";
		}
		else
		{
			name = ((c.Pid == 41220) ? "Lian Li UNI FAN AL V2" : "Lian Li UNI FAN SL V2");
		}
		LianLiWiredDevice lianLiWiredDevice = new LianLiWiredDevice(port, ctx, flag, name, "lianli_wired pid=" + c.Pid.ToString("X4") + " firmware=" + version + " product=" + product.TrimEnd(' ') + " interface=1 usage=FF72:00A1 output_len=353 channels=4 connected_fans=unknown count_source=protocol_max_default_or_explicit frame_semantics=" + (flag ? "fan_uniform" : "per_led") + " protocol=set_only ack=none identity_reports_sent=0 persistent_writes=0 physical_result=unverified completion_evidence=host_write");
		port.Promote(new LianLiWiredPolicy(in c, active: true), lianLiWiredDevice.Caps);
		return lianLiWiredDevice;
	}

	private static IRgbDevice? Reject(HidPort port, string reason)
	{
		RgbLog.Once("lianli_wired:reject:" + port.DeviceId + ":" + reason, "lianli wired not identified device=" + port.DeviceId + " reason=" + reason);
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
