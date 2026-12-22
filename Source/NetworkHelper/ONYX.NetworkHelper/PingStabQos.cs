using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
internal static class PingStabQos
{
	public const long MinCapBits = 512000L;

	private const string Store = " -PolicyStore ActiveStore";

	private static readonly object Gate = new object();

	private static Dictionary<string, long> _desired = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

	private static Dictionary<string, long> _verified = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

	private static string _lastError = "";

	private static readonly List<double> _applyMs = new List<double>();

	private static long _lastApplyMs;

	private static readonly BlockingCollection<byte> Kick = new BlockingCollection<byte>(new ConcurrentQueue<byte>(), 8);

	private static Thread? _worker;

	private static volatile bool _running;

	public static string Prefix => StoreEdition.DataFolder + "_PS_";

	public static double ApplyP90Ms
	{
		get
		{
			lock (Gate)
			{
				if (_applyMs.Count == 0)
				{
					return 0.0;
				}
				List<double> list = _applyMs.OrderBy((double x) => x).ToList();
				return list[Math.Clamp((int)((double)list.Count * 0.9), 0, list.Count - 1)];
			}
		}
	}

	public static bool Verified
	{
		get
		{
			lock (Gate)
			{
				return _verified.Count > 0;
			}
		}
	}

	public static bool HasAny
	{
		get
		{
			lock (Gate)
			{
				return _desired.Count > 0 || _verified.Count > 0;
			}
		}
	}

	public static string LastError
	{
		get
		{
			lock (Gate)
			{
				return _lastError;
			}
		}
	}

	public static long VerifiedCapFor(string fullPath)
	{
		lock (Gate)
		{
			long value;
			return _verified.TryGetValue(fullPath, out value) ? value : 0;
		}
	}

	public static IReadOnlyDictionary<string, long> VerifiedSnapshot()
	{
		lock (Gate)
		{
			return new Dictionary<string, long>(_verified, StringComparer.OrdinalIgnoreCase);
		}
	}

	public static void Start()
	{
		lock (Gate)
		{
			if (!_running)
			{
				_running = true;
				_worker = new Thread(WorkerLoop)
				{
					IsBackground = true,
					Name = "PingStabQosActuator"
				};
				_worker.Start();
			}
		}
	}

	public static void Stop()
	{
		_running = false;
		try
		{
			Kick.Add(0);
		}
		catch
		{
		}
	}

	private static void WorkerLoop()
	{
		while (_running)
		{
			try
			{
				Kick.Take();
				if (!_running)
				{
					break;
				}
				byte item;
				while (Kick.TryTake(out item))
				{
				}
				ApplyNow();
			}
			catch (InvalidOperationException)
			{
				break;
			}
			catch (Exception ex2)
			{
				HelperLog.Warn("pingstab qos actuator: " + ex2.GetType().Name + " " + ex2.Message);
			}
		}
	}

	private static void Signal()
	{
		try
		{
			if (Kick.Count < 4)
			{
				Kick.Add(0);
			}
		}
		catch
		{
		}
	}

	public static void Sync(IReadOnlyDictionary<string, long> desired)
	{
		lock (Gate)
		{
			Dictionary<string, long> dictionary = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
			foreach (KeyValuePair<string, long> item in desired)
			{
				string text = SanitizePath(item.Key);
				if (text.Length != 0)
				{
					dictionary[text] = Math.Max(512000L, item.Value);
				}
			}
			if (SameAsDesiredLocked(dictionary))
			{
				return;
			}
			_desired = dictionary;
		}
		Signal();
	}

	public static void ClearAll()
	{
		lock (Gate)
		{
			if (_desired.Count == 0 && _verified.Count == 0)
			{
				return;
			}
			_desired = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		}
		Signal();
	}

	public static void CleanupOrphans()
	{
		lock (Gate)
		{
			_desired = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
			_verified = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		}
		try
		{
			RunPs(BuildRemoveAllScript(), out string _);
			HelperLog.Info("pingstab qos: boot orphan sweep done");
		}
		catch (Exception ex)
		{
			HelperLog.Warn("pingstab qos: boot sweep failed: " + ex.Message);
		}
	}

