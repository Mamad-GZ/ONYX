using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Win32;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class CrashDumpService
{
	internal const string PolicyKey = "SOFTWARE\\Microsoft\\Windows\\Windows Error Reporting\\LocalDumps\\ONYX.exe";

	internal const int DumpCount = 3;

	internal const int CustomDumpFlags = 137248;

	internal const long MaxDumpBytes = 25165824L;

	internal static readonly TimeSpan MaxAge = TimeSpan.FromDays(14.0);

	private const string FilePrefix = "ONYX.exe.";

	private static readonly string WerRealFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTG());

	internal static string? WerFolderOverride;

	private const string SectionPrefix = "crash-dump";

	private static readonly string DefaultFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTg());

	internal static string? FolderOverride;

	internal static string WerDefaultFolder => WerFolderOverride ?? WerRealFolder;

	public static string DumpFolder => FolderOverride ?? DefaultFolder;

	public static bool EnsurePolicy()
	{
		if (InstallationIdentity.Current.IsGlobal || InstallationIdentity.Current.IsStore)
		{
			return false;
		}
		try
		{
			Directory.CreateDirectory(DumpFolder);
			using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bus(), writable: true))
			{
				if (registryKey == null)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsv());
					return false;
				}
				registryKey.SetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsW(), DumpFolder, RegistryValueKind.ExpandString);
				registryKey.SetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsw(), 3, RegistryValueKind.DWord);
				registryKey.SetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuT(), 0, RegistryValueKind.DWord);
				registryKey.SetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsX(), 137248, RegistryValueKind.DWord);
			}
			string why;
			bool num = PolicyMatches(out why);
			if (num)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsx());
				defaultInterpolatedStringHandler.AppendFormatted(DumpFolder);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsY());
				defaultInterpolatedStringHandler.AppendFormatted(3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsy());
				defaultInterpolatedStringHandler.AppendFormatted(137248, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			else
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsZ() + why);
			}
			return num;
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsz(), ex);
			return false;
		}
	}

	internal static bool PolicyMatches(out string why)
	{
		why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bus(), writable: false);
			if (registryKey == null)
			{
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTA();
				return false;
			}
			string text = registryKey.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsW(), null, RegistryValueOptions.DoNotExpandEnvironmentNames) as string;
			if (!string.Equals(text, DumpFolder, StringComparison.OrdinalIgnoreCase))
			{
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTa() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj();
				return false;
			}
			if (!(registryKey.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsw()) is int num) || num != 3)
			{
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsw();
				return false;
			}
			object value = registryKey.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuT());
			if (!(value is int) || (int)value != 0)
			{
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuT();
				return false;
			}
			if (!(registryKey.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsX()) is int num2) || num2 != 137248)
			{
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsX();
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			why = ex.GetType().Name;
			return false;
		}
	}

	internal static void RemovePolicy()
	{
		if (InstallationIdentity.Current.IsGlobal || InstallationIdentity.Current.IsStore)
		{
			return;
		}
		try
		{
			Registry.CurrentUser.DeleteSubKeyTree(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bus(), throwOnMissingSubKey: false);
		}
		catch
		{
		}
	}

	public static string? FindForPreviousSession(int pid, DateTime? lastSeenUtc)
	{
		try
		{
			string[] array = new string[2] { DumpFolder, WerDefaultFolder }.Where(Directory.Exists).ToArray();
			if (array.Length == 0)
			{
				return null;
			}
			if (pid > 0)
			{
				string path = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvv() + pid.ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvW();
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					string text = Path.Combine(array2[i], path);
					if (File.Exists(text))
					{
						return text;
					}
				}
			}
			if (lastSeenUtc.HasValue)
			{
				DateTime valueOrDefault = lastSeenUtc.GetValueOrDefault();
				DateTime from = valueOrDefault.AddMinutes(-5.0);
				DateTime to = valueOrDefault.AddMinutes(15.0);
				return (from p in array.SelectMany((string f) => Directory.EnumerateFiles(f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftt()))
					select new FileInfo(p) into f
					where f.LastWriteTimeUtc >= @from && f.LastWriteTimeUtc <= to
					orderby f.LastWriteTimeUtc descending
					select f.FullName).FirstOrDefault();
			}
			return null;
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTB(), ex);
			return null;
		}
	}

	public static (string Name, byte[] Bytes)? Package(string dumpPath)
	{
		try
		{
			FileInfo fileInfo = new FileInfo(dumpPath);
			if (!fileInfo.Exists)
			{
				return null;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (fileInfo.Length > 25165824)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTb());
				defaultInterpolatedStringHandler.AppendFormatted(fileInfo.Name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTC());
				defaultInterpolatedStringHandler.AppendFormatted(fileInfo.Length / 1024 / 1024);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTc());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				return null;
			}
			byte[] array = File.ReadAllBytes(dumpPath);
			byte[] array2;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionLevel.Optimal, leaveOpen: true))
				{
					gZipStream.Write(array, 0, array.Length);
				}
				array2 = memoryStream.ToArray();
			}
			string text = Convert.ToBase64String(array2, Base64FormattingOptions.InsertLineBreaks);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 5);
			defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTD());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(fileInfo.Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQM());
			defaultInterpolatedStringHandler.AppendFormatted(array.Length);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTd());
			defaultInterpolatedStringHandler.AppendFormatted(array2.Length);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTE());
			defaultInterpolatedStringHandler.AppendFormatted(fileInfo.Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return (defaultInterpolatedStringHandler.ToStringAndClear(), Encoding.ASCII.GetBytes(text + Environment.NewLine));
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTe() + Path.GetFileName(dumpPath), ex);
			return null;
		}
	}

	public static void Delete(string dumpPath)
	{
		try
		{
			File.Delete(dumpPath);
		}
		catch
		{
		}
	}

	public static int Prune()
	{
		try
		{
			if (!Directory.Exists(DumpFolder))
			{
				return 0;
			}
			List<FileInfo> list = (from p in Directory.EnumerateFiles(DumpFolder, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVh())
				select new FileInfo(p) into f
				orderby f.LastWriteTimeUtc descending
				select f).ToList();
			DateTime dateTime = DateTime.UtcNow - MaxAge;
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				if (i >= 3 || !(list[i].LastWriteTimeUtc >= dateTime))
				{
					try
					{
						list[i].Delete();
						num++;
					}
					catch
					{
					}
				}
			}
			if (num > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTF());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTf());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return num;
		}
		catch
		{
			return 0;
		}
	}
}
