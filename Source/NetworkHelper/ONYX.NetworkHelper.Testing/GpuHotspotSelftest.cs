using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;

namespace ONYX.NetworkHelper.Testing;

internal static class GpuHotspotSelftest
{
	public static int Run(bool live = false)
	{
		int fails = 0;
		Console.WriteLine("── رمزگشایی\u0650 رجیستر\u0650 0xAD0AA0 ──");
		Dec("measured 5070 Ti (bit30 set)", 1073755344uL, 52.8125f);
		Dec("same, bits above 16 ignored", 13520uL, 52.8125f);
		Dec("hot card 107°C", 1073769216uL, 107f);
		Dec("zero = empty channel", 0uL, null);
		Dec("0xFFFF = poisoned (255.99°)", 65535uL, null);
		Dec("0xBADF poison, plausible low half", 3135181056uL, null);
		Dec("below floor 9.9°", 2534uL, null);
		Dec("at ceiling 130°", 33280uL, null);
		Dec("just under ceiling 129.99°", 33279uL, 129.996f);
		Console.WriteLine("── گیت\u0650 معماری: فقط Blackwell ──");
		Arch("GB20x measured (0x1B0)", 432u, want: true);
		Arch("Blackwell sub-impl 0x1B7", 439u, want: true);
		Arch("Ada AD10x (0x190)", 400u, want: false);
		Arch("Ampere GA10x (0x170)", 368u, want: false);
		Arch("next gen 0x1C0 (no evidence)", 448u, want: false);
		Arch("0x1A0 neighbour", 416u, want: false);
		Arch("zero", 0u, want: false);
		Console.WriteLine("── سیم: کلید\u0650 gpu_hotspot_c ──");
		string text = JsonSerializer.Serialize(new HelperResponse
		{
			Ok = true,
			Op = "hw_sensors",
			GpuHotspotC = 52.8125f
		});
		Row(text.Contains("\"gpu_hotspot_c\":52.8125", StringComparison.Ordinal), "hotspot on the wire", (text.Length > 0) ? "gpu_hotspot_c present" : "empty");
		Row(JsonSerializer.Serialize(new HelperResponse
		{
			Ok = true,
			Op = "hw_sensors"
		}).Contains("\"gpu_hotspot_c\":0", StringComparison.Ordinal), "unavailable = 0 on the wire", "old app reads 0 as «none»");
		if (live)
		{
			Console.WriteLine("── زنده: GpuHotspotEngine.ReadC روی کارت\u0650 همین دستگاه ──");
			for (int i = 0; i < 5; i++)
			{
				long timestamp = Stopwatch.GetTimestamp();
				float? num = GpuHotspotEngine.ReadC(out string fail, out bool firstOk);
				double totalMicroseconds = Stopwatch.GetElapsedTime(timestamp).TotalMicroseconds;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 5);
				defaultInterpolatedStringHandler.AppendLiteral("LIVE  #");
				defaultInterpolatedStringHandler.AppendFormatted(i);
				defaultInterpolatedStringHandler.AppendLiteral(" ");
				string value;
				if (num.HasValue)
				{
					float valueOrDefault = num.GetValueOrDefault();
					value = $"{valueOrDefault:0.00}°C";
				}
				else
				{
					value = "null";
				}
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(" first=");
				defaultInterpolatedStringHandler.AppendFormatted(firstOk);
				defaultInterpolatedStringHandler.AppendLiteral(" ");
				defaultInterpolatedStringHandler.AppendFormatted(totalMicroseconds, "0");
				defaultInterpolatedStringHandler.AppendLiteral("µs ");
				defaultInterpolatedStringHandler.AppendFormatted(fail);
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				Thread.Sleep(500);
			}
		}
		Console.WriteLine((fails == 0) ? "gpuhotspot-selftest: ALL PASS" : $"gpuhotspot-selftest: {fails} FAIL");
		return (fails != 0) ? 1 : 0;
		void Arch(string name, uint arch, bool want)
		{
			bool flag = GpuHotspotEngine.IsBlackwell(arch);
			Row(flag == want, name, $"arch 0x{arch:X} → {flag} want {want}");
		}
		void Dec(string name, ulong raw, float? want)
		{
			float? num2 = GpuHotspotEngine.Decode(raw);
			int ok;
			if (want.HasValue)
			{
				if (num2.HasValue)
				{
					float valueOrDefault2 = num2.GetValueOrDefault();
					ok = ((Math.Abs(valueOrDefault2 - want.Value) < 0.001f) ? 1 : 0);
				}
				else
				{
					ok = 0;
				}
			}
			else
			{
				ok = ((!num2.HasValue) ? 1 : 0);
			}
			Row((byte)ok != 0, name, $"raw 0x{raw:X8} → {((!num2.HasValue) ? "null" : num2.GetValueOrDefault().ToString("0.000"))} want {((!want.HasValue) ? "null" : want.GetValueOrDefault().ToString("0.000"))}");
		}
		void Row(bool ok, string name, string detail)
		{
			if (!ok)
			{
				fails++;
			}
			Console.WriteLine($"{(ok ? "PASS" : "FAIL"),-4}  {name,-34} {detail}");
		}
	}
}
