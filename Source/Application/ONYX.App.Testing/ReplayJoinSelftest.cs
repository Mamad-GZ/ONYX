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
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class ReplayJoinSelftest
{
	private static int _fail;

	private const int Fps = 30;

	private const int Gop = 60;

	private static void R(string name, bool ok, string failDetail = "")
	{
		string value;
		if (!ok)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afo());
			defaultInterpolatedStringHandler.AppendFormatted<string>(name, -52);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(failDetail);
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVc() + name;
		}
		Console.WriteLine(value);
		if (!ok)
		{
			_fail++;
		}
	}

	private static string F(double v)
	{
		return v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), CultureInfo.InvariantCulture);
	}

	public static int Run()
	{
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = new FfmpegProvisioner().Probe();
		if (!ffmpegStatus.Found || ffmpegStatus.Path == null)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfE());
			return 2;
		}
		string exe = ffmpegStatus.Path;
		LogService.DivertToSelftestFile = true;
		string dir = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfe() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 8));
		Directory.CreateDirectory(dir);
		try
		{
			string text = Make(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cff(), 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfG());
			string text2 = Make(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cff(), 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfH());
			string text3 = Make(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfI(), 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfG());
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() || text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() || text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfi());
				return 2;
			}
			byte[] array = File.ReadAllBytes(text);
			byte[] array2 = File.ReadAllBytes(text2);
			byte[] array3 = File.ReadAllBytes(text3);
			byte[] head = Head(array);
			byte[] array4 = Head(array2);
			byte[] head2 = Head(array3);
			byte[] array5 = ReplayRingBuffer.CodecSignature(head);
			byte[] array6 = ReplayRingBuffer.CodecSignature(array4);
			byte[] array7 = ReplayRingBuffer.CodecSignature(head2);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfJ(), array5 != null && array6 != null && array5.AsSpan().SequenceEqual(array6), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfj(), array5 != null && array7 != null && !array5.AsSpan().SequenceEqual(array7), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			(int, int)? tuple = ReplayRingBuffer.VideoSize(head);
			(int, int)? tuple2 = ReplayRingBuffer.VideoSize(head2);
			string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfK();
			(int, int)? tuple3 = tuple;
			bool hasValue = tuple3.HasValue;
			int num;
			if (hasValue)
			{
				if (hasValue)
				{
					(int, int) valueOrDefault = tuple3.GetValueOrDefault();
					if (valueOrDefault.Item1 != 1280 || valueOrDefault.Item2 != 720)
					{
						goto IL_1e46;
					}
				}
				tuple3 = tuple2;
				hasValue = tuple3.HasValue;
				if (!hasValue)
				{
					num = 0;
				}
				else if (!hasValue)
				{
					num = 1;
				}
				else
				{
					(int, int) valueOrDefault2 = tuple3.GetValueOrDefault();
					num = ((valueOrDefault2.Item1 == 1920 && valueOrDefault2.Item2 == 1080) ? 1 : 0);
				}
				goto IL_0257;
			}
			goto IL_1e46;
			IL_1e46:
			num = 0;
			goto IL_0257;
			IL_0257:
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(tuple);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(tuple2);
			R(name, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
			long t = DateTime.UtcNow.Ticks;
			using (ReplayRingBuffer replayRingBuffer = NewRing(() => t))
			{
				Feed(replayRingBuffer, array, ref t, 8.0);
				replayRingBuffer.EndStream();
				List<string> list = Pieces(replayRingBuffer, 600.0, dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfk());
				string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfL();
				bool ok = list.Count == 1 && Same(File.ReadAllBytes(list[0]), UpTo(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfl()));
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfM());
				defaultInterpolatedStringHandler.AppendFormatted(list.Count);
				R(name2, ok, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			string text4 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfm());
			int dropsSame = 0;
			string detail;
			using (ReplayRingBuffer replayRingBuffer2 = NewRing(() => t))
			{
				replayRingBuffer2.Dropped += delegate
				{
					dropsSame++;
				};
				Feed(replayRingBuffer2, array, ref t, 8.0);
				replayRingBuffer2.EndStream();
				t += TimeSpan.FromSeconds(2.0).Ticks;
				replayRingBuffer2.BeginStream();
				Feed(replayRingBuffer2, array2, ref t, 6.0);
				replayRingBuffer2.EndStream();
				List<string> list2 = Pieces(replayRingBuffer2, 600.0, dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfN());
				string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfn();
				bool ok2 = dropsSame == 0;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfO());
				defaultInterpolatedStringHandler.AppendFormatted(dropsSame);
				R(name3, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
				string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfo();
				bool ok3 = list2.Count == 2 && Same(File.ReadAllBytes(list2[0]), UpTo(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfl())) && Same(File.ReadAllBytes(list2[1]), UpTo(array2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfl()));
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfM());
				defaultInterpolatedStringHandler.AppendFormatted(list2.Count);
				R(name4, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
				var (ok4, failDetail) = ReplayBufferService.JoinPiecesAsync(exe, list2, text4, dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfP()).GetAwaiter().GetResult();
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfp(), ok4, failDetail);
				List<string> list3 = Pieces(replayRingBuffer2, 9.0, dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfQ());
				string text5 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfq());
				bool flag;
				string value;
				if (list3.Count == 2)
				{
					(flag, value) = ReplayBufferService.JoinPiecesAsync(exe, list3, text5, dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfR()).GetAwaiter().GetResult();
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfM());
					defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
					detail = defaultInterpolatedStringHandler.ToStringAndClear();
					value = detail;
					flag = false;
				}
				int num2 = (flag ? (Frames(exe, list3[0]).Frames + Frames(exe, list3[1]).Frames) : (-1));
				double num3 = (flag ? (Duration(exe, Remuxed(exe, list3[0])) + Duration(exe, Remuxed(exe, list3[1]))) : (-1.0));
				int num4;
				int num5;
				if (flag)
				{
					(num4, num5) = Frames(exe, text5);
				}
				else
				{
					num4 = 0;
					num5 = 0;
				}
				double num6 = (flag ? Duration(exe, text5) : 0.0);
				string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfr();
				bool ok5 = flag && num4 == num2 && num5 == 0 && Math.Abs(num6 - num3) <= 0.15 && Monotonic(exe, text5, out detail);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 6);
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfS());
				defaultInterpolatedStringHandler.AppendFormatted(num4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfs());
				defaultInterpolatedStringHandler.AppendFormatted(num5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(F(num6));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkQ());
				defaultInterpolatedStringHandler.AppendFormatted(F(num3));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
				R(name5, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			int item = Frames(exe, text).Frames;
			int item2 = Frames(exe, text2).Frames;
			(int Frames, int Errors) tuple7 = Frames(exe, text4);
			int item3 = tuple7.Frames;
			int item4 = tuple7.Errors;
			string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfT();
			bool ok6 = item3 == item + item2 && item4 == 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cft());
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfU());
			defaultInterpolatedStringHandler.AppendFormatted(item + item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfu());
			defaultInterpolatedStringHandler.AppendFormatted(item4);
			R(name6, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
			double num7 = Duration(exe, text4);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfV(), Math.Abs(num7 - 14.0) <= 0.15, F(num7) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfv());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfW(), Monotonic(exe, text4, out var detail2), detail2);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfw(), !Directory.EnumerateFiles(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfX()).Any(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), Directory.EnumerateFiles(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfX()).Select(Path.GetFileName)));
			string text6 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfx());
			File.WriteAllBytes(text6, UpTo(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfl()).Concat(UpTo(array2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfl()).Skip(array4.Length)).ToArray());
			string text7 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfY());
			string exe2 = exe;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvr());
			defaultInterpolatedStringHandler.AppendFormatted(text6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvS());
			defaultInterpolatedStringHandler.AppendFormatted(text7);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			Exec(exe2, defaultInterpolatedStringHandler.ToStringAndClear());
			(int Frames, int Errors) tuple8 = Frames(exe, text7);
			int item5 = tuple8.Frames;
			int item6 = tuple8.Errors;
			double num8 = Duration(exe, text7);
			bool num9 = item5 != item + item2 || item6 != 0 || !(Math.Abs(num8 - 14.0) <= 0.15) || !Monotonic(exe, text7, out detail);
			string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfy();
			bool ok7 = num9;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(92, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfZ());
			defaultInterpolatedStringHandler.AppendFormatted(item5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfz());
			defaultInterpolatedStringHandler.AppendFormatted(F(num8));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGA());
			R(name7, ok7, defaultInterpolatedStringHandler.ToStringAndClear());
			using (ReplayRingBuffer replayRingBuffer3 = NewRing(() => t))
			{
				List<ReplayRingBuffer.RingDrop> drops = new List<ReplayRingBuffer.RingDrop>();
				replayRingBuffer3.Dropped += delegate(ReplayRingBuffer.RingDrop d)
				{
					drops.Add(d);
				};
				Feed(replayRingBuffer3, array, ref t, 8.0);
				replayRingBuffer3.EndStream();
				replayRingBuffer3.BeginStream();
				Feed(replayRingBuffer3, array3, ref t, 6.0);
				replayRingBuffer3.EndStream();
				List<string> list4 = Pieces(replayRingBuffer3, 600.0, dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGa());
				string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGB();
				int num10;
				if (drops.Count == 1 && drops[0].SizeChanged)
				{
					int oldW = drops[0].OldW;
					int oldH = drops[0].OldH;
					int newW = drops[0].NewW;
					int newH = drops[0].NewH;
					num10 = ((oldW == 1280 && oldH == 720 && newW == 1920 && newH == 1080) ? 1 : 0);
				}
				else
				{
					num10 = 0;
				}
				R(name8, (byte)num10 != 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ(), drops));
				string name9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGb();
				bool ok8 = list4.Count == 1 && Same(File.ReadAllBytes(list4[0]), UpTo(array3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfl()));
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfM());
				defaultInterpolatedStringHandler.AppendFormatted(list4.Count);
				R(name9, ok8, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			string text8 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGC());
			using (ReplayRingBuffer replayRingBuffer4 = NewRing(() => t))
			{
				Feed(replayRingBuffer4, array, ref t, 8.0);
				replayRingBuffer4.EndStream();
				replayRingBuffer4.BeginStream();
				int num11 = SecondMdatMiddle(array2);
				Feed(replayRingBuffer4, array2[..num11], ref t, 3.0);
				replayRingBuffer4.EndStream();
				replayRingBuffer4.BeginStream();
				Feed(replayRingBuffer4, array, ref t, 8.0);
				replayRingBuffer4.EndStream();
				List<string> list5 = Pieces(replayRingBuffer4, 600.0, dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGc());
				string name10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGD();
				bool ok9 = list5.Count == 3 && Same(File.ReadAllBytes(list5[1]), UpTo(array2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWM(), 2));
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfM());
				defaultInterpolatedStringHandler.AppendFormatted(list5.Count);
				R(name10, ok9, defaultInterpolatedStringHandler.ToStringAndClear());
				var (flag2, value2) = ReplayBufferService.JoinPiecesAsync(exe, list5, text8, dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGd()).GetAwaiter().GetResult();
				int num12;
				int num13;
				if (flag2)
				{
					(num12, num13) = Frames(exe, text8);
				}
				else
				{
					num12 = 0;
					num13 = 0;
				}
				string name11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGE();
				bool ok10 = flag2 && num12 == 2 * item + 60 && num13 == 0;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 4);
				defaultInterpolatedStringHandler.AppendFormatted(value2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfS());
				defaultInterpolatedStringHandler.AppendFormatted(num12);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfU());
				defaultInterpolatedStringHandler.AppendFormatted(2 * item + 60);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfu());
				defaultInterpolatedStringHandler.AppendFormatted(num13);
				R(name11, ok10, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			using (ReplayRingBuffer replayRingBuffer5 = NewRing(() => t))
			{
				Feed(replayRingBuffer5, UpTo(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWM(), 3), ref t, 4.0);
				List<string> list6 = Pieces(replayRingBuffer5, 600.0, dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGe());
				bool flag3 = list6 != null && list6.Count == 1 && Same(File.ReadAllBytes(list6[0]), UpTo(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWM(), 2));
				replayRingBuffer5.EndStream();
				List<string> list7 = Pieces(replayRingBuffer5, 600.0, dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGF());
				string name12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGf();
				bool ok11 = flag3 && list7.Count == 1 && Same(File.ReadAllBytes(list7[0]), UpTo(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWM(), 3));
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHg());
				defaultInterpolatedStringHandler.AppendFormatted(flag3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGG());
				defaultInterpolatedStringHandler.AppendFormatted(list7.Count);
				R(name12, ok11, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			using (ReplayRingBuffer replayRingBuffer6 = NewRing(() => t))
			{
				Feed(replayRingBuffer6, array, ref t, 8.0);
				replayRingBuffer6.EndStream();
				t += TimeSpan.FromSeconds(100.0).Ticks;
				replayRingBuffer6.BeginStream();
				Feed(replayRingBuffer6, array2, ref t, 6.0);
				replayRingBuffer6.EndStream();
				List<string> list8 = Pieces(replayRingBuffer6, 30.0, dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGg());
				string name13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGH();
				bool ok12 = list8.Count == 1 && Same(File.ReadAllBytes(list8[0]), UpTo(array2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfl()));
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfM());
				defaultInterpolatedStringHandler.AppendFormatted(list8.Count);
				R(name13, ok12, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			string text9 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGh());
			Directory.CreateDirectory(text9);
			string text10 = Path.Combine(text9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGI());
			string text11 = Path.Combine(text9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGi());
			File.WriteAllBytes(text10, UpTo(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfl()));
			File.WriteAllBytes(text11, UpTo(array2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfl()));
			string[] array8 = new string[2] { text10, text11 };
			string text12 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGJ());
			File.SetAttributes(text10, File.GetAttributes(text10) | FileAttributes.ReadOnly);
			bool result = ReplayBufferService.FinalizePieceAsync(exe, text11, array8, text12, 120000).GetAwaiter().GetResult();
			int num14;
			int num15;
			if (result)
			{
				(num14, num15) = Frames(exe, text12);
			}
			else
			{
				num14 = 0;
				num15 = 0;
			}
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGj(), result && num14 == item2 && num15 == 0 && Math.Abs(Duration(exe, text12) - 6.0) <= 0.15, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGK(), WebcamDevices.FileHasMediaData(text12) && !File.Exists(text11), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			if (File.Exists(text10))
			{
				File.SetAttributes(text10, FileAttributes.Normal);
			}
			File.WriteAllBytes(text10, UpTo(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfl()));
			File.WriteAllBytes(text11, UpTo(array2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfl()));
			bool flag4 = !ReplayBufferService.FinalizePieceAsync(Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGk()), text11, array8, Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGL()), 120000).GetAwaiter().GetResult();
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGl(), flag4 && File.Exists(text10) && File.Exists(text11) && Same(File.ReadAllBytes(text10), UpTo(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfl())) && Same(File.ReadAllBytes(text11), UpTo(array2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfl())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string[] array9 = array8;
			for (int i = 0; i < array9.Length; i++)
			{
				File.SetLastWriteTimeUtc(array9[i], DateTime.UtcNow.AddMinutes(-20.0));
			}
			string path3 = Path.Combine(text9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGM());
			File.WriteAllText(path3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGm());
			File.SetLastWriteTimeUtc(path3, DateTime.UtcNow.AddMinutes(-20.0));
			var (flag5, failDetail2) = ReplayBufferService.JoinPiecesAsync(exe, array8, Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGN()), text9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sQ()).GetAwaiter().GetResult();
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGn(), flag5 && array8.All(File.Exists), failDetail2);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGO(), !File.Exists(path3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text13 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGo());
			int num16 = Exec(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGP() + text13 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGp(), num16 == 0 && AudioIdentity(exe, text13) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGQ(), AudioIdentity(exe, text13));
			string text14 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGq());
			string exe3 = exe;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvr());
			defaultInterpolatedStringHandler.AppendFormatted(text13);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGR());
			defaultInterpolatedStringHandler.AppendFormatted(text14);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			int num17 = Exec(exe3, defaultInterpolatedStringHandler.ToStringAndClear());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGr(), num17 == 0 && AudioIdentity(exe, text14).Split('|').Length == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text15 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGS());
			string text16 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGs());
			File.Copy(text13, text15);
			bool result2 = ReplayBufferService.FinalizePieceAsync(exe, text15, new string[1] { text15 }, text16, 120000).GetAwaiter().GetResult();
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGT(), result2 && AudioIdentity(exe, text16) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text17 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGt());
			Directory.CreateDirectory(text17);
			string text18 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGU());
			var (flag6, failDetail3) = ReplayBufferService.JoinPiecesAsync(exe, new string[2] { text13, text13 }, text18, text17, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGu()).GetAwaiter().GetResult();
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGV(), flag6 && AudioIdentity(exe, text18) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGQ(), failDetail3);
			string text19 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGv());
			Directory.CreateDirectory(text19);
			string text20 = Path.Combine(text19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGW());
			File.Copy(text13, text20);
			File.SetLastWriteTimeUtc(text20, DateTime.UtcNow.AddMinutes(-2.0));
			int result3 = ReplayBufferService.SweepPartFilesAsync(exe, text19).GetAwaiter().GetResult();
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGw(), result3 == 1 && AudioIdentity(exe, Path.Combine(text19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGX())) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text21 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGx());
			int num18 = Exec(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGY() + text21 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			byte[] array10 = File.ReadAllBytes(text21);
			using (ReplayRingBuffer replayRingBuffer7 = NewRing(() => t))
			{
				Feed(replayRingBuffer7, array10, ref t, 2.0);
				replayRingBuffer7.EndStream();
				List<string> list9 = Pieces(replayRingBuffer7, 600.0, dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGy());
				string text22 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGZ());
				bool flag7 = list9.Count == 1 && ReplayBufferService.FinalizePieceAsync(exe, list9[0], list9, text22, 120000).GetAwaiter().GetResult();
				int num19;
				int num20;
				if (flag7)
				{
					(num19, num20) = Frames(exe, text22);
				}
				else
				{
					num19 = 0;
					num20 = 0;
				}
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGz(), num18 == 0 && array10.Length < 4096 && flag7 && num19 == 60 && num20 == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			string text23 = Path.Combine(text19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgA());
			File.Copy(text21, text23);
			File.SetLastWriteTimeUtc(text23, DateTime.UtcNow.AddMinutes(-2.0));
			int result4 = ReplayBufferService.SweepPartFilesAsync(exe, text19).GetAwaiter().GetResult();
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cga(), result4 == 1 && WebcamDevices.FileHasMediaData(Path.Combine(text19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgB())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text24 = Path.Combine(text19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgb());
			byte[] array11 = Head(array10);
			File.WriteAllBytes(text24, array11);
			File.SetLastWriteTimeUtc(text24, DateTime.UtcNow.AddMinutes(-2.0));
			int result5 = ReplayBufferService.SweepPartFilesAsync(exe, text19).GetAwaiter().GetResult();
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgC(), result5 == 0 && !WebcamDevices.FileHasMediaData(text24) && !ReplayBufferService.SnapshotMayContainMedia(new string[1] { text24 }) && Same(File.ReadAllBytes(text24), array11) && !File.Exists(Path.Combine(text19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgc())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text25 = Path.Combine(text19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgD());
			File.Copy(text21, text25);
			bool flag8 = WebcamDevices.FileHasMediaData(text25);
			using (new FileStream(text25, FileMode.Open, FileAccess.Read, FileShare.Delete))
			{
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgd(), flag8 && !WebcamDevices.FileHasMediaData(text25) && ReplayBufferService.SnapshotMayContainMedia(new string[1] { text25 }) && File.Exists(text25), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			string text26 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgE());
			Directory.CreateDirectory(text26);
			string text27 = Path.Combine(text26, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cge());
			string text28 = Path.Combine(text26, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgF());
			File.Copy(text21, text27);
			File.SetLastWriteTimeUtc(text27, DateTime.UtcNow.AddMinutes(-2.0));
			File.WriteAllBytes(text28, new byte[array10.Length + 512]);
			ReplayBufferService.SweepPartFilesAsync(exe, text26).GetAwaiter().GetResult();
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgf(), File.Exists(text27) && Same(File.ReadAllBytes(text27), array10), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string exe4 = exe;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvr());
			defaultInterpolatedStringHandler.AppendFormatted(text21);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgG());
			defaultInterpolatedStringHandler.AppendFormatted(text28);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			int num21 = Exec(exe4, defaultInterpolatedStringHandler.ToStringAndClear());
			ReplayBufferService.SweepPartFilesAsync(exe, text26).GetAwaiter().GetResult();
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgg(), num21 == 0 && !File.Exists(text27) && WebcamDevices.FileHasMediaData(text28), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string corruptWork = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgH());
			Directory.CreateDirectory(corruptWork);
			string[] array12 = new string[3]
			{
				Path.Combine(corruptWork, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgh()),
				Path.Combine(corruptWork, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgI()),
				Path.Combine(corruptWork, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgi())
			};
			File.Copy(text, array12[0]);
			File.Copy(text2, array12[1]);
			File.Copy(text, array12[2]);
			string guardedFinal = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgJ());
			string partialControl = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgj());
			bool damagedDerived = false;
			(bool Ok, string Why) result6 = ReplayBufferService.JoinPiecesAsync(exe, array12, guardedFinal, corruptWork, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ol(), delegate(double progress)
			{
				if (progress >= 1.0 && File.Exists(guardedFinal))
				{
					File.Copy(guardedFinal, partialControl);
				}
				else if (!damagedDerived && !(progress < 0.5))
				{
					damagedDerived = true;
					string path4 = Path.Combine(corruptWork, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCq());
					byte[] array14 = File.ReadAllBytes(path4);
					(string, int, int) tuple15 = TopBoxes(array14).First(((string Type, int Start, int Size) box) => box.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiD());
					Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awI()).CopyTo(array14, tuple15.Item2 + 4);
					File.WriteAllBytes(path4, array14);
				}
			}).GetAwaiter().GetResult();
			bool item7 = result6.Ok;
			string item8 = result6.Why;
			int num22 = (File.Exists(partialControl) ? Frames(exe, partialControl).Frames : 0);
			string name14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgK();
			bool ok13 = damagedDerived && item8.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgk(), StringComparison.Ordinal) && num22 > 0 && num22 < 2 * item + item2;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 3);
			defaultInterpolatedStringHandler.AppendFormatted(item8);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgL());
			defaultInterpolatedStringHandler.AppendFormatted(num22);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(2 * item + item2);
			R(name14, ok13, defaultInterpolatedStringHandler.ToStringAndClear());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgl(), !item7 && !File.Exists(guardedFinal) && array12.All(File.Exists) && Same(File.ReadAllBytes(array12[0]), array) && Same(File.ReadAllBytes(array12[1]), array2) && Same(File.ReadAllBytes(array12[2]), array), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text29 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgM());
			string text30 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgm());
			byte[] subArray = array[..SecondMdatMiddle(array)];
			File.WriteAllBytes(text29, subArray);
			string exe5 = exe;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvr());
			defaultInterpolatedStringHandler.AppendFormatted(text29);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgG());
			defaultInterpolatedStringHandler.AppendFormatted(text30);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			int num23 = Exec(exe5, defaultInterpolatedStringHandler.ToStringAndClear());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgN(), num23 == 0 && WebcamDevices.FileHasMediaData(text30), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			bool result7 = ReplayBufferService.FinalizePieceAsync(exe, text29, new string[1] { text29 }, Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgn()), 120000).GetAwaiter().GetResult();
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgO(), !result7 && File.Exists(text29) && Same(File.ReadAllBytes(text29), subArray), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			try
			{
				Directory.Delete(dir, recursive: true);
			}
			catch
			{
			}
		}
		string value3;
		if (_fail != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(32, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgo());
			defaultInterpolatedStringHandler2.AppendFormatted(_fail);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value3 = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			value3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgP();
		}
		Console.WriteLine(value3);
		return (_fail != 0) ? 1 : 0;
		string Make(string path2, string size, int sec, string pattern)
		{
			string text31 = Path.Combine(dir, path2);
			string[] array13 = new string[6];
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(110, 4);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgu());
			defaultInterpolatedStringHandler3.AppendFormatted(pattern);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgV());
			defaultInterpolatedStringHandler3.AppendFormatted(size);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgv());
			defaultInterpolatedStringHandler3.AppendFormatted(30);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgW());
			defaultInterpolatedStringHandler3.AppendFormatted(sec);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			array13[0] = defaultInterpolatedStringHandler3.ToStringAndClear();
			array13[1] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgw();
			defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(39, 1);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgX());
			defaultInterpolatedStringHandler3.AppendFormatted(60);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			array13[2] = defaultInterpolatedStringHandler3.ToStringAndClear();
			array13[3] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgx();
			array13[4] = text31;
			array13[5] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk();
			string args = string.Concat(array13);
			if (Exec(exe, args) != 0 || !File.Exists(text31))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			return text31;
		}
	}

	private static ReplayRingBuffer NewRing(Func<long> clock)
	{
		return new ReplayRingBuffer(67108864)
		{
			Now = clock
		};
	}

	private static string AudioIdentity(string exe, string path)
	{
		string item = Capture(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsI() + path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk()).Err;
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), from Match m in Regex.Matches(item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgp())
			where m.Value.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCP(), StringComparison.Ordinal)
			select Regex.Match(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCp()).Groups[1].Value.Trim() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + Regex.Match(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCQ()).Groups[1].Value);
	}

	private static void Feed(ReplayRingBuffer ring, byte[] data, ref long t, double seconds)
	{
		Random random = new Random(1405);
		long num = t;
		int num2;
		for (int i = 0; i < data.Length; i += num2)
		{
			num2 = Math.Min(data.Length - i, random.Next(1, 70000));
			t = num + (long)(Math.Min(seconds, seconds * (double)i / (double)data.Length + 2.0) * 10000000.0);
			ring.Append(data, i, num2);
		}
		t = num + (long)(seconds * 10000000.0);
	}

	private static List<string> Pieces(ReplayRingBuffer ring, double seconds, string dir, string tag)
	{
		List<string> paths = new List<string>();
		ring.WritePieces(seconds, delegate(int k)
		{
			string path = dir;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
			defaultInterpolatedStringHandler.AppendFormatted(tag);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			defaultInterpolatedStringHandler.AppendFormatted(k);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgQ());
			string text = Path.Combine(path, defaultInterpolatedStringHandler.ToStringAndClear());
			paths.Add(text);
			return new FileStream(text, FileMode.Create, FileAccess.Write);
		});
		return paths;
	}

	private static IEnumerable<(string Type, int Start, int Size)> TopBoxes(byte[] b)
	{
		int size;
		for (int o = 0; o + 8 <= b.Length; o += size)
		{
			size = (b[o] << 24) | (b[o + 1] << 16) | (b[o + 2] << 8) | b[o + 3];
			if (size >= 8)
			{
				yield return (Type: Encoding.ASCII.GetString(b, o + 4, 4), Start: o, Size: size);
				continue;
			}
			break;
		}
	}

	private static byte[] Head(byte[] b)
	{
		return b[..TopBoxes(b).First(delegate((string Type, int Start, int Size) x)
		{
			var (text, _, _) = x;
			return (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWM() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eic()) ? true : false;
		}).Start];
	}

	private static byte[] UpTo(byte[] b, string type, int nth = 1)
	{
		return b[..(from x in TopBoxes(b)
			where x.Type == type
			select x).Skip(nth - 1).First().Start];
	}

	private static int SecondMdatMiddle(byte[] b)
	{
		(string, int, int) tuple = (from x in TopBoxes(b)
			where x.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkZ()
			select x).Skip(1).First();
		return tuple.Item2 + tuple.Item3 / 2;
	}

	private static bool Same(byte[] x, byte[] y)
	{
		return x.AsSpan().SequenceEqual(y);
	}

	private static string Remuxed(string exe, string raw)
	{
		string text = raw.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgq());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvr());
		defaultInterpolatedStringHandler.AppendFormatted(raw);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cGR());
		defaultInterpolatedStringHandler.AppendFormatted(text);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		Exec(exe, defaultInterpolatedStringHandler.ToStringAndClear());
		return text;
	}

	private static int Exec(string exe, string args)
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo(exe, args)
			{
				UseShellExecute = false,
				RedirectStandardError = true,
				RedirectStandardOutput = true,
				CreateNoWindow = true
			});
			if (process == null)
			{
				return -1;
			}
			Task<string> task = process.StandardOutput.ReadToEndAsync();
			process.StandardError.ReadToEnd();
			task.Wait();
			process.WaitForExit(120000);
			return process.ExitCode;
		}
		catch
		{
			return -1;
		}
	}

	private static (string Out, string Err) Capture(string exe, string args)
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo(exe, args)
			{
				UseShellExecute = false,
				RedirectStandardError = true,
				RedirectStandardOutput = true,
				CreateNoWindow = true
			});
			if (process == null)
			{
				return (Out: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Err: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			Task<string> task = process.StandardOutput.ReadToEndAsync();
			string item = process.StandardError.ReadToEnd();
			process.WaitForExit(120000);
			return (Out: task.Result, Err: item);
		}
		catch
		{
			return (Out: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Err: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	private static double Duration(string exe, string path)
	{
		if (!File.Exists(path))
		{
			return 0.0;
		}
		Match match = Regex.Match(Capture(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsI() + path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk()).Err, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgR());
		if (!match.Success)
		{
			return 0.0;
		}
		return (double)(int.Parse(match.Groups[1].Value) * 3600 + int.Parse(match.Groups[2].Value) * 60) + double.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
	}

	private static (int Frames, int Errors) Frames(string exe, string path)
	{
		if (!File.Exists(path))
		{
			return (Frames: 0, Errors: 0);
		}
		string item = Capture(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsw() + path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgr()).Err;
		int item2 = 0;
		int num = 0;
		string[] array = item.Split('\r', '\n');
		foreach (string text in array)
		{
			Match match = Regex.Match(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgS());
			if (match.Success)
			{
				item2 = int.Parse(match.Groups[1].Value);
			}
			else if (text.Trim().Length > 0)
			{
				num++;
			}
		}
		return (Frames: item2, Errors: num);
	}

	private static bool Monotonic(string exe, string path, out string detail)
	{
		detail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (!File.Exists(path))
		{
			detail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgs();
			return false;
		}
		Dictionary<string, long> dictionary = new Dictionary<string, long>();
		int num = 0;
		string[] array = Capture(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsw() + path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgT()).Out.Split('\n');
		foreach (string text in array)
		{
			if (text.StartsWith('#') || text.Trim().Length == 0)
			{
				continue;
			}
			string[] array2 = text.Split(',');
			if (array2.Length >= 3 && long.TryParse(array2[1].Trim(), out var result))
			{
				string text2 = array2[0].Trim();
				if (dictionary.TryGetValue(text2, out var value) && result <= value)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgt());
					defaultInterpolatedStringHandler.AppendFormatted(text2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
					defaultInterpolatedStringHandler.AppendFormatted(value);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
					defaultInterpolatedStringHandler.AppendFormatted(result);
					detail = defaultInterpolatedStringHandler.ToStringAndClear();
					return false;
				}
				dictionary[text2] = result;
				num++;
			}
		}
		if (dictionary.Count < 2 || num == 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgU());
			defaultInterpolatedStringHandler2.AppendFormatted(dictionary.Count);
			detail = defaultInterpolatedStringHandler2.ToStringAndClear();
			return false;
		}
		return true;
	}
}
