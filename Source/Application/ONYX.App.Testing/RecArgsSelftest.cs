using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ONYX.App.Forms;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class RecArgsSelftest
{
	private static int _fail;

	private const string FieldArgs = "-hide_banner -y -loglevel warning -stats -init_hw_device d3d11va=dx -init_hw_device cuda=cu -filter_hw_device dx -f f32le -ar 48000 -ac 2 -thread_queue_size 2048 -i \\\\.\\pipe\\<PIPE> -f f32le -ar 48000 -ac 2 -thread_queue_size 2048 -i \\\\.\\pipe\\<PIPE> -filter_complex \"ddagrab=output_idx=0:framerate=30:draw_mouse=1[g];[g]hwdownload,format=bgra,scale=-2:1080,format=nv12,setparams=range=tv:colorspace=bt470bg:color_primaries=bt709:color_trc=iec61966-2-1[v];[0:a]aresample=async=1:first_pts=0,asplit[sa1][sa2];[1:a]aresample=async=1:first_pts=0,asplit[ma1][ma2];[sa1][ma1]amix=inputs=2:duration=longest[mix]\" -map \"[v]\" -map \"[mix]\" -map \"[ma2]\" -map \"[sa2]\" -c:v hevc_nvenc -preset p5 -tune hq -rc vbr -cq 32 -maxrate 2155k -bufsize 4310k -spatial-aq 1 -aq-strength 8 -bf 2 -fps_mode passthrough -c:a aac -b:a 192k -g 120 -movflags <FLAGS> -frag_duration 1000000 -flush_packets 1 \"<OUT>\"";

	private const string RingField1140ZeroCopy = "-hide_banner -y -loglevel warning -stats -init_hw_device d3d11va -f f32le -ar 48000 -ac 2 -thread_queue_size 2048 -i \\\\.\\pipe\\onyx_ring_a1_sys -filter_complex \"ddagrab=output_idx=0:framerate=60:draw_mouse=1,setparams=range=tv:colorspace=bt470bg:color_primaries=bt709:color_trc=iec61966-2-1[v]\" -filter_complex \"[0:a]aresample=async=1:first_pts=0[a0]\" -map \"[v]\" -map \"[a0]\" -c:v h264_nvenc -preset p5 -tune ll -rc vbr -cq 22 -maxrate 13653k -bufsize 27306k -spatial-aq 1 -aq-strength 8 -fps_mode passthrough -c:a aac -b:a 192k -g 120 -movflags [REDACTED] -f mp4 \\\\.\\pipe\\onyx_ring_8324_1";

	private const string RingField1140Bridge = "-hide_banner -y -loglevel warning -stats -init_hw_device d3d11va=dx -init_hw_device cuda=cu -filter_hw_device dx -f f32le -ar 48000 -ac 2 -thread_queue_size 2048 -i \\\\.\\pipe\\onyx_ring_a2_sys -f f32le -ar 48000 -ac 2 -thread_queue_size 2048 -i \\\\.\\pipe\\onyx_ring_a2_mic -filter_complex \"ddagrab=output_idx=0:framerate=60:draw_mouse=1[g];[g]hwdownload,format=bgra,scale=-2:720,format=nv12,setparams=range=tv:colorspace=bt470bg:color_primaries=bt709:color_trc=iec61966-2-1[v]\" -filter_complex \"[0:a]aresample=async=1:first_pts=0,asplit[sa1][sa2];[1:a]aresample=async=1:first_pts=0,asplit[ma1][ma2];[sa1][ma1]amix=inputs=2:duration=longest[mix]\" -map \"[v]\" -map \"[mix]\" -map \"[ma2]\" -map \"[sa2]\" -c:v h264_nvenc -preset p5 -tune ll -rc vbr -cq 22 -maxrate 2941k -bufsize 5882k -spatial-aq 1 -aq-strength 8 -fps_mode passthrough -c:a aac -b:a 320k -g 120 -movflags [REDACTED] -f mp4 \\\\.\\pipe\\onyx_ring_13808_2";

	private static void R(string name, bool ok, string detail)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
		defaultInterpolatedStringHandler.AppendFormatted<string>(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -38);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(detail);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!ok)
		{
			_fail++;
		}
	}

	private static string Normalize(string s)
	{
		s = Regex.Replace(s, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cav());
		s = Regex.Replace(s, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caw());
		s = Regex.Replace(s, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cax());
		s = Regex.Replace(s, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cay());
		return s;
	}

	public static int Run()
	{
		_fail = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caZ());
		HwEncoder.SetNvPackLevel(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz(), HwEncoder.NvPack.Full);
		RecorderService.RecOptions recOptions = new RecorderService.RecOptions(30, 32, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz(), SysAudio: true, Mic: true, SepTrack: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO(), 192, null, 1080, Intermediate: false, null, 2155, 0, 0, LightIntermediate: false, CaptureOnEncGpu: false, 1440, LowImpact: true, RecorderService.CaptureBackend.Ddagrab, AllowWgcFallback: true, 0, 0L);
		using AudioCaptureService audioCaptureService = new AudioCaptureService(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBA());
		(string, string, string, string) tuple = audioCaptureService.BuildArgs(sysOk: true, micOk: true, sepTrack: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO(), 192);
		string aIn = tuple.Item1;
		string aGraph = tuple.Item2;
		string aMap = tuple.Item3;
		string aEnc = tuple.Item4;
		(string, bool, bool, string, string) tuple2 = RecorderService.SegmentArgs(recOptions, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz(), 30, 32, aIn, aGraph, aMap, aEnc, sysOn: true, micOn: true, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBa());
		string text = Normalize(tuple2.Item1);
		string text2 = Normalize(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBB());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBb(), text == text2, (text == text2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBC() : ("ACTUAL>>>" + text));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBc(), tuple2.Item4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBD(), tuple2.Item4);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBd(), !tuple2.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBE());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBe(), tuple2.Item3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBF());
		(string, bool, bool, string, string) tuple3 = RecorderService.SegmentArgs(recOptions, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz(), 30, 32, aIn, aGraph, aMap, aEnc, sysOn: true, micOn: true, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBa(), gateAudio: true);
		string text3 = tuple3.Item1.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBg());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBH(), tuple3.Item1.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBh()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBI());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBi(), tuple3.Item1.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBJ()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBj());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBK(), text3 == tuple2.Item1, (text3 == tuple2.Item1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBk() : FirstDiff(tuple2.Item1, text3));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBL(), tuple3.Item1 != tuple2.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chw());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBl(), AudioCaptureService.FilterArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), gated: true) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBN());
		Func<double, double> M = (double v) => MainWindow.MigrateRecMb(v);
		string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBn();
		bool ok = M(15.0) == 30.0 && M(35.0) == 75.0 && M(70.0) == 150.0 && M(10.0) == 10.0 && M(100.0) == 200.0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBO());
		defaultInterpolatedStringHandler.AppendFormatted(M(15.0));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBo());
		defaultInterpolatedStringHandler.AppendFormatted(M(35.0));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUs());
		defaultInterpolatedStringHandler.AppendFormatted(M(70.0));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBP());
		defaultInterpolatedStringHandler.AppendFormatted(M(10.0));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBp());
		defaultInterpolatedStringHandler.AppendFormatted(M(100.0));
		R(name7, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBQ(), Enumerable.Range(10, 90).All((int v) => M(v + 1) >= M(v) && M(v) >= (double)v), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBq());
		Func<double, bool, int> func = (double mb, bool cpu) => MainWindow.RecCappedCq(mb, cpu);
		string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBR();
		bool ok2 = func(30.0, arg2: false) == 30 && func(75.0, arg2: false) == 24 && func(150.0, arg2: false) == 19 && func(200.0, arg2: false) == 19;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBr());
		defaultInterpolatedStringHandler.AppendFormatted(func(30.0, arg2: false));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBS());
		defaultInterpolatedStringHandler.AppendFormatted(func(75.0, arg2: false));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBs());
		defaultInterpolatedStringHandler.AppendFormatted(func(150.0, arg2: false));
		R(name8, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBT(), func(30.0, arg2: true) == 24 && func(75.0, arg2: true) == 21 && func(150.0, arg2: true) == 18, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBt());
		string name9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBU();
		bool ok3 = func(M(35.0), arg2: false) < MainWindow.CappedCq(35.0, cpuEnc: false);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBu());
		defaultInterpolatedStringHandler.AppendFormatted(MainWindow.CappedCq(35.0, cpuEnc: false));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBV());
		defaultInterpolatedStringHandler.AppendFormatted(func(M(35.0), arg2: false));
		R(name9, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBv(), MainWindow.CappedCq(15.0, cpuEnc: false) == 34 && MainWindow.CappedCq(35.0, cpuEnc: false) == 28 && MainWindow.CappedCq(70.0, cpuEnc: false) == 22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBW());
		CursorRow(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBy(), recOptions with
		{
			Backend = RecorderService.CaptureBackend.Ddagrab
		}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBz());
		ReplayBufferService.BufOptions bufOptions = new ReplayBufferService.BufOptions(30, 35, 60, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz(), SysAudio: true, Mic: false, SepTrack: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO(), 192);
		string text4 = ReplayBufferService.GrabArgs(bufOptions, 30);
		string text5 = ReplayBufferService.GrabArgs(bufOptions with
		{
			Cursor = false
		}, 30);
		bool flag = text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBZ()) && text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBz()) && text5 == text4.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBz());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbA(), flag, flag ? text5 : FirstDiff(text4.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBz()), text5));
		RingRows();
		int num = RecorderService.FinalizeTimeoutMs(14899530956L);
		string name10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cba();
		bool ok4 = num >= 600000;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
		defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbB());
		R(name10, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbb(), 60000 < num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbC() + num / 1000 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
		string name11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbc();
		int num2 = RecorderService.FinalizeTimeoutMs(10000000L);
		R(name11, num2 >= 60000 && num2 < 61000, RecorderService.FinalizeTimeoutMs(10000000L) / 1000 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbD());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbd(), RecorderService.FinalizeTimeoutMs(2000000000L) < RecorderService.FinalizeTimeoutMs(4000000000L) && RecorderService.FinalizeTimeoutMs(long.MaxValue) == int.MaxValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbE());
		string[] array = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbe()
		};
		string label2;
		foreach (string text6 in array)
		{
			string label;
			string text7 = HwEncoder.FileDeviceArgs(text6, hwDecode: true, out label);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbF() + text6, text7 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbf() && label.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbG()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbg());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbH() + text6, HwEncoder.FileDeviceArgs(text6, hwDecode: false, out label2) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbh());
		}
		array = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd()
		};
		foreach (string text8 in array)
		{
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbi() + text8, HwEncoder.FileDeviceArgs(text8, hwDecode: true, out label2) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbj());
		}
		string value;
		if (_fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbK());
			defaultInterpolatedStringHandler.AppendFormatted(_fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbk();
		}
		Console.WriteLine(value);
		return (_fail != 0) ? 1 : 0;
		void CursorRow(string name6, RecorderService.RecOptions o, string on, string off)
		{
			string item = RecorderService.SegmentArgs(o, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz(), 30, 32, aIn, aGraph, aMap, aEnc, sysOn: true, micOn: true, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBa()).Args;
			string item2 = RecorderService.SegmentArgs(o with
			{
				Cursor = false
			}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz(), 30, 32, aIn, aGraph, aMap, aEnc, sysOn: true, micOn: true, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBa()).Args;
			bool flag2 = item.Contains(on) && !item.Contains(off) && item2.Contains(off) && item2 == item.Replace(on, off);
			R(name6, flag2, flag2 ? (on + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx() + off) : FirstDiff(item.Replace(on, off), item2));
		}
	}

	private static void RingRows()
	{
		HwEncoder.SetNvPackLevel(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ(), HwEncoder.NvPack.Full);
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBf();
		string clock = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bve();
		ReplayBufferService.BufOptions bufOptions = new ReplayBufferService.BufOptions(60, 100, 60, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ(), SysAudio: true, Mic: false, SepTrack: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO(), 192, null, null, LowRam: false, null, CaptureOnEncGpu: true, 22);
		using (AudioCaptureService audioCaptureService = new AudioCaptureService(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbL()))
		{
			(string In, string Graph, string Map, string Enc) tuple = audioCaptureService.BuildArgs(sysOk: true, micOk: false, sepTrack: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO(), 192);
			string item = tuple.In;
			string item2 = tuple.Graph;
			string item3 = tuple.Map;
			string item4 = tuple.Enc;
			ReplayBufferService.RingPlan ringPlan = ReplayBufferService.RingArgs(bufOptions, 1080, item, item2, item3, item4, gated: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbl());
			ReplayBufferService.RingPlan ringPlan2 = ReplayBufferService.RingArgs(bufOptions, 1080, item, item2, item3, item4, gated: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbl(), omitTap: true);
			string text2 = Normalize(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbM());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbm(), ringPlan.Args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBZ() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbN()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbn());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbO(), Normalize(ringPlan.Args.Replace(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())) == text2, (Normalize(ringPlan.Args.Replace(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())) == text2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbo() : FirstDiff(text2, Normalize(ringPlan.Args.Replace(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))));
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbP(), Normalize(ringPlan2.Args) == text2, (Normalize(ringPlan2.Args) == text2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbp() : FirstDiff(text2, Normalize(ringPlan2.Args)));
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbQ(), ringPlan.ZeroCopy && ringPlan.HwDev == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbq(), ringPlan.HwDev ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string encoder = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ();
			string aCodec = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO();
			int? scaleH = 720;
			ReplayBufferService.BufOptions bufOptions2 = new ReplayBufferService.BufOptions(60, 70, 120, 0, encoder, SysAudio: true, Mic: true, SepTrack: true, aCodec, 320, null, null, LowRam: false, scaleH, CaptureOnEncGpu: true, 22);
			using AudioCaptureService audioCaptureService2 = new AudioCaptureService(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbR());
			(string In, string Graph, string Map, string Enc) tuple2 = audioCaptureService2.BuildArgs(sysOk: true, micOk: true, sepTrack: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO(), 320);
			string item5 = tuple2.In;
			string item6 = tuple2.Graph;
			string item7 = tuple2.Map;
			string item8 = tuple2.Enc;
			ReplayBufferService.RingPlan ringPlan3 = ReplayBufferService.RingArgs(bufOptions2, 1440, item5, item6, item7, item8, gated: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbr());
			string text3 = Normalize(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbS());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbs(), ringPlan3.Args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBZ() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbT()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbt());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbU(), Normalize(ringPlan3.Args.Replace(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())) == text3, (Normalize(ringPlan3.Args.Replace(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())) == text3) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBC() : FirstDiff(text3, Normalize(ringPlan3.Args.Replace(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))));
			ReplayBufferService.BufOptions bufOptions3 = bufOptions with
			{
				SysAudio = false,
				Mic = false
			};
			ReplayBufferService.RingPlan ringPlan4 = ReplayBufferService.RingArgs(bufOptions3, 1080, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), gated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbu());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbV(), !ringPlan4.Args.Contains(text) && ringPlan4.Args.Split(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbv()).Length == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbW());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbw(), !AudioCaptureService.GateCanRelease(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbM()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbx(), AudioCaptureService.GateCanRelease(ringPlan.Args), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbY());
			ReplayBufferService.RingPlan ringPlan5 = ReplayBufferService.RingArgs(bufOptions with
			{
				TrackSourceClock = true
			}, 1080, item, item2, item3, item4, gated: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbl());
			ReplayBufferService.RingPlan ringPlan6 = ReplayBufferService.RingArgs(bufOptions2 with
			{
				TrackSourceClock = true
			}, 1440, item5, item6, item7, item8, gated: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbr());
			ReplayBufferService.RingPlan ringPlan7 = ReplayBufferService.RingArgs(bufOptions3 with
			{
				TrackSourceClock = true
			}, 1080, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), gated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbu());
			ReplayBufferService.RingPlan ringPlan8 = ReplayBufferService.RingArgs(bufOptions with
			{
				TrackSourceClock = true
			}, 1080, item, item2, item3, item4, gated: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbl(), omitTap: true);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cby(), !bufOptions.TrackSourceClock && !bufOptions2.TrackSourceClock && !bufOptions3.TrackSourceClock && new string[4] { ringPlan.Args, ringPlan3.Args, ringPlan4.Args, ringPlan2.Args }.All((string a) => ClockCount(a) == 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbZ());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbz(), ClockCount(ringPlan5.Args) == 1 && ringPlan5.Args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBZ() + clock + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbN()) && ringPlan5.Args.Replace(clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == ringPlan.Args && ringPlan5.ZeroCopy, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCA());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCa(), ClockCount(ringPlan6.Args) == 1 && ringPlan6.Args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBZ() + clock + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbT()) && ringPlan6.Args.Replace(clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == ringPlan3.Args && !ringPlan6.ZeroCopy, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCB());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCb(), ClockCount(ringPlan7.Args) == 1 && !ringPlan7.Args.Contains(text) && ringPlan7.Args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBZ() + clock + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbN()) && ringPlan7.Args.Replace(clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == ringPlan4.Args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCC());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCc(), ClockCount(ringPlan8.Args) == 1 && !ringPlan8.Args.Contains(text) && ringPlan8.Args.Replace(clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == ringPlan2.Args && !AudioCaptureService.GateCanRelease(ringPlan8.Args), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCD());
		}
		int ClockCount(string args)
		{
			return args.Split(new string[1] { clock }, StringSplitOptions.None).Length - 1;
		}
	}

	private static string FirstDiff(string a, string b)
	{
		int num = Math.Min(a.Length, b.Length);
		int i;
		for (i = 0; i < num && a[i] == b[i]; i++)
		{
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCd());
		defaultInterpolatedStringHandler.AppendFormatted(i);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCE());
		int num2 = Math.Max(0, i - 40);
		defaultInterpolatedStringHandler.AppendFormatted(a.Substring(num2, Math.Min(a.Length, i + 60) - num2));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCe());
		num2 = Math.Max(0, i - 40);
		defaultInterpolatedStringHandler.AppendFormatted(b.Substring(num2, Math.Min(b.Length, i + 60) - num2));
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}
}
