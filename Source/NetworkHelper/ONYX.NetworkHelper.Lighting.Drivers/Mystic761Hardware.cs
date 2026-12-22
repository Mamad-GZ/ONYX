using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class Mystic761Hardware
{
	internal const int FirstUntouched = 65;

	internal const int Save = 289;

	internal static bool Eligible(string? ms, ReadOnlySpan<byte> baseline, Mystic761Profile profile)
	{
		Mystic761WaveProfile waveProfile = profile.WaveProfile;
		if ((object)waveProfile != null && string.Equals(ms, waveProfile.MsNumber, StringComparison.Ordinal) && baseline.Length == 290)
		{
			return baseline[0] == 80;
		}
		return false;
	}

	internal static bool Supports(HwMode mode, Mystic761Profile? profile = null, int header = -1)
	{
		bool flag = (((uint)mode <= 2u || mode == HwMode.Rainbow) ? true : false);
		if (!flag && (mode != HwMode.Meteor || (object)profile == null || !profile.ProB850P || header < 0 || header >= 3))
		{
			if (mode == HwMode.UserWave)
			{
				return profile?.SupportsUserWave(header) ?? false;
			}
			return false;
		}
		return true;
	}

	internal static bool ValidIntent(RgbHwIntent intent, Mystic761Profile? profile = null, int header = -1)
	{
		if (Supports(intent.Mode, profile, header))
		{
			if (intent.Mode != HwMode.UserWave)
			{
				return !intent.Wave.HasValue;
			}
			RgbWavePalette? wave = intent.Wave;
			if (wave.HasValue)
			{
				RgbWavePalette valueOrDefault = wave.GetValueOrDefault();
				switch (valueOrDefault.Count)
				{
				case 2:
				case 3:
				case 4:
					return intent.Color == valueOrDefault.C0;
				}
			}
			return false;
		}
		return false;
	}

	internal static byte Bright(int percent)
	{
		return (byte)((Math.Clamp(percent, 0, 100) + 10) / 20);
	}

	internal static byte Speed(int percent)
	{
		return (byte)((percent >= 34) ? ((percent < 67) ? 1u : 2u) : 0u);
	}

	internal static byte[] Build(ReadOnlySpan<byte> baseline, IReadOnlyList<RgbHwIntent> intents, IReadOnlyList<int> counts, int enabledMask, Mystic761Profile? profile = null)
	{
		if (baseline.Length == 290 && baseline[0] == 80 && intents.Count == 4 && counts.Count == 4 && !intents.Where((RgbHwIntent intent, int header) => !ValidIntent(intent, profile, header)).Any() && !counts.Any((int c) => (c < 1 || c > 240) ? true : false))
		{
			Mystic761Profile? mystic761Profile = profile;
			if ((object)mystic761Profile == null || !mystic761Profile.HasJrgb || counts[3] == 1)
			{
				byte[] array = baseline.ToArray();
				array[289] = 0;
				for (int num = 0; num < 4; num++)
				{
					RgbHwIntent rgbHwIntent = intents[num];
					int num2 = 1 + (profile?.Row(num) ?? num) * 16;
					bool flag = (enabledMask & (1 << num)) == 0 || rgbHwIntent.Mode == HwMode.Off || rgbHwIntent.Bright <= 0;
					bool flag2 = !flag && rgbHwIntent.Mode == HwMode.Rainbow;
					bool flag3 = !flag && rgbHwIntent.Mode == HwMode.UserWave;
					byte[] array2 = array;
					int num3 = num2;
					byte b;
					if (flag)
					{
						b = 0;
					}
					else
					{
						byte b2;
						switch (rgbHwIntent.Mode)
						{
						case HwMode.Rainbow:
						case HwMode.UserWave:
							b2 = 1;
							break;
						case HwMode.Static:
							b2 = 2;
							break;
						case HwMode.Breath:
							b2 = 4;
							break;
						case HwMode.Meteor:
							b2 = 8;
							break;
						default:
							b2 = 0;
							break;
						}
						b = b2;
					}
					array2[num3] = b;
					for (int num4 = 0; num4 < 4; num4++)
					{
						Rgb8 rgb;
						if (flag)
						{
							rgb = Rgb8.Black;
						}
						else
						{
							Rgb8 rgb2;
							if (flag3)
							{
								rgb2 = ((num4 < rgbHwIntent.Wave.Value.Count) ? rgbHwIntent.Wave.Value.At(num4) : Rgb8.Black);
							}
							else
							{
								Rgb8 rgb3 = ((!flag2) ? rgbHwIntent.Color : (num4 switch
								{
									0 => new Rgb8(byte.MaxValue, 0, 0), 
									1 => new Rgb8(0, byte.MaxValue, 0), 
									2 => new Rgb8(0, 0, byte.MaxValue), 
									_ => new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue), 
								}));
								rgb2 = rgb3;
							}
							rgb = rgb2;
						}
						Rgb8 rgb4 = rgb;
						array[num2 + 1 + num4 * 3] = rgb4.R;
						array[num2 + 2 + num4 * 3] = rgb4.G;
						array[num2 + 3 + num4 * 3] = rgb4.B;
					}
					array[num2 + 13] = (byte)(flag3 ? ((uint)(rgbHwIntent.Wave.Value.Count - 1)) : (flag2 ? 3u : 0u));
					array[num2 + 14] = (byte)(((!flag2) ? 32 : 0) | ((flag3 && rgbHwIntent.Wave.Value.Reverse) ? 64 : 0) | (Bright((!flag) ? rgbHwIntent.Bright : 0) << 2) | Speed(rgbHwIntent.Speed));
					array[num2 + 15] = (byte)counts[num];
				}
				return array;
			}
		}
		throw new ArgumentException("invalid MB800 hardware intent");
	}

	internal static bool Valid(ReadOnlySpan<byte> baseline, ReadOnlySpan<byte> packet, Mystic761Profile? profile = null)
	{
		if (baseline.Length != 290 || packet.Length != 290 || packet[0] != 80 || packet[289] != 0)
		{
			return false;
		}
		int row;
		for (row = 0; row < 18; row++)
		{
			if (!Enumerable.Range(0, 4).Any((int h) => (profile?.Row(h) ?? h) == row) && !packet.Slice(1 + row * 16, 16).SequenceEqual(baseline.Slice(1 + row * 16, 16)))
			{
				return false;
			}
		}
		int num = 0;
		while (num < 4)
		{
			int num2 = 1 + (profile?.Row(num) ?? num) * 16;
			byte b = packet[num2 + 14];
			int num3;
			if (packet[num2] == 8)
			{
				Mystic761Profile? mystic761Profile = profile;
				if ((object)mystic761Profile != null && mystic761Profile.ProB850P)
				{
					num3 = ((num < 3) ? 1 : 0);
					goto IL_0120;
				}
			}
			num3 = 0;
			goto IL_0120;
			IL_0120:
			bool flag = (byte)num3 != 0;
			bool flag2 = packet[num2] == 1 && (b & 0x20) != 0;
			byte b2 = packet[num2];
			bool flag3 = (((uint)b2 <= 2u || b2 == 4) ? true : false);
			bool flag4 = !flag3 && !flag;
			if (!flag4)
			{
				bool flag7;
				if (flag2)
				{
					Mystic761Profile? mystic761Profile2 = profile;
					bool flag5 = (object)mystic761Profile2 == null || !mystic761Profile2.SupportsUserWave(num);
					if (!flag5)
					{
						byte b3 = packet[num2 + 13];
						bool flag6 = ((b3 < 1 || b3 > 3) ? true : false);
						flag5 = flag6;
					}
					flag7 = flag5;
				}
				else
				{
					flag7 = packet[num2 + 13] != ((packet[num2] == 1) ? 3 : 0);
				}
				flag4 = flag7;
			}
			bool flag8 = flag4 || (b & 0x80) != 0 || (!flag2 && (b & 0x40) != 0) || ((b >> 2) & 7) > 5 || (b & 3) > 2 || (!flag2 && (b & 0x20) != ((packet[num2] != 1) ? 32 : 0));
			if (!flag8)
			{
				byte b3 = packet[num2 + 15];
				bool flag7 = ((b3 < 1 || b3 > 240) ? true : false);
				flag8 = flag7;
			}
			if (!flag8)
			{
				Mystic761Profile? mystic761Profile3 = profile;
				if ((object)mystic761Profile3 == null || !mystic761Profile3.HasJrgb || num != 3 || packet[num2 + 15] == 1)
				{
					if (flag2 && packet.Slice(num2 + 1 + (packet[num2 + 13] + 1) * 3, (3 - packet[num2 + 13]) * 3).IndexOfAnyExcept<byte>(0) >= 0)
					{
						return false;
					}
					num++;
					continue;
				}
			}
			return false;
		}
		return true;
	}
}
