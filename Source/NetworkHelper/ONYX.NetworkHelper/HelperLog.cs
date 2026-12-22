using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using ONYX.App;

namespace ONYX.NetworkHelper;

public static class HelperLog
{
	private static readonly object Lock = new object();

	private static readonly string LogPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName, "logs", "network-helper.log");

	private const long MaxBytes = 2097152L;

	private static TimeZoneInfo? _iranTz;

	public static void Info(string msg)
	{
		Write("INFO", msg);
	}

	public static void Warn(string msg)
	{
		Write("WARN", msg);
	}

	public static void Error(string msg, Exception? ex = null)
	{
		Write("ERROR", (ex == null) ? msg : $"{msg}: {ex.GetType().Name} hr=0x{(uint)ex.HResult:X8} {ex.Message}");
	}

	private static TimeSpan IranOffset()
	{
		try
		{
			if (_iranTz == null)
			{
				_iranTz = FindIranTz();
			}
			if (_iranTz != null)
			{
				return _iranTz.GetUtcOffset(DateTime.UtcNow);
			}
		}
		catch
		{
		}
		return new TimeSpan(3, 30, 0);
	}

	private static TimeZoneInfo? FindIranTz()
	{
		string[] array = new string[2] { "Iran Standard Time", "Asia/Tehran" };
		foreach (string id in array)
		{
			try
			{
				return TimeZoneInfo.FindSystemTimeZoneById(id);
			}
			catch
			{
			}
		}
		return null;
	}

	private static void Write(string level, string msg)
	{
		try
		{
			lock (Lock)
			{
				Directory.CreateDirectory(Path.GetDirectoryName(LogPath));
				if (File.Exists(LogPath) && new FileInfo(LogPath).Length > 2097152)
				{
					File.Copy(LogPath, LogPath + ".old", overwrite: true);
					File.Delete(LogPath);
				}
				TimeSpan timeSpan = IranOffset();
				DateTime value = DateTime.UtcNow + timeSpan;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(1, 3);
				handler.AppendFormatted((timeSpan < TimeSpan.Zero) ? "-" : "+");
				handler.AppendFormatted(Math.Abs(timeSpan.Hours), "00");
				handler.AppendLiteral(":");
				handler.AppendFormatted(Math.Abs(timeSpan.Minutes), "00");
				string value2 = handler.ToStringAndClear();
				string logPath = LogPath;
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				handler = new DefaultInterpolatedStringHandler(4, 5, invariantCulture);
				handler.AppendFormatted(value, "yyyy-MM-dd HH:mm:ss");
				handler.AppendFormatted(value2);
				handler.AppendLiteral(" [");
				handler.AppendFormatted(level);
				handler.AppendLiteral("] ");
				handler.AppendFormatted(msg);
				handler.AppendFormatted(Environment.NewLine);
				File.AppendAllText(logPath, string.Create(invariantCulture, ref handler));
			}
		}
		catch
		{
		}
	}
}
