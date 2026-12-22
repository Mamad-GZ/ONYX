using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class TrimPlanner
{
	public const double HeadMaxSec = 12.0;

	public const string TempPrefix = ".pgtrim_";

	public static bool IsTempName(string name)
	{
		return name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQa(), StringComparison.OrdinalIgnoreCase);
	}

	public static void SweepStaleTemps(string dir, IEnumerable<string> liveTemps)
	{
		try
		{
			if (!Directory.Exists(dir))
			{
				return;
			}
			HashSet<string> hashSet = new HashSet<string>(liveTemps, StringComparer.OrdinalIgnoreCase);
			DateTime dateTime = DateTime.UtcNow.AddHours(-1.0);
			FileInfo[] files = new DirectoryInfo(dir).GetFiles(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQB());
			foreach (FileInfo fileInfo in files)
			{
				if (IsTempName(fileInfo.Name) && fileInfo.LastWriteTimeUtc < dateTime && !hashSet.Contains(fileInfo.FullName))
				{
					try
					{
						fileInfo.Delete();
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
	}

	public static (List<EncodeQueueService.Step> Steps, List<string> Temps, string Detail) Plan(string ffmpegExe, string src, double In, double Out, string outPath, string fallbackDir, bool omitInBandParams = false)
	{
		CultureInfo inv = CultureInfo.InvariantCulture;
		List<string> list = new List<string>();
		((string Codec, string? Profile, string? PixFmt, string Audio) Video, int VideoKbps, int[] AudioKbps) media = ProbeMedia(ffmpegExe, src);
		(string, string, string, string) item = media.Video;
		string item2 = item.Item1;
		string profile = item.Item2;
		string pixfmt = item.Item3;
		string text = ((!(item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx())) ? ((!(item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Del())) ? null : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvM()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd());
		string enc = text;
		string value = ((media.AudioKbps.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ(), media.AudioKbps.Select(delegate(int kbps)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler3.AppendFormatted(AudioKbps(kbps));
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGO());
			return defaultInterpolatedStringHandler3.ToStringAndClear();
		})));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeI());
		defaultInterpolatedStringHandler.AppendFormatted(S(In));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEQ());
		defaultInterpolatedStringHandler.AppendFormatted(S(Out));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQb());
		defaultInterpolatedStringHandler.AppendFormatted(media.VideoKbps);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQC());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		double num = ((enc == null) ? double.NaN : FirstKeyframeAtOrAfter(ffmpegExe, src, In, 13.0));
		if (enc == null)
		{
			return (Steps: FullReencode(), Temps: list, Detail: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQc() + item2 + text2);
		}
		if (double.IsNaN(num) || num - In > 12.0 || num >= Out)
		{
			return (Steps: FullReencode(), Temps: list, Detail: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQD() + (double.IsNaN(num) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj() : S(num - In)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV() + text2);
		}
		if (num - In < 0.04)
		{
			List<EncodeQueueService.Step> list2 = new List<EncodeQueueService.Step>();
			string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vf();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DER());
			defaultInterpolatedStringHandler.AppendFormatted(S(num));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEr());
			defaultInterpolatedStringHandler.AppendFormatted(S(Out));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTP());
			defaultInterpolatedStringHandler.AppendFormatted(src);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQd());
			defaultInterpolatedStringHandler.AppendFormatted(outPath);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			list2.Add(new EncodeQueueService.Step(text3 + defaultInterpolatedStringHandler.ToStringAndClear(), outPath, Out - In));
			return (Steps: list2, Temps: list, Detail: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQE() + text2);
		}
		string text4 = Path.Combine(Path.GetDirectoryName(outPath) ?? fallbackDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQa() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 8));
		string text5 = text4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQe();
		string text6 = text4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQF();
		string text7 = text4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmg();
		list.Add(text5);
		list.Add(text6);
		list.Add(text7);
		try
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQf());
			defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(text5));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQG());
			defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(text6));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQg());
			File.WriteAllText(text7, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQH() + ex.GetType().Name);
			return (Steps: FullReencode(), Temps: list, Detail: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQh() + text2);
		}
		bool flag = item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Del() && !omitInBandParams;
		string value2 = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQI() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string value3 = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQi() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string value4 = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vf();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DER());
		defaultInterpolatedStringHandler.AppendFormatted(S(In));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEr());
		defaultInterpolatedStringHandler.AppendFormatted(S(num));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTP());
		defaultInterpolatedStringHandler.AppendFormatted(src);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQj());
		defaultInterpolatedStringHandler.AppendFormatted(VEncArgs(enc, profile, pixfmt, media.VideoKbps));
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQK());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		defaultInterpolatedStringHandler.AppendFormatted(text5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		EncodeQueueService.Step item3 = new EncodeQueueService.Step(text8 + defaultInterpolatedStringHandler.ToStringAndClear(), text5, num - In);
		string text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vf();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DER());
		defaultInterpolatedStringHandler.AppendFormatted(S(num));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEr());
		defaultInterpolatedStringHandler.AppendFormatted(S(Out));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTP());
		defaultInterpolatedStringHandler.AppendFormatted(src);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQk());
		defaultInterpolatedStringHandler.AppendFormatted(value3);
		defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQK());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		defaultInterpolatedStringHandler.AppendFormatted(text6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		EncodeQueueService.Step item4 = new EncodeQueueService.Step(text9 + defaultInterpolatedStringHandler.ToStringAndClear(), text6, Out - num);
		string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vf();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQL());
		defaultInterpolatedStringHandler.AppendFormatted(text7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQl());
		defaultInterpolatedStringHandler.AppendFormatted(S(In));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTP());
		defaultInterpolatedStringHandler.AppendFormatted(src);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA());
		string text11 = defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQM());
		defaultInterpolatedStringHandler.AppendFormatted(AEncArgs(media.AudioKbps));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWG());
		defaultInterpolatedStringHandler.AppendFormatted(S(Out - In));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(value4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEs());
		defaultInterpolatedStringHandler.AppendFormatted(outPath);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		EncodeQueueService.Step item5 = new EncodeQueueService.Step(text10 + text11 + defaultInterpolatedStringHandler.ToStringAndClear(), outPath, Out - In);
		List<EncodeQueueService.Step> item6 = new List<EncodeQueueService.Step> { item3, item4, item5 };
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQm());
		defaultInterpolatedStringHandler.AppendFormatted(S(num - In));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQN());
		defaultInterpolatedStringHandler.AppendFormatted(enc);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQn());
		return (Steps: item6, Temps: list, Detail: defaultInterpolatedStringHandler.ToStringAndClear() + text2 + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		List<EncodeQueueService.Step> FullReencode()
		{
			string enc2 = enc ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd();
			List<EncodeQueueService.Step> list3 = new List<EncodeQueueService.Step>();
			string[] array = new string[6]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vf(),
				null,
				null,
				null,
				null,
				null
			};
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(38, 4);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DER());
			defaultInterpolatedStringHandler2.AppendFormatted(S(In));
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEr());
			defaultInterpolatedStringHandler2.AppendFormatted(S(Out));
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTP());
			defaultInterpolatedStringHandler2.AppendFormatted(src);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqa());
			defaultInterpolatedStringHandler2.AppendFormatted(VEncArgs(enc2, profile, pixfmt, media.VideoKbps));
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			array[1] = defaultInterpolatedStringHandler2.ToStringAndClear();
			array[2] = AEncArgs(media.AudioKbps);
			array[3] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqB();
			array[4] = outPath;
			array[5] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk();
			list3.Add(new EncodeQueueService.Step(string.Concat(array), outPath, Out - In));
			return list3;
		}
		string S(double v)
		{
			return v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsq(), inv);
		}
	}

	private static int AudioKbps(int sourceAudioKbps)
	{
		if (sourceAudioKbps <= 0)
		{
			return 192;
		}
		return Math.Min(sourceAudioKbps, 192);
	}

	private static string AEncArgs(IReadOnlyList<int> sourceAudioKbps)
	{
		if (sourceAudioKbps.Count == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQo();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQP() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), sourceAudioKbps.Select(delegate(int kbps, int index)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnI());
			defaultInterpolatedStringHandler.AppendFormatted(index);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(AudioKbps(kbps));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGO());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}));
	}

	public static string VEncArgs(string enc, string? profile, string? pixfmt, int sourceVideoKbps = 0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
		handler.AppendFormatted(enc);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQp());
		stringBuilder3.Append(ref handler);
		stringBuilder.Append((enc == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvM()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQQ());
		if (sourceVideoKbps > 0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(22, 2, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYY());
			handler.AppendFormatted(sourceVideoKbps);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYy());
			handler.AppendFormatted((long)sourceVideoKbps * 2L);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRT());
			stringBuilder4.Append(ref handler);
		}
		if (!string.IsNullOrEmpty(pixfmt))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQR());
			handler.AppendFormatted(pixfmt);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			stringBuilder5.Append(ref handler);
		}
		if (!string.IsNullOrEmpty(profile))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQr());
			handler.AppendFormatted(profile);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			stringBuilder6.Append(ref handler);
		}
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQS());
		return stringBuilder.ToString();
	}

	public static (string Codec, string? Profile, string? PixFmt, string Audio) ProbeVideoCodec(string ffmpegExe, string path)
	{
		return ProbeMedia(ffmpegExe, path).Video;
	}

	private static ((string Codec, string? Profile, string? PixFmt, string Audio) Video, int VideoKbps, int[] AudioKbps) ProbeMedia(string ffmpegExe, string path)
	{
		try
		{
			if (string.IsNullOrEmpty(ffmpegExe) || !File.Exists(ffmpegExe) || !File.Exists(path))
			{
				return (Video: (Codec: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Profile: null, PixFmt: null, Audio: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), VideoKbps: 0, AudioKbps: Array.Empty<int>());
			}
			string err = ReadProbe(ffmpegExe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsI() + path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk(), 8000);
			Match match = Regex.Match(err, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQs());
			if (!match.Success)
			{
				return (Video: (Codec: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Profile: null, PixFmt: null, Audio: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), VideoKbps: 0, AudioKbps: Array.Empty<int>());
			}
			int num = err.IndexOf('\n', match.Index);
			string text2;
			if (num >= 0)
			{
				string text = err;
				int index = match.Index;
				text2 = text.Substring(index, num - index);
			}
			else
			{
				string text3 = err;
				int index2 = match.Index;
				text2 = text3.Substring(index2, text3.Length - index2);
			}
			string text4 = match.Groups[1].Value.ToLowerInvariant();
			string text5 = (match.Groups[2].Success ? match.Groups[2].Value : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string item = ((text4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx()) ? (text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQu(), StringComparison.OrdinalIgnoreCase) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dl() : (text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQV(), StringComparison.OrdinalIgnoreCase) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQW() : ((!text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQv(), StringComparison.OrdinalIgnoreCase)) ? (text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQt(), StringComparison.OrdinalIgnoreCase) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bos() : null) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwp()))) : ((!(text4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Del())) ? null : ((!text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQT(), StringComparison.OrdinalIgnoreCase)) ? (text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQt(), StringComparison.OrdinalIgnoreCase) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bos() : null) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQU())));
			Match match2 = Regex.Match(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQw());
			MatchCollection matchCollection = Regex.Matches(err, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQX());
			int[] array = matchCollection.Cast<Match>().Select(delegate(Match audio)
			{
				int num4 = err.IndexOf('\n', audio.Index);
				string line;
				if (num4 >= 0)
				{
					string text6 = err;
					int index3 = audio.Index;
					line = text6.Substring(index3, num4 - index3);
				}
				else
				{
					string text7 = err;
					int index4 = audio.Index;
					line = text7.Substring(index4, text7.Length - index4);
				}
				return Bitrate(line);
			}).ToArray();
			int num2 = Bitrate(text2);
			if (num2 == 0)
			{
				Match match3 = Regex.Match(err, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQx());
				if (match3.Success)
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					double num3 = double.Parse(match3.Groups[1].Value, invariantCulture) * 3600.0 + double.Parse(match3.Groups[2].Value, invariantCulture) * 60.0 + double.Parse(match3.Groups[3].Value, invariantCulture);
					if (num3 > 0.0)
					{
						num2 = (int)Math.Clamp((double)new FileInfo(path).Length * 8.0 / num3 / 1000.0 - (double)((IEnumerable<int>)array).Sum((Func<int, long>)((int kbps) => kbps)), 1.0, 2147483647.0);
					}
				}
			}
			return (Video: (text4, item, match2.Success ? match2.Groups[1].Value : null, (matchCollection.Count > 0) ? matchCollection[0].Groups[1].Value.ToLowerInvariant() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), VideoKbps: num2, AudioKbps: array);
		}
		catch
		{
			return (Video: (Codec: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Profile: null, PixFmt: null, Audio: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), VideoKbps: 0, AudioKbps: Array.Empty<int>());
		}
	}

	private static int Bitrate(string line)
	{
		Match match = Regex.Match(line, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQY());
		if (!match.Success || !double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return 0;
		}
		return (int)Math.Clamp(Math.Ceiling(result), 1.0, 2147483647.0);
	}

	private static string ReadProbe(string exe, string args, int timeoutMs)
	{
		using Process process = Process.Start(new ProcessStartInfo(exe, args)
		{
			UseShellExecute = false,
			RedirectStandardError = true,
			CreateNoWindow = true
		});
		if (process == null)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		Task<string> task = process.StandardError.ReadToEndAsync();
		if (!process.WaitForExit(timeoutMs))
		{
			try
			{
				process.Kill(entireProcessTree: true);
			}
			catch
			{
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return task.GetAwaiter().GetResult();
	}

	public static double FirstKeyframeAtOrAfter(string ffmpegExe, string path, double from, double window)
	{
		try
		{
			if (string.IsNullOrEmpty(ffmpegExe) || !File.Exists(ffmpegExe) || !File.Exists(path))
			{
				return double.NaN;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQy());
			defaultInterpolatedStringHandler.AppendFormatted(from.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), invariantCulture));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsQ());
			defaultInterpolatedStringHandler.AppendFormatted(window.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), invariantCulture));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQZ());
			defaultInterpolatedStringHandler.AppendFormatted(path);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA());
			string args = defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQz();
			foreach (Match item in Regex.Matches(ReadProbe(ffmpegExe, args, 20000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqA()))
			{
				if (double.TryParse(item.Groups[1].Value, NumberStyles.Float, invariantCulture, out var result) && result >= from - 0.001)
				{
					return result;
				}
			}
			return double.NaN;
		}
		catch
		{
			return double.NaN;
		}
	}
}
