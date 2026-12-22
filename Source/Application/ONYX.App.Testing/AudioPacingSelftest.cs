using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using NAudio.Wave;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class AudioPacingSelftest
{
	private sealed class Fixture
	{
		private static readonly Type SourceType = typeof(AudioCaptureService).GetNestedType(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzq(), BindingFlags.NonPublic);

		private static readonly MethodInfo ReadMethod = typeof(AudioCaptureService).GetMethod(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzR(), BindingFlags.Static | BindingFlags.NonPublic);

		private static readonly FieldInfo WindowField = SourceType.GetField(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzr());

		private static readonly FieldInfo MinimumField = SourceType.GetField(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzS());

		private readonly object _source;

		private readonly object _gate;

		private readonly BufferedWaveProvider _buffer;

		private int _nextFrame;

		public AudioLatencySampleProvider Sampler { get; }

		public int BufferedFrames => _buffer.BufferedBytes / 8;

		public double LogicalFrames => (double)BufferedFrames + Sampler.PendingFrames;

		public double MinimumBacklog => (double)MinimumField.GetValue(_source);

		public Fixture(int initialFrames)
		{
			_buffer = new BufferedWaveProvider(WaveFormat.CreateIeeeFloatWaveFormat(48000, 2))
			{
				ReadFully = true,
				BufferDuration = TimeSpan.FromSeconds(4.0)
			};
			Sampler = new AudioLatencySampleProvider(_buffer.ToSampleProvider());
			_source = Activator.CreateInstance(SourceType, nonPublic: true);
			SourceType.GetField(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzo()).SetValue(_source, _buffer);
			SourceType.GetField(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzP()).SetValue(_source, Sampler);
			SourceType.GetField(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fzp()).SetValue(_source, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FzQ());
			_gate = SourceType.GetField(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSA()).GetValue(_source);
			WindowField.SetValue(_source, DateTime.UtcNow.Ticks);
			Append(initialFrames);
		}

		public void Append(int frames)
		{
			float[] array = new float[frames * 2];
			for (int i = 0; i < frames; i++)
			{
				array[i * 2 + 1] = 0f - (array[i * 2] = Sample(_nextFrame++));
			}
			byte[] array2 = new byte[array.Length * 4];
			Buffer.BlockCopy(array, 0, array2, 0, array2.Length);
			_buffer.AddSamples(array2, 0, array2.Length);
		}

		public void ExpireWindow()
		{
			WindowField.SetValue(_source, DateTime.UtcNow.AddSeconds(-11.0).Ticks);
		}

		public int Read(float[] output, int count)
		{
			lock (_gate)
			{
				return (int)ReadMethod.Invoke(null, new object[3] { _source, output, count });
			}
		}
	}

	private const int Rate = 48000;

	private const int Channels = 2;

	private const int TickFrames = 960;

	public static int Run()
	{
		int failed = 0;
		Fixture fixture = new Fixture(1920);
		float[] array = new float[1920];
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		for (int i = 0; i < 24; i++)
		{
			fixture.Append(960);
			fixture.ExpireWindow();
			flag &= fixture.Read(array, array.Length) == array.Length;
			for (int j = 0; j < 960; j++)
			{
				flag2 &= Near(array[j * 2], Sample(i * 960 + j)) && Near(array[j * 2 + 1], 0f - Sample(i * 960 + j));
			}
			flag3 &= fixture.BufferedFrames == 1920 && fixture.Sampler.PendingFrames == 0.0;
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqR(), flag3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqr());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqS(), flag && flag2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqs());
		Fixture fixture2 = new Fixture(3360);
		fixture2.Append(960);
		fixture2.ExpireWindow();
		int num = fixture2.Read(array, array.Length);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqT(), num == array.Length && fixture2.Sampler.PendingFrames == 240.0 && NearFrames(fixture2.LogicalFrames, 2880.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqt());
		fixture2.Append(960);
		bool flag4 = fixture2.Read(array, array.Length) == array.Length;
		for (int k = 0; k < 960; k++)
		{
			float num2 = Sample(1440 + k);
			if (k < 240)
			{
				float num3 = Sample(960 + k);
				float num4 = (float)k / 239f;
				num2 = num3 + (num2 - num3) * num4;
			}
			flag4 &= Near(array[k * 2], num2) && Near(array[k * 2 + 1], 0f - num2);
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqU(), flag4 && fixture2.Sampler.PendingFrames == 0.0 && NearFrames(fixture2.LogicalFrames, 2880.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqu());
		Fixture fixture3 = new Fixture(3360);
		fixture3.Append(960);
		fixture3.ExpireWindow();
		fixture3.Read(array, array.Length);
		float[] array2 = new float[2];
		int num5 = fixture3.Read(array2, array2.Length);
		double num6 = fixture3.LogicalFrames / 48000.0;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqV(), num5 == 2 && fixture3.Sampler.PendingFrames == 239.0 && Math.Abs(fixture3.MinimumBacklog - num6) < 1E-12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqv());
		return failed;
		void Check(string name, bool ok, string detail)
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

	private static float Sample(int frame)
	{
		return (float)frame / 100000f;
	}

	private static bool Near(float actual, float expected)
	{
		return Math.Abs(actual - expected) < 1E-06f;
	}

	private static bool NearFrames(double actual, double expected)
	{
		return Math.Abs(actual - expected) < 1E-09;
	}
}
