using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class LogService
{
	private const long MaxBytes = 524288L;

	private static readonly object Gate = new object();

	internal static Action<string, string>? WorkerSink;

	private static TimeZoneInfo? _iranTz;

	private static readonly TimeSpan IranFallbackOffset = new TimeSpan(3, 30, 0);

	private static readonly Stopwatch _since = Stopwatch.StartNew();

	private static readonly Dictionary<string, DateTime> StackSeen = new Dictionary<string, DateTime>();

	private static readonly TimeSpan StackCooldown = TimeSpan.FromMinutes(10.0);

	private const int MaxStackFrames = 12;

	private static readonly string[] ClassifiedFailureMarkers = new string[5]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAA(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAc(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAC(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAb(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAa()
	};

	[ThreadStatic]
	private static bool _inHook;

	public static string LogDirectory { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpw());


	public static string LogFilePath { get; } = Path.Combine(LogDirectory, "onyx.log");


	public static string OldLogFilePath { get; } = Path.Combine(LogDirectory, "onyx.old.log");


	public static string SelftestLogFilePath { get; } = Path.Combine(LogDirectory, "onyx-selftest.log");


	static LogService()
	{
		try
		{
		}
		catch
		{
		}
	}




public static bool DivertToSelftestFile { get; set; }

	private static string IranOffsetLabel
	{
		get
		{
			TimeSpan timeSpan = IranOffset();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(0, 2);
			defaultInterpolatedStringHandler.AppendFormatted((timeSpan < TimeSpan.Zero) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
			defaultInterpolatedStringHandler.AppendFormatted(timeSpan, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rj());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	public static event Action<string, string>? WarnOrErrorLogged;

	private static DateTime IranNow()
	{
		return DateTime.UtcNow + IranOffset();
	}

	private static TimeSpan IranOffset()
	{
		try
		{
			TimeZoneInfo timeZoneInfo = _iranTz ?? (_iranTz = FindIranTz());
			if (timeZoneInfo != null)
			{
				return timeZoneInfo.GetUtcOffset(DateTime.UtcNow);
			}
		}
		catch
		{
		}
		return IranFallbackOffset;
	}

	private static TimeZoneInfo? FindIranTz()
	{
		string[] array = new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAJ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAj()
		};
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

	public static string ToLogStamp(DateTime utc)
	{
		return (utc + IranOffset()).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zs(), CultureInfo.InvariantCulture);
	}

	public static long SinceStartMs()
	{
		return _since.ElapsedMilliseconds;
	}

	public static void Info(string message)
	{
		Write(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NC(), message);
	}

	public static void Warn(string message)
	{
		Write(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj(), message);
	}

	public static void Error(string message)
	{
		Write(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZK(), message);
	}

	private static bool IsClassifiedFailure(string context)
	{
		string[] classifiedFailureMarkers = ClassifiedFailureMarkers;
		foreach (string value in classifiedFailureMarkers)
		{
			if (context.Contains(value, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	public static void Error(string context, Exception ex)
	{
		WriteException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZK(), context, ex);
	}

	public static void WarnException(string context, Exception ex)
	{
		WriteException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj(), context, ex);
	}

	private static void WriteException(string level, string context, Exception ex)
	{
		try
		{
			Write(level, context + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + DescribeChain(ex));
			if (IsClassifiedFailure(context))
			{
				return;
			}
			string key = SignatureOf(ex);
			bool flag;
			lock (Gate)
			{
				DateTime utcNow = DateTime.UtcNow;
				flag = !StackSeen.TryGetValue(key, out var value) || utcNow - value > StackCooldown;
				if (flag)
				{
					StackSeen[key] = utcNow;
					if (StackSeen.Count > 64)
					{
						PruneStackSeen(utcNow);
					}
				}
			}
			if (!flag)
			{
				Write(level, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAK(), notifyHook: false);
				return;
			}
			foreach (string item in StackLines(ex))
			{
				Write(level, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAk() + item, notifyHook: false);
			}
		}
		catch
		{
		}
	}

	private static string DescribeChain(Exception ex)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Exception ex2 = ex;
		int num = 0;
		while (ex2 != null && num < 4)
		{
			if (num > 0)
			{
				stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAL());
			}
			stringBuilder.Append(ex2.GetType().Name).Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz()).Append(ex2.Message);
			if (ex2 is AggregateException ex3 && ex3.InnerExceptions.Count > 1)
			{
				stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNh()).Append(ex3.InnerExceptions.Count - 1).Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAl());
			}
			ex2 = ex2.InnerException;
			num++;
		}
		if (ex2 != null)
		{
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAM());
		}
		return stringBuilder.ToString();
	}

	private static string SignatureOf(Exception ex)
	{
		Exception ex2 = ex;
		while (ex2.InnerException != null)
		{
			ex2 = ex2.InnerException;
		}
		return ex2.GetType().FullName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + (ex2.TargetSite?.Name ?? ex.TargetSite?.Name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
	}

	private static void PruneStackSeen(DateTime now)
	{
		foreach (string item in StackSeen.Where(delegate(KeyValuePair<string, DateTime> kv)
		{
			DateTime dateTime = now;
			KeyValuePair<string, DateTime> keyValuePair2 = kv;
			return dateTime - keyValuePair2.Value > StackCooldown;
		}).Select(delegate(KeyValuePair<string, DateTime> kv)
		{
			KeyValuePair<string, DateTime> keyValuePair = kv;
			return keyValuePair.Key;
		}).ToList())
		{
			StackSeen.Remove(item);
		}
		if (StackSeen.Count > 64)
		{
			StackSeen.Clear();
		}
	}

	private static IEnumerable<string> StackLines(Exception ex)
	{
		int emitted = 0;
		Exception cur = ex;
		int depth = 0;
		while (cur != null && depth < 4)
		{
			if (depth > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHE());
				defaultInterpolatedStringHandler.AppendFormatted(depth);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
				defaultInterpolatedStringHandler.AppendFormatted(cur.GetType().Name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHe());
				yield return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string stackTrace = cur.StackTrace;
			if (!string.IsNullOrWhiteSpace(stackTrace))
			{
				string[] array = stackTrace.Split('\n');
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (emitted >= 12)
					{
						yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHF();
						yield break;
					}
					string text2 = text.TrimEnd('\r').Trim();
					if (text2.Length != 0)
					{
						emitted++;
						yield return text2;
					}
				}
			}
			else if (depth == 0)
			{
				yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHf();
			}
			cur = cur.InnerException;
			depth++;
		}
	}

	public static bool IsContinuationRecord(string message)
	{
		if (string.IsNullOrEmpty(message))
		{
			return false;
		}
		int num = message.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAm(), StringComparison.Ordinal);
		if (num <= 0)
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			char c = message[i];
			if (c == ' ' || c == ':')
			{
				return false;
			}
		}
		return true;
	}

	public static void Block(string level, string header, IEnumerable<string> body, string prefix, int maxLines = 20)
	{
		Write(level, header);
		int num = 0;
		foreach (string item in body)
		{
			if (item == null)
			{
				continue;
			}
			string[] array = item.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DA(), string.Empty).Split('\n');
			foreach (string text in array)
			{
				if (text.Trim().Length != 0)
				{
					if (num++ >= maxLines)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
						defaultInterpolatedStringHandler.AppendFormatted(prefix);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAN());
						defaultInterpolatedStringHandler.AppendFormatted(maxLines);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAn());
						Write(level, defaultInterpolatedStringHandler.ToStringAndClear(), notifyHook: false);
						return;
					}
					Write(level, prefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAm() + text.Trim(), notifyHook: false);
				}
			}
		}
	}

	private static void Write(string level, string message, bool notifyHook = true)
	{
		string text;
		try
		{
			text = Redact(message);
			Action<string, string> workerSink = WorkerSink;
			if (workerSink != null)
			{
				workerSink(level, text);
				return;
			}
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(4, 4, invariantCulture);
			handler.AppendFormatted(IranNow(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zs());
			handler.AppendFormatted(IranOffsetLabel);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzO());
			handler.AppendFormatted(level);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi());
			handler.AppendFormatted(text);
			string text2 = string.Create(invariantCulture, ref handler);
			lock (Gate)
			{
				Directory.CreateDirectory(LogDirectory);
				if (DivertToSelftestFile)
				{
					TrimSelftestIfNeeded();
					File.AppendAllText(SelftestLogFilePath, text2 + Environment.NewLine, Encoding.UTF8);
				}
				else
				{
					RotateIfNeeded();
					File.AppendAllText(LogFilePath, text2 + Environment.NewLine, Encoding.UTF8);
				}
			}
		}
		catch
		{
			return;
		}
		if (!notifyHook || level == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NC() || _inHook || LogService.WarnOrErrorLogged == null)
		{
			return;
		}
		try
		{
			_inHook = true;
			LogService.WarnOrErrorLogged(level, text);
		}
		catch
		{
		}
		finally
		{
			_inHook = false;
		}
	}

	private static void RotateIfNeeded()
	{
		try
		{
			FileInfo fileInfo = new FileInfo(LogFilePath);
			if (fileInfo.Exists && fileInfo.Length > 524288)
			{
				if (File.Exists(OldLogFilePath))
				{
					File.Delete(OldLogFilePath);
				}
				File.Move(LogFilePath, OldLogFilePath);
			}
		}
		catch
		{
		}
	}

	private static void TrimSelftestIfNeeded()
	{
		try
		{
			FileInfo fileInfo = new FileInfo(SelftestLogFilePath);
			if (fileInfo.Exists && fileInfo.Length > 524288)
			{
				File.Delete(SelftestLogFilePath);
			}
		}
		catch
		{
		}
	}

	private static string Redact(string message)
	{
		if (string.IsNullOrEmpty(message))
		{
			return string.Empty;
		}
		return Regex.Replace(Regex.Replace(Regex.Replace(message, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAO()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAP()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAP());
	}

	public static string GetRecentText(int maxBytes = 12288)
	{
		try
		{
			lock (Gate)
			{
				if (!File.Exists(LogFilePath))
				{
					return string.Empty;
				}
				byte[] array = File.ReadAllBytes(LogFilePath);
				if (array.Length <= maxBytes)
				{
					return Encoding.UTF8.GetString(array);
				}
				byte[] array2 = new byte[maxBytes];
				Array.Copy(array, array.Length - maxBytes, array2, 0, maxBytes);
				string @string = Encoding.UTF8.GetString(array2);
				int num = @string.IndexOf('\n');
				string result;
				if (num <= 0)
				{
					result = @string;
				}
				else
				{
					string text = @string;
					int num2 = num + 1;
					result = text.Substring(num2, text.Length - num2);
				}
				return result;
			}
		}
		catch
		{
			return string.Empty;
		}
	}
}
