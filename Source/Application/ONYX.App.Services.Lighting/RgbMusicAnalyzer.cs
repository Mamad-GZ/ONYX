using System;
using NAudio.Dsp;
using ONYX.Rgb;

namespace ONYX.App.Services.Lighting;

public sealed class RgbMusicAnalyzer
{
	public const int N = 1024;

	public const int HopMs = 20;

	private const double SilenceRms = 0.001;

	private const double PeakDecay = 0.997;

	private const double Attack = 0.7;

	private const double Release = 0.18;

	private const double BeatDecay = 0.82;

	private readonly float[] _ring = new float[1024];

	private readonly Complex[] _fft = new Complex[1024];

	private readonly double[] _peak = new double[4];

	private readonly double[] _out = new double[4];

	private int _w;

	private int _sinceHop;

	private int _rate = 48000;

	private double _beat;

	private double _bassAvg;

	private double _bassPrev;

	private double _msSinceBeat = 1000.0;

	public RgbAudio Current { get; private set; }

	public bool Push(ReadOnlySpan<float> mono, int sampleRate)
	{
		if (sampleRate > 0)
		{
			_rate = sampleRate;
		}
		int num = Math.Max(1, _rate * 20 / 1000);
		bool result = false;
		ReadOnlySpan<float> readOnlySpan = mono;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			float num2 = readOnlySpan[i];
			_ring[_w] = (float.IsFinite(num2) ? num2 : 0f);
			_w = (_w + 1) % 1024;
			if (++_sinceHop >= num)
			{
				_sinceHop = 0;
				Analyze();
				result = true;
			}
		}
		return result;
	}

	private void Analyze()
	{
		double num = 0.0;
		for (int i = 0; i < 1024; i++)
		{
			float num2 = _ring[(_w + i) % 1024];
			num += (double)(num2 * num2);
			double num3 = 0.5 - 0.5 * Math.Cos(Math.PI * 2.0 * (double)i / 1023.0);
			_fft[i].X = (float)((double)num2 * num3);
			_fft[i].Y = 0f;
		}
		double num4 = Math.Sqrt(num / 1024.0);
		FastFourierTransform.FFT(forward: true, 10, _fft);
		double binHz = (double)_rate / 1024.0;
		double[] array = new double[4]
		{
			num4,
			Band(30.0, 150.0, binHz),
			Band(150.0, 2000.0, binHz),
			Band(2000.0, 10000.0, binHz)
		};
		bool flag = num4 < 0.001;
		for (int j = 0; j < 4; j++)
		{
			_peak[j] = Math.Max(array[j], _peak[j] * 0.997);
			double x = ((flag || _peak[j] <= 0.0) ? 0.0 : Math.Clamp(array[j] / _peak[j], 0.0, 1.0));
			x = Math.Pow(x, 1.4);
			_out[j] += (x - _out[j]) * ((x > _out[j]) ? 0.7 : 0.18);
		}
		_msSinceBeat += 20.0;
		double num5 = array[1];
		if (flag)
		{
			_beat = 0.0;
		}
		else if (_out[1] > 0.3 && num5 > _bassAvg * 1.5 && num5 > _bassPrev && _msSinceBeat >= 200.0)
		{
			_beat = 1.0;
			_msSinceBeat = 0.0;
		}
		else
		{
			_beat *= 0.82;
		}
		if (flag)
		{
			_bassAvg = 0.0;
		}
		else
		{
			_bassAvg += (num5 - _bassAvg) * 0.15;
		}
		_bassPrev = num5;
		Current = new RgbAudio(_out[0], _out[1], _out[2], _out[3], _beat);
	}

	private double Band(double lo, double hi, double binHz)
	{
		int num = Math.Max(1, (int)Math.Ceiling(lo / binHz));
		int num2 = Math.Min(511, (int)Math.Floor(hi / binHz));
		if (num2 < num)
		{
			return 0.0;
		}
		double num3 = 0.0;
		for (int i = num; i <= num2; i++)
		{
			num3 += (double)_fft[i].X * (double)_fft[i].X + (double)_fft[i].Y * (double)_fft[i].Y;
		}
		return Math.Sqrt(num3 / (double)(num2 - num + 1));
	}
}
