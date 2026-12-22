using System;
using System.Collections.Concurrent;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class MicLeveler
{
	internal const double TargetDb = -23.0;

	internal const double MinGainDb = -15.0;

	internal const double MaxGainDb = 24.0;

	internal const double UpDbPerSec = 10.0;

	internal const double DownDbPerSec = 12.0;

	internal const double SpeechAboveFloorDb = 12.0;

	internal const double SpeechMinDb = -65.0;

	internal const double FloorRiseDbPerSec = 3.0;

	internal const double SpeechTauSec = 1.5;

	internal const float Ceiling = 0.891f;

	internal const double LimiterReleaseSec = 0.2;

	internal const double GateOpenAboveFloorDb = 10.0;

	internal const double GateHoldSec = 0.35;

	internal const double GateDepthDb = -24.0;

	internal const double GateCloseDbPerSec = 60.0;

	internal const double GateGraceSec = 1.0;

	private const int Rate = 48000;

	private const int Chans = 2;

	private const int WinFrames = 480;

	private static readonly ConcurrentDictionary<string, double> LearnedGain = new ConcurrentDictionary<string, double>();

	private string _device = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private double _gainDb;

	private double _floorDb;

	private double _speechPow = -1.0;

	private float _lim = 1f;

	private float _lastApplied = 1f;

	private bool _autoLevel = true;

	private int _modeFadeFrames;

	private float _modeFadeFrom;

	private double _gateDb;

	private double _gateHold;

	private double _sinceBind;

	public double GainDb => _gainDb;

	public double GateDb => _gateDb;

	public double SpeechDb
	{
		get
		{
			if (!(_speechPow > 0.0))
			{
				return double.NegativeInfinity;
			}
			return 10.0 * Math.Log10(_speechPow);
		}
	}

	internal static void ForgetAll()
	{
		LearnedGain.Clear();
	}

	public void Process(float[] buf, int count, string deviceId, float userGain = 1f, bool gate = true, bool autoLevel = true)
	{
		userGain = Math.Clamp(userGain, 0f, 2f);
		if (deviceId != _device)
		{
			if (_device.Length > 0 && _autoLevel)
			{
				LearnedGain[_device] = _gainDb;
			}
			_device = deviceId ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			_gainDb = ((autoLevel && LearnedGain.TryGetValue(_device, out var value)) ? value : 0.0);
			_autoLevel = autoLevel;
			_modeFadeFrames = 0;
			_floorDb = 0.0;
			_speechPow = -1.0;
			_lim = 1f;
			_gateDb = 0.0;
			_gateHold = 0.0;
			_sinceBind = 0.0;
			_lastApplied = (float)Math.Pow(10.0, _gainDb / 20.0) * userGain;
		}
		if (_autoLevel != autoLevel)
		{
			_autoLevel = autoLevel;
			_gainDb = 0.0;
			_speechPow = -1.0;
			_lim = 1f;
			LearnedGain[_device] = 0.0;
			_modeFadeFrom = _lastApplied;
			_modeFadeFrames = 480;
		}
		int num = count / 2;
		for (int i = 0; i < num; i += 480)
		{
			int num2 = Math.Min(480, num - i);
			int num3 = i * 2;
			int num4 = num3 + num2 * 2;
			double num5 = (double)num2 / 48000.0;
			double num6 = 0.0;
			for (int j = num3; j < num4; j++)
			{
				num6 += (double)buf[j] * (double)buf[j];
			}
			double num7 = num6 / (double)(num4 - num3);
			double num8 = ((num7 > 1E-12) ? (10.0 * Math.Log10(num7)) : (-120.0));
			if (num8 < _floorDb)
			{
				_floorDb = num8;
			}
			else
			{
				_floorDb = Math.Min(num8, _floorDb + 3.0 * num5);
			}
			bool flag = num8 > -65.0 && num8 > _floorDb + 12.0;
			if (autoLevel && flag)
			{
				double num9 = num5 / 1.5;
				_speechPow = ((_speechPow < 0.0) ? num7 : (_speechPow + num9 * (num7 - _speechPow)));
				double num10 = Math.Clamp(-23.0 - 10.0 * Math.Log10(_speechPow), -15.0, 24.0);
				double num11 = ((num10 > _gainDb) ? Math.Min(num10 - _gainDb, 10.0 * num5) : (0.0 - Math.Min(_gainDb - num10, 12.0 * num5)));
				_gainDb += num11;
				LearnedGain[_device] = _gainDb;
			}
			_sinceBind += num5;
			if (!gate || num8 > _floorDb + 10.0 || _sinceBind < 1.0)
			{
				_gateHold = 0.35;
				_gateDb = 0.0;
			}
			else if (_gateHold > 0.0)
			{
				_gateHold -= num5;
			}
			else
			{
				_gateDb = Math.Max(-24.0, _gateDb - 60.0 * num5);
			}
			float num12 = (float)Math.Pow(10.0, ((autoLevel ? _gainDb : 0.0) + _gateDb) / 20.0) * userGain;
			float num13 = 0f;
			for (int k = num3; k < num4; k++)
			{
				float num14 = Math.Abs(buf[k]);
				if (num14 > num13)
				{
					num13 = num14;
				}
			}
			float num15 = ((autoLevel && num13 * num12 > 0.891f) ? (0.891f / (num13 * num12)) : 1f);
			if (num15 < _lim)
			{
				_lim = num15;
			}
			float num16 = num12 * _lim;
			float num17 = ((num16 < _lastApplied && num15 < 1f) ? num16 : _lastApplied);
			bool flag2 = _modeFadeFrames > 0;
			float num18 = num17;
			for (int l = 0; l < num2; l++)
			{
				float num19 = num17 + (num16 - num17) * ((float)(l + 1) / (float)num2);
				if (flag2)
				{
					num19 = ((_modeFadeFrames <= 1) ? num16 : (_modeFadeFrom + (num16 - _modeFadeFrom) * ((float)(480 - _modeFadeFrames + 1) / 480f)));
					if (_modeFadeFrames > 0)
					{
						_modeFadeFrames--;
					}
				}
				num18 = num19;
				int num20 = num3 + l * 2;
				float num21 = buf[num20] * num19;
				float num22 = buf[num20 + 1] * num19;
				buf[num20] = (autoLevel ? Math.Clamp(num21, -0.891f, 0.891f) : num21);
				buf[num20 + 1] = (autoLevel ? Math.Clamp(num22, -0.891f, 0.891f) : num22);
			}
			_lastApplied = ((_modeFadeFrames > 0) ? num18 : num16);
			if (_lim < 1f)
			{
				_lim = Math.Min(1f, _lim + (float)(num5 / 0.2) * (1f - _lim) + 0.0001f);
			}
		}
	}
}
