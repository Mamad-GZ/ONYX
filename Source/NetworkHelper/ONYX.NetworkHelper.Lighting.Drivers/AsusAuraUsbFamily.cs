using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class AsusAuraUsbFamily : IHidFamily, IRgbFamilyInfo
{
	public const int ReplyTimeoutMs = 500;

	public const int MaxDiscardedReports = 8;

	public const int FlushTimeoutMs = 10;

	public const int FlushMaxReports = 8;

	public RgbFamily Family => RgbFamily.AuraUsb;

	public bool MatchesIds(ushort vid, ushort pid)
	{
		AuraUsbGen gen;
		return AsusAuraUsbIds.TryGen(vid, pid, out gen);
	}

	public bool AcceptsCollection(in HidCandidate c)
	{
		if (AsusAuraUsbIds.CollectionRule(in c) == null)
		{
			return false;
		}
		if (!AsusAuraUsbIds.CapsOk(in c))
		{
			RgbLog.Once("aura:caps:" + c.Pid.ToString("x4") + ":" + c.Interface + ":" + c.UsagePage.ToString("x4"), "aura " + c.Pid.ToString("X4") + ": caps refused in=" + c.InputLen + " out=" + c.OutputLen);
			return false;
		}
		return true;
	}

	public HidReportPolicy IdentityPolicy(in HidCandidate c)
	{
		return new AsusAuraUsbIdentityPolicy(c.OutputLen);
	}

	public static bool SelectCollection(IReadOnlyList<HidCandidate> sameDevice, out HidCandidate chosen, out string rule)
	{
		chosen = default;
		rule = "none";
		HidCandidate? hidCandidate = null;
		HidCandidate? hidCandidate2 = null;
		int num = 0;
		int num2 = 0;
		AsusAuraUsbFamily asusAuraUsbFamily = new AsusAuraUsbFamily();
		foreach (HidCandidate item in sameDevice)
		{
			HidCandidate c = item;
			if (asusAuraUsbFamily.AcceptsCollection(in c))
			{
				if (AsusAuraUsbIds.CollectionRule(in c) == "primary")
				{
					num++;
					hidCandidate = c;
				}
				else
				{
					num2++;
					hidCandidate2 = c;
				}
			}
		}
		if (num == 1)
		{
			chosen = hidCandidate.Value;
			rule = "primary";
			return true;
		}
		if (num > 1)
		{
			rule = "ambiguous_primary";
			return false;
		}
		if (num2 == 1)
		{
			chosen = hidCandidate2.Value;
			rule = AsusAuraUsbIds.CollectionRule(in chosen);
			return true;
		}
		rule = ((num2 > 1) ? "ambiguous_fallback" : "none");
		return false;
	}

	public IRgbDevice? Identify(HidPort port, in HidCandidate c, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		string id = port.DeviceId;
		if (!AsusAuraUsbIds.TryGen(c.Vid, c.Pid, out var gen) || !AcceptsCollection(in c))
		{
			return Reject(id, "collection");
		}
		if ((facts?.Smbios?.BoardManufacturer ?? "").IndexOf("ASUS", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return Reject(id, "smbios_not_asus");
		}
		int outputLen = c.OutputLen;
		byte[] input = new byte[c.InputLen];
		byte[] array = Exchange(port, 130, 2, 18, outputLen, input, out var tx);
		if (array == null)
		{
			return Reject(id, "firmware_" + tx);
		}
		if (!AsusAuraUsbConfig.TryParseFirmware(array, out string firmware))
		{
			return Reject(id, "firmware_malformed");
		}
		byte[] array2 = Exchange(port, 176, 48, 64, outputLen, input, out tx);
		if (array2 == null)
		{
			return Reject(id, "config_" + tx);
		}
		string text = facts.Smbios.BoardProduct ?? "";
		AuraUsbParse auraUsbParse = AsusAuraUsbConfig.ParseReply(gen, array2, firmware, text);
		string text2 = AsusAuraUsbIds.CollectionRule(in c) ?? "?";
		string text3 = "aura pid=" + c.Pid.ToString("X4") + " gen=" + gen.ToString() + " coll=" + text2 + " fw='" + Printable(firmware, 16) + "' board='" + Printable(text, 64) + "' table=" + auraUsbParse.RawTableHex + " parsed=" + auraUsbParse.ParsedCounts + ((auraUsbParse.OverrideKey == null) ? "" : (" override=" + auraUsbParse.OverrideKey)) + (((object)auraUsbParse.Layout == null) ? "" : (" final=" + auraUsbParse.Layout.Counts())) + " counts_source=" + ((!auraUsbParse.Ok) ? "unvalidated" : ((auraUsbParse.OverrideKey == null) ? "table" : "override")) + " " + AsusAuraUsbConfig.HeaderStateSnapshot(gen, array2.AsSpan(4));
		if (!auraUsbParse.Ok || (object)auraUsbParse.Layout == null)
		{
			return Reject(id, auraUsbParse.Reason + " " + text3);
		}
		if (auraUsbParse.Note != null)
		{
			RgbLog.Once("aura:note:" + id, "aura " + id + ": " + auraUsbParse.Note);
			text3 = text3 + " note='" + auraUsbParse.Note + "'";
		}
		double? onboardFreeWaveStepDegrees = AsusAuraUsbConfig.OnboardWaveStepDegrees(c.Vid, c.Pid, auraUsbParse, firmware, text);
		if (onboardFreeWaveStepDegrees.HasValue)
		{
			text3 += " onboard_wave_profile=tuf-b760-0304-local-spectrum wave_step_degrees=40 native_match=unverified wave_gamma=peak_preserve_hue";
		}
		AsusAuraUsbDarkProfile asusAuraUsbDarkProfile = AsusAuraUsbDarkProfile.Select(in c, firmware, auraUsbParse, out string reason);
		text3 = text3 + " dark_activation=" + ((asusAuraUsbDarkProfile == null) ? "guarded" : "19af-ar32-0309-table60-v1") + " dark_compatibility=" + reason + " dark_state=unknown";
		AuraUsbLayout auraUsbLayout = auraUsbParse.Layout with
		{
			OnboardFreeWaveStepDegrees = onboardFreeWaveStepDegrees,
			DarkProfile = asusAuraUsbDarkProfile,
			DarkCompatibility = reason,
			BoundedDirectRefresh = (c.Vid == 2821 && c.Pid == 6575 && gen == AuraUsbGen.B && string.Equals(AsusAuraUsbConfig.NormBoard(text), "TUF GAMING Z590-PLUS WIFI", StringComparison.OrdinalIgnoreCase) && string.Equals(AsusAuraUsbConfig.NormFirmware(firmware), "AULA3-AR32-0207", StringComparison.OrdinalIgnoreCase) && auraUsbParse.OverrideKey == null && auraUsbParse.Layout.Onboard == 2 && auraUsbParse.Layout.Rgb12v == 2 && auraUsbParse.Layout.ArgbHeaders == 2),
			HeaderLeds = (from i in Enumerable.Range(0, auraUsbParse.Layout.ArgbHeaders)
				select ctx?.ArgbLedsFor(id, i, 120) ?? 60).ToArray()
		};
		if (auraUsbLayout.HeaderLeds.Any((int n) => n != 60))
		{
			text3 = text3 + " leds=" + string.Join("/", auraUsbLayout.HeaderLeds);
		}
		text3 = text3 + " direct_refresh=" + (auraUsbLayout.BoundedDirectRefresh ? "bounded_30s_5s_6" : "none");
		AsusAuraUsbDevice asusAuraUsbDevice = new AsusAuraUsbDevice(port, auraUsbLayout, outputLen, DeviceName(text), text3, ctx?.Clock, ctx?.Hold);
		port.Promote(new AsusAuraUsbActivePolicy(auraUsbLayout, outputLen), asusAuraUsbDevice.Caps);
		return asusAuraUsbDevice;
	}

	private static byte[]? Exchange(HidPort port, byte cmd, byte replyCode, int minLen, int outLen, byte[] input, out TxResult tx)
	{
		tx = port.ReadMatching(input, (ReadOnlySpan<byte> _) => false, 10, 8, out var _);
		TxResult txResult = tx;
		if ((txResult != TxResult.Ok && txResult != TxResult.Timeout) || 1 == 0)
		{
			return null;
		}
		tx = port.Send(HidReportKind.Output, AsusAuraUsbPackets.Request(cmd, outLen));
		if (tx != TxResult.Ok)
		{
			return null;
		}
		tx = port.ReadMatching(input, (ReadOnlySpan<byte> r) => r.Length >= minLen && r[0] == 236 && r[1] == replyCode, 500, 9, out var count2);
		if (tx != TxResult.Ok)
		{
			return null;
		}
		return input.AsSpan(0, count2).ToArray();
	}

	private static IRgbDevice? Reject(string id, string reason)
	{
		RgbLog.Once("aura:reject:" + id, "aura " + id + ": not identified (" + reason + ")");
		return null;
	}

	internal static string DeviceName(string boardProduct)
	{
		string text = Printable(boardProduct, 64).Trim();
		if (text.Length == 0)
		{
			return "ASUS Aura";
		}
		if (!text.StartsWith("ASUS", StringComparison.OrdinalIgnoreCase))
		{
			text = "ASUS " + text;
		}
		if (text.Length <= 64)
		{
			return text;
		}
		return text.Substring(0, 64).TrimEnd();
	}

	private static string Printable(string s, int max)
	{
		StringBuilder stringBuilder = new StringBuilder(Math.Min(s.Length, max));
		foreach (char c in s)
		{
			if (stringBuilder.Length >= max)
			{
				break;
			}
			stringBuilder.Append((c >= ' ' && c <= '~') ? c : '?');
		}
		return stringBuilder.ToString();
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
