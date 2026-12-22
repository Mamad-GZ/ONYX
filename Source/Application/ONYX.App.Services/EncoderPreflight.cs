using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

// Preflight check that the configured ffmpeg executable actually provides the
// video/audio encoders a recording session is about to use. Replaces the
// encoder-validation half of the retired GfxCaptureEngine (the gfxcapture
// binary-selection half is gone; only the stock ffmpeg.exe is used now).
internal static class EncoderPreflight
{
	private static readonly ConcurrentDictionary<string, Lazy<HashSet<string>>> EncoderLists = new ConcurrentDictionary<string, Lazy<HashSet<string>>>(StringComparer.OrdinalIgnoreCase);

	internal static void RequireEncoders(string exe, string videoEncoder, string? audioEncoder)
	{
		string key = FileKey(exe) ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddy());
		HashSet<string> value;
		try
		{
			value = EncoderLists.GetOrAdd(key, (string _) => new Lazy<HashSet<string>>(() => (from line in ReadOutput(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVw()).Split('\n')
				select line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries) into fields
				where fields.Length >= 2 && fields[0].Length == 6 && _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvN().Contains(fields[0][0])
				select fields[1]).ToHashSet<string>(StringComparer.Ordinal))).Value;
		}
		catch
		{
			EncoderLists.TryRemove(key, out var _);
			throw;
		}
		if (!value.Contains(videoEncoder) || (audioEncoder != null && !value.Contains(audioEncoder)))
		{
			throw new NotSupportedException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddZ() + videoEncoder + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + audioEncoder);
		}
	}

	private static string? FileKey(string path)
	{
		try
		{
			FileInfo fileInfo = new FileInfo(path);
			return fileInfo.Exists ? (fileInfo.FullName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + fileInfo.Length + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + fileInfo.LastWriteTimeUtc.Ticks) : null;
		}
		catch
		{
			return null;
		}
	}

	private static string ReadOutput(string exe, string arguments)
	{
		using Process process = Process.Start(new ProcessStartInfo(exe, arguments)
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		});
		if (process == null)
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEB());
		}
		Task<string> task = process.StandardOutput.ReadToEndAsync();
		Task<string> task2 = process.StandardError.ReadToEndAsync();
		if (!process.WaitForExit(3000))
		{
			try
			{
				process.Kill(entireProcessTree: true);
			}
			catch
			{
			}
			throw new TimeoutException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEb());
		}
		if (process.ExitCode != 0)
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEC());
		}
		return task.GetAwaiter().GetResult() + task2.GetAwaiter().GetResult();
	}
}
