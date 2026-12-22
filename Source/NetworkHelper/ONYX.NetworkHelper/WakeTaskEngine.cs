using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ONYX.App;

namespace ONYX.NetworkHelper;

internal static class WakeTaskEngine
{
	private const string Prefix = "Wake_";

	private static readonly string[] Dow = new string[7] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };

	private static string Folder => InstallationIdentity.Current.FolderName;

	private static string SafeId(string id)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in id)
		{
			if (char.IsAsciiLetterOrDigit(c) || c == '_')
			{
				stringBuilder.Append(c);
			}
		}
		string text = stringBuilder.ToString();
		int i = text.Length;
		if (i <= 0 || i > 40)
		{
			return "";
		}
		return text;
	}

	private static string TaskPath(string safeId)
	{
		return $"\\{Folder}\\{"Wake_"}{safeId}";
	}

	private static (int Code, string Out) Schtasks(params string[] args)
	{
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo
			{
				FileName = Path.Combine(Environment.SystemDirectory, "schtasks.exe"),
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true
			};
			foreach (string item in args)
			{
				processStartInfo.ArgumentList.Add(item);
			}
			using Process process = Process.Start(processStartInfo);
			if (process == null)
			{
				return (Code: -1, Out: string.Empty);
			}
			Task<string> task = process.StandardOutput.ReadToEndAsync();
			Task<string> task2 = process.StandardError.ReadToEndAsync();
			if (!process.WaitForExit(15000))
			{
				try
				{
					process.Kill(entireProcessTree: true);
				}
				catch
				{
				}
				HelperLog.Warn("schtasks(wake) timed out after 15s; killed");
				return (Code: -1, Out: string.Empty);
			}
			Task.WaitAll(new Task[2] { task, task2 }, 5000);
			return (Code: process.ExitCode, Out: (task.IsCompletedSuccessfully ? task.Result : "") + (task2.IsCompletedSuccessfully ? task2.Result : ""));
		}
		catch (Exception ex)
		{
			HelperLog.Warn("schtasks(wake) failed: " + ex.Message);
			return (Code: -1, Out: string.Empty);
		}
	}

	public static (bool Ok, string? Error) Create(string id, string time, int days)
	{
		string text = SafeId(id);
		if (text.Length == 0)
		{
			return (Ok: false, Error: "bad_id");
		}
		if (!TryParseTime(time, out var hh, out var mm))
		{
			return (Ok: false, Error: "bad_time");
		}
		string contents = BuildXml(hh, mm, days);
		string text2 = Path.Combine(Path.GetTempPath(), "onyx_wake_" + text + ".xml");
		try
		{
			File.WriteAllText(text2, contents, new UnicodeEncoding(bigEndian: false, byteOrderMark: true));
			var (num, text3) = Schtasks("/Create", "/TN", TaskPath(text), "/XML", text2, "/RU", "SYSTEM", "/F");
			if (num != 0)
			{
				HelperLog.Warn($"wake task create failed ({num}): {text3.Trim()}");
				return (Ok: false, Error: "schtasks_failed");
			}
			var (num2, text4) = Schtasks("/Query", "/TN", TaskPath(text));
			if (num2 != 0)
			{
				HelperLog.Warn($"wake task '{text}' reported created but query failed ({num2}): {text4.Trim()}");
				return (Ok: false, Error: "verify_failed");
			}
			HelperLog.Info($"wake task '{text}' created and verified @ {hh:D2}:{mm:D2} days={days}");
			return (Ok: true, Error: null);
		}
		catch (Exception ex)
		{
			HelperLog.Warn("wake task write failed: " + ex.Message);
			return (Ok: false, Error: "write_failed");
		}
		finally
		{
			try
			{
				File.Delete(text2);
			}
			catch
			{
			}
		}
	}

	public static bool Delete(string id)
	{
		string text = SafeId(id);
		if (text.Length == 0)
		{
			return false;
		}
		var (num, text2) = Schtasks("/Delete", "/TN", TaskPath(text), "/F");
		if (num != 0 && !Exists(text))
		{
			return true;
		}
		if (num != 0)
		{
			HelperLog.Warn($"wake task delete failed ({num}): {text2.Trim()}");
		}
		return num == 0;
	}

	private static bool Exists(string safeId)
	{
		return Schtasks("/Query", "/TN", TaskPath(safeId)).Code == 0;
	}

	public static List<string> List()
	{
		var (num, text) = Schtasks("/Query", "/TN", "\\" + Folder + "\\", "/FO", "LIST");
		if (num == 0 && text.Length != 0)
		{
			return ParseTaskList(text, Folder, "Wake_");
		}
		return new List<string>();
	}

	internal static List<string> ParseTaskList(string outp, string folder, string prefix)
	{
		List<string> list = new List<string>();
		string text = "\\" + folder + "\\" + prefix;
		string[] array = outp.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			int num = text2.IndexOf(text, StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				string text3 = text2;
				int num2 = num + text.Length;
				string text4 = text3.Substring(num2, text3.Length - num2).Trim();
				if (text4.Length > 0 && SafeId(text4) == text4 && !list.Contains(text4))
				{
					list.Add(text4);
				}
			}
		}
		return list;
	}

	private static bool TryParseTime(string? t, out int hh, out int mm)
	{
		hh = (mm = 0);
		if (string.IsNullOrWhiteSpace(t))
		{
			return false;
		}
		string[] array = t.Split(':');
		if (array.Length != 2)
		{
			return false;
		}
		if (!int.TryParse(array[0], out hh) || !int.TryParse(array[1], out mm))
		{
			return false;
		}
		int num = hh;
		if (num >= 0 && num <= 23)
		{
			num = mm;
			if (num >= 0)
			{
				return num <= 59;
			}
			return false;
		}
		return false;
	}

	private static string BuildXml(int hh, int mm, int days)
	{
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(15, 2);
		handler.AppendLiteral("2020-01-01T");
		handler.AppendFormatted(hh, "D2");
		handler.AppendLiteral(":");
		handler.AppendFormatted(mm, "D2");
		handler.AppendLiteral(":00");
		string text = handler.ToStringAndClear();
		string text2 = "";
		string text3;
		if (days < 0)
		{
			DateTime now = DateTime.Now;
			DateTime dateTime = new DateTime(now.Year, now.Month, now.Day, hh, mm, 0, DateTimeKind.Local);
			if (dateTime <= now.AddSeconds(30.0))
			{
				dateTime = dateTime.AddDays(1.0);
			}
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			handler = new DefaultInterpolatedStringHandler(108, 2, invariantCulture);
			handler.AppendLiteral("<TimeTrigger><StartBoundary>");
			handler.AppendFormatted(dateTime, "yyyy-MM-ddTHH:mm:ss");
			handler.AppendLiteral("</StartBoundary>");
			handler.AppendLiteral("<EndBoundary>");
			handler.AppendFormatted(dateTime.AddMinutes(10.0), "yyyy-MM-ddTHH:mm:ss");
			handler.AppendLiteral("</EndBoundary><Enabled>true</Enabled></TimeTrigger>");
			text3 = string.Create(invariantCulture, ref handler);
			text2 = "<DeleteExpiredTaskAfter>PT1M</DeleteExpiredTaskAfter>";
		}
		else if (days == 0 || (days & 0x7F) == 127)
		{
			text3 = "<CalendarTrigger><StartBoundary>" + text + "</StartBoundary><Enabled>true</Enabled><ScheduleByDay><DaysInterval>1</DaysInterval></ScheduleByDay></CalendarTrigger>";
		}
		else
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < 7; i++)
			{
				if ((days & (1 << i)) != 0)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
					handler2.AppendLiteral("<");
					handler2.AppendFormatted(Dow[i]);
					handler2.AppendLiteral(" />");
					stringBuilder2.Append(ref handler2);
				}
			}
			handler = new DefaultInterpolatedStringHandler(179, 2);
			handler.AppendLiteral("<CalendarTrigger><StartBoundary>");
			handler.AppendFormatted(text);
			handler.AppendLiteral("</StartBoundary><Enabled>true</Enabled><ScheduleByWeek><DaysOfWeek>");
			handler.AppendFormatted(stringBuilder);
			handler.AppendLiteral("</DaysOfWeek><WeeksInterval>1</WeeksInterval></ScheduleByWeek></CalendarTrigger>");
			text3 = handler.ToStringAndClear();
		}
		return "<?xml version=\"1.0\" encoding=\"UTF-16\"?><Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\"><RegistrationInfo><Author>ONYX</Author><Description>بیدارباش\u0650 زمان\u200cبندی\u200cشده\u0654 اونیکس</Description></RegistrationInfo><Triggers>" + text3 + "</Triggers><Principals><Principal id=\"Author\"><UserId>S-1-5-18</UserId><RunLevel>HighestAvailable</RunLevel></Principal></Principals><Settings><MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy><DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries><StopIfGoingOnBatteries>false</StopIfGoingOnBatteries><AllowHardTerminate>true</AllowHardTerminate><StartWhenAvailable>false</StartWhenAvailable><RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable><WakeToRun>true</WakeToRun><Enabled>true</Enabled>" + text2 + "<ExecutionTimeLimit>PT2M</ExecutionTimeLimit><Priority>7</Priority></Settings><Actions Context=\"Author\"><Exec><Command>cmd.exe</Command><Arguments>/c exit</Arguments></Exec></Actions></Task>";
	}
}
