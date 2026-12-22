using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class CrashDumpSelftest
{
	private const int FakePid = 424242;

	internal static string? KeepBundlePath;

	internal static int Run(bool live, string kind = "av")
	{
		int pass = 0;
		int fail = 0;
		string text8 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Buq());
		try
		{
			if (Directory.Exists(text8))
			{
				Directory.Delete(text8, recursive: true);
			}
		}
		catch
		{
		}
		CrashDumpService.FolderOverride = text8;
		string text9 = Path.Combine(text8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuR());
		try
		{
			if (Directory.Exists(text9))
			{
				Directory.Delete(text9, recursive: true);
			}
		}
		catch
		{
		}
		Directory.CreateDirectory(text9);
		CrashDumpService.WerFolderOverride = text9;
		try
		{
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bur(), CrashDumpService.EnsurePolicy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuS(), CrashDumpService.PolicyMatches(out var why), why);
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bus(), writable: true))
			{
				registryKey.SetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuT(), 2, RegistryValueKind.DWord);
			}
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.But(), !CrashDumpService.PolicyMatches(out var why2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuU(), CrashDumpService.EnsurePolicy() && CrashDumpService.PolicyMatches(out why2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Buu(), !CrashDumpService.DumpFolder.Contains('%') && Path.IsPathRooted(CrashDumpService.DumpFolder), CrashDumpService.DumpFolder);
			string text10 = MakeFakeDump(text8, 424242, 307200, DateTime.UtcNow);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuV(), CrashDumpService.FindForPreviousSession(424242, null) == text10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Buv(), CrashDumpService.FindForPreviousSession(999, DateTime.UtcNow.AddMinutes(-2.0)) == text10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuW(), CrashDumpService.FindForPreviousSession(999, DateTime.UtcNow.AddDays(-1.0)) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Buw(), CrashDumpService.FindForPreviousSession(999, null) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			(string, byte[])? extra = CrashDumpService.Package(text10);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuX(), extra.HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (extra.HasValue)
			{
				(string, byte[]) valueOrDefault = extra.GetValueOrDefault();
				string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bux();
				string item = valueOrDefault.Item1;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuY());
				defaultInterpolatedStringHandler.AppendFormatted(424242);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Buy());
				Check(text11, item.StartsWith(defaultInterpolatedStringHandler.ToStringAndClear(), StringComparison.Ordinal) && valueOrDefault.Item1.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuZ()), valueOrDefault.Item1);
				byte[] array = Decode(valueOrDefault.Item2);
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Buz(), array?.AsSpan().SequenceEqual(File.ReadAllBytes(text10)) ?? false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVA(), Array.TrueForAll(valueOrDefault.Item2, (byte b) => b < 128), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVa();
				bool flag2 = valueOrDefault.Item2.Length < new FileInfo(text10).Length;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item2.Length);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB());
				defaultInterpolatedStringHandler.AppendFormatted(new FileInfo(text10).Length);
				Check(text12, flag2, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			string text13 = LogAlertService.BuildLogPackageBase64(extra);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVb(), text13 != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			if (text13 != null && KeepBundlePath != null)
			{
				File.WriteAllBytes(KeepBundlePath, Convert.FromBase64String(text13));
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVC() + KeepBundlePath);
			}
			if (text13 != null)
			{
				string @string = Encoding.UTF8.GetString(Gunzip(Convert.FromBase64String(text13)));
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVc());
				defaultInterpolatedStringHandler.AppendFormatted(424242);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Buy());
				int num = @string.IndexOf(defaultInterpolatedStringHandler.ToStringAndClear(), StringComparison.Ordinal);
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVD(), num >= 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVd());
				int num2 = @string.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVE(), StringComparison.Ordinal);
				string text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVe();
				bool flag3 = num > num2;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVF());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVf());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				Check(text14, flag3, defaultInterpolatedStringHandler.ToStringAndClear());
				if (num >= 0)
				{
					string s = @string.Substring(@string.IndexOf('\n', num) + 1);
					byte[] array2 = Decode(Encoding.ASCII.GetBytes(s));
					Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVG(), array2?.AsSpan().SequenceEqual(File.ReadAllBytes(text10)) ?? false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				}
			}
			string text15 = Path.Combine(text8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVg());
			using (FileStream fileStream = new FileStream(text15, FileMode.Create, FileAccess.Write))
			{
				fileStream.Write("MDMP"u8);
				fileStream.SetLength(25165825L);
			}
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVH(), !CrashDumpService.Package(text15).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			File.Delete(text15);
			for (int i = 0; i < 4; i++)
			{
				MakeFakeDump(text8, 1000 + i, 1024, DateTime.UtcNow.AddMinutes(-i));
			}
			MakeFakeDump(text8, 2000, 1024, DateTime.UtcNow.AddDays(-20.0));
			int num3 = CrashDumpService.Prune();
			string[] files = Directory.GetFiles(text8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVh());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVI());
			defaultInterpolatedStringHandler.AppendFormatted(3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVi());
			string text16 = defaultInterpolatedStringHandler.ToStringAndClear();
			bool flag4 = num3 == 3 && files.Length == 3 && !File.Exists(Path.Combine(text8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVJ())) && File.Exists(text10);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVj());
			defaultInterpolatedStringHandler.AppendFormatted(num3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVK());
			defaultInterpolatedStringHandler.AppendFormatted(files.Length);
			Check(text16, flag4, defaultInterpolatedStringHandler.ToStringAndClear());
			CrashDumpService.Delete(text10);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVk(), !File.Exists(text10), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			SelfDump(text8, Check);
			if (live)
			{
				RunLive(text8, Check, kind);
			}
		}
		finally
		{
			CrashDumpService.FolderOverride = null;
			CrashDumpService.WerFolderOverride = null;
			CrashDumpService.EnsurePolicy();
			try
			{
				Directory.Delete(text8, recursive: true);
			}
			catch
			{
			}
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVL(), CrashDumpService.PolicyMatches(out var why3) && CrashDumpService.DumpFolder.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVl(), StringComparison.OrdinalIgnoreCase), why3);
		string value;
		if (fail != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(24, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVM());
			defaultInterpolatedStringHandler2.AppendFormatted(fail);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJV());
			defaultInterpolatedStringHandler2.AppendFormatted(pass);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJv());
			value = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(30, 2);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVm());
			defaultInterpolatedStringHandler3.AppendFormatted(pass);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVN());
			defaultInterpolatedStringHandler3.AppendFormatted(live ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVn() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			value = defaultInterpolatedStringHandler3.ToStringAndClear();
		}
		Console.WriteLine(value);
		return (fail != 0) ? 1 : 0;
		void Check(string text7, bool flag, string detail = "")
		{
			if (flag)
			{
				pass++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyj() + text7);
			}
			else
			{
				fail++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + text7 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + detail);
			}
		}
	}

	private static void RunLive(string folder, Action<string, bool, string> check, string kind)
	{
		string processPath = Environment.ProcessPath;
		if (processPath == null)
		{
			check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVO(), arg2: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVo());
			return;
		}
		uint num = SetErrorMode(0u);
		if (num != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVP());
			defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVp());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		using Process process = Process.Start(new ProcessStartInfo(processPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVQ() + kind)
		{
			UseShellExecute = false,
			CreateNoWindow = true
		});
		if (process == null)
		{
			check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVq(), arg2: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVR());
			return;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(64, 2);
		defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVr());
		defaultInterpolatedStringHandler2.AppendFormatted(process.Id);
		defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVS());
		defaultInterpolatedStringHandler2.AppendFormatted(kind);
		defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVs());
		Console.WriteLine(defaultInterpolatedStringHandler2.ToStringAndClear());
		Stopwatch stopwatch = Stopwatch.StartNew();
		bool flag = process.WaitForExit(120000);
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVT(), flag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVt());
		if (flag)
		{
			defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(35, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVU());
			defaultInterpolatedStringHandler2.AppendFormatted((uint)process.ExitCode, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVu());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVV());
			defaultInterpolatedStringHandler2.AppendFormatted(stopwatch.Elapsed.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVv());
			Console.WriteLine(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		DateTime utcNow = DateTime.UtcNow;
		string text = null;
		string text2 = null;
		for (int i = 0; i < 30; i++)
		{
			if (text != null && text2 != null)
			{
				break;
			}
			if (text == null)
			{
				text = RunMarkerService.ReadWindowsCrashRecordFor(process.Id, utcNow);
			}
			if (text2 == null)
			{
				text2 = RunMarkerService.ReadDotnetCrashRecordFor(utcNow);
			}
			if (text == null || text2 == null)
			{
				Thread.Sleep(1000);
			}
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVW() + (text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVw()));
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVX() + (text2 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVw()));
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVx(), text != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVY());
		if (kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDC())
		{
			check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVy(), text != null && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVZ(), StringComparison.OrdinalIgnoreCase) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVz(), StringComparison.OrdinalIgnoreCase), text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVw());
		}
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvA(), text2?.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bva(), StringComparison.Ordinal) ?? false, text2 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVw());
		string text3 = null;
		DateTime dateTime = DateTime.UtcNow.AddSeconds(90.0);
		while (DateTime.UtcNow < dateTime && (text3 = CrashDumpService.FindForPreviousSession(process.Id, null)) == null)
		{
			Thread.Sleep(1000);
		}
		string arg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvB();
		bool arg2 = text3 != null;
		defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(160, 3);
		defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvb());
		defaultInterpolatedStringHandler2.AppendFormatted(process.Id);
		defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvC());
		defaultInterpolatedStringHandler2.AppendFormatted(folder);
		defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvc());
		defaultInterpolatedStringHandler2.AppendFormatted(CrashDumpService.WerDefaultFolder);
		defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvD());
		check(arg, arg2, defaultInterpolatedStringHandler2.ToStringAndClear());
		if (text3 == null)
		{
			return;
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvd() + text3 + (text3.StartsWith(folder, StringComparison.OrdinalIgnoreCase) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bve() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvE()));
		long num2 = -1L;
		for (int j = 0; j < 30; j++)
		{
			long length = new FileInfo(text3).Length;
			if (length == num2 && length > 0)
			{
				break;
			}
			num2 = length;
			Thread.Sleep(1000);
		}
		byte[] array;
		try
		{
			array = File.ReadAllBytes(text3);
		}
		catch (Exception ex)
		{
			check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvF(), arg2: false, ex.Message);
			return;
		}
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvf(), array.Length > 32 && Encoding.ASCII.GetString(array, 0, 4) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		List<uint> list = StreamTypes(array);
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvg(), list.Contains(3u) && list.Contains(4u) && list.Contains(6u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvH() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list));
		(string, byte[])? tuple = CrashDumpService.Package(text3);
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvh(), tuple.HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvI());
		if (tuple.HasValue)
		{
			(string, byte[]) valueOrDefault = tuple.GetValueOrDefault();
			defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(38, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvi());
			defaultInterpolatedStringHandler2.AppendFormatted(array.Length / 1024);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvJ());
			defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault.Item2.Length / 1024);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvj());
			Console.WriteLine(defaultInterpolatedStringHandler2.ToStringAndClear());
			check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvK(), valueOrDefault.Item2.Length < 1400000, valueOrDefault.Item2.Length.ToString());
		}
		CrashDumpService.Delete(text3);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint CreateThread(nint attrs, nuint stackSize, nint startAddress, nint parameter, uint flags, out uint threadId);

	[DllImport("kernel32.dll")]
	private static extern uint SetErrorMode(uint mode);

	[DllImport("kernel32.dll")]
	private static extern nint GetCurrentProcess();

	[DllImport("dbghelp.dll", SetLastError = true)]
	private static extern bool MiniDumpWriteDump(nint hProcess, uint processId, SafeFileHandle hFile, int dumpType, nint exceptionParam, nint userStreamParam, nint callbackParam);

	private static void SelfDump(string folder, Action<string, bool, string> check)
	{
		string text = Path.Combine(folder, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvk());
		bool flag;
		using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
		{
			flag = MiniDumpWriteDump(GetCurrentProcess(), (uint)Environment.ProcessId, fileStream.SafeFileHandle, 137248, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
		}
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvL(), flag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvl() + Marshal.GetLastWin32Error());
		if (flag)
		{
			byte[] array = File.ReadAllBytes(text);
			List<uint> list = StreamTypes(array);
			check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvM(), list.Contains(3u) && list.Contains(4u) && list.Contains(16u) && list.Contains(17u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvH() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list));
			check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvm(), !list.Contains(9u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvH() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list));
			(string, byte[])? tuple = CrashDumpService.Package(text);
			check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvN(), tuple.HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvI());
			if (tuple.HasValue)
			{
				(string, byte[]) valueOrDefault = tuple.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvn());
				defaultInterpolatedStringHandler.AppendFormatted(DumpBucket(array.Length));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvO());
				defaultInterpolatedStringHandler.AppendFormatted(Bucket(valueOrDefault.Item2.Length));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvo());
				defaultInterpolatedStringHandler.AppendFormatted(list.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvP());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			File.Delete(text);
		}
	}

	internal unsafe static void CrashChild(string kind)
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvp() + kind);
		Console.Out.Flush();
		if (!(kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvQ()))
		{
			if (kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvq())
			{
				uint threadId;
				nint value = CreateThread(IntPtr.Zero, UIntPtr.Zero, new IntPtr(70368744177664L), IntPtr.Zero, 0u, out threadId);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvr());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvS());
				defaultInterpolatedStringHandler.AppendFormatted(Marshal.GetLastWin32Error());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				Thread.Sleep(15000);
			}
			else
			{
				int* ptr = (int*)70368744177664uL;
				*ptr = 1;
			}
		}
		else
		{
			Environment.FailFast(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvR());
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvs());
		Environment.Exit(3);
	}

	private static List<uint> StreamTypes(byte[] d)
	{
		List<uint> list = new List<uint>();
		try
		{
			uint num = BitConverter.ToUInt32(d, 8);
			uint num2 = BitConverter.ToUInt32(d, 12);
			for (uint num3 = 0u; num3 < num && num3 < 64; num3++)
			{
				uint num4 = num2 + num3 * 12;
				if (num4 + 12 <= d.Length)
				{
					list.Add(BitConverter.ToUInt32(d, (int)num4));
					continue;
				}
				break;
			}
		}
		catch
		{
		}
		return list;
	}

	private static string Bucket(long n)
	{
		if (n >= 1048576)
		{
			if (n >= 4194304)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvT();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvt();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvU();
	}

	private static string DumpBucket(long n)
	{
		if (n >= 2097152)
		{
			if (n >= 4194304)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvT();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvu();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvV();
	}

	private static string MakeFakeDump(string folder, int pid, int size, DateTime mtimeUtc)
	{
		Directory.CreateDirectory(folder);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvv());
		defaultInterpolatedStringHandler.AppendFormatted(pid);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvW());
		string text = Path.Combine(folder, defaultInterpolatedStringHandler.ToStringAndClear());
		byte[] array = new byte[size];
		Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvG()).CopyTo(array, 0);
		for (int i = 4; i < size; i++)
		{
			array[i] = (byte)(i * 7 % 251);
		}
		File.WriteAllBytes(text, array);
		File.SetLastWriteTimeUtc(text, mtimeUtc);
		return text;
	}

	private static byte[]? Decode(byte[] sectionText)
	{
		try
		{
			return Gunzip(Convert.FromBase64String(Encoding.ASCII.GetString(sectionText)));
		}
		catch
		{
			return null;
		}
	}

	private static byte[] Gunzip(byte[] gz)
	{
		using MemoryStream stream = new MemoryStream(gz);
		using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
		using MemoryStream memoryStream = new MemoryStream();
		gZipStream.CopyTo(memoryStream);
		return memoryStream.ToArray();
	}
}