	private static void ApplyNow()
	{
		Dictionary<string, long> dictionary;
		lock (Gate)
		{
			dictionary = new Dictionary<string, long>(_desired, StringComparer.OrdinalIgnoreCase);
		}
		Dictionary<string, long> dictionary2;
		lock (Gate)
		{
			dictionary2 = new Dictionary<string, long>(_verified, StringComparer.OrdinalIgnoreCase);
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in dictionary2.Keys)
		{
			if (!dictionary.ContainsKey(key))
			{
				stringBuilder.Append("Remove-NetQosPolicy -Name '").Append(Prefix).Append(ShortHash(key))
					.Append("'")
					.Append(" -PolicyStore ActiveStore")
					.Append(" -Confirm:$false -ErrorAction SilentlyContinue; ");
			}
		}
		foreach (KeyValuePair<string, long> item in dictionary)
		{
			if (dictionary2.TryGetValue(item.Key, out var value) && value > 0)
			{
				stringBuilder.Append("Set-NetQosPolicy -Name '").Append(Prefix).Append(ShortHash(item.Key))
					.Append("' -ThrottleRateActionBitsPerSecond ")
					.Append(item.Value)
					.Append(" -PolicyStore ActiveStore")
					.Append(" -Confirm:$false -ErrorAction SilentlyContinue; ");
				continue;
			}
			stringBuilder.Append("Remove-NetQosPolicy -Name '").Append(Prefix).Append(ShortHash(item.Key))
				.Append("'")
				.Append(" -PolicyStore ActiveStore")
				.Append(" -Confirm:$false -ErrorAction SilentlyContinue; ");
			stringBuilder.Append("New-NetQosPolicy -Name '").Append(Prefix).Append(ShortHash(item.Key))
				.Append("' -AppPathNameMatchCondition '")
				.Append(PsQuote(item.Key))
				.Append("' -IPProtocolMatchCondition TCP")
				.Append(" -ThrottleRateActionBitsPerSecond ")
				.Append(item.Value)
				.Append(" -PolicyStore ActiveStore")
				.Append(" -ErrorAction Continue | Out-Null; ");
		}
		stringBuilder.Append("Get-NetQosPolicy").Append(" -PolicyStore ActiveStore").Append(" -ErrorAction SilentlyContinue | ")
			.Append("Where-Object { $_.Name -like '")
			.Append(Prefix)
			.Append("*' } | ")
			.Append("ForEach-Object { 'PGV|' + $_.AppPathName + '|' + $_.ThrottleRate }; ");
		Stopwatch stopwatch = Stopwatch.StartNew();
		bool flag = RunPs(stringBuilder.ToString(), out string stdout);
		stopwatch.Stop();
		lock (Gate)
		{
			_applyMs.Add(stopwatch.Elapsed.TotalMilliseconds);
			if (_applyMs.Count > 40)
			{
				_applyMs.RemoveAt(0);
			}
		}
		Dictionary<string, long> dictionary3 = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		if (flag && stdout.Length > 0)
		{
			string[] array = stdout.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (!text.StartsWith("PGV|", StringComparison.Ordinal))
				{
					continue;
				}
				string[] array2 = text.Split('|');
				if (array2.Length >= 3)
				{
					string text2 = array2[1].Trim();
					if (text2.Length != 0)
					{
						long.TryParse(array2[2].Trim(), out var result);
						dictionary3[text2] = result;
					}
				}
			}
		}
		lock (Gate)
		{
			_verified = dictionary3;
			_lastApplyMs = Environment.TickCount64;
		}
		if (dictionary.Count > 0 && dictionary3.Count == 0)
		{
			if (_lastError.Length == 0)
			{
				lock (Gate)
				{
					_lastError = "qos_gate_closed";
				}
				HelperLog.Warn("pingstab qos: policies created but none read back — QoS gate is closed (non-domain machine needs HKLM\\SYSTEM\\CurrentControlSet\\Services\\Tcpip\\QoS \"Do not use NLA\"=1 + reboot)");
			}
		}
		else if (dictionary3.Count > 0)
		{
			lock (Gate)
			{
				_lastError = "";
			}
		}
	}

	private static bool SameAsDesiredLocked(Dictionary<string, long> norm)
	{
		if (norm.Count != _desired.Count)
		{
			return false;
		}
		foreach (KeyValuePair<string, long> item in norm)
		{
			if (!_desired.TryGetValue(item.Key, out var value))
			{
				return false;
			}
			if (Math.Abs(Math.Log((double)item.Value / (double)value)) > 0.03)
			{
				return false;
			}
		}
		return true;
	}

	private static string BuildRemoveAllScript()
	{
		return "Get-NetQosPolicy -PolicyStore ActiveStore -ErrorAction SilentlyContinue | Where-Object { $_.Name -like '" + Prefix + "*' } | Remove-NetQosPolicy -PolicyStore ActiveStore -Confirm:$false -ErrorAction SilentlyContinue; ";
	}

	private static bool RunPs(string script, out string stdout)
	{
		stdout = "";
		try
		{
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = "powershell.exe",
				Arguments = "-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command \"" + script.Replace("\"", "\\\"") + "\"",
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				WindowStyle = ProcessWindowStyle.Hidden
			});
			if (process == null)
			{
				return false;
			}
			Task<string> task = process.StandardOutput.ReadToEndAsync();
			Task<string> task2 = process.StandardError.ReadToEndAsync();
			if (!process.WaitForExit(10000))
			{
				try
				{
					process.Kill(entireProcessTree: true);
				}
				catch
				{
				}
				HelperLog.Warn("pingstab qos: powershell timeout (killed)");
				return false;
			}
			stdout = task.GetAwaiter().GetResult();
			string result = task2.GetAwaiter().GetResult();
			if (!string.IsNullOrWhiteSpace(result))
			{
				HelperLog.Warn("pingstab qos stderr: " + result.Replace("\r", " ").Replace("\n", " ").Trim());
			}
			return true;
		}
		catch (Exception ex)
		{
			HelperLog.Warn("pingstab qos: powershell failed: " + ex.GetType().Name + " " + ex.Message);
			return false;
		}
	}

	private static string SanitizePath(string? path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return "";
		}
		string text = path.Trim();
		if (text.Length < 4 || text.Length > 260)
		{
			return "";
		}
		if (!text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			return "";
		}
		if (text.Length < 3 || text[1] != ':' || (text[2] != '\\' && text[2] != '/'))
		{
			return "";
		}
		string text2 = text;
		foreach (char c in text2)
		{
			if (c < ' ' || c == '"' || c == '*' || c == '?' || c == '<' || c == '>' || c == '|')
			{
				return "";
			}
		}
		return text;
	}

	private static string PsQuote(string s)
	{
		return s.Replace("'", "''");
	}

	private static string ShortHash(string s)
	{
		uint num = 2166136261u;
		string text = s.ToLowerInvariant();
		foreach (char c in text)
		{
			num ^= c;
			num *= 16777619;
		}
		return num.ToString("x8");
	}
}
