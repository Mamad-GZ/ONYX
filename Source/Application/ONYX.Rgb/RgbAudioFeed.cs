using System;

namespace ONYX.Rgb;

public static class RgbAudioFeed
{
	[ThreadStatic]
	public static RgbAudio Current;

	public static volatile Func<RgbAudio>? Source;

	public static RgbAudio Read()
	{
		try
		{
			return Source?.Invoke() ?? RgbAudio.Silent;
		}
		catch
		{
			return RgbAudio.Silent;
		}
	}
}
