using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class MysticLegacyDiscoverySuite : IRgbSelftestSuite
{
	public string Name => "mystic-legacy-discovery";

	public int Order => 39;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		MysticLightFamily mysticLightFamily = new MysticLightFamily();
		MysticLegacyGen2Profile[] array = new MysticLegacyGen2Profile[2]
		{
			MysticLegacyGen2Profile.TomahawkMax,
			MysticLegacyGen2Profile.EdgeTiMax
		};
		string reason;
		foreach (MysticLegacyGen2Profile mysticLegacyGen2Profile in array)
		{
			RgbPlatformFacts facts = Facts(mysticLegacyGen2Profile.Name);
			string[] array2 = new string[3] { "7E25PRIVATE_SERIAL", "", "unreadable" };
			foreach (string text in array2)
			{
				string text2 = ((mysticLegacyGen2Profile.Onboard == 0) ? "tomahawk" : "edge");
				string text3;
				if (text.Length != 0)
				{
					text3 = ((text == "unreadable") ? "invalid" : "parsed");
				}
				else
				{
					text3 = "missing";
				}
				string text4 = text2 + "/" + text3;
				HidCandidate c = Candidate(text);
				t.Check("admission/" + text4, mysticLightFamily.AcceptsCollection(in c, facts, out reason));
				var (simHidBackend, hidPort, rgbDevice) = Identify(mysticLightFamily, c, facts, Response(185, 82));
				t.Check("identify/" + text4, rgbDevice is MysticLegacyGen2Device && hidPort.Promoted && rgbDevice.Id == "mystic:7e25" && rgbDevice.Name == "MSI " + mysticLegacyGen2Profile.Name);
				t.Check("readonly/" + text4, simHidBackend.SendCount == 0 && simHidBackend.FeatureGetLog.Count == 1 && simHidBackend.FeatureGetLog[0][0] == 82 && simHidBackend.FeatureGetLog[0].Skip(1).All((byte b) => b == 0));
				t.Check("topology/" + text4, rgbDevice != null && Enumerable.Count(rgbDevice.Zones, (RgbZone z) => z.Kind == RgbZoneKind.ArgbHeader) == 3 && rgbDevice.Zones.Where((RgbZone z) => z.Kind == RgbZoneKind.ArgbHeader).All((RgbZone z) => z.LedCount == 60 && z.MaxLeds == 200) && Enumerable.Count(rgbDevice.Zones, (RgbZone z) => z.Kind == RgbZoneKind.Rgb12vHeader) == 1 && rgbDevice.Zones.Where((RgbZone z) => z.Group == RgbGroup.Mb).Sum((RgbZone z) => z.LedCount) == mysticLegacyGen2Profile.DirectOnboard);
				hidPort.Close();
			}
		}
		RgbPlatformFacts rgbPlatformFacts = Facts(MysticLegacyGen2Profile.TomahawkMax.Name);
		(string, HidCandidate, RgbPlatformFacts)[] array3 = new (string, HidCandidate, RgbPlatformFacts)[11]
		{
			("unknown-model", Candidate(), Facts("UNKNOWN (MS-7E25)")),
			("non-max", Candidate(), Facts("MAG Z790 TOMAHAWK WIFI (MS-7D91)")),
			("wrong-vendor", Candidate(), Facts(MysticLegacyGen2Profile.TomahawkMax.Name, "ASUSTeK COMPUTER INC.")),
			("unknown-serial-on-other-board", Candidate(""), Facts("UNKNOWN (MS-1234)")),
			("contradictory-known-serial", Candidate("7C91PRIVATE"), rgbPlatformFacts),
			("contradictory-unknown-serial", Candidate("1234PRIVATE"), rgbPlatformFacts),
			("wrong-usage", Candidate() with
			{
				UsagePage = 65280,
				Usage = 1
			}, rgbPlatformFacts),
			("short-caps", Candidate() with
			{
				FeatureLen = 724
			}, rgbPlatformFacts),
			("wrong-input", Candidate() with
			{
				InputLen = 0
			}, rgbPlatformFacts),
			("wrong-output", Candidate() with
			{
				OutputLen = 0
			}, rgbPlatformFacts),
			("own-pid-unverified", Candidate() with
			{
				Vid = 5218,
				Pid = 32293
			}, rgbPlatformFacts)
		};
		for (int i = 0; i < array3.Length; i++)
		{
			(string, HidCandidate, RgbPlatformFacts) tuple2 = array3[i];
			t.Check("admission/refuse/" + tuple2.Item1, !mysticLightFamily.AcceptsCollection(in tuple2.Item2, tuple2.Item3, out reason));
			var (simHidBackend2, hidPort2, rgbDevice2) = Identify(mysticLightFamily, tuple2.Item2, tuple2.Item3, Response(185, 82));
			t.Check("zero-io/refuse/" + tuple2.Item1, rgbDevice2 == null && !hidPort2.Promoted && simHidBackend2.CallCount == 0);
			hidPort2.Close();
		}
		int[] array4 = new int[5] { 112, 162, 184, 187, 200 };
		for (int i = 0; i < array4.Length; i++)
		{
			int length = array4[i];
			var (simHidBackend3, hidPort3, rgbDevice3) = Identify(mysticLightFamily, Candidate(), rgbPlatformFacts, Response(length, 82));
			t.Check("probe/refuse-length/" + length, rgbDevice3 == null && !hidPort3.Promoted && simHidBackend3.SendCount == 0);
			hidPort3.Close();
		}
		byte[] array5 = new byte[4] { 0, 80, 81, 83 };
		for (int i = 0; i < array5.Length; i++)
		{
			byte id = array5[i];
			var (simHidBackend4, hidPort4, rgbDevice4) = Identify(mysticLightFamily, Candidate(), rgbPlatformFacts, Response(185, id));
			t.Check("probe/refuse-id/" + id, rgbDevice4 == null && !hidPort4.Promoted && simHidBackend4.SendCount == 0);
			hidPort4.Close();
		}
		var (simHidBackend5, hidPort5, rgbDevice5) = Identify(mysticLightFamily, Candidate(), rgbPlatformFacts, Response(185, 82), plusOne: true);
		t.Check("probe/185-plus-one-accepted", rgbDevice5 is MysticLegacyGen2Device && simHidBackend5.SendCount == 0 && hidPort5.Promoted);
		hidPort5.Close();
		string text5 = mysticLightFamily.CollectionDiagnostic(Candidate("7E25PRIVATE_SERIAL\nunsafe"), Facts("UNKNOWN (MS-7E25)"));
		t.Check("diagnostic/short-pid-no-private-serial", text5.Contains("parsed_7e25") && text5.Contains("legacy_gen2_model") && !text5.Contains("PRIVATE") && !text5.Contains('\n') && text5.Length < 140);
		string text6 = mysticLightFamily.CollectionDiagnostic(Candidate("1234PRIVATE"), Facts("UNKNOWN"));
		t.Check("diagnostic/unsupported-pid-specific", text6.Contains("serial_pid_1234") && !text6.Contains("PRIVATE"));
		t.Check("regression/existing185-serial-route", mysticLightFamily.AcceptsCollection(Candidate("7C91"), Facts("UNKNOWN"), out reason));
		t.Check("regression/unknown-serial-default-interface-closed", !mysticLightFamily.AcceptsCollection(Candidate("")));
	}

	private static RgbPlatformFacts Facts(string name, string manufacturer = "Micro-Star International Co., Ltd.")
	{
		return new RgbPlatformFacts(SimSmbios.Build(manufacturer, name));
	}

	internal static HidCandidate Candidate(string serial = "7E25SIM")
	{
		return new HidCandidate("\\\\?\\hid#vid_0db0&pid_0076#legacy-gen2-sim", 3504, 118, -1, 1, 0, 64, 64, 761, "{sim-gen2}", serial);
	}

	internal static byte[] Response(int length = 185, byte id = 82)
	{
		byte[] array = new byte[length];
		array[0] = id;
		return array;
	}

	private static (SimHidBackend, HidPort, IRgbDevice?) Identify(MysticLightFamily family, HidCandidate candidate, RgbPlatformFacts facts, byte[] response, bool plusOne = false)
	{
		SimHidBackend simHidBackend = new SimHidBackend(new RgbTrace(), candidate)
		{
			FeatureResponder = (byte[] _) => response,
			FeatureCountPlusOne = plusOne
		};
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(RgbPolicy.Animate);
		FakeClock clock = new FakeClock(1000000L);
		HidPort hidPort = new HidPort(simHidBackend, family.IdentityPolicy(in candidate, facts), holdGate, clock, "mystic-test");
		IRgbDevice item = family.Identify(hidPort, in candidate, facts, new RgbDriverContext
		{
			Clock = clock,
			Hold = holdGate,
			Host = RgbHostKind.Helper
		});
		return (simHidBackend, hidPort, item);
	}
}
