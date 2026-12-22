using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NAudio.Wave;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class AudioUnderrunSelftest
{
	private sealed class Fixture
	{
		private readonly AudioCaptureService.Source _source;

		private readonly BufferedWaveProvider _buffer;

		private readonly bool _nativePcm16;

		public AudioLatencySampleProvider Sampler { get; }

		public int ValidSamples => _source.LastReadSamples;

		public bool Refill => _source.RefillCushion;

		public bool UnderrunRefill => _source.UnderrunRefill;

		public double Minimum => _source.MinBackSec;

		public double BufferedSeconds => _buffer.BufferedDuration.TotalSeconds;

		public Fixture(bool readFully = false, MicLeveler? leveler = null, int nativeRate = 48000, int nativeChannels = 2, bool nativePcm16 = false)
		{
			_nativePcm16 = nativePcm16;
			_buffer = new BufferedWaveProvider(nativePcm16 ? new WaveFormat(nativeRate, 16, nativeChannels) : WaveFormat.CreateIeeeFloatWaveFormat(nativeRate, nativeChannels))
			{
				ReadFully = readFully,
				BufferDuration = TimeSpan.FromSeconds(4.0)
			};
			Sampler = new AudioLatencySampleProvider(AudioCaptureService.ToPipeFormat(_buffer.ToSampleProvider()));
			_source = new AudioCaptureService.Source
			{
				Pipe = null,
				IsLoopback = false,
				Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzs(),
				BoundDeviceId = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzs(),
				Buffer = _buffer,
				Sampler = Sampler,
				Leveler = leveler,
				TrimWinTicks = DateTime.UtcNow.Ticks
			};
		}

		public void Append(float[] pcm)
		{
			byte[] array2;
			if (_nativePcm16)
			{
				short[] array = new short[pcm.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = (short)Math.Clamp(Math.Round((double)pcm[i] * 32768.0), -32768.0, 32767.0);
				}
				array2 = new byte[array.Length * 2];
				Buffer.BlockCopy(array, 0, array2, 0, array2.Length);
			}
			else
			{
				array2 = new byte[pcm.Length * 4];
				Buffer.BlockCopy(pcm, 0, array2, 0, array2.Length);
			}
			_buffer.AddSamples(array2, 0, array2.Length);
		}

		public void SetMinimum(double value)
		{
			_source.MinBackSec = value;
		}

		public void ExpireWindow()
		{
			_source.TrimWinTicks = DateTime.UtcNow.AddSeconds(-11.0).Ticks;
		}

		public float[] Read(int frames, bool process = true)
		{
			float[] array = new float[frames * 2];
			Array.Fill(array, 99f);
			lock (_source.Gate)
			{
				int num = AudioCaptureService.ReadPacedSamples(_source, array, array.Length);
				if (num != array.Length)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzT());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
					defaultInterpolatedStringHandler.AppendFormatted(array.Length);
					throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				if (process)
				{
					AudioCaptureService.ProcessPacedSamples(_source, array, num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzs());
				}
			}
			return array;
		}
	}

	private const int Rate = 48000;

	private const int Channels = 2;

	private const int FadeFrames = 240;

	public static int Run()
	{
		int failed = 0;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brg(), delegate
		{
			Fixture fixture11 = new Fixture();
			bool flag11 = true;
			int num18 = 0;
			int[] array30 = new int[6] { 1, 7, 240, 960, 3, 481 };
			foreach (int num20 in array30)
			{
				fixture11.Append(Tone(num18, num20));
				float[] array31 = fixture11.Read(num20);
				flag11 &= BitsEqual(array31, Tone(num18, num20)) && fixture11.ValidSamples == array31.Length;
				flag11 &= !fixture11.Refill && !fixture11.UnderrunRefill;
				num18 += num20;
			}
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brg(), flag11, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzt());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrH(), delegate
		{
			Fixture fixture10 = new Fixture(readFully: true);
			fixture10.Append(Tone(0, 960));
			float[] array28 = fixture10.Read(1200, process: false);
			fixture10.Append(Tone(960, 960));
			float[] array29 = fixture10.Read(960, process: false);
			float num16 = Math.Abs(array28[1918] - array28[1920]);
			float num17 = Math.Abs(array28[^2] - array29[0]);
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrH(), num16 > 0.23f && num17 > 0.23f && MaxStep(Tone(0, 1920)) < 0.005f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzU());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brh(), delegate
		{
			Fixture fixture9 = new Fixture();
			fixture9.Append(Tone(0, 960));
			float[] array27 = fixture9.Read(1200, process: false);
			bool flag10 = true;
			for (int num15 = 1920; num15 < array27.Length; num15++)
			{
				flag10 &= array27[num15] == 0f;
			}
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brh(), array27.Length == 2400 && fixture9.ValidSamples == 1920 && flag10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzu());
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzV(), fixture9.Refill && fixture9.UnderrunRefill, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzv());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrI(), delegate
		{
			Fixture fixture7 = new Fixture();
			fixture7.Append(Tone(0, 1920));
			bool flag9 = !AudioCaptureService.HasRefillCushion(fixture7.BufferedSeconds, 960);
			fixture7.Append(Tone(1920, 912));
			flag9 &= !AudioCaptureService.HasRefillCushion(fixture7.BufferedSeconds, 960);
			fixture7.Append(Tone(2832, 48));
			flag9 &= AudioCaptureService.HasRefillCushion(fixture7.BufferedSeconds, 960);
			fixture7.Read(960, process: false);
			flag9 &= Math.Abs(fixture7.BufferedSeconds - 0.04) < 1E-12 && fixture7.ValidSamples == 1920;
			Fixture fixture8 = new Fixture();
			fixture8.Append(Tone(0, 13872));
			flag9 &= !AudioCaptureService.HasRefillCushion(fixture8.BufferedSeconds, 12000);
			fixture8.Append(Tone(13872, 48));
			flag9 &= AudioCaptureService.HasRefillCushion(fixture8.BufferedSeconds, 12000);
			fixture8.Read(12000, process: false);
			flag9 &= Math.Abs(fixture8.BufferedSeconds - 0.04) < 1E-12 && fixture8.ValidSamples == 24000;
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrI(), flag9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzW());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bri(), delegate
		{
			Fixture fixture6 = new Fixture();
			fixture6.SetMinimum(0.125);
			fixture6.ExpireWindow();
			fixture6.Append(Tone(0, 3));
			fixture6.Read(960, process: false);
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bri(), double.IsPositiveInfinity(fixture6.Minimum) && fixture6.Sampler.PendingFrames == 0.0 && fixture6.ValidSamples == 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzw());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrJ(), delegate
		{
			Fixture fixture5 = new Fixture();
			fixture5.Append(new float[1920]);
			float[] array26 = fixture5.Read(960);
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrJ(), fixture5.ValidSamples == array26.Length && !fixture5.Refill && !fixture5.UnderrunRefill && AllZero(array26), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzX());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brj(), delegate
		{
			Fixture fixture4 = new Fixture();
			fixture4.Append(Tone(0, 960));
			float[] array23 = fixture4.Read(1200);
			fixture4.Append(Tone(960, 960));
			float[] array24 = fixture4.Read(960);
			float[] pcm = Join(array23, array24);
			bool flag7 = BitsEqual(array24.AsSpan(480), Tone(1200, 720));
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brj(), MaxStep(pcm) < 0.02f && array23[1918] == 0f && array23[1919] == 0f && array24[0] == 0f && array24[1] == 0f && flag7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzx());
			bool flag8 = true;
			float[] array25 = Tone(0, 960);
			for (int num13 = 720; num13 < 959; num13++)
			{
				int num14 = num13 * 2;
				if (Math.Abs(array25[num14]) > 0.01f && Math.Abs(array25[num14 + 1]) > 0.01f)
				{
					flag8 &= Math.Abs(array23[num14] / array25[num14] - array23[num14 + 1] / array25[num14 + 1]) < 1E-05f;
				}
			}
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzY(), flag8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzy());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrK(), delegate
		{
			bool flag6 = true;
			int[] array18 = new int[2] { 0, 1 };
			foreach (int num10 in array18)
			{
				Fixture fixture3 = new Fixture();
				fixture3.Append(Tone(0, 960, num10));
				float[] array19 = fixture3.Read(1200);
				fixture3.Append(Tone(960, 960, num10));
				float[] array20 = fixture3.Read(960);
				float num11 = 0f;
				float[][] array21 = new float[2][] { array19, array20 };
				foreach (float[] array22 in array21)
				{
					for (int num12 = 0; num12 < array22.Length / 2; num12++)
					{
						flag6 &= array22[num12 * 2 + num10] == 0f;
						num11 = Math.Max(num11, Math.Abs(array22[num12 * 2 + 1 - num10]));
					}
				}
				flag6 = flag6 && num11 > 0.1f;
			}
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrK(), flag6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzZ());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brk(), delegate
		{
			AudioGapSmoother audioGapSmoother2 = new AudioGapSmoother(2);
			float[] array12 = Tone(0, 1);
			audioGapSmoother2.Process(array12, array12.Length, array12.Length);
			float[] array13 = new float[4];
			Array.Copy(Tone(1, 1), array13, 2);
			audioGapSmoother2.Process(array13, array13.Length, 2);
			List<float> list2 = new List<float>();
			list2.AddRange(array12);
			list2.AddRange(array13);
			int[] array14 = new int[5] { 1, 3, 7, 19, 43 };
			int num6 = 251;
			int num7 = 0;
			bool flag4 = true;
			while (num6 > 0)
			{
				int num8 = Math.Min(num6, array14[num7++ % array14.Length]);
				float[] array15 = new float[num8 * 2];
				audioGapSmoother2.Process(array15, array15.Length, 0);
				list2.AddRange(array15);
				num6 -= num8;
				if (num6 == 0)
				{
					flag4 = AllZero(array15);
				}
			}
			int l = 0;
			List<float> list3 = new List<float>();
			int num9;
			for (; l < 271; l += num9)
			{
				num9 = Math.Min(271 - l, array14[num7++ % array14.Length]);
				float[] array16 = Tone(2 + l, num9);
				audioGapSmoother2.Process(array16, array16.Length, array16.Length);
				list3.AddRange(array16);
				list2.AddRange(array16);
			}
			float[] array17 = list3.ToArray();
			bool flag5 = BitsEqual(array17.AsSpan(480), Tone(242, 31));
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brk(), flag4 && flag5 && array17[0] == 0f && array17[1] == 0f && MaxStep(list2.ToArray()) < 0.02f && list2.Count == 1050, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzz());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrL(), delegate
		{
			AudioGapSmoother audioGapSmoother = new AudioGapSmoother(2);
			float[] array9 = Tone(0, 37);
			audioGapSmoother.Process(array9, array9.Length, array9.Length);
			float[] array10 = new float[2];
			audioGapSmoother.Process(array10, array10.Length, 0);
			float[] array11 = Tone(37, 257);
			audioGapSmoother.Process(array11, array11.Length, array11.Length);
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrL(), MaxStep(Join(Join(array9, array10), array11)) < 0.02f && BitsEqual(array11.AsSpan(480), Tone(277, 17)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAA());
		});
		(int, int)[] array = new(int, int)[3]
		{
			(16000, 1),
			(44100, 1),
			(96000, 2)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(int Rate, int Channels) native = array[i];
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brl());
			defaultInterpolatedStringHandler.AppendFormatted(native.Rate);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrM());
			defaultInterpolatedStringHandler.AppendFormatted(native.Channels);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brm());
			string name3 = defaultInterpolatedStringHandler.ToStringAndClear();
			Check(name3, delegate
			{
				Fixture fixture2 = new Fixture(readFully: false, null, native.Rate, native.Channels, native.Rate == 16000);
				int num = native.Rate / 100;
				fixture2.Append(NativeTone(0, num, native.Rate, native.Channels));
				float[] array5 = fixture2.Read(960);
				bool flag = fixture2.ValidSamples > 0 && fixture2.ValidSamples < array5.Length && fixture2.Refill && fixture2.UnderrunRefill;
				int num2 = native.Rate * 6 / 100;
				fixture2.Append(NativeTone(num, num2, native.Rate, native.Channels));
				num += num2;
				float[] array6 = fixture2.Read(960);
				bool flag2 = fixture2.ValidSamples == array6.Length;
				List<float> list = new List<float>();
				list.AddRange(array5);
				list.AddRange(array6);
				for (int j = 0; j < 4; j++)
				{
					int num3 = native.Rate / 50;
					fixture2.Append(NativeTone(num, num3, native.Rate, native.Channels));
					num += num3;
					float[] array7 = fixture2.Read(960);
					flag2 &= fixture2.ValidSamples == array7.Length && AudioCaptureService.PeakAbs(array7, array7.Length) > 0.05f;
					list.AddRange(array7);
				}
				float[] array8 = list.ToArray();
				bool flag3 = true;
				float num4 = 0f;
				for (int k = 0; k < array8.Length; k += 2)
				{
					float num5 = Math.Abs(array8[k] - array8[k + 1]);
					if (native.Channels == 1)
					{
						flag3 = flag3 && num5 < 1E-06f;
					}
					num4 = Math.Max(num4, num5);
				}
				if (native.Channels == 2)
				{
					flag3 = flag3 && num4 > 0.1f;
				}
				Result(name3, flag && flag2 && flag3 && Array.TrueForAll(array8, float.IsFinite) && MaxStep(array8) < 0.02f && array8.Length == 11520, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAB());
			});
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrN(), delegate
		{
			float micGain = AudioCaptureService.Mix.MicGain;
			bool micGate = AudioCaptureService.Mix.MicGate;
			try
			{
				AudioCaptureService.Mix.MicGain = 0.5f;
				AudioCaptureService.Mix.MicGate = false;
				Fixture fixture = new Fixture(readFully: false, new MicLeveler());
				float[] array2 = new float[1920];
				Array.Fill(array2, 0.2f);
				fixture.Append(array2);
				float[] array3 = fixture.Read(960);
				float[] array4 = fixture.Read(245);
				Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrN(), Math.Abs(array3[^1] - 0.1f) < 1E-06f && Math.Abs(array4[0] - array3[^2]) < 0.002f && MaxStep(Join(array3, array4)) < 0.002f && array4[^1] == 0f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAa());
			}
			finally
			{
				AudioCaptureService.Mix.MicGain = micGain;
				AudioCaptureService.Mix.MicGate = micGate;
			}
		});
		return failed;
		void Check(string name2, Action test)
		{
			try
			{
				test();
			}
			catch (Exception ex)
			{
				Result(name2, ok: false, ex.GetBaseException().GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.GetBaseException().Message);
			}
		}
		void Result(string value, bool ok, string detail)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler2.AppendFormatted<string>(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler2.AppendFormatted<string>(value, -34);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler2.AppendFormatted(detail);
			Console.WriteLine(defaultInterpolatedStringHandler2.ToStringAndClear());
			if (!ok)
			{
				failed++;
			}
		}
	}

	private static float[] Tone(int startFrame, int frames, int silentChannel = -1)
	{
		float[] array = new float[frames * 2];
		for (int i = 0; i < frames; i++)
		{
			double num = (double)(startFrame + i) / 48000.0;
			array[i * 2] = ((silentChannel == 0) ? 0f : ((float)(0.25 * Math.Cos(Math.PI * 246.0 * num))));
			array[i * 2 + 1] = ((silentChannel == 1) ? 0f : ((float)(0.15 * Math.Cos(Math.PI * 422.0 * num + 0.73))));
		}
		return array;
	}

	private static float[] NativeTone(int startFrame, int frames, int nativeRate, int nativeChannels)
	{
		float[] array = new float[frames * nativeChannels];
		for (int i = 0; i < frames; i++)
		{
			double num = (double)(startFrame + i) / (double)nativeRate;
			array[i * nativeChannels] = (float)(0.25 * Math.Sin(Math.PI * 246.0 * num));
			if (nativeChannels == 2)
			{
				array[i * nativeChannels + 1] = (float)(0.15 * Math.Sin(Math.PI * 422.0 * num));
			}
		}
		return array;
	}

	private static bool BitsEqual(ReadOnlySpan<float> actual, ReadOnlySpan<float> expected)
	{
		if (actual.Length != expected.Length)
		{
			return false;
		}
		for (int i = 0; i < actual.Length; i++)
		{
			if (BitConverter.SingleToInt32Bits(actual[i]) != BitConverter.SingleToInt32Bits(expected[i]))
			{
				return false;
			}
		}
		return true;
	}

	private static bool AllZero(float[] pcm)
	{
		return Array.TrueForAll(pcm, (float sample) => sample == 0f);
	}

	private static float MaxStep(float[] pcm)
	{
		float num = 0f;
		for (int i = 2; i < pcm.Length; i++)
		{
			num = Math.Max(num, Math.Abs(pcm[i] - pcm[i - 2]));
		}
		return num;
	}

	private static float[] Join(float[] before, float[] after)
	{
		float[] array = new float[before.Length + after.Length];
		Array.Copy(before, array, before.Length);
		Array.Copy(after, 0, array, before.Length, after.Length);
		return array;
	}
}
