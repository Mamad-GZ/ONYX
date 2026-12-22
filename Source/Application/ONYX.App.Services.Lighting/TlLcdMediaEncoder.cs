using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions.Generated;
using System.Threading;
using System.Threading.Tasks;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public static class TlLcdMediaEncoder
{
	private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

	private static readonly object JpegGate = new object();

	private static readonly ImageCodecInfo JpegCodec = ImageCodecInfo.GetImageEncoders().First((ImageCodecInfo c) => c.FormatID == ImageFormat.Jpeg.Guid);

	public static string Executable()
	{
		string text = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc());
		if (File.Exists(text))
		{
			return text;
		}
		string text2 = Path.Combine(FfmpegProvisioner.PreferredDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc());
		if (File.Exists(text2))
		{
			return text2;
		}
		throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyv());
	}

	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.26413")]
	private static Regex Dimensions()
	{
		return _003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Dimensions_0.Instance;
	}

	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.26413")]
	private static Regex Duration()
	{
		return _003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Duration_1.Instance;
	}

	public static async Task<TlLcdMediaInfo> ProbeAsync(string file, CancellationToken token)
	{
		string input = await RunAsync(new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evs(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvV(),
			file
		}, token, 30000, allowFailure: true).ConfigureAwait(continueOnCapturedContext: false);
		Match? obj = Dimensions().Matches(input).Cast<Match>().LastOrDefault((Match m) => int.Parse(m.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bt()].Value, Inv) >= 2) ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZm());
		int num = int.Parse(obj.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bt()].Value, Inv);
		int num2 = int.Parse(obj.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bT()].Value, Inv);
		if (num > 16384 || num2 > 16384 || (long)num * (long)num2 > 67108864)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrE());
		}
		Match match = Duration().Match(input);
		double? duration = null;
		if (match.Success)
		{
			duration = (double)(int.Parse(match.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bT()].Value, Inv) * 3600 + int.Parse(match.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bu()].Value, Inv) * 60) + double.Parse(match.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV()].Value, Inv);
		}
		return new TlLcdMediaInfo(num, num2, duration);
	}

	public static async Task<IReadOnlyList<TlLcdEncodedTile>> EncodeAsync(string source, string kind, TlLcdFraming framing, TlLcdComposition composition, string directory, CancellationToken token, Action<double>? progress = null, long? previewPosition = null)
	{
		TlLcdFraming f = TlLcdFraming.Clean(framing);
		TlLcdComposition c = TlLcdComposition.Clean(composition, composition.Ids);
		if (c.Ids.Count == 0)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYB());
		}
		TlLcdMediaInfo tlLcdMediaInfo = await ProbeAsync(source, token).ConfigureAwait(continueOnCapturedContext: false);
		bool single = kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc() || previewPosition.HasValue;
		double num;
		if (previewPosition.HasValue)
		{
			long valueOrDefault = previewPosition.GetValueOrDefault();
			num = Math.Max(0.0, (double)valueOrDefault / 1000.0);
		}
		else
		{
			num = f.Start;
		}
		double start = num;
		double? duration = tlLcdMediaInfo.Duration;
		if (duration.HasValue)
		{
			double valueOrDefault2 = duration.GetValueOrDefault();
			if (start >= valueOrDefault2 && kind != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc())
			{
				start = Math.Max(0.0, valueOrDefault2 - 0.001);
			}
		}
		double num2 = ((f.End > f.Start) ? f.End : (tlLcdMediaInfo.Duration ?? (f.Start + 600.0)));
		double seconds = Math.Min(600.0, Math.Max(0.001, num2 - f.Start));
		duration = tlLcdMediaInfo.Duration;
		if (duration.HasValue)
		{
			double valueOrDefault3 = duration.GetValueOrDefault();
			seconds = Math.Min(seconds, Math.Max(0.001, valueOrDefault3 - f.Start));
		}
		if (f.End > f.Start && f.End - f.Start > 600.001)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRw());
		}
		Directory.CreateDirectory(directory);
		int count = ((!(c.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYb())) ? 1 : c.Ids.Count);
		int width = ((c.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYb() && c.Axis == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qa()) ? (400 * count) : 400);
		int height = ((c.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYb() && c.Axis == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QB()) ? (400 * count) : 400);
		List<TlLcdEncodedTile> result = new List<TlLcdEncodedTile>(count);
		for (int tile = 0; tile < count; tile++)
		{
			token.ThrowIfCancellationRequested();
			string text = BuildFilter(f, width, height, tile, c.Axis, single);
			List<string> list = new List<string>
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evs(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvS(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evr(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHS()
			};
			if (kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA())
			{
				list.AddRange(new string[2]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRx(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk()
				});
			}
			if (kind != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc() && start > 0.0)
			{
				list.AddRange(new string[2]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRY(),
					start.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsq(), Inv)
				});
			}
			list.AddRange(new string[7]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvV(),
				source,
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWB(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRy(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRZ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evw(),
				text
			});
			if (single)
			{
				list.AddRange(new string[2]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWa(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk()
				});
			}
			else
			{
				list.AddRange(new string[4]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYX(),
					seconds.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsq(), Inv),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWa(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRz()
				});
			}
			list.AddRange(new string[11]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evx(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVr(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvZ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cDS(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvY(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evy(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHS(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWb(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVr(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrA()
			});
			string pack = Path.Combine(directory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gra() + tile + (single ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrB()));
			(int Count, byte[] Thumb) converted = default((int, byte[]));
			await RunAsync(list, token, 600000, allowFailure: false, async delegate(Stream stream)
			{
				converted = await PackageAsync(stream, pack, f.Fps, single, token).ConfigureAwait(continueOnCapturedContext: false);
			}).ConfigureAwait(continueOnCapturedContext: false);
			if (converted.Thumb == null || converted.Count == 0)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYr());
			}
			result.Add(new TlLcdEncodedTile(c.Ids[tile], pack, single ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewy() + Convert.ToBase64String(converted.Thumb), converted.Count));
			progress?.Invoke(((double)tile + 1.0) / (double)count);
		}
		if (c.Mode != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYb())
		{
			TlLcdEncodedTile one = result[0];
			result = c.Ids.Select((string id) => one with
			{
				Id = id
			}).ToList();
		}
		return result;
	}

	public static string BuildFilter(TlLcdFraming framing, int width, int height, int tile, string axis, bool single)
	{
		TlLcdFraming tlLcdFraming = TlLcdFraming.Clean(framing);
		bool flag = ((width < 400 || width > 1200) ? true : false);
		if (!flag)
		{
			flag = ((height < 400 || height > 1200) ? true : false);
		}
		bool flag2 = flag || width % 400 != 0 || height % 400 != 0;
		if (!flag2)
		{
			flag2 = ((tile < 0 || tile > 2) ? true : false);
		}
		if (flag2)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDO());
		}
		List<string> list = new List<string>();
		if (!single)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVx() + tlLcdFraming.Fps.ToString(Inv));
		}
		if (tlLcdFraming.Rotate == 90)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyW());
		}
		else if (tlLcdFraming.Rotate == 180)
		{
			list.AddRange(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkh(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyw()
			});
		}
		else if (tlLcdFraming.Rotate == 270)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyX());
		}
		if (tlLcdFraming.FlipX)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkh());
		}
		if (tlLcdFraming.FlipY)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyw());
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (tlLcdFraming.Fit == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyx() && width == 400 && height == 400)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyY());
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkf());
			defaultInterpolatedStringHandler.AppendFormatted(width);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(height);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyy());
			defaultInterpolatedStringHandler.AppendFormatted((tlLcdFraming.Fit == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyx()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyz() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyZ());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZA());
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZa() + ((double)tlLcdFraming.Zoom / 100.0).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb(), Inv) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZB() + ((double)tlLcdFraming.Zoom / 100.0).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb(), Inv) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZb());
		string value = tlLcdFraming.PanX.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsq(), Inv);
		string value2 = tlLcdFraming.PanY.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsq(), Inv);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(89, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZC());
		defaultInterpolatedStringHandler.AppendFormatted(width);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZc());
		defaultInterpolatedStringHandler.AppendFormatted(height);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZD());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZd());
		defaultInterpolatedStringHandler.AppendFormatted(width);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZE());
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZd());
		defaultInterpolatedStringHandler.AppendFormatted(height);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZe());
		list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZF());
		defaultInterpolatedStringHandler.AppendFormatted(width);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted(height);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZf());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZG());
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZg());
		list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZH());
		defaultInterpolatedStringHandler.AppendFormatted((axis == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qa()) ? (tile * 400) : 0);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted((axis == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QB()) ? (tile * 400) : 0);
		list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZh());
		return string.Join(',', list);
	}

	private static async Task<(int Count, byte[] Thumb)> PackageAsync(Stream input, string output, int fps, bool single, CancellationToken token)
	{
		FileStream packed = new FileStream(output, FileMode.Create, FileAccess.ReadWrite, FileShare.None, 65536, FileOptions.Asynchronous);
		(int Count, byte[] Thumb) result;
		try
		{
			if (!single)
			{
				await packed.WriteAsync(new byte[6] { 80, 71, 70, 49, 0, 0 }, token).ConfigureAwait(continueOnCapturedContext: false);
			}
			byte[] buffer = new byte[65536];
			byte[] frame = new byte[262144];
			int length2 = 0;
			int count = 0;
			byte previous = 0;
			byte[] thumb = null;
			while (true)
			{
				int num;
				int read = (num = await input.ReadAsync(buffer, token).ConfigureAwait(continueOnCapturedContext: false));
				if (num <= 0)
				{
					break;
				}
				for (int i = 0; i < read; i++)
				{
					byte b = buffer[i];
					if (length2 >= frame.Length)
					{
						throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYS());
					}
					frame[length2++] = b;
					if (previous == byte.MaxValue && b == 217)
					{
						byte[] jpeg = NormalizeJpeg(frame.AsSpan(0, length2).ToArray());
						length2 = jpeg.Length;
						if (!TlLcdProtocol.ValidateJpeg(jpeg, out var reason))
						{
							throw new InvalidOperationException(reason);
						}
						if (thumb == null)
						{
							thumb = jpeg;
						}
						if (count >= 18000 || (single && count != 0))
						{
							throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRw());
						}
						if (packed.Length + length2 + 6 > 536870912)
						{
							throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grd());
						}
						if (!single)
						{
							int num2 = (int)(Math.Round((double)(count + 1) * 1000.0 / (double)fps) - Math.Round((double)count * 1000.0 / (double)fps));
							byte[] array = new byte[6]
							{
								(byte)num2,
								(byte)(num2 >> 8),
								(byte)length2,
								(byte)(length2 >> 8),
								(byte)(length2 >> 16),
								(byte)(length2 >> 24)
							};
							await packed.WriteAsync(array, token).ConfigureAwait(continueOnCapturedContext: false);
						}
						await packed.WriteAsync(jpeg, token).ConfigureAwait(continueOnCapturedContext: false);
						count++;
						length2 = 0;
						previous = 0;
					}
					else
					{
						previous = b;
					}
				}
			}
			if (length2 != 0 || count == 0 || thumb == null)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYr());
			}
			if (!single)
			{
				packed.Position = 4L;
				await packed.WriteAsync(new byte[2]
				{
					(byte)count,
					(byte)(count >> 8)
				}, token).ConfigureAwait(continueOnCapturedContext: false);
			}
			await packed.FlushAsync(token).ConfigureAwait(continueOnCapturedContext: false);
			result = (Count: count, Thumb: thumb);
		}
		finally
		{
			if (packed != null)
			{
				await packed.DisposeAsync();
			}
		}
		return result;
	}

	private static byte[] NormalizeJpeg(byte[] data)
	{
		if (data.Length <= 65535)
		{
			return data;
		}
		lock (JpegGate)
		{
			using MemoryStream stream = new MemoryStream(data, writable: false);
			using Image image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
			if (image.Width != 400 || image.Height != 400)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw());
			}
			long[] array = new long[4] { 80L, 65L, 50L, 35L };
			foreach (long value in array)
			{
				using MemoryStream memoryStream = new MemoryStream();
				using EncoderParameters encoderParameters = new EncoderParameters(1);
				encoderParameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, value);
				image.Save(memoryStream, JpegCodec, encoderParameters);
				if (memoryStream.Length <= 65535)
				{
					return memoryStream.ToArray();
				}
			}
		}
		throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYS());
	}

	public static async Task<string> GifPreviewAsync(string source, string directory, CancellationToken token, string? cacheKey = null)
	{
		if (cacheKey != null && (cacheKey.Length != 64 || cacheKey.AsSpan().IndexOfAnyExcept(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PT()) >= 0))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYr());
		}
		string name = (cacheKey ?? Path.GetFileNameWithoutExtension(source)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZN();
		string target = Path.Combine(directory, name);
		if (File.Exists(target))
		{
			return name;
		}
		string temp = target + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grb();
		try
		{
			await RunAsync(new string[29]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evs(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvS(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evr(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHS(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRx(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvV(),
				source,
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWB(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRy(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRZ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmv(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evw(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrC(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evx(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYx(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyh(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYY(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIg(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvY(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYZ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYz(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyA(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWC(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grc(),
				temp
			}, token, 600000).ConfigureAwait(continueOnCapturedContext: false);
			if (new FileInfo(temp).Length >= 268435456)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrD());
			}
			File.Move(temp, target, overwrite: true);
			return name;
		}
		finally
		{
			if (File.Exists(temp))
			{
				File.Delete(temp);
			}
		}
	}

	private static async Task<string> RunAsync(IEnumerable<string> arguments, CancellationToken cancellation, int timeoutMs, bool allowFailure = false, Func<Stream, Task>? consume = null)
	{
		Process process;
		StringBuilder stderr;
		using (CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellation))
		{
			timeout.CancelAfter(timeoutMs);
			process = new Process
			{
				StartInfo = new ProcessStartInfo
				{
					FileName = Executable(),
					UseShellExecute = false,
					CreateNoWindow = true,
					RedirectStandardError = true,
					RedirectStandardOutput = true
				}
			};
			try
			{
				process.StartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gre());
				process.StartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrF());
				foreach (string argument in arguments)
				{
					process.StartInfo.ArgumentList.Add(argument);
				}
				if (!process.Start())
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grf());
				}
				using (timeout.Token.Register(delegate
				{
					try
					{
						if (!process.HasExited)
						{
							process.Kill(entireProcessTree: true);
						}
					}
					catch (InvalidOperationException)
					{
					}
					catch (Win32Exception)
					{
					}
				}))
				{
					stderr = new StringBuilder();
					Task drain = DrainError();
					Task stdout = ((consume == null) ? process.StandardOutput.BaseStream.CopyToAsync(Stream.Null) : consume(process.StandardOutput.BaseStream));
					_ = stdout.ContinueWith(delegate
					{
						try
						{
							if (!process.HasExited)
							{
								process.Kill(entireProcessTree: true);
							}
						}
						catch (InvalidOperationException)
						{
						}
						catch (Win32Exception)
						{
						}
					}, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
					await process.WaitForExitAsync(CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
					await Task.WhenAll(drain, stdout).ConfigureAwait(continueOnCapturedContext: false);
					cancellation.ThrowIfCancellationRequested();
					if (timeout.IsCancellationRequested)
					{
						throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrG());
					}
					if (!allowFailure && process.ExitCode != 0)
					{
						throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grf());
					}
					return stderr.ToString();
				}
			}
			finally
			{
				if (process != null)
				{
					((IDisposable)process).Dispose();
				}
			}
		}
		async Task DrainError()
		{
			char[] chars = new char[1024];
			int val;
			while ((val = await process.StandardError.ReadAsync(chars.AsMemory(), CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false)) > 0)
			{
				if (stderr.Length < 32768)
				{
					stderr.Append(chars, 0, Math.Min(val, 32768 - stderr.Length));
				}
			}
		}
	}
}
