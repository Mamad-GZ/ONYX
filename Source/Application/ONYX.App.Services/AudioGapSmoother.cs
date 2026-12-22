using System;

namespace ONYX.App.Services;

internal sealed class AudioGapSmoother
{
	private const int FadeFrames = 240;

	private readonly int _channels;

	private readonly float[] _last;

	private readonly float[] _gapFrom;

	private readonly float[] _resumeFrom;

	private bool _inGap;

	private int _gapFadePos = 240;

	private int _resumeFadePos = 240;

	public AudioGapSmoother(int channels)
	{
		_channels = channels;
		_last = new float[channels];
		_gapFrom = new float[channels];
		_resumeFrom = new float[channels];
	}

	public void Process(float[] buffer, int count, int validSampleCount)
	{
		int num = count / _channels;
		if (num == 0)
		{
			return;
		}
		int num2 = Math.Clamp(validSampleCount / _channels, 0, num);
		if (_inGap && num2 > 0)
		{
			Array.Copy(_last, _resumeFrom, _channels);
			_resumeFadePos = 0;
		}
		int num3 = 0;
		while (num3 < num2 && _resumeFadePos < 240)
		{
			float num4 = (float)_resumeFadePos / 239f;
			for (int i = 0; i < _channels; i++)
			{
				int num5 = num3 * _channels + i;
				buffer[num5] = _resumeFrom[i] + (buffer[num5] - _resumeFrom[i]) * num4;
			}
			num3++;
			_resumeFadePos++;
		}
		if (num2 < num)
		{
			if (num2 >= 240)
			{
				for (int j = 0; j < 240; j++)
				{
					float num6 = 1f - (float)j / 239f;
					for (int k = 0; k < _channels; k++)
					{
						buffer[(num2 - 240 + j) * _channels + k] *= num6;
					}
				}
				_gapFadePos = 240;
			}
			else if (num2 > 0 || !_inGap)
			{
				if (num2 > 0)
				{
					Array.Copy(buffer, (num2 - 1) * _channels, _gapFrom, 0, _channels);
				}
				else
				{
					Array.Copy(_last, _gapFrom, _channels);
				}
				_gapFadePos = 0;
			}
			for (int l = num2; l < num; l++)
			{
				float num7 = ((_gapFadePos < 240) ? (1f - (float)_gapFadePos / 239f) : 0f);
				for (int m = 0; m < _channels; m++)
				{
					buffer[l * _channels + m] = _gapFrom[m] * num7;
				}
				if (_gapFadePos < 240)
				{
					_gapFadePos++;
				}
			}
			_inGap = true;
			_resumeFadePos = 240;
		}
		else
		{
			_inGap = false;
		}
		Array.Copy(buffer, (num - 1) * _channels, _last, 0, _channels);
	}
}
