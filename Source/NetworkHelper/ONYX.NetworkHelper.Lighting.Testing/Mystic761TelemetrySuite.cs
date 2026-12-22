using System;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class Mystic761TelemetrySuite : IRgbSelftestSuite
{
	public string Name => "mystic-761-telemetry";

	public int Order => 57;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		byte[] array = new byte[290];
		array[0] = 80;
		RgbHwIntent[] intents = new RgbHwIntent[4]
		{
			new RgbHwIntent(HwMode.Off, Rgb8.Black, 0, 0),
			new RgbHwIntent(HwMode.Static, new Rgb8(30, 40, 50), 34, 20),
			new RgbHwIntent(HwMode.Breath, new Rgb8(60, 70, 80), 66, 60),
			new RgbHwIntent(HwMode.Rainbow, Rgb8.Black, 100, 100)
		};
		byte[] array2 = Mystic761Hardware.Build(array, intents, new int[4] { 15, 30, 120, 240 }, 15);
		array2[15] = (byte)((array2[15] & -4) | 2);
		array2[16] = 23;
		array2[18] = 169;
		byte[] array3 = (byte[])array2.Clone();
		string text = MysticLightDevice.NativeFields761(array2, intents);
		t.Check("actual-wire-fields-independent-of-intent", text == " header_order=Jargb1,Jargb2,Jargb3,Jaf wire_modes=0,2,4,1 wire_rgb=000000,A92832,3C4650,FF0000 wire_palettes=000000000000000000000000,A928321E28321E28321E2832,3C46503C46503C46503C4650,FF000000FF000000FFFFFFFF wire_color_counts=1,1,1,4 wire_usercolor=1,1,1,0 wire_reverse=0,0,0,0 requested_speed_pct=0,34,66,100 requested_brightness_pct=0,20,60,100 wire_speed_levels=2,1,1,2 brightness_levels=0,1,3,5 cycle_counts=23,30,120,240 store=0", text);
		t.Check("diagnostics-preserve-packet", array2.AsSpan().SequenceEqual(array3));
	}
}
