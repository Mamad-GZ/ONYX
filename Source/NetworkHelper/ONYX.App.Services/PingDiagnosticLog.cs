using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace ONYX.App.Services;

internal static class PingDiagnosticLog
{
	private static readonly object Gate;

	private static long Dropped;

	private static readonly Channel<(bool Helper, string Trace, string Stage, IReadOnlyDictionary<string, long> Metrics)> Queue;

	static PingDiagnosticLog()
	{
		Gate = new object();
		Queue = Channel.CreateBounded<(bool, string, string, IReadOnlyDictionary<string, long>)>(new BoundedChannelOptions(128)
		{
			FullMode = BoundedChannelFullMode.Wait,
			SingleReader = true,
			AllowSynchronousContinuations = false
		});
		Task.Run(async () =>
		{
			await foreach ((bool, string, string, IReadOnlyDictionary<string, long>) item in Queue.Reader.ReadAllAsync())
			{
				try
				{
					Append(Path.Combine(Environment.GetFolderPath(item.Item1 ? Environment.SpecialFolder.CommonApplicationData : Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, "logs", "ping-diagnostics.jsonl"), item.Item2, item.Item3, item.Item4);
				}
				catch
				{
				}
			}
		});
	}

	public static string Trace(string sessionId)
	{
		if (!Guid.TryParseExact(sessionId, "D", out var result))
		{
			throw new FormatException("invalid_trace_binding");
		}
		return Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(result.ToString("D")))).Substring(0, 16).ToLowerInvariant();
	}

	public static long Phase(string? phase)
	{
		return phase switch
		{
			"off" => 0, 
			"connecting" => 1, 
			"connected" => 2, 
			"reconnecting" => 3, 
			"disconnecting" => 4, 
			_ => 5, 
		};
	}

	public static void Write(bool helper, string trace, string stage, IReadOnlyDictionary<string, long> metrics)
	{
		try
		{
			if (trace.Length <= 32 && stage.Length <= 64 && metrics.Count <= 22)
			{
				Dictionary<string, long> item = new Dictionary<string, long>(metrics)
				{
					["observed_at_ms"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
					["observed_tick_ms"] = Environment.TickCount64
				};
				if (!Queue.Writer.TryWrite((helper, trace, stage, item)))
				{
					Interlocked.Increment(ref Dropped);
				}
			}
		}
		catch
		{
		}
	}

	internal static bool Append(string path, string trace, string stage, IReadOnlyDictionary<string, long> metrics, int maxBytes = 524288)
	{
		if (!Regex.IsMatch(trace, "\\A(?:[a-f0-9]{16}|pending|legacy)\\z") || !Regex.IsMatch(stage, "\\A[a-z_]{1,64}\\z") || metrics.Count > 24 || metrics.Keys.Any((string k) => !Regex.IsMatch(k, "\\A[a-z_]{1,48}\\z")) || maxBytes < 1024)
		{
			return false;
		}
		string text = JsonSerializer.Serialize(new
		{
			schema = 1,
			utc = DateTimeOffset.UtcNow,
			monotonic_ms = Environment.TickCount64,
			version = typeof(PingDiagnosticLog).Assembly.GetName().Version?.ToString(),
			build = typeof(PingDiagnosticLog).Assembly.ManifestModule.ModuleVersionId.ToString("N"),
			trace = trace,
			stage = stage,
			dropped_records = Interlocked.Read(in Dropped),
			metrics = metrics
		});
		if (Encoding.UTF8.GetByteCount(text) > 2048 || Encoding.UTF8.GetByteCount(text) + 1 > maxBytes)
		{
			return false;
		}
		try
		{
			lock (Gate)
			{
				Directory.CreateDirectory(Path.GetDirectoryName(path));
				if (File.Exists(path) && (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
				{
					return false;
				}
				if (File.Exists(path) && new FileInfo(path).Length + Encoding.UTF8.GetByteCount(text) + 1 > maxBytes)
				{
					File.Move(path, path + ".previous", overwrite: true);
				}
				File.AppendAllText(path, text + "\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	internal static void AddToExport(ZipArchive zip, string watchdog, string helper)
	{
		List<string> list = new List<string>();
		(string, string)[] array = new (string, string)[2]
		{
			(watchdog, "app"),
			(helper, "helper")
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string) tuple = array[i];
			string[] array2 = new string[2] { "", ".previous" };
			foreach (string text in array2)
			{
				string text2 = "ping/" + tuple.Item2 + text + ".jsonl";
				try
				{
					string path = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(tuple.Item1)), "ping-diagnostics.jsonl" + text);
					if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
					{
						list.Add(text2);
						continue;
					}
					using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
					using Stream stream = zip.CreateEntry(text2, CompressionLevel.Optimal).Open();
					long num = Math.Min(fileStream.Length, 524288L);
					byte[] array3 = new byte[8192];
					while (num > 0)
					{
						int num2 = fileStream.Read(array3, 0, (int)Math.Min(num, array3.Length));
						if (num2 != 0)
						{
							stream.Write(array3, 0, num2);
							num -= num2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
				{
					list.Add(text2);
				}
			}
		}
		using StreamWriter streamWriter = new StreamWriter(zip.CreateEntry("ping/README.txt").Open());
		streamWriter.WriteLine("Schema 1. Join app/helper/node records using trace and UTC/monotonic times. Trace is a per-session hash, not an account or authentication token.");
		streamWriter.WriteLine("Adapter error/discard counters are not the game's end-to-end packet-loss rate. No packet content or active probes are collected.");
		if (list.Count > 0)
		{
			streamWriter.WriteLine("Unavailable diagnostics: " + string.Join(", ", list));
		}
	}
}
