using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public static class Lc3AviNormalizer
{
	internal sealed record Options(string Encoder, string TempRoot, TimeSpan Timeout, Func<ProcessStartInfo, CancellationToken, Task<int>>? Run = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGj());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQA());
			builder.Append((object?)Encoder);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQa());
			builder.Append((object?)TempRoot);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQB());
			builder.Append(Timeout.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQb());
			builder.Append(Run);
			return true;
		}
	}

	private static readonly TimeSpan EncoderTimeout = TimeSpan.FromSeconds(120.0);

	public static Task<byte[]> NormalizeAsync(byte[] input)
	{
		return NormalizeAsync(input, new Options(ResolveBundledEncoder(), Path.GetTempPath(), EncoderTimeout));
	}

	internal static async Task<byte[]> NormalizeAsync(byte[] input, Options options)
	{
		if (input == null || input.Length > 16777216)
		{
			throw Failure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQC());
		}
		byte[] array = input.ToArray();
		if (!Lc3Avi.Validate(array, out Lc3Avi.Info before, out string reason) || (object)before == null || before.Profile != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mz())
		{
			throw Failure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQC());
		}
		if (options.Timeout <= TimeSpan.Zero || options.Timeout > EncoderTimeout)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWM());
		}
		string inputHash = Convert.ToHexString(SHA256.HashData(array)).ToLowerInvariant();
		Stopwatch watch = Stopwatch.StartNew();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(97, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQc());
		defaultInterpolatedStringHandler.AppendFormatted(inputHash);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQD());
		defaultInterpolatedStringHandler.AppendFormatted(array.Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWD());
		defaultInterpolatedStringHandler.AppendFormatted(before.Profile);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.np());
		defaultInterpolatedStringHandler.AppendFormatted(before.Frames);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nQ());
		defaultInterpolatedStringHandler.AppendFormatted(before.Fps);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nq());
		defaultInterpolatedStringHandler.AppendFormatted(Math.Round(before.DurationSeconds * 1000.0));
		RgbLog.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		string folder = Path.Combine(Path.GetFullPath(options.TempRoot), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQd() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()));
		string inputPath = Path.Combine(folder, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQE());
		string outputPath = Path.Combine(folder, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQe());
		using (CancellationTokenSource timeout = new CancellationTokenSource(options.Timeout))
		{
			_ = 2;
			try
			{
				if (string.IsNullOrEmpty(options.Encoder) || !File.Exists(options.Encoder))
				{
					throw Failure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flz());
				}
				Directory.CreateDirectory(folder);
				await File.WriteAllBytesAsync(inputPath, array, timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
				ProcessStartInfo arg = CreateStartInfo(options.Encoder, inputPath, outputPath, before.Frames);
				int num = await (options.Run ?? new Func<ProcessStartInfo, CancellationToken, Task<int>>(RunEncoderAsync))(arg, timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
				timeout.Token.ThrowIfCancellationRequested();
				if (num != 0)
				{
					throw Failure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMC());
				}
				if (!File.Exists(outputPath))
				{
					throw Failure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQF());
				}
				long length = new FileInfo(outputPath).Length;
				if ((length < 264 || length > 16777216) ? true : false)
				{
					throw Failure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMB());
				}
				byte[] array2 = await File.ReadAllBytesAsync(outputPath, timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
				if (!Lc3Avi.Validate(array2, out Lc3Avi.Info info, out reason) || (object)info == null || info.Profile != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nd())
				{
					throw Failure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQF());
				}
				if (info.Frames != before.Frames || info.Fps != before.Fps)
				{
					throw Failure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQf());
				}
				timeout.Token.ThrowIfCancellationRequested();
				string value = Convert.ToHexString(SHA256.HashData(array2)).ToLowerInvariant();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(144, 9);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQG());
				defaultInterpolatedStringHandler.AppendFormatted(inputHash);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQg());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQH());
				defaultInterpolatedStringHandler.AppendFormatted(array2.Length);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQh());
				defaultInterpolatedStringHandler.AppendFormatted(info.Profile);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.np());
				defaultInterpolatedStringHandler.AppendFormatted(info.Frames);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nQ());
				defaultInterpolatedStringHandler.AppendFormatted(info.Fps);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nq());
				defaultInterpolatedStringHandler.AppendFormatted(Math.Round(info.DurationSeconds * 1000.0));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQI());
				defaultInterpolatedStringHandler.AppendFormatted(info.LargestFrameBytes);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nf());
				defaultInterpolatedStringHandler.AppendFormatted(watch.ElapsedMilliseconds);
				RgbLog.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return array2;
			}
			catch (OperationCanceledException)
			{
				Failed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMA());
				throw Failure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMA());
			}
			catch (InvalidOperationException ex2)
			{
				string obj = (ex2.Message.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQi(), StringComparison.Ordinal) ? ex2.Message : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMC());
				Failed(obj);
				if (obj == ex2.Message)
				{
					throw;
				}
				throw Failure(obj);
			}
			catch (Exception ex3) when (((ex3 is IOException || ex3 is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				Failed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQJ());
				throw Failure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQJ());
			}
			finally
			{
				TryDelete(inputPath);
				TryDelete(outputPath);
				try
				{
					if (Directory.Exists(folder))
					{
						Directory.Delete(folder);
					}
				}
				catch (Exception ex4) when (((ex4 is IOException || ex4 is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
				}
			}
		}
		void Failed(string code)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(91, 6);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWc());
			defaultInterpolatedStringHandler2.AppendFormatted(inputHash);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWD());
			defaultInterpolatedStringHandler2.AppendFormatted(before.Profile);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.np());
			defaultInterpolatedStringHandler2.AppendFormatted(before.Frames);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nQ());
			defaultInterpolatedStringHandler2.AppendFormatted(before.Fps);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nJ());
			defaultInterpolatedStringHandler2.AppendFormatted(code);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nf());
			defaultInterpolatedStringHandler2.AppendFormatted(watch.ElapsedMilliseconds);
			RgbLog.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
	}

	private static string ResolveBundledEncoder()
	{
		string text = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc());
		if (File.Exists(text))
		{
			return text;
		}
		string text2 = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc());
		if (!File.Exists(text2))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return text2;
	}

	private static ProcessStartInfo CreateStartInfo(string encoder, string input, string output, int frames)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo
		{
			FileName = encoder,
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			WorkingDirectory = Path.GetDirectoryName(input)
		};
		string[] array = new string[30]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evr(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvS(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evs(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvT(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evt(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evu(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvV(),
			input,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evv(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvW(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evw(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvX(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evx(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVr(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvY(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evy(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvZ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cDS(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evz(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWA(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWa(),
			frames.ToString(CultureInfo.InvariantCulture),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWC(),
			16777217L.ToString(CultureInfo.InvariantCulture),
			output
		};
		foreach (string item in array)
		{
			processStartInfo.ArgumentList.Add(item);
		}
		return processStartInfo;
	}

	internal static async Task<int> RunEncoderAsync(ProcessStartInfo start, CancellationToken cancellation)
	{
		using Process process = new Process
		{
			StartInfo = start
		};
		try
		{
			if (!process.Start())
			{
				throw Failure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flz());
			}
		}
		catch (Exception ex) when (((ex is Win32Exception || ex is FileNotFoundException) ? 1 : 0) != 0)
		{
			throw Failure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flz());
		}
		Task stdout = DrainAsync(process.StandardOutput, cancellation);
		Task stderr = DrainAsync(process.StandardError, cancellation);
		try
		{
			await process.WaitForExitAsync(cancellation).ConfigureAwait(continueOnCapturedContext: false);
			await Task.WhenAll(stdout, stderr).ConfigureAwait(continueOnCapturedContext: false);
			return process.ExitCode;
		}
		catch (OperationCanceledException)
		{
			try
			{
				if (!process.HasExited)
				{
					process.Kill(entireProcessTree: true);
				}
			}
			catch (Exception ex2) when (((ex2 is InvalidOperationException || ex2 is Win32Exception || ex2 is NotSupportedException) ? 1 : 0) != 0)
			{
			}
			try
			{
				process.WaitForExit(1000);
			}
			catch (InvalidOperationException)
			{
			}
			throw;
		}
	}

	private static async Task DrainAsync(StreamReader reader, CancellationToken cancellation)
	{
		char[] buffer = new char[1024];
		while (await reader.ReadAsync(buffer.AsMemory(), cancellation).ConfigureAwait(continueOnCapturedContext: false) != 0)
		{
		}
	}

	private static InvalidOperationException Failure(string code)
	{
		return new InvalidOperationException(code);
	}

	private static void TryDelete(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
		}
	}
}
