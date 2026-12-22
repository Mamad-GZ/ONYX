using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class WasapiQpcProbe
{
	private sealed class SineBed : ISampleProvider
	{
		private double _p;

		public WaveFormat WaveFormat { get; } = WaveFormat.CreateIeeeFloatWaveFormat(48000, 2);


		public int Read(float[] buffer, int offset, int count)
		{
			for (int i = 0; i < count; i += 2)
			{
				_p += 0.007853981633974482;
				if (_p > Math.PI * 2.0)
				{
					_p -= Math.PI * 2.0;
				}
				buffer[offset + i + 1] = (buffer[offset + i] = (float)(0.03 * Math.Sin(_p)));
			}
			return count;
		}
	}

	public static int Run(string[] args)
	{
		int result;
		int num = ((args.Length >= 2 && int.TryParse(args[1], out result)) ? Math.Clamp(result, 2, 60) : 6);
		SineBed sampleProvider = new SineBed();
		WasapiOut wasapiOut = null;
		try
		{
			wasapiOut = new WasapiOut(AudioClientShareMode.Shared, 30);
			wasapiOut.Init(sampleProvider);
			wasapiOut.Play();
		}
		catch (Exception ex)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiP() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
			return 2;
		}
		try
		{
			using MMDeviceEnumerator mMDeviceEnumerator = new MMDeviceEnumerator();
			MMDevice defaultAudioEndpoint = mMDeviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Console);
			AudioClient audioClient = defaultAudioEndpoint.AudioClient;
			WaveFormat mixFormat = audioClient.MixFormat;
			audioClient.Initialize(AudioClientShareMode.Shared, AudioClientStreamFlags.Loopback, 300000L, 0L, mixFormat, Guid.Empty);
			AudioCaptureClient audioCaptureClient = audioClient.AudioCaptureClient;
			audioClient.Start();
			double num2 = Stopwatch.Frequency;
			List<double> list = new List<double>();
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			long num7 = 0L;
			Stopwatch stopwatch = Stopwatch.StartNew();
			while (stopwatch.Elapsed.TotalSeconds < (double)num)
			{
				for (int nextPacketSize = audioCaptureClient.GetNextPacketSize(); nextPacketSize != 0; nextPacketSize = audioCaptureClient.GetNextPacketSize())
				{
					audioCaptureClient.GetBuffer(out var numFramesToRead, out var bufferFlags, out var _, out var qpcPosition);
					long timestamp = Stopwatch.GetTimestamp();
					audioCaptureClient.ReleaseBuffer(numFramesToRead);
					num3++;
					if (qpcPosition == 0L)
					{
						num4++;
					}
					else
					{
						if (num7 == 0L)
						{
							num7 = qpcPosition;
						}
						double num8 = (double)timestamp * 10000000.0 / num2;
						list.Add((num8 - (double)qpcPosition) / 10000000.0);
					}
					if ((bufferFlags & AudioClientBufferFlags.Silent) != 0)
					{
						num5++;
					}
					if ((bufferFlags & AudioClientBufferFlags.DataDiscontinuity) != 0)
					{
						num6++;
					}
				}
				Thread.Sleep(5);
			}
			audioClient.Stop();
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dip() + defaultAudioEndpoint.FriendlyName);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiQ());
			defaultInterpolatedStringHandler.AppendFormatted(mixFormat.SampleRate);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPW());
			defaultInterpolatedStringHandler.AppendFormatted(mixFormat.Channels);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpC());
			defaultInterpolatedStringHandler.AppendFormatted(mixFormat.Encoding);
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Diq());
			defaultInterpolatedStringHandler.AppendFormatted((double)audioClient.StreamLatency / 10000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiR());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dir());
			defaultInterpolatedStringHandler.AppendFormatted(num3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiS());
			defaultInterpolatedStringHandler.AppendFormatted(num4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dis());
			defaultInterpolatedStringHandler.AppendFormatted(num5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiT());
			defaultInterpolatedStringHandler.AppendFormatted(num6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			if (list.Count == 0)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dit());
				return 1;
			}
			List<double> list2 = ((list.Count > 2) ? list.GetRange(1, list.Count - 1) : list);
			list2.Sort();
			double num9 = list2[list2.Count / 2];
			double num10 = list2[Math.Min(list2.Count - 1, (int)Math.Ceiling((double)list2.Count * 0.9) - 1)];
			bool num11 = Math.Abs(num9) < 0.05 && Math.Abs(num10) < 0.1;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(93, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiU());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Diu());
			defaultInterpolatedStringHandler.AppendFormatted(list2[0] * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiV());
			defaultInterpolatedStringHandler.AppendFormatted(num9 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zu());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Div());
			defaultInterpolatedStringHandler.AppendFormatted(num10 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiW());
			defaultInterpolatedStringHandler.AppendFormatted(list2[list2.Count - 1] * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Diw());
			defaultInterpolatedStringHandler.AppendFormatted(list[0] * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiX());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			Console.WriteLine();
			Console.WriteLine((num11 && num4 == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiY() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dix());
			return (!num11 || num4 != 0) ? 1 : 0;
		}
		catch (Exception ex2)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afo() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex2.Message);
			return 2;
		}
		finally
		{
			try
			{
				wasapiOut.Stop();
				wasapiOut.Dispose();
			}
			catch
			{
			}
		}
	}
}
