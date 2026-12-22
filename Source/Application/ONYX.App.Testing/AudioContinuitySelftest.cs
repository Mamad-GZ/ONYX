using System;
using System.Runtime.CompilerServices;
using NAudio.Wave;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class AudioContinuitySelftest
{
	private sealed class ToneSource : ISampleProvider
	{
		private readonly int _chunk;

		private readonly int _silentChannel;

		public long SamplesRead { get; private set; }

		public WaveFormat WaveFormat { get; } = WaveFormat.CreateIeeeFloatWaveFormat(48000, 2);


		public ToneSource(int chunk = int.MaxValue, int silentChannel = -1)
		{
			_chunk = chunk;
			_silentChannel = silentChannel;
		}

		public float At(long sample)
		{
			int num = (int)(sample % 2);
			if (num == _silentChannel)
			{
				return 0f;
			}
			long num2 = sample / 2;
			double num3 = ((num == 0) ? 123 : 211);
			double num4 = ((num == 0) ? 0.25 : 0.15);
			double num5 = ((num == 0) ? 0.0 : 0.73);
			return (float)(num4 * Math.Sin(Math.PI * 2.0 * num3 * (double)num2 / 48000.0 + num5));
		}

		public int Read(float[] buffer, int offset, int count)
		{
			int num = Math.Min(count, _chunk);
			for (int i = 0; i < num; i++)
			{
				buffer[offset + i] = At(SamplesRead + i);
			}
			SamplesRead += num;
			return num;
		}
	}

	private const int Channels = 2;

	private const int PrefixFrames = 90;

	private const int SkipFrames = 960;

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

	private static void Check(string name, Action test)
	{
		try
		{
			test();
		}
		catch (Exception ex)
		{
			R(name, ok: false, ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
		}
	}

	private static float[] ReadAll(ISampleProvider source, int samples, int[]? chunks = null)
	{
		float[] array = new float[samples];
		int num = 0;
		int num2 = 0;
		while (num < samples)
		{
			int num3 = ((chunks == null) ? (samples - num) : Math.Min(chunks[num2 % chunks.Length], samples - num));
			int num4 = source.Read(array, num, num3);
			if (num4 <= 0 || num4 > num3)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqE());
				defaultInterpolatedStringHandler.AppendFormatted(num4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqe());
				defaultInterpolatedStringHandler.AppendFormatted(num3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqF());
				throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			num += num4;
			num2++;
		}
		return array;
	}

	private static bool BitsEqual(float[] a, float[] b)
	{
		if (a.Length != b.Length)
		{
			return false;
		}
		for (int i = 0; i < a.Length; i++)
		{
			if (BitConverter.SingleToInt32Bits(a[i]) != BitConverter.SingleToInt32Bits(b[i]))
			{
				return false;
			}
		}
		return true;
	}

	private static bool Near(float a, float b)
	{
		return Math.Abs(a - b) <= 1E-06f;
	}

	private static float MaxStep(float[] samples)
	{
		float num = 0f;
		for (int i = 2; i < samples.Length; i++)
		{
			num = Math.Max(num, Math.Abs(samples[i] - samples[i - 2]));
		}
		return num;
	}

	private static float[] Joined(float[] a, float[] b)
	{
		float[] array = new float[a.Length + b.Length];
		Array.Copy(a, array, a.Length);
		Array.Copy(b, 0, array, a.Length, b.Length);
		return array;
	}

	public static int Run()
	{
		_fail = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqf());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqG(), delegate
		{
			ToneSource source = new ToneSource();
			float[] a3 = ReadAll(source, 180);
			ReadAll(source, 1920);
			float[] array12 = Joined(a3, ReadAll(source, 680));
			float num23 = MaxStep(ReadAll(new ToneSource(), array12.Length));
			float num24 = MaxStep(array12);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqG(), num23 < 0.005f && num24 > 0.45f && num24 > num23 * 50f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZT());
			AudioLatencySampleProvider audioLatencySampleProvider12 = new AudioLatencySampleProvider(new ToneSource());
			float[] a4 = ReadAll(audioLatencySampleProvider12, 180);
			audioLatencySampleProvider12.DiscardFrames(960);
			float num25 = MaxStep(Joined(a4, ReadAll(audioLatencySampleProvider12, 680)));
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZt(), num25 < 0.02f && num25 < num24 / 10f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZU());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqg(), delegate
		{
			ToneSource toneSource10 = new ToneSource();
			AudioLatencySampleProvider audioLatencySampleProvider11 = new AudioLatencySampleProvider(toneSource10);
			ReadAll(audioLatencySampleProvider11, 180);
			audioLatencySampleProvider11.DiscardFrames(960);
			int num19 = 240;
			bool flag7 = toneSource10.SamplesRead == (1050 + num19) * 2 && audioLatencySampleProvider11.PendingFrames == (double)num19;
			float[] array11 = ReadAll(audioLatencySampleProvider11, (num19 + 31) * 2);
			bool flag8 = true;
			bool flag9 = true;
			for (int num20 = 0; num20 < 2; num20++)
			{
				flag8 &= Near(array11[num20], toneSource10.At(180 + num20));
				flag8 &= Near(array11[(num19 - 1) * 2 + num20], toneSource10.At((1050 + num19 - 1) * 2 + num20));
			}
			for (int num21 = num19 * 2; num21 < array11.Length; num21++)
			{
				flag9 &= BitConverter.SingleToInt32Bits(array11[num21]) == BitConverter.SingleToInt32Bits(toneSource10.At(2100 + num21));
			}
			long num22 = 180 + array11.Length;
			bool flag10 = toneSource10.SamplesRead - num22 == 1920 && audioLatencySampleProvider11.PendingFrames == 0.0;
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqg(), flag7 && flag8 && flag9 && flag10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZu());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqH(), delegate
		{
			ToneSource toneSource8 = new ToneSource();
			ToneSource toneSource9 = new ToneSource();
			AudioLatencySampleProvider audioLatencySampleProvider9 = new AudioLatencySampleProvider(toneSource8);
			AudioLatencySampleProvider audioLatencySampleProvider10 = new AudioLatencySampleProvider(toneSource9);
			ReadAll(audioLatencySampleProvider9, 180);
			ReadAll(audioLatencySampleProvider10, 180);
			audioLatencySampleProvider9.DiscardFrames(960);
			audioLatencySampleProvider10.DiscardFrames(960);
			int samples2 = 754;
			float[] a2 = ReadAll(audioLatencySampleProvider9, samples2);
			float[] b = ReadAll(audioLatencySampleProvider10, samples2, new int[5] { 1, 3, 7, 19, 43 });
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqH(), BitsEqual(a2, b) && toneSource8.SamplesRead == toneSource9.SamplesRead, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZV());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqh(), delegate
		{
			ToneSource toneSource6 = new ToneSource();
			AudioLatencySampleProvider audioLatencySampleProvider7 = new AudioLatencySampleProvider(toneSource6);
			ReadAll(audioLatencySampleProvider7, 180);
			audioLatencySampleProvider7.DiscardFrames(960);
			int samples = 754;
			float[] a = ReadAll(audioLatencySampleProvider7, samples);
			bool flag6 = true;
			int[] array10 = new int[4] { 3, 5, 17, 127 };
			for (int num18 = 0; num18 < array10.Length; num18++)
			{
				ToneSource toneSource7 = new ToneSource(array10[num18]);
				AudioLatencySampleProvider audioLatencySampleProvider8 = new AudioLatencySampleProvider(toneSource7);
				ReadAll(audioLatencySampleProvider8, 180);
				audioLatencySampleProvider8.DiscardFrames(960);
				flag6 &= BitsEqual(a, ReadAll(audioLatencySampleProvider8, samples, new int[3] { 1, 13, 59 }));
				flag6 &= toneSource7.SamplesRead == toneSource6.SamplesRead;
			}
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqh(), flag6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZv());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqI(), delegate
		{
			bool flag5 = true;
			int[] array8 = new int[2] { 0, 1 };
			foreach (int num15 in array8)
			{
				AudioLatencySampleProvider audioLatencySampleProvider6 = new AudioLatencySampleProvider(new ToneSource(7, num15));
				ReadAll(audioLatencySampleProvider6, 180);
				audioLatencySampleProvider6.DiscardFrames(960);
				float[] array9 = ReadAll(audioLatencySampleProvider6, 1120);
				float num16 = 0f;
				for (int num17 = 0; num17 < array9.Length / 2; num17++)
				{
					flag5 &= array9[num17 * 2 + num15] == 0f;
					num16 = Math.Max(num16, Math.Abs(array9[num17 * 2 + 1 - num15]));
				}
				flag5 = flag5 && num16 > 0.1f;
			}
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqI(), flag5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZW());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqi(), delegate
		{
			ToneSource toneSource4 = new ToneSource(17);
			ToneSource toneSource5 = new ToneSource(17);
			AudioLatencySampleProvider audioLatencySampleProvider5 = new AudioLatencySampleProvider(toneSource5);
			bool flag4 = toneSource5.WaveFormat == audioLatencySampleProvider5.WaveFormat;
			audioLatencySampleProvider5.DiscardFrames(0);
			audioLatencySampleProvider5.DiscardFrames(-1);
			flag4 &= toneSource5.SamplesRead == 0;
			int[] array5 = new int[7] { 1, 3, 28, 57, 2, 17, 91 };
			foreach (int num11 in array5)
			{
				float[] array6 = new float[num11 + 6];
				float[] array7 = new float[num11 + 6];
				Array.Fill(array6, 123.5f);
				Array.Fill(array7, 123.5f);
				int num12 = toneSource4.Read(array6, 3, num11);
				int num13 = audioLatencySampleProvider5.Read(array7, 3, num11);
				flag4 &= num12 == num13 && BitsEqual(array6, array7);
			}
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqi(), flag4 && toneSource5.SamplesRead == toneSource4.SamplesRead, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZw());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqJ(), delegate
		{
			ToneSource toneSource3 = new ToneSource(127);
			AudioLatencySampleProvider audioLatencySampleProvider4 = new AudioLatencySampleProvider(toneSource3);
			ReadAll(audioLatencySampleProvider4, 180);
			audioLatencySampleProvider4.DiscardFrames(144317);
			int num9 = 240;
			float[] array4 = ReadAll(audioLatencySampleProvider4, (num9 + 3) * 2);
			bool flag3 = toneSource3.SamplesRead - (180 + array4.Length) == 288634;
			for (int n = num9 * 2; n < array4.Length; n++)
			{
				flag3 &= Near(array4[n], toneSource3.At(288814 + n));
			}
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqJ(), flag3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZX());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqj(), delegate
		{
			int num6 = 240;
			ToneSource toneSource2 = new ToneSource(13);
			AudioLatencySampleProvider audioLatencySampleProvider3 = new AudioLatencySampleProvider(toneSource2);
			ReadAll(audioLatencySampleProvider3, 180);
			audioLatencySampleProvider3.DiscardFrames(960);
			ReadAll(audioLatencySampleProvider3, (num6 + 37) * 2);
			audioLatencySampleProvider3.DiscardFrames(480);
			float[] array3 = ReadAll(audioLatencySampleProvider3, (num6 + 31) * 2);
			long num7 = (90 + num6 + 37 + num6 + 31) * 2;
			bool flag2 = toneSource2.SamplesRead - num7 == 2880;
			long num8 = 1050 + num6 + 37;
			for (int l = 0; l < 2; l++)
			{
				flag2 &= Near(array3[l], toneSource2.At(num8 * 2 + l));
			}
			for (int m = num6 * 2; m < array3.Length; m++)
			{
				flag2 &= Near(array3[m], toneSource2.At((num8 + 480) * 2 + m));
			}
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqj(), flag2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZx());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqK(), delegate
		{
			int num = 240;
			AudioLatencySampleProvider audioLatencySampleProvider = new AudioLatencySampleProvider(new ToneSource());
			ReadAll(audioLatencySampleProvider, 180);
			audioLatencySampleProvider.DiscardFrames(960);
			float[] array = ReadAll(audioLatencySampleProvider, (517 + num + 31) * 2);
			ToneSource toneSource = new ToneSource(7);
			AudioLatencySampleProvider audioLatencySampleProvider2 = new AudioLatencySampleProvider(toneSource);
			ReadAll(audioLatencySampleProvider2, 180);
			audioLatencySampleProvider2.DiscardFrames(960);
			ReadAll(audioLatencySampleProvider2, 74);
			audioLatencySampleProvider2.DiscardFrames(480);
			float[] array2 = ReadAll(audioLatencySampleProvider2, (num + 31) * 2, new int[3] { 1, 3, 43 });
			bool flag = true;
			for (int i = 0; i < num; i++)
			{
				float num2 = (float)i / (float)(num - 1);
				for (int j = 0; j < 2; j++)
				{
					float num3 = array[(37 + i) * 2 + j];
					float num4 = array[(517 + i) * 2 + j];
					flag &= Near(array2[i * 2 + j], num3 + (num4 - num3) * num2);
				}
			}
			for (int k = num * 2; k < array2.Length; k++)
			{
				flag &= Near(array2[k], array[1034 + k]);
			}
			long num5 = (127 + num + 31) * 2;
			flag &= toneSource.SamplesRead - num5 == 2880;
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqK(), flag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZY());
		});
		string value;
		if (_fail != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqk());
			defaultInterpolatedStringHandler.AppendFormatted(_fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qc());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqL();
		}
		Console.WriteLine(value);
		return (_fail != 0) ? 1 : 0;
	}
}
