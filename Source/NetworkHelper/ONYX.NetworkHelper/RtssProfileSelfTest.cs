using System;
using System.IO;
using System.Linq;
using System.Text;
using ONYX.Shared;

namespace ONYX.NetworkHelper;

internal static class RtssProfileSelfTest
{
	private static int _fails;

	private static void C(string name, string got, string want, string note = "")
	{
		bool flag = got == want;
		if (!flag)
		{
			_fails++;
		}
		Console.WriteLine($"{(flag ? "PASS" : "FAIL")}  {name,-40} got=[{got}] want=[{want}]  {note}");
	}

	private static string Esc(string s)
	{
		return s.Replace("\r", "\\r").Replace("\n", "\\n");
	}

	public static int Run()
	{
		Console.WriteLine("── پروفایل\u0650 RTSS: «Show own statistics» خاموش (EnableStat=0) فقط در [OSD]\u0650 Global و پروفایل\u0650 همان بازی ──");
		C("ini/set-existing", Esc(RtssIni.Set("[OSD]\r\nEnableOSD=1\r\nEnableBgnd=1\r\nEnableStat=1\r\nBaseColor=00FF8000\r\n[Statistics]\r\nEnableStat=1\r\n", "OSD", "EnableStat", "0")), Esc("[OSD]\r\nEnableOSD=1\r\nEnableBgnd=1\r\nEnableStat=0\r\nBaseColor=00FF8000\r\n[Statistics]\r\nEnableStat=1\r\n"), "فقط همان خط؛ همنام\u0650 بخش\u0650 دیگر دست نمی\u200cخورد، CRLF می\u200cماند");
		string text = RtssIni.Set("[OSD]\r\nEnableOSD=1\r\nEnableBgnd=1\r\nEnableStat=1\r\nBaseColor=00FF8000\r\n[Statistics]\r\nEnableStat=1\r\n", "OSD", "EnableStat", "0");
		C("ini/already-off-is-same-text", (RtssIni.Set(text, "OSD", "EnableStat", "0") == text).ToString(), "True", "بی تغییر ⇒ هلپر فایل را نمی\u200cنویسد");
		C("ini/missing-key-under-header", Esc(RtssIni.Set("[OSD]\r\nEnableOSD=1\r\n[Font]\r\nHeight=9\r\n", "OSD", "EnableStat", "0")), Esc("[OSD]\r\nEnableStat=0\r\nEnableOSD=1\r\n[Font]\r\nHeight=9\r\n"));
		C("ini/missing-section-appended", Esc(RtssIni.Set("[Font]\nHeight=9", "OSD", "EnableStat", "0")), Esc("[Font]\nHeight=9\n[OSD]\nEnableStat=0\n"), "LF می\u200cماند");
		C("ini/case-and-spaces", Esc(RtssIni.Set("[osd]\r\n enablestat = 1\r\n", "OSD", "EnableStat", "0")), Esc("[osd]\r\n enablestat =0\r\n"));
		C("ini/get", $"{RtssIni.Get("[OSD]\r\nEnableOSD=1\r\nEnableBgnd=1\r\nEnableStat=1\r\nBaseColor=00FF8000\r\n[Statistics]\r\nEnableStat=1\r\n", "OSD", "EnableStat")}/{RtssIni.Get(text, "OSD", "EnableStat")}/{RtssIni.Get("[OSD]\r\nEnableOSD=1\r\nEnableBgnd=1\r\nEnableStat=1\r\nBaseColor=00FF8000\r\n[Statistics]\r\nEnableStat=1\r\n", "OSD", "Nope") ?? "null"}", "1/0/null");
		C("ini/get-only-that-section", RtssIni.Get("[Statistics]\r\nEnableStat=1\r\n[OSD]\r\nEnableStat=0\r\n", "OSD", "EnableStat") ?? "null", "0", "همنام\u0650 بخش\u0650 قبلی خوانده نمی\u200cشود (جهش\u0650 «هر بخشی» زنده ماند تا این ردیف آمد)");
		C("exe/safe-names", string.Join(",", new string[3] { "League of Legends.exe", "cs2.exe", "FortniteClient-Win64-Shipping.exe" }.Select((string e) => RtssProfileEngine.ProfileNameFor(e) ?? "null")), "League of Legends.exe.cfg,cs2.exe.cfg,FortniteClient-Win64-Shipping.exe.cfg");
		C("exe/unsafe-names", string.Join(",", new string[6] { "..\\Global", "a/b.exe", "C:\\x.exe", "x.cfg", "", "Global" }.Select((string e) => RtssProfileEngine.ProfileNameFor(e) ?? "null")), "null,null,null,null,null,null", "مسیر یا نام\u0650 غیر\u0650 exe ⇒ فقط Global");
		string text2 = Path.Combine(Path.GetTempPath(), $"OnyxRtssProfile_{Environment.ProcessId}");
		try
		{
			string prof = Path.Combine(text2, "Profiles");
			Directory.CreateDirectory(prof);
			File.WriteAllBytes(Path.Combine(prof, "Global"), Encoding.Latin1.GetBytes("[OSD]\r\nEnableOSD=1\r\nEnableBgnd=1\r\nEnableStat=1\r\nBaseColor=00FF8000\r\n[Statistics]\r\nEnableStat=1\r\n"));
			File.WriteAllBytes(Path.Combine(prof, "League of Legends.exe.cfg"), Encoding.Latin1.GetBytes("[OSD]\r\nEnableOSD=1\r\nEnableStat=1\r\nZoomRatio=2\r\n"));
			File.WriteAllBytes(Path.Combine(prof, "cs2.exe.cfg"), Encoding.Latin1.GetBytes("[OSD]\r\nEnableOSD=1\r\nEnableStat=1\r\nZoomRatio=2\r\n"));
			var (value, text3) = RtssProfileEngine.DisableOwnStats("League of Legends.exe", text2);
			C("engine/global-and-this-game", $"{value}/{text3 ?? "ok"}/{RtssIni.Get(Read("Global"), "OSD", "EnableStat")}/{RtssIni.Get(Read("League of Legends.exe.cfg"), "OSD", "EnableStat")}", "2/ok/0/0");
			C("engine/other-game-untouched", (Read("cs2.exe.cfg") == "[OSD]\r\nEnableOSD=1\r\nEnableStat=1\r\nZoomRatio=2\r\n") ? "same" : "changed", "same", "فقط پروفایل\u0650 بازی\u0650 همین نشست");
			C("engine/rest-of-file-same", Esc(Read("Global")), Esc(text), "بقیه\u0654 Global بایت\u200cبه\u200cبایت همان");
			int item = RtssProfileEngine.DisableOwnStats("League of Legends.exe", text2).Changed;
			C("engine/second-run-writes-nothing", item.ToString(), "0");
			var (value2, text4) = RtssProfileEngine.DisableOwnStats("..\\cs2.exe", text2);
			C("engine/unsafe-exe-only-global", $"{value2}/{text4 ?? "ok"}/{((Read("cs2.exe.cfg") == "[OSD]\r\nEnableOSD=1\r\nEnableStat=1\r\nZoomRatio=2\r\n") ? "same" : "changed")}", "0/ok/same");
			var (value3, text5) = RtssProfileEngine.DisableOwnStats("Game.exe", Path.Combine(text2, "nope"));
			C("engine/no-profiles-folder", $"{value3}/{text5 ?? "ok"}", "0/ok", "پوشه\u0654 نصب\u0650 بی Global ⇒ هیچ نوشتنی");
			C("engine/no-temp-left", Directory.GetFiles(prof, "*.pgtmp").Length.ToString(), "0");
			string Read(string f)
			{
				return Encoding.Latin1.GetString(File.ReadAllBytes(Path.Combine(prof, f)));
			}
		}
		finally
		{
			try
			{
				Directory.Delete(text2, recursive: true);
			}
			catch
			{
			}
		}
		Console.WriteLine();
		Console.WriteLine((_fails == 0) ? "rtssprofile-selftest: ALL PASS" : $"rtssprofile-selftest: {_fails} FAILURE(S)");
		return (_fails != 0) ? 1 : 0;
	}
}
