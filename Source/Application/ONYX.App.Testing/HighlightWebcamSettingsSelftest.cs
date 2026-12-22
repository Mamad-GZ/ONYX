using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class HighlightWebcamSettingsSelftest
{
	internal static void Run(string exe, string dir, Action<string, bool, string> report)
	{
		WebcamDevices.Device device = new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWp());
		WebcamDevices.Choice choice = new WebcamDevices.Choice(1280, 720, 30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVE(), Mjpeg: false);
		WebcamDevices.Choice choice2 = new WebcamDevices.Choice(640, 480, 30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVE(), Mjpeg: false);
		WebcamDevices.Choice[] choices = new WebcamDevices.Choice[2] { choice, choice2 };
		HighlightWebcamPolicy.CaptureIdentity captureIdentity = HighlightWebcamPolicy.Identity(device, WebcamDevices.ResolveCaptureMode(device, choices, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh());
		HighlightWebcamPolicy.CaptureIdentity requested = HighlightWebcamPolicy.Identity(device, WebcamDevices.ResolveCaptureMode(device, choices, choice.Id), choice.Id);
		report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWQ(), HighlightWebcamPolicy.Settings(captureIdentity, captureIdentity, requested, consumerPresent: true, saving: false) == HighlightWebcamPolicy.SettingsAction.Keep, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWq(), HighlightWebcamPolicy.SameCapture(captureIdentity, HighlightWebcamPolicy.Identity(new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWr()), choice, choice.Id)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		WebcamDevices.Device device2 = new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWS());
		report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWs(), HighlightWebcamPolicy.SameCapture(HighlightWebcamPolicy.Identity(device2, choice, choice.Id), HighlightWebcamPolicy.Identity(device2, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		HighlightWebcamPolicy.CaptureIdentity captureIdentity2 = HighlightWebcamPolicy.Identity(device, choice with
		{
			FpsArg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWT()
		}, choice.Id);
		HighlightWebcamPolicy.CaptureIdentity requested2 = HighlightWebcamPolicy.Identity(device, choice with
		{
			Mjpeg = true
		}, choice.Id);
		HighlightWebcamPolicy.CaptureIdentity requested3 = HighlightWebcamPolicy.Identity(new WebcamDevices.Device(device.Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWt()), choice, choice.Id);
		report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWU(), HighlightWebcamPolicy.Settings(captureIdentity, captureIdentity, captureIdentity2, consumerPresent: true, saving: false) == HighlightWebcamPolicy.SettingsAction.Restart && HighlightWebcamPolicy.Settings(captureIdentity, captureIdentity, requested2, consumerPresent: true, saving: false) == HighlightWebcamPolicy.SettingsAction.Restart && HighlightWebcamPolicy.Settings(captureIdentity, captureIdentity, requested3, consumerPresent: true, saving: false) == HighlightWebcamPolicy.SettingsAction.Restart, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWu(), HighlightWebcamPolicy.Settings(captureIdentity, captureIdentity, captureIdentity2, consumerPresent: true, saving: true) == HighlightWebcamPolicy.SettingsAction.RestartAfterSave && HighlightWebcamPolicy.Settings(captureIdentity, captureIdentity, requested, consumerPresent: true, saving: true) == HighlightWebcamPolicy.SettingsAction.Keep && HighlightWebcamPolicy.Settings(captureIdentity, captureIdentity2, captureIdentity, consumerPresent: true, saving: true) == HighlightWebcamPolicy.SettingsAction.Keep, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWV(), HighlightWebcamPolicy.Settings(null, captureIdentity, captureIdentity, consumerPresent: false, saving: false) == HighlightWebcamPolicy.SettingsAction.Start && HighlightWebcamPolicy.Settings(null, captureIdentity, captureIdentity, consumerPresent: true, saving: false) == HighlightWebcamPolicy.SettingsAction.Keep, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWv(), HighlightWebcamPolicy.Settings(null, HighlightWebcamPolicy.Identity(device, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh()), HighlightWebcamPolicy.Identity(device, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWW()), consumerPresent: true, saving: false) == HighlightWebcamPolicy.SettingsAction.Restart, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWw(), HighlightWebcamPolicy.SameCapture(captureIdentity, HighlightWebcamPolicy.RequestedIdentity(device, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh(), captureIdentity, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh())) && !HighlightWebcamPolicy.SameCapture(captureIdentity, HighlightWebcamPolicy.RequestedIdentity(device, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWW(), captureIdentity, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWX(), HighlightWebcamPolicy.SaveFailureNotice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWx()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWY() && HighlightWebcamPolicy.SaveFailureNotice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWy()) != HighlightWebcamPolicy.SaveFailureNotice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWx()) && HighlightWebcamPolicy.SaveFailureNotice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWZ()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		using HighlightWebcamBuffer highlightWebcamBuffer = new HighlightWebcamBuffer();
		HighlightWebcamBuffer.Options options = new HighlightWebcamBuffer.Options(device, choice, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd(), 30, 0);
		bool flag = highlightWebcamBuffer.StartTestSource(exe, options, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWd());
		DateTime dateTime = DateTime.UtcNow.AddSeconds(5.0);
		while (!highlightWebcamBuffer.T0Utc.HasValue && highlightWebcamBuffer.Running && DateTime.UtcNow < dateTime)
		{
			Thread.Sleep(10);
		}
		DateTime? t0Utc = highlightWebcamBuffer.T0Utc;
		object obj;
		if (t0Utc.HasValue)
		{
			DateTime valueOrDefault = t0Utc.GetValueOrDefault();
			obj = new WebcamDevices.Segment[1]
			{
				new WebcamDevices.Segment(valueOrDefault.AddSeconds(0.2), 1.2)
			};
		}
		else
		{
			obj = Array.Empty<WebcamDevices.Segment>();
		}
		WebcamDevices.Segment[] array = (WebcamDevices.Segment[])obj;
		WebcamDevices.Layout @default = WebcamDevices.Layout.Default;
		Task<HighlightWebcamBuffer.SavedClip?> obj2 = ((array.Length != 0) ? highlightWebcamBuffer.SaveAsync(array, Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwA())) : null);
		WebcamDevices.Layout layout = @default with
		{
			Corner = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwa(),
			Mirror = true,
			Rotate = 90
		};
		HighlightWebcamPolicy.SettingsAction settingsAction = HighlightWebcamPolicy.Settings(captureIdentity, captureIdentity, requested, highlightWebcamBuffer.Running, saving: true);
		if ((uint)(settingsAction - 2) <= 1u)
		{
			highlightWebcamBuffer.StopAsync().GetAwaiter().GetResult();
			highlightWebcamBuffer.StartTestSource(exe, options, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWd());
		}
		HighlightWebcamBuffer.SavedClip savedClip = obj2?.GetAwaiter().GetResult();
		HighlightWebcamBuffer.SavedClip savedClip2 = (((object)savedClip != null) ? highlightWebcamBuffer.SaveAsync(array, Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwB())).GetAwaiter().GetResult() : null);
		string arg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwb();
		int num;
		if (flag && (object)savedClip != null && (object)savedClip2 != null && settingsAction == HighlightWebcamPolicy.SettingsAction.Keep)
		{
			DateTime? t0Utc2 = highlightWebcamBuffer.T0Utc;
			DateTime? dateTime2 = t0Utc;
			if (t0Utc2.HasValue == dateTime2.HasValue && (!t0Utc2.HasValue || t0Utc2.GetValueOrDefault() == dateTime2.GetValueOrDefault()) && savedClip.CamT0Utc == savedClip2.CamT0Utc && @default.Corner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwC() && !@default.Mirror && layout.Corner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwa())
			{
				num = (layout.Mirror ? 1 : 0);
				goto IL_0543;
			}
		}
		num = 0;
		goto IL_0543;
		IL_0543:
		report(arg, (byte)num != 0, highlightWebcamBuffer.LastSaveError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		highlightWebcamBuffer.StopAsync().GetAwaiter().GetResult();
		highlightWebcamBuffer.StartTestSource(exe, options, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWd());
		HighlightWebcamBuffer.SavedClip savedClip3 = ((array.Length != 0) ? highlightWebcamBuffer.SaveAsync(array, Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwc())).GetAwaiter().GetResult() : null);
		report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwD(), (object)savedClip != null && (object)savedClip3 == null && highlightWebcamBuffer.LastSaveError == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWx() && !File.Exists(Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwc())), highlightWebcamBuffer.LastSaveError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		highlightWebcamBuffer.StopAsync().GetAwaiter().GetResult();
	}
}
