using System;
using NAudio.Wave;

namespace ONYX.App.Services;

internal sealed class AudioLatencySampleProvider : ISampleProvider
{
	internal const int FadeFrames = 240;

	private readonly ISampleProvider _source;

	private readonly int _channels;

	private readonly float[] _scratch;

	private float[] _transition = Array.Empty<float>();

	private int _transitionOffset;

	public WaveFormat WaveFormat => _source.WaveFormat;

	internal double PendingFrames => (double)(_transition.Length - _transitionOffset) / (double)_channels;

	public AudioLatencySampleProvider(ISampleProvider source)
	{
		_source = source;
		_channels = source.WaveFormat.Channels;
		_scratch = new float[2048 * _channels];
	}

	public int Read(float[] buffer, int offset, int count)
	{
		int num = Math.Min(count, _transition.Length - _transitionOffset);
		if (num > 0)
		{
			Array.Copy(_transition, _transitionOffset, buffer, offset, num);
			_transitionOffset += num;
		}
		if (num != count)
		{
			return num + _source.Read(buffer, offset + num, count - num);
		}
		return num;
	}

	internal void DiscardFrames(int frames)
	{
		if (frames <= 0)
		{
			return;
		}
		int num = Math.Min(240, frames);
		float[] array = new float[num * _channels];
		float[] array2 = new float[array.Length];
		ReadFully(array, array.Length);
		int num2 = frames - num;
		while (num2 > 0)
		{
			int num3 = Math.Min(num2, _scratch.Length / _channels);
			ReadFully(_scratch, num3 * _channels);
			num2 -= num3;
		}
		ReadFully(array2, array2.Length);
		for (int i = 0; i < num; i++)
		{
			float num4 = ((num == 1) ? 1f : ((float)i / (float)(num - 1)));
			for (int j = 0; j < _channels; j++)
			{
				int num5 = i * _channels + j;
				array[num5] += (array2[num5] - array[num5]) * num4;
			}
		}
		_transition = array;
		_transitionOffset = 0;
	}

	private void ReadFully(float[] buffer, int count)
	{
		int num;
		for (int i = 0; i < count; i += num)
		{
			num = Read(buffer, i, count - i);
			if (num <= 0)
			{
				Array.Clear(buffer, i, count - i);
				break;
			}
		}
	}
}
