using System;
using System.Runtime.CompilerServices;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class AudioManualLevelSelftest
{
	private const int Rate = 48000;

	private const int Channels = 2;

	private const int TickFrames = 960;

	private const int FadeFrames = 480;

	public static int Run()
	{
		int failed = 0;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bql(), delegate
		{
			float[] array38 = Tone(0, 192000, 0.98f);
			float[] array39 = (float[])array38.Clone();
			Process(new MicLeveler(), array39, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZy(), 1f, gate: false, autoLevel: false);
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bql(), BitsEqual(array39, array38), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZZ());
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZz(), AudioCaptureService.PeakAbs(array39, array39.Length) > 0.97f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzA());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqM(), delegate
		{
			float[] array36 = Talk(576000, 0.004f);
			float[] array37 = (float[])array36.Clone();
			MicLeveler micLeveler9 = new MicLeveler();
			Process(micLeveler9, array37, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fza(), 1f, gate: false, autoLevel: false);
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqM(), BitsEqual(array37, array36) && micLeveler9.GainDb == 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzB());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqm(), delegate
		{
			MicLeveler micLeveler7 = new MicLeveler();
			float[] pcm5 = Talk(384000, 0.004f);
			Process(micLeveler7, pcm5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzb(), 1f, gate: false, autoLevel: true);
			bool flag4 = micLeveler7.GainDb > 10.0;
			float[] array34 = Tone(0, 960, 0.04f);
			float[] array35 = (float[])array34.Clone();
			MicLeveler micLeveler8 = new MicLeveler();
			Process(micLeveler8, array35, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzb(), 1f, gate: false, autoLevel: false);
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqm(), flag4 && BitsEqual(array35, array34) && micLeveler8.GainDb == 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzC());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqN(), delegate
		{
			float[] array31 = Tone(0, 2880, 0.2f);
			(float, string)[] array32 = new(float, string)[2]
			{
				(0.5f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzc()),
				(2f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzD())
			};
			for (int k = 0; k < array32.Length; k++)
			{
				(float, string) tuple = array32[k];
				float[] array33 = (float[])array31.Clone();
				Process(new MicLeveler(), array33, tuple.Item2, tuple.Item1, gate: false, autoLevel: false);
				Result(tuple.Item2, HasScale(array33, array31, tuple.Item1), (tuple.Item1 == 0.5f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzd());
			}
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqn(), delegate
		{
			MicLeveler leveler = new MicLeveler();
			float[] array26 = Tone(0, 960, 0.1f);
			Process(leveler, array26, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fze(), 1f, gate: false, autoLevel: false);
			float[] array27 = Tone(960, 960, 0.1f);
			float[] array28 = (float[])array27.Clone();
			Process(leveler, array28, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fze(), 0.5f, gate: false, autoLevel: false);
			float[] array29 = Tone(1920, 960, 0.1f);
			float[] array30 = (float[])array29.Clone();
			Process(leveler, array30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fze(), 2f, gate: false, autoLevel: false);
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqn(), HasScale(array28, array27, 0.5f, 960) && HasScale(array30, array29, 2f, 960) && MaxStep(Join(Join(array26, array28), array30)) < 0.01f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzF());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqO(), delegate
		{
			float[] array22 = GateScene();
			float[] array23 = (float[])array22.Clone();
			float[] pcm4 = (float[])array22.Clone();
			Process(new MicLeveler(), array23, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzf(), 1f, gate: false, autoLevel: false);
			MicLeveler micLeveler6 = new MicLeveler();
			Process(micLeveler6, pcm4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzG(), 1f, gate: true, autoLevel: false);
			double num6 = 20.0 * Math.Log10(Rms(pcm4, 4.0, 5.0) / Rms(array22, 4.0, 5.0));
			double value = 20.0 * Math.Log10(Rms(pcm4, 1.7, 2.0) / Rms(array22, 1.7, 2.0));
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqO(), BitsEqual(array23, array22) && Math.Abs(num6 + 24.0) < 0.1 && Math.Abs(value) < 0.05 && micLeveler6.GainDb == 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzg());
			float[] array24 = Tone(288000, 960, 0.001f);
			float[] array25 = (float[])array24.Clone();
			Process(micLeveler6, array25, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzG(), 1f, gate: false, autoLevel: false);
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzH(), HasScale(array25, array24, 1f, 960), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzh());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqo(), delegate
		{
			MicLeveler micLeveler5 = new MicLeveler();
			float[] pcm3 = Talk(384000, 0.004f);
			Process(micLeveler5, pcm3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzI(), 1f, gate: false, autoLevel: true);
			float[] array18 = Tone(384000, 48000, 0.004f);
			Process(micLeveler5, array18, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzI(), 1f, gate: false, autoLevel: true);
			bool flag3 = micLeveler5.GainDb > 10.0;
			float[] array19 = Tone(432000, 960, 0.004f);
			float[] array20 = (float[])array19.Clone();
			Process(micLeveler5, array20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzI(), 1f, gate: false, autoLevel: false);
			float[] before = array18.AsSpan(array18.Length - 2).ToArray();
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqo(), flag3 && micLeveler5.GainDb == 0.0 && HasScale(array20, array19, 1f, 960) && MaxStep(Join(before, array20)) < 0.01f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzi());
			float[] array21 = Tone(432960, 960, 0.004f);
			float[] before2 = array20.AsSpan(array20.Length - 2).ToArray();
			Process(micLeveler5, array21, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzI(), 1f, gate: false, autoLevel: true);
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzJ(), micLeveler5.GainDb >= 0.0 && micLeveler5.GainDb <= 0.21 && MaxStep(Join(before2, array21)) < 0.01f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzj());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqP(), delegate
		{
			MicLeveler micLeveler4 = new MicLeveler();
			float[] pcm2 = Talk(384000, 0.004f);
			Process(micLeveler4, pcm2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzK(), 1f, gate: false, autoLevel: true);
			float[] array12 = Tone(384000, 48000, 0.004f);
			Process(micLeveler4, array12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzK(), 1f, gate: false, autoLevel: true);
			bool flag2 = micLeveler4.GainDb > 10.0;
			float[] array13 = Tone(432000, 521, 0.004f);
			float[] array14 = new float[array13.Length];
			int[] array15 = new int[6] { 1, 3, 7, 19, 43, 100 };
			int j = 0;
			int num4 = 0;
			int num5;
			for (; j < array13.Length / 2; j += num5)
			{
				num5 = Math.Min(array15[num4++ % array15.Length], array13.Length / 2 - j);
				float[] array16 = array13.AsSpan(j * 2, num5 * 2).ToArray();
				micLeveler4.Process(array16, array16.Length, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzK(), 1f, gate: false, autoLevel: false);
				Array.Copy(array16, 0, array14, j * 2, array16.Length);
			}
			float[] array17 = array12.AsSpan(array12.Length - 2).ToArray();
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqP(), flag2 && Math.Abs(array14[0] - array17[0]) < 0.001f && HasScale(array14, array13, 1f, 960) && MaxStep(Join(array17, array14)) < 0.01f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzk());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqp(), delegate
		{
			MicLeveler micLeveler3 = new MicLeveler();
			float[] pcm = Talk(384000, 0.004f);
			Process(micLeveler3, pcm, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzL(), 1f, gate: false, autoLevel: true);
			bool num2 = micLeveler3.GainDb > 10.0;
			float[] array8 = Tone(0, 960, 0.98f);
			Process(micLeveler3, array8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzL(), 1f, gate: false, autoLevel: true);
			float num3 = AudioCaptureService.PeakAbs(array8, array8.Length);
			bool flag = num2 && Math.Abs(num3 - 0.891f) < 0.0001f;
			float[] array9 = Tone(960, 960, 0.98f);
			float[] array10 = (float[])array9.Clone();
			Process(micLeveler3, array10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzL(), 1f, gate: false, autoLevel: false);
			float[] array11 = array10.AsSpan(960).ToArray();
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqp(), flag && micLeveler3.GainDb == 0.0 && HasScale(array10, array9, 1f, 960) && AudioCaptureService.PeakAbs(array11, array11.Length) > 0.97f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzl());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqQ(), delegate
		{
			float[] array3 = Talk(192000, 0.01f);
			float[] array4 = (float[])array3.Clone();
			float[] array5 = (float[])array3.Clone();
			MicLeveler micLeveler = new MicLeveler();
			MicLeveler micLeveler2 = new MicLeveler();
			float[] array6 = new float[1920];
			float[] array7 = new float[1920];
			for (int i = 0; i < array3.Length; i += 1920)
			{
				int num = Math.Min(1920, array3.Length - i);
				Array.Copy(array4, i, array6, 0, num);
				Array.Copy(array5, i, array7, 0, num);
				micLeveler.Process(array6, num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzM(), 1f, gate: false);
				micLeveler2.Process(array7, num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzm(), 1f, gate: false);
				Array.Copy(array6, 0, array4, i, num);
				Array.Copy(array7, 0, array5, i, num);
			}
			Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqQ(), BitsEqual(array4, array5) && micLeveler.GainDb > 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzN());
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqq(), delegate
		{
			bool micAutoLevel = AudioCaptureService.Mix.MicAutoLevel;
			bool micGate = AudioCaptureService.Mix.MicGate;
			float micGain = AudioCaptureService.Mix.MicGain;
			try
			{
				AudioCaptureService.Mix.MicAutoLevel = false;
				AudioCaptureService.Mix.MicGate = false;
				AudioCaptureService.Mix.MicGain = 1f;
				float[] array = Tone(0, 960, 0.98f);
				float[] array2 = (float[])array.Clone();
				AudioCaptureService.Source source = new AudioCaptureService.Source
				{
					Pipe = null,
					IsLoopback = false,
					Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzn(),
					BoundDeviceId = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzn(),
					Leveler = new MicLeveler(),
					LastReadSamples = array2.Length
				};
				AudioCaptureService.ProcessPacedSamples(source, array2, array2.Length, source.BoundDeviceId);
				Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqq(), BitsEqual(array2, array), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzO());
			}
			finally
			{
				AudioCaptureService.Mix.MicAutoLevel = micAutoLevel;
				AudioCaptureService.Mix.MicGate = micGate;
				AudioCaptureService.Mix.MicGain = micGain;
			}
		});
		return failed;
		void Check(string name, Action test)
		{
			try
			{
				test();
			}
			catch (Exception ex)
			{
				Result(name, ok: false, ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
			}
		}
		void Result(string name, bool ok, string detail)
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
				failed++;
			}
		}
	}

	private static void Process(MicLeveler leveler, float[] pcm, string device, float gain, bool gate, bool autoLevel)
	{
		float[] array = new float[1920];
		for (int i = 0; i < pcm.Length; i += array.Length)
		{
			int num = Math.Min(array.Length, pcm.Length - i);
			Array.Copy(pcm, i, array, 0, num);
			leveler.Process(array, num, device, gain, gate, autoLevel);
			Array.Copy(array, 0, pcm, i, num);
		}
	}

	private static float[] Tone(int startFrame, int frames, float amplitude)
	{
		float[] array = new float[frames * 2];
		for (int i = 0; i < frames; i++)
		{
			double num = (double)(startFrame + i) / 48000.0;
			array[i * 2] = amplitude * (float)Math.Cos(Math.PI * 246.0 * num);
			array[i * 2 + 1] = amplitude * 0.6f * (float)Math.Cos(Math.PI * 422.0 * num + 0.7);
		}
		return array;
	}

	private static float[] Talk(int frames, float amplitude)
	{
		float[] array = Tone(0, frames, amplitude);
		Random random = new Random(69);
		for (int i = 0; i < frames; i++)
		{
			bool flag = i % 24000 < 14400;
			float num = (float)((random.NextDouble() * 2.0 - 1.0) * 1E-05);
			for (int j = 0; j < 2; j++)
			{
				array[i * 2 + j] = (flag ? array[i * 2 + j] : 0f) + num;
			}
		}
		return array;
	}

	private static float[] GateScene()
	{
		float[] array = Tone(0, 288000, 0.12f);
		Random random = new Random(73);
		for (int i = 0; i < array.Length / 2; i++)
		{
			bool flag = (double)i >= 57600.0 && (double)i < 105600.00000000001;
			float num = (float)((random.NextDouble() * 2.0 - 1.0) * 0.0001);
			for (int j = 0; j < 2; j++)
			{
				array[i * 2 + j] = (flag ? array[i * 2 + j] : 0f) + num;
			}
		}
		return array;
	}

	private static bool BitsEqual(float[] actual, float[] expected)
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

	private static bool HasScale(float[] actual, float[] expected, float gain, int start = 0)
	{
		if (actual.Length != expected.Length)
		{
			return false;
		}
		for (int i = start; i < actual.Length; i++)
		{
			if (Math.Abs(actual[i] - expected[i] * gain) > 1E-07f)
			{
				return false;
			}
		}
		return true;
	}

	private static double Rms(float[] pcm, double startSec, double endSec)
	{
		int num = (int)(startSec * 48000.0) * 2;
		int num2 = (int)(endSec * 48000.0) * 2;
		double num3 = 0.0;
		for (int i = num; i < num2; i++)
		{
			num3 += (double)pcm[i] * (double)pcm[i];
		}
		return Math.Sqrt(num3 / (double)(num2 - num));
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
