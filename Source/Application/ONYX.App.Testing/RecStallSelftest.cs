using System;
using System.Runtime.CompilerServices;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class RecStallSelftest
{
	private static int _fails;

	private static readonly string TicketTail = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cDA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cDa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cDB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cDb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cDC());

	private static void C(string name, string got, string want, string why)
	{
		bool flag = got == want;
		if (!flag)
		{
			_fails++;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 5);
		defaultInterpolatedStringHandler.AppendFormatted<string>(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -40);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPQ());
		defaultInterpolatedStringHandler.AppendFormatted(got);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPq());
		defaultInterpolatedStringHandler.AppendFormatted(want);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPR());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static bool OldStallRule(RecorderService.CaptureBackend b, bool allow, bool fullScreen, long hwnd, bool stallFellBack)
	{
		bool flag = allow && !stallFellBack && fullScreen && hwnd == 0;
		if (flag)
		{
			flag = (b == RecorderService.CaptureBackend.Ddagrab);
		}
		return flag;
	}

	public static int Run()
	{
		_fails = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCl());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCM(), RecorderService.BestErrorLine(TicketTail), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCN());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCn(), RecorderService.BestErrorLine(TicketTail, captureFirst: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCo());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCP(), RecorderService.BestErrorLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCp(), captureFirst: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCq());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCR(), RecorderService.BestErrorLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCr(), captureFirst: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCs());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCT(), RecorderService.BestErrorLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCt(), captureFirst: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCu());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCV(), RecorderService.CaptureLossCause(TicketTail) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCW());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCw(), $"{RecorderService.StallHasLowerRung(RecorderService.CaptureBackend.Ddagrab, allowFallback: true, fullScreen: false, 4660L, wgcTried: false, wgcSupported: true)}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCx(), $"{RecorderService.StallHasLowerRung(RecorderService.CaptureBackend.Ddagrab, allowFallback: true, fullScreen: true, 0L, wgcTried: false, wgcSupported: true)}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCY());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCy(), $"{RecorderService.StallHasLowerRung(RecorderService.CaptureBackend.Wgc, allowFallback: true, fullScreen: true, 0L, wgcTried: false, wgcSupported: true)}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCZ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCz(), $"{RecorderService.StallHasLowerRung(RecorderService.CaptureBackend.Ddagrab, allowFallback: true, fullScreen: true, 0L, wgcTried: true, wgcSupported: true)}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccA());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cca(), $"{RecorderService.StallHasLowerRung(RecorderService.CaptureBackend.Ddagrab, allowFallback: true, fullScreen: true, 0L, wgcTried: false, wgcSupported: false)}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccB());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccb();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(RecorderService.StallHasLowerRung(RecorderService.CaptureBackend.Ddagrab, allowFallback: true, fullScreen: true, 4660L, wgcTried: false, wgcSupported: true));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(RecorderService.StallHasLowerRung(RecorderService.CaptureBackend.Ddagrab, allowFallback: true, fullScreen: false, 0L, wgcTried: false, wgcSupported: true));
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccc());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccD(), $"{RecorderService.StallHasLowerRung(RecorderService.CaptureBackend.Ddagrab, allowFallback: false, fullScreen: true, 0L, wgcTried: false, wgcSupported: true)}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccd());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccF(), $"{OldStallRule(RecorderService.CaptureBackend.Ddagrab, allow: true, fullScreen: true, 0L, stallFellBack: true)}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccf());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccG(), $"{OldStallRule(RecorderService.CaptureBackend.Ddagrab, allow: true, fullScreen: true, 0L, stallFellBack: true) == RecorderService.StallHasLowerRung(RecorderService.CaptureBackend.Ddagrab, allowFallback: true, fullScreen: true, 0L, wgcTried: false, wgcSupported: true)}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccg());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccH(), $"{RecorderService.BestErrorLine(TicketTail) == RecorderService.BestErrorLine(TicketTail, captureFirst: true)}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cch());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccI(), $"{RecorderService.NextCaptureBackend(RecorderService.CaptureBackend.Ddagrab, allowFallback: true, fullScreen: false, 327840L, wgcTried: false, wgcSupported: true)}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cci(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccJ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccj(), (RecorderService.NextCaptureBackend(RecorderService.CaptureBackend.Ddagrab, allowFallback: true, fullScreen: false, 327840L, wgcTried: false, wgcSupported: false)?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccK());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cck(), (RecorderService.NextCaptureBackend(RecorderService.CaptureBackend.Ddagrab, allowFallback: true, fullScreen: false, 327840L, wgcTried: true, wgcSupported: true)?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccL());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccl(), (RecorderService.NextCaptureBackend(RecorderService.CaptureBackend.Wgc, allowFallback: true, fullScreen: false, 327840L, wgcTried: true, wgcSupported: true)?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccM());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccm(), (RecorderService.NextCaptureBackend(RecorderService.CaptureBackend.Ddagrab, allowFallback: false, fullScreen: false, 327840L, wgcTried: false, wgcSupported: true)?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccN());
		RecorderService.CaptureFrameWatch captureFrameWatch = new RecorderService.CaptureFrameWatch();
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccn();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(captureFrameWatch.Stalled(11.0, 0L));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(captureFrameWatch.Stalled(12.0, 0L));
		C(name2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cco());
		RecorderService.CaptureFrameWatch captureFrameWatch2 = new RecorderService.CaptureFrameWatch();
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccP();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(captureFrameWatch2.Stalled(1.0, 1L));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(captureFrameWatch2.Stalled(12.0, 1L));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(captureFrameWatch2.Stalled(13.0, 1L));
		C(name3, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccQ());
		RecorderService.CaptureFrameWatch captureFrameWatch3 = new RecorderService.CaptureFrameWatch();
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccq();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(captureFrameWatch3.Stalled(1.0, 1L));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(captureFrameWatch3.Stalled(11.0, 300L));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(captureFrameWatch3.Stalled(22.0, 301L));
		C(name4, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccr());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccS(), $"{FfmpegRunner.ReadFrameCount(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccs())}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccT());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cct(), (FfmpegRunner.ReadFrameCount(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccU())?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccu());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccV(), (FfmpegRunner.ReadFrameCount(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccv())?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccW());
		string value;
		if (_fails != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccw());
			defaultInterpolatedStringHandler.AppendFormatted(_fails);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccX();
		}
		Console.WriteLine(value);
		return (_fails != 0) ? 1 : 0;
	}
}
