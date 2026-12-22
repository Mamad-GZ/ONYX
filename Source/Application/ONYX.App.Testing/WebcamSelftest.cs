using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.App.Forms;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class WebcamSelftest
{
	private static int _fail;

	private const string ListDevices = "[in#0 @ 0000026b7317f400] \"DroidCam Source 3\" (video)\n[in#0 @ 0000026b7317f400]   Alternative name \"@device_pnp_\\\\?\\root#media#0000#{65e8773d-8f56-11d0-a3b9-00a0c9223196}\\global\"\n[in#0 @ 0000026b7317f400] \"DroidCam Source 2\" (video)\n[in#0 @ 0000026b7317f400]   Alternative name \"@device_sw_{860BB310-5D01-11D0-BD3B-00A0C911CE86}\\{9E2FBAC0-C951-4AA8-BFA9-4B196644964C}\"\n[in#0 @ 0000026b7317f400] \"OBS Virtual Camera\" (video)\n[in#0 @ 0000026b7317f400]   Alternative name \"@device_sw_{860BB310-5D01-11D0-BD3B-00A0C911CE86}\\{A3FCE0F5-3493-419F-958A-ABA1250EC20B}\"\n[in#0 @ 0000026b7317f400] \"Microphone (DroidCam Virtual Audio)\" (audio)\n[in#0 @ 0000026b7317f400]   Alternative name \"@device_cm_{33D9A762-90C8-11D0-BD43-00A0C911CE86}\\wave_{25ABDCD2-F933-40EC-AA65-55E1A1E161BD}\"\nError opening input file dummy.";

	private const string OptionsObs = "[in#0 @ 0000022e731bf300] DirectShow video device options (from video devices)\n[in#0 @ 0000022e731bf300]  Pin \"Video Output\" (alternative pin name \"Output Pin\")\n[in#0 @ 0000022e731bf300]   pixel_format=nv12  min s=1920x1080 fps=30 max s=1920x1080 fps=30\n[in#0 @ 0000022e731bf300]   pixel_format=yuv420p  min s=1920x1080 fps=30 max s=1920x1080 fps=30\n[in#0 @ 0000022e731bf300]   pixel_format=yuyv422  min s=1920x1080 fps=30 max s=1920x1080 fps=30\nError opening input file video=OBS Virtual Camera.";

	private const string OptionsDroidCam = "[in#0 @ 00000214e4fef580] DirectShow video device options (from video devices)\n[in#0 @ 00000214e4fef580]  Pin \"Capture\" (alternative pin name \"0\")\n[in#0 @ 00000214e4fef580]   pixel_format=bgr24  min s=640x480 fps=1 max s=640x480 fps=29.97\nError opening input file video=DroidCam Source 3.";

	private const string OptionsUsbSynthetic = "[in#0 @ 0000000000000000] DirectShow video device options (from video devices)\n[in#0 @ 0000000000000000]  Pin \"Capture\" (alternative pin name \"0\")\n[in#0 @ 0000000000000000]   pixel_format=yuyv422  min s=640x480 fps=5 max s=640x480 fps=30\n[in#0 @ 0000000000000000]   pixel_format=yuyv422  min s=1280x720 fps=5 max s=1280x720 fps=10\n[in#0 @ 0000000000000000]   vcodec=mjpeg  min s=640x480 fps=5 max s=640x480 fps=30\n[in#0 @ 0000000000000000]   vcodec=mjpeg  min s=1280x720 fps=5 max s=1280x720 fps=60\n[in#0 @ 0000000000000000]   vcodec=mjpeg  min s=1920x1080 fps=5 max s=1920x1080 fps=30\n[in#0 @ 0000000000000000]   unknown compression type 0x34363248 min s=1920x1080 fps=5 max s=1920x1080 fps=30";

	private const string RecordBadSize = "[in#0 @ 0000022b308ff300] Could not set video options\n[in#0 @ 0000022b3090a980] Error opening input: I/O error\nError opening input file video=OBS Virtual Camera.\nError opening input files: I/O error";

	private const string OpenBusySecond = "[in#0 @ 000001b408def280] Could not RenderStream to connect pins\n[in#0 @ 000001b408def040] Error opening input: I/O error\nError opening input file video=DroidCam Source 3.\nError opening input files: I/O error";

	private const string ProgressChunk = "frame=   64 fps= 25 q=19.0 size=       0KiB time=00:00:02.03 bitrate=   0.2kbits/s speed=0.789x elapsed=0:00:02.57    \rframe=   91 fps= 30 q=18.0 Lsize=      49KiB time=00:00:02.93 bitrate= 136.7kbits/s speed=0.957x elapsed=0:00:03.06    ";

	private static void R(string name, bool ok, string detail)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
		defaultInterpolatedStringHandler.AppendFormatted<string>(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -34);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(detail);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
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
		_fail = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJy());
		IReadOnlyList<WebcamDevices.Device> readOnlyList = WebcamDevices.ParseDeviceList(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJZ());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJz(), readOnlyList.Count == 3 && readOnlyList.All((WebcamDevices.Device d) => !d.Name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fri())), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), readOnlyList.Select((WebcamDevices.Device d) => d.Name)));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjA(), readOnlyList.Count == 3 && readOnlyList[0].Path.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dja(), StringComparison.Ordinal) && readOnlyList[2].Path.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjB(), StringComparison.Ordinal), (readOnlyList.Count == 3) ? (readOnlyList[0].Path.Substring(0, 24) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jd() + readOnlyList.Count));
		IReadOnlyList<WebcamDevices.Device> readOnlyList2 = WebcamDevices.ParseDeviceList(string.Join('\n', from text21 in _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJZ().Split('\n')
			where !text21.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frJ())
			select text21));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djb(), readOnlyList2.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jd() + readOnlyList2.Count);
		IReadOnlyList<WebcamDevices.Choice> readOnlyList3 = WebcamDevices.Choices(WebcamDevices.ParseOptions(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjC()));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djc(), readOnlyList3.Count == 1 && readOnlyList3[0].Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjD() && !readOnlyList3[0].Mjpeg, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), readOnlyList3.Select((WebcamDevices.Choice c) => c.Id)));
		IReadOnlyList<WebcamDevices.Choice> readOnlyList4 = WebcamDevices.Choices(WebcamDevices.ParseOptions(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djd()));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjE(), readOnlyList4.Count == 1 && readOnlyList4[0].Fps == 30, (readOnlyList4.Count == 1) ? readOnlyList4[0].Label : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jd() + readOnlyList4.Count));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dje(), readOnlyList4.Count == 1 && readOnlyList4[0].FpsArg == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWT(), (readOnlyList4.Count == 1) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjF() + readOnlyList4[0].FpsArg) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		IReadOnlyList<WebcamDevices.Choice> readOnlyList5 = WebcamDevices.Choices(WebcamDevices.ParseOptions(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djf()));
		string text22 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), readOnlyList5.Select((WebcamDevices.Choice c) => c.Id + (c.Mjpeg ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjG(), text22 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djg(), text22);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjH(), readOnlyList5.Any((WebcamDevices.Choice c) => c.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWW() && !c.Mjpeg), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djh());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjI(), !readOnlyList5.Any((WebcamDevices.Choice c) => c.Fps == 10), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dji());
		WebcamDevices.Choice choice = WebcamDevices.PickAuto(readOnlyList5);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjJ(), choice?.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjK() + choice?.Id);
		IReadOnlyList<WebcamDevices.Choice> readOnlyList6 = WebcamDevices.Choices(new WebcamDevices.Mode[1]
		{
			new WebcamDevices.Mode(1280, 720, 45.0, 60.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
		});
		WebcamDevices.Choice choice2 = WebcamDevices.PickAuto(readOnlyList6);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djk(), readOnlyList6.Count == 1 && choice2?.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djl() + choice2?.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjM());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djm(), WebcamDevices.PickAuto(readOnlyList3)?.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjK() + WebcamDevices.PickAuto(readOnlyList3)?.Id);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjN(), WebcamDevices.Resolve(readOnlyList5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjL())?.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjL() && WebcamDevices.Resolve(readOnlyList5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djn())?.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjO());
		WebcamDevices.Device device = WebcamDevices.Resolve(readOnlyList, readOnlyList[2].Path, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djo());
		WebcamDevices.Device device2 = WebcamDevices.Resolve(readOnlyList, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djp());
		WebcamDevices.Device device3 = WebcamDevices.Resolve(new WebcamDevices.Device[2]
		{
			new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJv()),
			new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJw())
		}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bar(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjQ());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djq(), device?.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djp(), device?.Name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjR(), device2?.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djp(), device2?.Name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djr(), device3 == null, (device3 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : device3.Path);
		WebcamDevices.Device device4 = new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjS());
		WebcamDevices.Device device5 = new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjT());
		WebcamDevices.Device[] devices = new WebcamDevices.Device[2] { device5, device4 };
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djt(), WebcamDevices.Resolve(devices, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjU(), device5.Name) == device4 && WebcamDevices.Resolve(devices, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dju()) == device4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjV());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djv(), WebcamDevices.Resolve(devices, device5.Path, device5.Name) == device5 && WebcamDevices.Resolve(devices, device4.Path, device5.Name) == device4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjW());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djw(), (object)WebcamDevices.Resolve(new WebcamDevices.Device[2]
		{
			device4,
			device4 with
			{
				Path = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjX()
			}
		}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dju()) == null && (object)WebcamDevices.Resolve(devices, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjQ()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djx());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjY(), WebcamDevices.ClassifyOpenError(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djy()) == WebcamDevices.OpenFailure.BadMode, WebcamDevices.ClassifyOpenError(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djy()).ToString());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DjZ(), WebcamDevices.ClassifyOpenError(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djz()) == WebcamDevices.OpenFailure.Busy, WebcamDevices.ClassifyOpenError(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djz()).ToString());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKA(), WebcamDevices.ClassifyOpenError(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKa()) == WebcamDevices.OpenFailure.None, WebcamDevices.ClassifyOpenError(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKa()).ToString());
		long frame;
		double fps;
		double timeSec;
		bool num = WebcamDevices.TryParseProgress(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKa(), out frame, out fps, out timeSec);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKB();
		bool ok = num && frame == 91 && Math.Abs(fps - 30.0) < 0.01 && Math.Abs(timeSec - 2.93) < 0.001;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKb());
		defaultInterpolatedStringHandler.AppendFormatted(frame);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nQ());
		defaultInterpolatedStringHandler.AppendFormatted(F(fps));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKC());
		defaultInterpolatedStringHandler.AppendFormatted(F(timeSec));
		R(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKc(), !WebcamDevices.PrivacyBlocks(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKD(), null), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKd());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKE(), WebcamDevices.PrivacyBlocks(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKe()) && WebcamDevices.PrivacyBlocks(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKe(), null, null), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKF());
		string text23 = WebcamDevices.InputArgs(readOnlyList[0], readOnlyList4[0]);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKf(), text23.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKG()) && !text23.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKg()) && text23.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKH()), text23.Substring(0, Math.Min(text23.Length, 72)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv());
		string text24 = WebcamDevices.InputArgs(new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKI()), readOnlyList5[0]);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKi(), text24.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKJ()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKj());
		WebcamDevices.Device device6 = new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKK());
		R(ok: WebcamDevices.InputArgs(device6, readOnlyList5[0]) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKL(), name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKk(), detail: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKl());
		R(ok: WebcamDevices.InputArgs(device6 with
		{
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dju(),
			Path = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()
		}, readOnlyList4[0]) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKm(), name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKM(), detail: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKN());
		WebcamDevices.Choice choice3 = WebcamDevices.ResolveCaptureMode(device6, Array.Empty<WebcamDevices.Choice>(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKn());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKO(), (object)choice3 != null && choice3.DeviceDefaults && choice3.W == 0 && choice3.H == 0 && choice3.Fps == 0 && choice3.Res == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && choice3.Label == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKP());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKp(), !WebcamDevices.UsesDeviceDefaults(new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKI())) && WebcamDevices.ResolveCaptureMode(new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKI()), readOnlyList5, readOnlyList5[0].Id) == readOnlyList5[0] && (object)WebcamDevices.ResolveCaptureMode(new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKI()), Array.Empty<WebcamDevices.Choice>(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh()) == null && WebcamDevices.InputArgs(new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKI()), readOnlyList5[0]) == text24, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKq());
		WebcamDevices.Layout @default = WebcamDevices.Layout.Default;
		(double, double, double, double) tuple = WebcamDevices.Box(@default, 1.7777777777777777);
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKR();
		bool ok4 = Near(tuple.Item1, 70.0) && Near(tuple.Item2, 68.0) && Near(tuple.Item3, 27.0) && Near(tuple.Item4, 27.0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKr());
		defaultInterpolatedStringHandler.AppendFormatted(F(tuple.Item1));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKS());
		defaultInterpolatedStringHandler.AppendFormatted(F(tuple.Item2));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYD());
		defaultInterpolatedStringHandler.AppendFormatted(F(tuple.Item3));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKs());
		defaultInterpolatedStringHandler.AppendFormatted(F(tuple.Item4));
		R(name2, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, int, int, int) tuple2 = WebcamDevices.BoxPixels(@default, 2560, 1440);
		(int, int, int, int) tuple3 = WebcamDevices.BoxPixels(@default, 5120, 1440);
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKT();
		bool ok5 = tuple2.Item3 == tuple3.Item3 && tuple2.Item4 == tuple3.Item4;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKt());
		defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKU());
		defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item4);
		R(name3, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKu();
		bool ok6 = 2560 - (tuple2.Item1 + tuple2.Item3) == 5120 - (tuple3.Item1 + tuple3.Item3);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKV());
		defaultInterpolatedStringHandler.AppendFormatted(2560 - (tuple2.Item1 + tuple2.Item3));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(5120 - (tuple3.Item1 + tuple3.Item3));
		R(name4, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, int, int, int) tuple4 = WebcamDevices.BoxPixels(@default with
		{
			Shape = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv()
		}, 1920, 1080);
		string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKW();
		bool ok7 = tuple4.Item3 == tuple4.Item4 && tuple4.Item3 % 2 == 0 && tuple4.Item2 + tuple4.Item4 <= 1080;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 4);
		defaultInterpolatedStringHandler.AppendFormatted(tuple4.Item3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		defaultInterpolatedStringHandler.AppendFormatted(tuple4.Item4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgv());
		defaultInterpolatedStringHandler.AppendFormatted(tuple4.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(tuple4.Item2);
		R(name5, ok7, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, int, int, int) tuple5 = WebcamDevices.BoxPixels(@default with
		{
			Corner = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			X = 97.0,
			Y = -5.0,
			Size = 45.0
		}, 1920, 1080);
		string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKw();
		bool ok8 = tuple5.Item1 + tuple5.Item3 <= 1920 && tuple5.Item2 == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 4);
		defaultInterpolatedStringHandler.AppendFormatted(tuple5.Item3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		defaultInterpolatedStringHandler.AppendFormatted(tuple5.Item4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgv());
		defaultInterpolatedStringHandler.AppendFormatted(tuple5.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(tuple5.Item2);
		R(name6, ok8, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, int, int, int) tuple6 = WebcamDevices.BoxPixels(@default with
		{
			Size = 45.0
		}, 1080, 1920);
		(int, int, int, int) tuple7 = WebcamDevices.BoxPixels(@default with
		{
			Size = 45.0,
			Shape = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv()
		}, 1080, 1920);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKX(), tuple6.Item3 > 0 && tuple6.Item4 > 0 && tuple6.Item1 >= 0 && tuple6.Item2 >= 0 && tuple6.Item1 + tuple6.Item3 <= 1080 && tuple6.Item2 + tuple6.Item4 <= 1920 && Near(WebcamDevices.MaxLayoutSize(0.5625, circle: false), 25.640625), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKx());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKY(), tuple7.Item3 == tuple7.Item4 && tuple7.Item3 % 2 == 0 && tuple7.Item1 + tuple7.Item3 <= 1080 && tuple7.Item2 + tuple7.Item4 <= 1920, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKy());
		string clipPath = Path.Combine(RecorderService.RecordDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKZ());
		string clipPath2 = Path.Combine(RecorderService.HighlightDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKZ());
		string text25 = MainWindow.CamPathForClip(clipPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKz());
		string text26 = MainWindow.CamPathForClip(clipPath2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKz());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkA(), !string.Equals(text25, text26, StringComparison.OrdinalIgnoreCase) && text25 == MainWindow.CamPath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKz()) && text26 == MainWindow.CamPath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKz(), RecorderService.HighlightDir), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dka());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkB(), MainWindow.CamPathForClip(Path.Combine(RecorderService.HighlightDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkb()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKz()) == text26, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkC());
		bool flag = false;
		try
		{
			MainWindow.CamPath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKz());
		}
		catch (ArgumentException)
		{
			flag = true;
		}
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkD(), flag && MainWindow.CamManagedDir(Path.Combine(RecorderService.RecordDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKZ())) == null && MainWindow.CamManagedDir(Path.Combine(RecorderService.RecordDir + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKZ())) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dke());
		string text27 = WebcamDevices.CompositeFilter(@default, 1920, 1080, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text28 = WebcamDevices.CompositeFilter(@default with
		{
			Shape = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv(),
			Mirror = true
		}, 1920, 1080, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(int, int, int, int) tuple8 = WebcamDevices.BoxPixels(@default, 1920, 1080);
		string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkF();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkf());
		defaultInterpolatedStringHandler.AppendFormatted(tuple8.Item3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted(tuple8.Item4);
		int num2;
		if (text27.Contains(defaultInterpolatedStringHandler.ToStringAndClear()))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkG());
			defaultInterpolatedStringHandler.AppendFormatted(tuple8.Item1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(tuple8.Item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkg());
			if (text27.Contains(defaultInterpolatedStringHandler.ToStringAndClear()) && !text27.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkH()))
			{
				num2 = ((!text27.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkh())) ? 1 : 0);
				goto IL_1297;
			}
		}
		num2 = 0;
		goto IL_1297;
		IL_1297:
		R(name7, (byte)num2 != 0, text27);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkI(), text28.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkH()) && text28.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkh()) && text28.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dki()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkJ());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkj(), text28.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkK()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkk());
		(int, int, int, int) tuple9 = WebcamDevices.BoxPixels(@default with
		{
			Shape = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv()
		}, 1920, 1080);
		string text29 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkL() + Environment.ProcessId);
		Directory.CreateDirectory(text29);
		try
		{
			string text30 = Path.Combine(text29, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkl());
			WebcamDevices.WriteCircleMask(text30, tuple9.Item3);
			using Bitmap bitmap = new Bitmap(text30);
			Color pixel = bitmap.GetPixel(bitmap.Width / 2, bitmap.Height / 2);
			Color pixel2 = bitmap.GetPixel(2, 2);
			string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkM();
			bool ok9 = bitmap.Width == tuple9.Item3 && bitmap.Height == tuple9.Item3 && pixel.R == byte.MaxValue && pixel2.R == 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 4);
			defaultInterpolatedStringHandler.AppendFormatted(bitmap.Width);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			defaultInterpolatedStringHandler.AppendFormatted(bitmap.Height);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkm());
			defaultInterpolatedStringHandler.AppendFormatted(pixel.R);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkN());
			defaultInterpolatedStringHandler.AppendFormatted(pixel2.R);
			R(name8, ok9, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		finally
		{
			try
			{
				Directory.Delete(text29, recursive: true);
			}
			catch
			{
			}
		}
		DateTime dateTime = new DateTime(2026, 9, 15, 18, 0, 0, DateTimeKind.Utc);
		string text31 = WebcamDevices.TimelineFilter(new WebcamDevices.Segment[1]
		{
			new WebcamDevices.Segment(dateTime, 60.0)
		}, dateTime.AddSeconds(0.4));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkn(), text31 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkO(), text31);
		string text32 = WebcamDevices.TimelineFilter(new WebcamDevices.Segment[2]
		{
			new WebcamDevices.Segment(dateTime, 30.0),
			new WebcamDevices.Segment(dateTime.AddSeconds(32.5), 20.0)
		}, dateTime.AddSeconds(-1.0));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dko(), text32.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkP()) && text32.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkp()) && text32.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkQ()), text32);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkq(), WebcamDevices.TimelineFilter(Array.Empty<WebcamDevices.Segment>(), dateTime) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && WebcamDevices.TimelineFilter(new WebcamDevices.Segment[1]
		{
			new WebcamDevices.Segment(dateTime, 5.0)
		}, default(DateTime)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkR());
		string text33 = WebcamDevices.CompositeFilter(@default, 1920, 1080, text31);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkr(), text33.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkS(), StringComparison.Ordinal) && text33.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dks()), text33.Substring(0, Math.Min(text33.Length, 60)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv());
		string text34 = new string[3]
		{
			Path.Combine(FfmpegProvisioner.PreferredDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc()),
			Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc()),
			Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc())
		}.FirstOrDefault(File.Exists);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkT(), text34 != null, (text34 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkU() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkt());
		string text35 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dku() + Environment.ProcessId);
		Directory.CreateDirectory(text35);
		try
		{
			string text36 = Path.Combine(text35, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkV());
			if (text34 != null)
			{
				WebcamCapture.RunCaptureAsync(text34, WebcamCapture.RecordArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkv(), WebcamDevices.CaptureVideoArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd()), text36), 30000).GetAwaiter().GetResult();
			}
			byte[] array = (File.Exists(text36) ? File.ReadAllBytes(text36) : Array.Empty<byte>());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkW(), WebcamDevices.FileHasMediaData(text36), (array.Length != 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkw());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkx(), array.Length != 0 && array.Length < 20000, (array.Length < 20000) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dky() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkY());
			int num3 = At(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWM()) - 4;
			int num4 = At(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkZ()) - 4;
			int num5 = num4 + 8 + 16;
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkz(), num3 > 0 && !WebcamDevices.HasMediaData(new MemoryStream(array[..num3])), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLA());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLa(), num4 > num3 && num5 < array.Length && WebcamDevices.HasMediaData(new MemoryStream(array[..num5])), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLB());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLb(), !WebcamDevices.FileHasMediaData(Path.Combine(text35, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLC())) && !WebcamDevices.HasMediaData(new MemoryStream(new byte[8] { 0, 0, 0, 4, 109, 100, 97, 116 })) && !WebcamDevices.HasMediaData(new MemoryStream(Array.Empty<byte>())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLc());
		}
		finally
		{
			try
			{
				Directory.Delete(text35, recursive: true);
			}
			catch
			{
			}
		}
		string text37 = WebcamDevices.CompositeFilter(@default with
		{
			Rotate = 90,
			Mirror = true
		}, 1920, 1080, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLD(), text37.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLd(), StringComparison.Ordinal) && text37.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkh(), StringComparison.Ordinal) > text37.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dkf(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLE());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLe(), WebcamDevices.CompositeFilter(@default with
		{
			Rotate = 180
		}, 1920, 1080, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLF(), StringComparison.Ordinal) && WebcamDevices.CompositeFilter(@default with
		{
			Rotate = 270
		}, 1920, 1080, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLf(), StringComparison.Ordinal) && WebcamDevices.CompositeFilter(@default, 1920, 1080, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLG(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLg());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLH(), WebcamDevices.NormalizeRotate(-90.0) == 270 && WebcamDevices.NormalizeRotate(450.0) == 90 && WebcamDevices.NormalizeRotate(44.0) == 0 && WebcamDevices.NormalizeRotate(double.NaN) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLh());
		string text38 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLI() + Environment.ProcessId);
		Directory.CreateDirectory(text38);
		try
		{
			WebcamDevices.Layout layout = @default with
			{
				Corner = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
				X = 30.0,
				Y = 20.0,
				Size = 45.0
			};
			(int, string)[] array2 = new(int, string)[4]
			{
				(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLi()),
				(90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLJ()),
				(180, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLj()),
				(270, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLK())
			};
			for (int i = 0; i < array2.Length; i++)
			{
				(int, string) tuple10 = array2[i];
				int item = tuple10.Item1;
				string item2 = tuple10.Item2;
				WebcamDevices.Layout l = layout with
				{
					Rotate = item
				};
				(int, int, int, int) tuple11 = WebcamDevices.BoxPixels(l, 640, 360);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks());
				defaultInterpolatedStringHandler.AppendFormatted(item);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy());
				string text39 = Path.Combine(text38, defaultInterpolatedStringHandler.ToStringAndClear());
				if (text34 != null)
				{
					string text40 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLk();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azx());
					defaultInterpolatedStringHandler.AppendFormatted(WebcamDevices.CompositeFilter(l, 640, 360, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLL());
					defaultInterpolatedStringHandler.AppendFormatted(text39);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
					WebcamCapture.RunCaptureAsync(text34, text40 + defaultInterpolatedStringHandler.ToStringAndClear(), 30000).GetAwaiter().GetResult();
				}
				string text41 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLl();
				Bitmap im;
				if (File.Exists(text39))
				{
					im = new Bitmap(text39);
					try
					{
						text41 = ((item == 90 || item == 270) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLN() + C(tuple11.Item1 + tuple11.Item3 / 2, tuple11.Item2 + tuple11.Item4 / 4) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLn() + C(tuple11.Item1 + tuple11.Item3 / 2, tuple11.Item2 + tuple11.Item4 * 3 / 4)) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLM() + C(tuple11.Item1 + tuple11.Item3 / 4, tuple11.Item2 + tuple11.Item4 / 2) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLm() + C(tuple11.Item1 + tuple11.Item3 * 3 / 4, tuple11.Item2 + tuple11.Item4 / 2)));
					}
					finally
					{
						if (im != null)
						{
							((IDisposable)im).Dispose();
						}
					}
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLO());
				defaultInterpolatedStringHandler.AppendFormatted(item);
				R(defaultInterpolatedStringHandler.ToStringAndClear(), text41 == item2, text41);
				string C(int px, int py)
				{
					Color pixel3 = im.GetPixel(px, py);
					if (pixel3.R <= 150 || pixel3.B >= 100)
					{
						if (pixel3.B <= 150 || pixel3.R >= 100)
						{
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO();
						}
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWb();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWa();
				}
			}
		}
		finally
		{
			try
			{
				Directory.Delete(text38, recursive: true);
			}
			catch
			{
			}
		}
		string value;
		if (_fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLo());
			defaultInterpolatedStringHandler.AppendFormatted(_fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLP();
		}
		Console.WriteLine(value);
		return (_fail != 0) ? 1 : 0;
		static int At(byte[] b, string ascii)
		{
			for (int j = 0; j + ascii.Length <= b.Length; j++)
			{
				int k;
				for (k = 0; k < ascii.Length && b[j + k] == ascii[k]; k++)
				{
				}
				if (k == ascii.Length)
				{
					return j;
				}
			}
			return -1;
		}
	}

	private static bool Near(double a, double b)
	{
		return Math.Abs(a - b) < 0.001;
	}
}
