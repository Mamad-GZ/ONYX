using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using NAudio.Wave;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class AudioChainSelftest
{
	private sealed class Src : ISampleProvider
	{
		private readonly float[] _v;

		private readonly int _chunk;

		private long _pos;

		public long FramesRead => _pos / _v.Length;

		public WaveFormat WaveFormat { get; }

		public Src(float[] vals, int rate = 48000, int chunk = int.MaxValue)
		{
			_v = vals;
			_chunk = chunk;
			WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(rate, vals.Length);
		}

		public int Read(float[] buffer, int offset, int count)
		{
			int num = Math.Min(count, _chunk);
			for (int i = 0; i < num; i++)
			{
				buffer[offset + i] = _v[(int)((_pos + i) % _v.Length)];
			}
			_pos += num;
			return num;
		}
	}

	private static int _fail;

	private static void R(string name, bool ok, string detail)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
		defaultInterpolatedStringHandler.AppendFormatted<string>(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -34);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(detail);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!ok)
		{
			_fail++;
		}
	}

	private static bool Near(float a, float b, float eps = 0.0001f)
	{
		return Math.Abs(a - b) <= eps;
	}

	private static float[] Silent(int ch)
	{
		return new float[ch];
	}

	public static int Run()
	{
		_fail = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPS());
		int[] array = new int[3] { 4, 6, 8 };
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (int num in array)
		{
			Src src = new Src(Silent(num));
			float[] buffer = new float[960];
			src.Read(buffer, 0, 960);
			double num2 = 480.0 / (double)src.FramesRead;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPs());
			string name = defaultInterpolatedStringHandler.ToStringAndClear();
			bool ok = Near((float)num2, (float)num / 2f, 0.001f);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPT());
			defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPt());
			defaultInterpolatedStringHandler.AppendFormatted(src.FramesRead);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPU());
			R(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPu());
		array = new int[4] { 44100, 48000, 96000, 192000 };
		foreach (int num3 in array)
		{
			int[] array2 = new int[9] { 1, 2, 3, 4, 5, 6, 7, 8, 16 };
			foreach (int num4 in array2)
			{
				Src src2 = new Src(Silent(num4), num3);
				ISampleProvider sampleProvider;
				try
				{
					sampleProvider = AudioCaptureService.ToPipeFormat(src2);
				}
				catch (Exception ex)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
					defaultInterpolatedStringHandler.AppendFormatted(num4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPV());
					defaultInterpolatedStringHandler.AppendFormatted(num3);
					R(defaultInterpolatedStringHandler.ToStringAndClear(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPv() + ex.Message);
					continue;
				}
				float[] buffer2 = new float[960];
				int num5 = sampleProvider.Read(buffer2, 0, 960);
				bool num6 = sampleProvider.WaveFormat.Channels == 2 && sampleProvider.WaveFormat.SampleRate == 48000;
				double num7 = ((num3 == 48000 && src2.FramesRead > 0) ? ((double)(num5 / 2) / (double)src2.FramesRead) : 1.0);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
				defaultInterpolatedStringHandler.AppendFormatted(num4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPV());
				defaultInterpolatedStringHandler.AppendFormatted(num3);
				string name2 = defaultInterpolatedStringHandler.ToStringAndClear();
				bool ok2 = num6 && num5 == 960 && Near((float)num7, 1f, 0.001f);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 4);
				defaultInterpolatedStringHandler.AppendFormatted(sampleProvider.WaveFormat.SampleRate);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPW());
				defaultInterpolatedStringHandler.AppendFormatted(sampleProvider.WaveFormat.Channels);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPw());
				defaultInterpolatedStringHandler.AppendFormatted(num5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPX());
				defaultInterpolatedStringHandler.AppendFormatted(num7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN());
				R(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPx());
		(int, string[], (float, float)[])[] array3 = new(int, string[], (float, float)[])[3]
		{
			(6, new string[6]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPY(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPy(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPZ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPz(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpA(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpa()
			}, new(float, float)[6]
			{
				(1f, 0f),
				(0f, 1f),
				(0.70710677f, 0.70710677f),
				(0f, 0f),
				(0.70710677f, 0f),
				(0f, 0.70710677f)
			}),
			(8, new string[8]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPY(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPy(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPZ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPz(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpA(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpa(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpB(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpb()
			}, new(float, float)[8]
			{
				(1f, 0f),
				(0f, 1f),
				(0.70710677f, 0.70710677f),
				(0f, 0f),
				(0.70710677f, 0f),
				(0f, 0.70710677f),
				(0.70710677f, 0f),
				(0f, 0.70710677f)
			}),
			(4, new string[4]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPY(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPy(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpA(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpa()
			}, new(float, float)[4]
			{
				(1f, 0f),
				(0f, 1f),
				(0.70710677f, 0f),
				(0f, 0.70710677f)
			})
		};
		for (int k = 0; k < array3.Length; k++)
		{
			(int, string[], (float, float)[]) tuple = array3[k];
			int item = tuple.Item1;
			string[] item2 = tuple.Item2;
			(float, float)[] item3 = tuple.Item3;
			for (int l = 0; l < item; l++)
			{
				float[] array4 = new float[item];
				array4[l] = 0.5f;
				ISampleProvider sampleProvider2 = AudioCaptureService.ToPipeFormat(new Src(array4));
				float[] array5 = new float[2];
				sampleProvider2.Read(array5, 0, 2);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
				defaultInterpolatedStringHandler.AppendFormatted(item);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpC());
				defaultInterpolatedStringHandler.AppendFormatted(item2[l]);
				string name3 = defaultInterpolatedStringHandler.ToStringAndClear();
				bool ok3 = Near(array5[0], item3[l].Item1 * 0.5f) && Near(array5[1], item3[l].Item2 * 0.5f);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpc());
				defaultInterpolatedStringHandler.AppendFormatted(array5[0], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpD());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpd());
				defaultInterpolatedStringHandler.AppendFormatted(array5[1], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpD());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpE());
				defaultInterpolatedStringHandler.AppendFormatted(item3[l].Item1 * 0.5f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpD());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(item3[l].Item2 * 0.5f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpD());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				R(name3, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpe());
		ISampleProvider sampleProvider3 = AudioCaptureService.ToPipeFormat(new Src(new float[8] { 0.8f, -0.6f, 0f, 0f, 0f, 0f, 0f, 0f }));
		float[] array6 = new float[2];
		sampleProvider3.Read(array6, 0, 2);
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpF();
		bool ok4 = Near(array6[0], 0.8f) && Near(array6[1], -0.6f);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpc());
		defaultInterpolatedStringHandler.AppendFormatted(array6[0], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpD());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpd());
		defaultInterpolatedStringHandler.AppendFormatted(array6[1], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpD());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpf());
		R(name4, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpG());
		ISampleProvider sampleProvider4 = AudioCaptureService.ToPipeFormat(new Src(new float[6] { 1f, 1f, 1f, 0f, 1f, 1f }));
		float[] array7 = new float[2];
		sampleProvider4.Read(array7, 0, 2);
		string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpg();
		bool ok5 = Math.Abs(array7[0]) <= 1f && Math.Abs(array7[1]) <= 1f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpc());
		defaultInterpolatedStringHandler.AppendFormatted(array7[0], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpD());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpd());
		defaultInterpolatedStringHandler.AppendFormatted(array7[1], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpD());
		R(name5, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpH());
		array = new int[4] { 5, 7, 13, 101 };
		foreach (int num8 in array)
		{
			ISampleProvider sampleProvider5 = AudioCaptureService.ToPipeFormat(new Src(new float[6] { 1f, -1f, 0f, 0f, 0f, 0f }, 48000, num8));
			float[] array8 = new float[64];
			bool flag = true;
			int num9 = 0;
			for (int m = 0; m < 200; m++)
			{
				int num10 = sampleProvider5.Read(array8, 0, 64);
				int num11 = 0;
				while (num11 + 1 < num10)
				{
					if (!Near(array8[num11], 1f) || !Near(array8[num11 + 1], -1f))
					{
						flag = false;
					}
					num11 += 2;
					num9++;
				}
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bph());
			defaultInterpolatedStringHandler.AppendFormatted(num8);
			string name6 = defaultInterpolatedStringHandler.ToStringAndClear();
			bool ok6 = flag && num9 > 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 1);
			defaultInterpolatedStringHandler.AppendFormatted(num9);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpI());
			R(name6, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpi());
		ISampleProvider sampleProvider6 = AudioCaptureService.ToPipeFormat(new Src(new float[8]));
		float[] array9 = new float[9600];
		for (int n = 0; n < 50; n++)
		{
			sampleProvider6.Read(array9, 0, array9.Length);
		}
		Stopwatch stopwatch = new Stopwatch();
		long allocatedBytesForCurrentThread = GC.GetAllocatedBytesForCurrentThread();
		stopwatch.Start();
		for (int num12 = 0; num12 < 1000; num12++)
		{
			sampleProvider6.Read(array9, 0, array9.Length);
		}
		stopwatch.Stop();
		long num13 = GC.GetAllocatedBytesForCurrentThread() - allocatedBytesForCurrentThread;
		string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpJ();
		bool ok7 = num13 == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num13);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpj());
		defaultInterpolatedStringHandler.AppendFormatted(1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpK());
		R(name7, ok7, defaultInterpolatedStringHandler.ToStringAndClear());
		double num14 = stopwatch.Elapsed.TotalMilliseconds / 100.0;
		bool num15 = num14 < 10.0;
		string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpk();
		bool ok8 = num15;
		string detail;
		if (!num15)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 1);
			defaultInterpolatedStringHandler.AppendFormatted(num14, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpl());
			detail = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			detail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpM();
		}
		R(name8, ok8, detail);
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpm());
		WaveFormat waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(48000, 2);
		ISampleProvider sampleProvider7 = AudioCaptureService.ToPipeFormat(new BufferedWaveProvider(waveFormat)
		{
			ReadFully = true,
			BufferDuration = TimeSpan.FromSeconds(4.0)
		}.ToSampleProvider());
		float[] array10 = new float[1920];
		int num16 = sampleProvider7.Read(array10, 0, array10.Length);
		string name9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpN();
		bool ok9 = num16 == array10.Length;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpn());
		defaultInterpolatedStringHandler.AppendFormatted(num16);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpO());
		R(name9, ok9, defaultInterpolatedStringHandler.ToStringAndClear());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpo(), AudioCaptureService.PeakAbs(array10, num16) == 0f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpP());
		BufferedWaveProvider bufferedWaveProvider = new BufferedWaveProvider(waveFormat)
		{
			ReadFully = true,
			BufferDuration = TimeSpan.FromSeconds(4.0)
		};
		byte[] array11 = new byte[7680];
		byte[] bytes = BitConverter.GetBytes(3E-05f);
		for (int num17 = 0; num17 < array11.Length; num17 += 4)
		{
			Buffer.BlockCopy(bytes, 0, array11, num17, 4);
		}
		bufferedWaveProvider.AddSamples(array11, 0, array11.Length);
		int count = AudioCaptureService.ToPipeFormat(bufferedWaveProvider.ToSampleProvider()).Read(array10, 0, array10.Length);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpp(), AudioCaptureService.PeakAbs(array10, count) > 0f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpQ());
		DateTime now = new DateTime(2026, 9, 3, 22, 50, 35, DateTimeKind.Utc);
		DateTime clipEnd = now.AddSeconds(-5.0);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpq(), V(70.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpR());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpr(), !V(30.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpS());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bps(), !V(62.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpT());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpt());
		(double Drop, double Uncorrected) tuple2 = AudioCaptureService.PlanPreRoll(0.3, 0.35);
		double item4 = tuple2.Drop;
		double item5 = tuple2.Uncorrected;
		string name10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpU();
		bool ok10 = Math.Abs(item4 - 0.26) < 1E-09 && item5 == 0.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpu());
		defaultInterpolatedStringHandler.AppendFormatted(item4 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpV());
		defaultInterpolatedStringHandler.AppendFormatted(item5 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
		R(name10, ok10, defaultInterpolatedStringHandler.ToStringAndClear());
		(double Drop, double Uncorrected) tuple3 = AudioCaptureService.PlanPreRoll(0.01, 0.02);
		double item6 = tuple3.Drop;
		double item7 = tuple3.Uncorrected;
		string name11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpv();
		bool ok11 = item6 == 0.0 && item7 == 0.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpu());
		defaultInterpolatedStringHandler.AppendFormatted(item6 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
		R(name11, ok11, defaultInterpolatedStringHandler.ToStringAndClear());
		(double Drop, double Uncorrected) tuple4 = AudioCaptureService.PlanPreRoll(4.0, 6.0);
		double item8 = tuple4.Drop;
		double item9 = tuple4.Uncorrected;
		string name12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpW();
		bool ok12 = Math.Abs(item9 - 2.0) < 1E-09 && Math.Abs(item8 - 3.96) < 1E-09;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpu());
		defaultInterpolatedStringHandler.AppendFormatted(item8 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpV());
		defaultInterpolatedStringHandler.AppendFormatted(item9 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
		R(name12, ok12, defaultInterpolatedStringHandler.ToStringAndClear());
		double item10 = AudioCaptureService.PlanPreRoll(4.0, 4.0).Uncorrected;
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpw(), item10 == 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpX());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpx());
		MicLeveler.ForgetAll();
		double item11 = OnOff(Talk(-40.0, -80.0, 20.0), 15.0, 20.0).on;
		string name13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpY();
		bool ok13 = Math.Abs(item11 + 40.0) < 0.5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpy());
		defaultInterpolatedStringHandler.AppendFormatted(item11, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpZ());
		R(name13, ok13, defaultInterpolatedStringHandler.ToStringAndClear());
		float[] b = Talk(-40.0, -80.0, 20.0);
		MicLeveler micLeveler = new MicLeveler();
		Run(micLeveler, b, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpz());
		(double on, double off) tuple5 = OnOff(b, 15.0, 20.0);
		double item12 = tuple5.on;
		double item13 = tuple5.off;
		string name14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQA();
		bool ok14 = Math.Abs(item12 - -23.0) < 2.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQa());
		defaultInterpolatedStringHandler.AppendFormatted(item12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQB());
		defaultInterpolatedStringHandler.AppendFormatted(micLeveler.GainDb, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpZ());
		R(name14, ok14, defaultInterpolatedStringHandler.ToStringAndClear());
		string name15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQC();
		bool ok15 = item13 < -80.0 + micLeveler.GainDb + 2.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQc());
		defaultInterpolatedStringHandler.AppendFormatted(item13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQD());
		R(name15, ok15, defaultInterpolatedStringHandler.ToStringAndClear());
		double item14 = OnOff(b, 0.0, 1.0).on;
		string name16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQd();
		bool ok16 = item14 < -28.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQE());
		defaultInterpolatedStringHandler.AppendFormatted(item14, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQe());
		R(name16, ok16, defaultInterpolatedStringHandler.ToStringAndClear());
		float[] array12 = Talk(-8.0, -60.0, 20.0);
		Run(new MicLeveler(), array12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQF());
		double item15 = OnOff(array12, 15.0, 20.0).on;
		string name17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQf();
		bool ok17 = Math.Abs(item15 - -23.0) < 2.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQG());
		defaultInterpolatedStringHandler.AppendFormatted(item15, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpZ());
		R(name17, ok17, defaultInterpolatedStringHandler.ToStringAndClear());
		string name18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQg();
		bool ok18 = AudioCaptureService.PeakAbs(array12, array12.Length) <= 0.891f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQH());
		defaultInterpolatedStringHandler.AppendFormatted(AudioCaptureService.PeakAbs(array12, array12.Length), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQh());
		defaultInterpolatedStringHandler.AppendFormatted(0.891f);
		R(name18, ok18, defaultInterpolatedStringHandler.ToStringAndClear());
		float[] array13 = Talk(-40.0, -80.0, 20.0);
		for (int num18 = 1632000; num18 < 1636800; num18++)
		{
			array13[num18] = ((num18 % 2 == 0) ? 0.9f : (-0.9f));
		}
		Run(new MicLeveler(), array13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQI());
		string name19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQi();
		bool ok19 = AudioCaptureService.PeakAbs(array13, array13.Length) <= 0.891f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQH());
		defaultInterpolatedStringHandler.AppendFormatted(AudioCaptureService.PeakAbs(array13, array13.Length), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
		R(name19, ok19, defaultInterpolatedStringHandler.ToStringAndClear());
		float[] b2 = Talk(-120.0, -60.0, 10.0);
		MicLeveler micLeveler2 = new MicLeveler();
		Run(micLeveler2, b2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQJ());
		string name20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQj();
		bool ok20 = Math.Abs(micLeveler2.GainDb) < 0.01;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQK());
		defaultInterpolatedStringHandler.AppendFormatted(micLeveler2.GainDb, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQk());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpZ());
		R(name20, ok20, defaultInterpolatedStringHandler.ToStringAndClear());
		float[] array14 = new float[96000];
		Run(new MicLeveler(), array14, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpz());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQL(), AudioCaptureService.PeakAbs(array14, array14.Length) == 0f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQl());
		MicLeveler lv = new MicLeveler();
		float[] b3 = Talk(-40.0, -80.0, 1.0);
		Run(lv, b3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpz());
		double item16 = OnOff(b3, 0.0, 1.0).on;
		string name21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQM();
		bool ok21 = Math.Abs(item16 - -23.0) < 2.5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQm());
		defaultInterpolatedStringHandler.AppendFormatted(item16, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpZ());
		R(name21, ok21, defaultInterpolatedStringHandler.ToStringAndClear());
		string environmentVariable = Environment.GetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQN());
		if (!string.IsNullOrEmpty(environmentVariable) && File.Exists(environmentVariable))
		{
			byte[] array15 = File.ReadAllBytes(environmentVariable);
			float[] array16 = new float[array15.Length / 4];
			Buffer.BlockCopy(array15, 0, array16, 0, array16.Length * 4);
			MicLeveler micLeveler3 = new MicLeveler();
			Run(micLeveler3, array16, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn());
			string text = environmentVariable + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQO();
			byte[] array17 = new byte[array16.Length * 4];
			Buffer.BlockCopy(array16, 0, array17, 0, array17.Length);
			File.WriteAllBytes(text, array17);
			string name22 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQo();
			bool ok22 = AudioCaptureService.PeakAbs(array16, array16.Length) <= 0.891f;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
			defaultInterpolatedStringHandler.AppendFormatted((double)array16.Length / 96000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQP());
			defaultInterpolatedStringHandler.AppendFormatted(micLeveler3.GainDb, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQb());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQp());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			R(name22, ok22, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQQ());
		MicLeveler.ForgetAll();
		float[] array18 = Speech(-40.0, -55.0, 30.0, 0.0);
		(double on, double off) tuple6 = LongOnOff(array18, 20.0, 30.0);
		double item17 = tuple6.on;
		double item18 = tuple6.off;
		string name23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQq();
		bool ok23 = Math.Abs(item17 + 40.0) < 0.5 && Math.Abs(item18 + 55.0) < 0.5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQR());
		defaultInterpolatedStringHandler.AppendFormatted(item17, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DU());
		defaultInterpolatedStringHandler.AppendFormatted(item18, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpZ());
		R(name23, ok23, defaultInterpolatedStringHandler.ToStringAndClear());
		float[] b4 = (float[])array18.Clone();
		MicLeveler micLeveler4 = new MicLeveler();
		Run(micLeveler4, b4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQr(), 1f, gate: false);
		float[] b5 = (float[])array18.Clone();
		Run(new MicLeveler(), b5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQS());
		(double on, double off) tuple7 = LongOnOff(b4, 20.0, 30.0);
		double item19 = tuple7.on;
		double item20 = tuple7.off;
		(double on, double off) tuple8 = LongOnOff(b5, 20.0, 30.0);
		double item21 = tuple8.on;
		double item22 = tuple8.off;
		string name24 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQs();
		bool ok24 = Math.Abs(item20 - (-55.0 + micLeveler4.GainDb)) < 1.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQc());
		defaultInterpolatedStringHandler.AppendFormatted(item20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQT());
		defaultInterpolatedStringHandler.AppendFormatted(micLeveler4.GainDb, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		R(name24, ok24, defaultInterpolatedStringHandler.ToStringAndClear());
		string name25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQt();
		bool ok25 = item20 - item22 > 20.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
		defaultInterpolatedStringHandler.AppendFormatted(item20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
		defaultInterpolatedStringHandler.AppendFormatted(item22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpZ());
		R(name25, ok25, defaultInterpolatedStringHandler.ToStringAndClear());
		string name26 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQU();
		bool ok26 = Math.Abs(item21 - item19) < 0.5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
		defaultInterpolatedStringHandler.AppendFormatted(item19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
		defaultInterpolatedStringHandler.AppendFormatted(item21, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpZ());
		R(name26, ok26, defaultInterpolatedStringHandler.ToStringAndClear());
		float[] b6 = Speech(-40.0, -55.0, 30.0, 3.0);
		MicLeveler micLeveler5 = new MicLeveler();
		Run(micLeveler5, b6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQu());
		double item23 = LongOnOff(b6, 20.0, 30.0).off;
		string name27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQV();
		bool ok27 = item23 < -55.0 + micLeveler5.GainDb - 20.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQc());
		defaultInterpolatedStringHandler.AppendFormatted(item23, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQv());
		defaultInterpolatedStringHandler.AppendFormatted(-55.0 + micLeveler5.GainDb, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		R(name27, ok27, defaultInterpolatedStringHandler.ToStringAndClear());
		MicLeveler.ForgetAll();
		float[] b7 = Speech(-40.0, -80.0, 30.0, 0.0);
		Run(new MicLeveler(), b7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQW(), 2f, gate: false);
		double item24 = LongOnOff(b7, 20.0, 30.0).on;
		string name28 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQw();
		bool ok28 = Math.Abs(item24 - -16.98) < 0.6;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQR());
		defaultInterpolatedStringHandler.AppendFormatted(item24, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpZ());
		R(name28, ok28, defaultInterpolatedStringHandler.ToStringAndClear());
		float[] b8 = Speech(-40.0, -80.0, 30.0, 0.0);
		Run(new MicLeveler(), b8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQX(), 0.5f, gate: false);
		double item25 = LongOnOff(b8, 20.0, 30.0).on;
		string name29 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQx();
		bool ok29 = Math.Abs(item25 - -29.02) < 0.6;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQR());
		defaultInterpolatedStringHandler.AppendFormatted(item25, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpZ());
		R(name29, ok29, defaultInterpolatedStringHandler.ToStringAndClear());
		float[] array19 = Speech(-40.0, -80.0, 5.0, 0.0);
		Run(new MicLeveler(), array19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQY(), 0f);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQy(), AudioCaptureService.PeakAbs(array19, array19.Length) == 0f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQZ());
		float[] array20 = Talk(-8.0, -60.0, 20.0);
		Run(new MicLeveler(), array20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQz(), 2f);
		string name30 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqA();
		bool ok30 = AudioCaptureService.PeakAbs(array20, array20.Length) <= 0.891f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQH());
		defaultInterpolatedStringHandler.AppendFormatted(AudioCaptureService.PeakAbs(array20, array20.Length), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
		R(name30, ok30, defaultInterpolatedStringHandler.ToStringAndClear());
		float[] array21 = Talk(-20.0, -120.0, 2.0);
		float[] array22 = (float[])array21.Clone();
		AudioCaptureService.ScaleInPlace(array21, array21.Length, 1f);
		bool ok31 = true;
		for (int num19 = 0; num19 < array21.Length; num19++)
		{
			if (array21[num19] != array22[num19])
			{
				ok31 = false;
				break;
			}
		}
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqa(), ok31, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqB());
		AudioCaptureService.ScaleInPlace(array21, array21.Length, 0.5f);
		double num20 = 20.0 * Math.Log10(Rms(array21) / Rms(array22));
		string name31 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqb();
		bool ok32 = Math.Abs(num20 + 6.02) < 0.05;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
		defaultInterpolatedStringHandler.AppendFormatted(num20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpZ());
		R(name31, ok32, defaultInterpolatedStringHandler.ToStringAndClear());
		AudioCaptureService.ScaleInPlace(array21, array21.Length, 3f);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqC(), Math.Abs(Rms(array21) / Rms(array22) - 0.5) < 1E-06, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqc());
		_fail += AudioContinuitySelftest.Run();
		_fail += AudioPacingSelftest.Run();
		_fail += AudioUnderrunSelftest.Run();
		_fail += AudioManualLevelSelftest.Run();
		string value;
		if (_fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqD());
			defaultInterpolatedStringHandler.AppendFormatted(_fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqd();
		}
		Console.WriteLine(value);
		return (_fail != 0) ? 1 : 0;
		bool V(double quiet)
		{
			return ReplayBufferService.SilentWindow(quiet, now, clipEnd, 60.0);
		}
	}

	private static float[] Speech(double onDb, double floorDb, double sec, double wobbleDb)
	{
		int num = (int)(48000.0 * sec);
		float[] array = new float[num * 2];
		Random random = new Random(11);
		double num2 = Math.Pow(10.0, onDb / 20.0) * Math.Sqrt(2.0);
		double num3 = Math.Pow(10.0, floorDb / 20.0) * Math.Sqrt(3.0);
		for (int i = 0; i < num; i++)
		{
			bool num4 = i % 240000 < 96000;
			double num5 = ((wobbleDb == 0.0) ? 1.0 : Math.Pow(10.0, wobbleDb * Math.Sin(Math.PI * 6.0 * (double)i / 48000.0) / 20.0));
			double num6 = (num4 ? (num2 * Math.Sin(Math.PI * 440.0 * (double)i / 48000.0)) : 0.0) + num3 * num5 * (2.0 * random.NextDouble() - 1.0);
			array[2 * i] = (array[2 * i + 1] = (float)num6);
		}
		return array;
	}

	private static (double on, double off) LongOnOff(float[] b, double a, double e)
	{
		double num = 0.0;
		double num2 = 0.0;
		long num3 = 0L;
		long num4 = 0L;
		for (int i = (int)(a * 48000.0); i < (int)(e * 48000.0) && 2 * i < b.Length; i++)
		{
			int num5 = i % 240000;
			if (num5 >= 4800 && num5 < 91200)
			{
				num += (double)b[2 * i] * (double)b[2 * i];
				num3++;
			}
			else if (num5 >= 168000)
			{
				num2 += (double)b[2 * i] * (double)b[2 * i];
				num4++;
			}
		}
		return (on: Db(num, num3), off: Db(num2, num4));
		static double Db(double s, long n)
		{
			if (n != 0L && !(s <= 0.0))
			{
				return 10.0 * Math.Log10(s / (double)n);
			}
			return -120.0;
		}
	}

	private static double Rms(float[] b)
	{
		double num = 0.0;
		for (int i = 0; i < b.Length; i++)
		{
			num += (double)b[i] * (double)b[i];
		}
		return Math.Sqrt(num / (double)Math.Max(1, b.Length));
	}

	private static float[] Talk(double onDb, double floorDb, double sec)
	{
		int num = (int)(48000.0 * sec);
		float[] array = new float[num * 2];
		Random random = new Random(7);
		double num2 = Math.Pow(10.0, onDb / 20.0) * Math.Sqrt(2.0);
		double num3 = Math.Pow(10.0, floorDb / 20.0) * Math.Sqrt(3.0);
		for (int i = 0; i < num; i++)
		{
			double num4 = ((i % 24000 < 14400) ? (num2 * Math.Sin(Math.PI * 440.0 * (double)i / 48000.0)) : 0.0) + num3 * (2.0 * random.NextDouble() - 1.0);
			array[2 * i] = (array[2 * i + 1] = (float)num4);
		}
		return array;
	}

	private static (double on, double off) OnOff(float[] b, double a, double e)
	{
		double num = 0.0;
		double num2 = 0.0;
		long num3 = 0L;
		long num4 = 0L;
		for (int i = (int)(a * 48000.0); i < (int)(e * 48000.0) && 2 * i < b.Length; i++)
		{
			int num5 = i % 24000;
			if (num5 >= 2400 && num5 < 12000)
			{
				num += (double)b[2 * i] * (double)b[2 * i];
				num3++;
			}
			else if (num5 >= 16800 && num5 < 21600)
			{
				num2 += (double)b[2 * i] * (double)b[2 * i];
				num4++;
			}
		}
		return (on: Db(num, num3), off: Db(num2, num4));
		static double Db(double s, long n)
		{
			if (n != 0L && !(s <= 0.0))
			{
				return 10.0 * Math.Log10(s / (double)n);
			}
			return -120.0;
		}
	}

	private static void Run(MicLeveler lv, float[] b, string dev, float userGain = 1f, bool gate = true)
	{
		float[] array = new float[1920];
		for (int i = 0; i < b.Length; i += 1920)
		{
			int num = Math.Min(1920, b.Length - i);
			Array.Copy(b, i, array, 0, num);
			lv.Process(array, num, dev, userGain, gate);
			Array.Copy(array, 0, b, i, num);
		}
	}
}
