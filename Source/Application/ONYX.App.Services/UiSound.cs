using System;
using System.IO;
using System.Media;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class UiSound
{
	private readonly record struct Tone(double At, double Freq, double Dur, double Amp, double Harm2, double Tau)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnY());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gny());
			builder.Append(At.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnZ());
			builder.Append(Freq.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lm());
			builder.Append(Dur.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnz());
			builder.Append(Amp.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GOA());
			builder.Append(Harm2.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GOa());
			builder.Append(Tau.ToString());
			return true;
		}
	}

	private const int SampleRate = 48000;

	private const double AttackSec = 0.004;

	private const double FadeSec = 0.004;

	private static readonly Tone[] Saved = new Tone[3]
	{
		new Tone(0.0, 659.25, 0.09, 0.3, 0.14, 0.04),
		new Tone(0.048, 880.0, 0.09, 0.32, 0.12, 0.04),
		new Tone(0.096, 1318.51, 0.26, 0.36, 0.1, 0.12)
	};

	private static readonly Tone[] Failed = new Tone[2]
	{
		new Tone(0.0, 587.33, 0.12, 0.32, 0.18, 0.06),
		new Tone(0.07, 440.0, 0.3, 0.34, 0.18, 0.13)
	};

	private static byte[]? _savedWav;

	private static byte[]? _failedWav;

	public static void PlaySaved()
	{
		Play(ref _savedWav, Saved);
	}

	public static void PlayFailed()
	{
		Play(ref _failedWav, Failed);
	}

	private static void Play(ref byte[]? cache, Tone[] tones)
	{
		try
		{
			if (cache == null)
			{
				cache = BuildWav(tones, 0.55);
			}
			new SoundPlayer(new MemoryStream(cache, writable: false)).Play();
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErN() + ex.GetType().Name);
		}
	}

	private static byte[] BuildWav(Tone[] tones, double totalSec)
	{
		int num = (int)(48000.0 * totalSec);
		float[] array = new float[num];
		for (int i = 0; i < tones.Length; i++)
		{
			Tone tone = tones[i];
			int num2 = (int)(tone.At * 48000.0);
			int num3 = (int)(tone.Dur * 48000.0);
			double num4 = tone.Amp / (1.0 + tone.Harm2);
			for (int j = 0; j < num3; j++)
			{
				int num5 = num2 + j;
				if (num5 >= 0 && num5 < num)
				{
					double num6 = (double)j / 48000.0;
					double num7 = Math.Exp((0.0 - num6) / tone.Tau);
					if (num6 < 0.004)
					{
						num7 *= num6 / 0.004;
					}
					double num8 = (double)(num3 - j) / 48000.0;
					if (num8 < 0.004)
					{
						num7 *= num8 / 0.004;
					}
					array[num5] += (float)(num4 * num7 * (Math.Sin(Math.PI * 2.0 * tone.Freq * num6) + tone.Harm2 * Math.Sin(Math.PI * 4.0 * tone.Freq * num6)));
				}
			}
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		int num9 = num * 2;
		binaryWriter.Write("RIFF"u8.ToArray());
		binaryWriter.Write(36 + num9);
		binaryWriter.Write("WAVE"u8.ToArray());
		binaryWriter.Write("fmt "u8.ToArray());
		binaryWriter.Write(16);
		binaryWriter.Write((short)1);
		binaryWriter.Write((short)1);
		binaryWriter.Write(48000);
		binaryWriter.Write(96000);
		binaryWriter.Write((short)2);
		binaryWriter.Write((short)16);
		binaryWriter.Write("data"u8.ToArray());
		binaryWriter.Write(num9);
		float[] array2 = array;
		foreach (float value in array2)
		{
			binaryWriter.Write((short)(Math.Clamp(value, -1f, 1f) * 32767f));
		}
		binaryWriter.Flush();
		return memoryStream.ToArray();
	}
}
