using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class HighlightWebcamSelftest
{
	private readonly record struct Fragment(byte[] Moof)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBa());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBB());
			builder.Append(Moof);
			return true;
		}
	}

	private static int _fail;

	private static void R(string name, bool ok, string detail = "")
	{
		Console.WriteLine((ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVc() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afo()) + name + ((!ok && detail.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + detail) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		if (!ok)
		{
			_fail++;
		}
	}

	internal static int Run()
	{
		_fail = 0;
		LogService.DivertToSelftestFile = true;
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = new FfmpegProvisioner().Probe();
		if (!ffmpegStatus.Found || ffmpegStatus.Path == null)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVD());
			return 2;
		}
		string exe = ffmpegStatus.Path;
		string dir = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVd() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()));
		Directory.CreateDirectory(dir);
		try
		{
			WebcamDevices.Choice mode = new WebcamDevices.Choice(1280, 720, 30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVE(), Mjpeg: false);
			string text = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVe());
			string text2 = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVF());
			Directory.CreateDirectory(text2);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVf(), ReplayBufferService.UniqueClipStem(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVG()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string path = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVg());
			File.WriteAllText(path, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVH());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVh(), ReplayBufferService.UniqueClipStem(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVG()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVI() && File.ReadAllText(path) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			File.Delete(path);
			string path2 = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVi());
			File.WriteAllText(path2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVJ());
			bool flag = ReplayBufferService.UniqueClipStem(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVG()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVI() && File.ReadAllText(path2) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVJ();
			File.Delete(path2);
			string path3 = Path.Combine(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVj());
			File.WriteAllText(path3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVK());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVk(), flag && ReplayBufferService.UniqueClipStem(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVG()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVI() && File.ReadAllText(path3) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			File.Delete(path3);
			File.WriteAllText(Path.Combine(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVL()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVl());
			File.WriteAllText(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVM()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVm());
			File.WriteAllText(Path.Combine(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVN()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVn());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVO(), ReplayBufferService.UniqueClipStem(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVG()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVo() && File.ReadAllText(Path.Combine(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVL())) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVl() && File.ReadAllText(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVM())) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVm() && File.ReadAllText(Path.Combine(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVN())) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			WebcamDevices.Choice choice = new WebcamDevices.Choice(0, 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Mjpeg: false, DeviceDefaults: true);
			string text3 = WebcamDevices.InputArgs(new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVp()), choice);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVQ(), !text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVq()) && !text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVR()) && !text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVr()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVS(), HighlightWebcamBuffer.EstimateBufferMb(mode, 120, 20) > HighlightWebcamBuffer.EstimateBufferMb(mode, 30, 0) && HighlightWebcamBuffer.EstimateKbps(new WebcamDevices.Choice(1920, 1080, 60, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVs(), Mjpeg: true)) > HighlightWebcamBuffer.EstimateKbps(mode), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVT(), HighlightWebcamBuffer.EstimateKbps(choice) == 6000 && HighlightWebcamBuffer.EstimateBufferMb(choice, 600, 60) < 600.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text4 = HighlightWebcamBuffer.EncodeArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd(), 1500, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVU(), text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVu()) && !text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVV()) && text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVv()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVW(), text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVw()) && text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVX()) && !text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVx()) && !text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVY()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVy(), HighlightWebcamBuffer.IndependentKeyframeArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ()).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVz()) && HighlightWebcamBuffer.IndependentKeyframeArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvA()).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bva()) && HighlightWebcamBuffer.IndependentKeyframeArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB()).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bva()) && HighlightWebcamBuffer.IndependentKeyframeArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd()).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvb()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvC();
			DateTime? dateTime = CaptureClock.Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvc());
			R(name, dateTime.HasValue && dateTime.GetValueOrDefault().Kind == DateTimeKind.Utc && !CaptureClock.Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvD()).HasValue && !CaptureClock.Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvd()).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			ReplayBufferService.BufOptions bufOptions = new ReplayBufferService.BufOptions(30, 70, 60, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd(), SysAudio: false, Mic: false, SepTrack: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO(), 128);
			string args = ReplayBufferService.RingArgs(bufOptions, 1080, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), gated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO()).Args;
			string args2 = ReplayBufferService.RingArgs(bufOptions with
			{
				TrackSourceClock = true
			}, 1080, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), gated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO()).Args;
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvE(), !args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bve()) && args2.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bve(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			long num = ReplayBufferService.RingBytes(70, 60, 60, 1.0);
			long num2 = ReplayBufferService.RingBytesForSave(70, 60, 60, 1.0, 60);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvF(), (double)num2 > (double)num * 1.9 && ReplayBufferService.EstimateRamMb(70, 60, 60, 1.0, 60) == (double)num2 / 1048576.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvf(), ReplayBufferService.RingBytesForSave(70, 10, 60, 1.0, 0) > ReplayBufferService.RingBytes(70, 10, 60, 1.0) && ReplayBufferService.EstimateRamMb(70, 60, 60, 1.0) == (double)num / 1048576.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvG(), ReplayBufferService.CapacityMeetsWindow(ReplayBufferService.RingBytesForSave(100, 600, 30, 1.0, 60)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvg(), !ReplayBufferService.CapacityMeetsWindow(ReplayBufferService.RingBytesForSave(800, 600, 240, 1.0, 60)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text5 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvH());
			text4 = text4.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk() + text5 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk(), StringComparison.Ordinal);
			DateTime? epoch = null;
			using (FfmpegRunner ffmpegRunner = new FfmpegRunner())
			{
				ffmpegRunner.CaptureEpochUtc += delegate(DateTime t)
				{
					epoch = t;
				};
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvI(), ffmpegRunner.Start(exe, text4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				DateTime dateTime2 = DateTime.UtcNow.AddSeconds(15.0);
				while (ffmpegRunner.IsRunning && DateTime.UtcNow < dateTime2)
				{
					Thread.Sleep(10);
				}
				Thread.Sleep(100);
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvi(), epoch.HasValue && epoch.GetValueOrDefault().Kind == DateTimeKind.Utc && Math.Abs((DateTime.UtcNow - epoch.Value).TotalSeconds) < 15.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvJ(), ClockRace(legacy: false) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvj(), ClockRace(legacy: true) == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			if (!File.Exists(text5))
			{
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvK(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				return 1;
			}
			byte[] data = File.ReadAllBytes(text5);
			(byte[], List<Fragment>) tuple = Split(data);
			FragmentTimeline.Track? track = FragmentTimeline.ReadTrack(tuple.Item1);
			string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvk();
			int num3;
			if (track.HasValue)
			{
				FragmentTimeline.Track valueOrDefault = track.GetValueOrDefault();
				if (valueOrDefault.Id != 0)
				{
					num3 = ((valueOrDefault.Scale != 0) ? 1 : 0);
					goto IL_0905;
				}
			}
			num3 = 0;
			goto IL_0905;
			IL_0905:
			R(name2, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			FragmentTimeline.Span?[] array;
			if (track.HasValue)
			{
				FragmentTimeline.Track tr = track.GetValueOrDefault();
				array = tuple.Item2.Select((Fragment f) => FragmentTimeline.Read(f.Moof, tr)).ToArray();
			}
			else
			{
				array = Array.Empty<FragmentTimeline.Span?>();
			}
			FragmentTimeline.Span?[] array2 = array;
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvL(), array2.Length == 4 && array2.All((FragmentTimeline.Span? s) => s?.Keyframe ?? false) && Math.Abs(array2[0].Value.Start) < 0.001 && Math.Abs(array2[^1].Value.End - 8.0) < 0.001, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array2.Select((FragmentTimeline.Span? s) => s?.ToString())));
			DateTime dateTime3 = new DateTime(2026, 10, 7, 10, 0, 0, DateTimeKind.Utc);
			long delivery = dateTime3.AddSeconds(90.0).Ticks;
			using (ReplayRingBuffer replayRingBuffer = new ReplayRingBuffer(8388608))
			{
				replayRingBuffer.Now = () => delivery;
				replayRingBuffer.SetCaptureEpochUtc(dateTime3);
				Feed(replayRingBuffer, data);
				replayRingBuffer.EndStream();
				MemoryStream mem = new MemoryStream();
				IReadOnlyList<WebcamDevices.Segment> timeline;
				List<long> list = replayRingBuffer.WriteWindow(dateTime3.AddSeconds(2.4), dateTime3.AddSeconds(6.3), (int _) => mem, out timeline);
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvl(), list.Count == 1 && timeline.Count == 1 && timeline[0].T0Utc == dateTime3.AddSeconds(2.0) && Math.Abs(timeline[0].Sec - 6.0) < 0.001, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvM(), timeline.Count == 1 && timeline[0].T0Utc < dateTime3.AddSeconds(10.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				replayRingBuffer.WriteWindow(dateTime3.AddSeconds(-0.4), dateTime3.AddSeconds(4.0), (int _) => new MemoryStream(), out var timeline2);
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvm(), timeline2.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				replayRingBuffer.WriteWindow(dateTime3.AddSeconds(2.0), dateTime3.AddSeconds(9.0), (int _) => new MemoryStream(), out var timeline3);
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvN(), timeline3.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				replayRingBuffer.WritePiecesTimed(600.0, (int _) => new MemoryStream(), out var timeline4);
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvn(), timeline4.Count == 1 && timeline4[0].T0Utc == dateTime3 && Math.Abs(timeline4[0].Sec - 8.0) < 0.001, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			using (ReplayRingBuffer replayRingBuffer2 = new ReplayRingBuffer(8388608))
			{
				Feed(replayRingBuffer2, data);
				replayRingBuffer2.EndStream();
				List<long> list2 = replayRingBuffer2.WritePieces(600.0, (int _) => new MemoryStream());
				replayRingBuffer2.WriteWindow(dateTime3, dateTime3.AddSeconds(4.0), (int _) => new MemoryStream(), out var timeline5);
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvO(), list2.Count == 1 && timeline5.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				replayRingBuffer2.SetCaptureEpochUtc(dateTime3);
				replayRingBuffer2.WritePiecesTimed(600.0, (int _) => new MemoryStream(), out var timeline6);
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvo(), timeline6.Count == 1 && timeline6[0].T0Utc == dateTime3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			string text6 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvP());
			int result = FfmpegRunner.RunAsync(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvp() + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk()).GetAwaiter().GetResult();
			(byte[], List<Fragment>) tuple2 = ((result == 0) ? Split(File.ReadAllBytes(text6)) : default((byte[], List<Fragment>)));
			FragmentTimeline.Track? track2 = ((tuple2.Item1 != null) ? FragmentTimeline.ReadTrack(tuple2.Item1) : null);
			FragmentTimeline.Span?[] array3;
			if (track2.HasValue)
			{
				FragmentTimeline.Track btrack = track2.GetValueOrDefault();
				array3 = tuple2.Item2.Select((Fragment f) => FragmentTimeline.Read(f.Moof, btrack)).ToArray();
			}
			else
			{
				array3 = Array.Empty<FragmentTimeline.Span?>();
			}
			FragmentTimeline.Span?[] array4 = array3;
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvQ(), array4.Length == 4 && array4.All((FragmentTimeline.Span? s) => s.HasValue) && array4[0].Value.Start > 0.05 && Math.Abs(array4[^1].Value.End - array4[0].Value.Start - 8.0) < 0.001, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			if (result == 0)
			{
				using ReplayRingBuffer replayRingBuffer3 = new ReplayRingBuffer(8388608);
				replayRingBuffer3.SetCaptureEpochUtc(dateTime3);
				Feed(replayRingBuffer3, File.ReadAllBytes(text6));
				replayRingBuffer3.EndStream();
				string cut = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvq());
				string text7 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvR());
				replayRingBuffer3.WriteWindow(dateTime3.AddSeconds(2.4), dateTime3.AddSeconds(6.3), (int _) => File.Create(cut), out var timeline7);
				string ffmpegExe = exe;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvr());
				defaultInterpolatedStringHandler.AppendFormatted(cut);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvS());
				defaultInterpolatedStringHandler.AppendFormatted(text7);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
				int result2 = FfmpegRunner.RunAsync(ffmpegExe, defaultInterpolatedStringHandler.ToStringAndClear()).GetAwaiter().GetResult();
				string result3 = WebcamCapture.RunCaptureAsync(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsI() + text7 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvs()).GetAwaiter().GetResult();
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvT(), result2 == 0 && timeline7.Count == 1 && timeline7[0].T0Utc == dateTime3.AddSeconds(2.0) && Regex.IsMatch(result3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvt()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			if (track.HasValue)
			{
				FragmentTimeline.Track valueOrDefault2 = track.GetValueOrDefault();
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvU(), !FragmentTimeline.Read(tuple.Item2[0].Moof[..20], valueOrDefault2).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			HighlightWebcamBuffer.Options options = new HighlightWebcamBuffer.Options(new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), mode, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd(), 30, 0);
			using (HighlightWebcamBuffer highlightWebcamBuffer = new HighlightWebcamBuffer())
			{
				highlightWebcamBuffer.StartTestSource(exe, options, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvu());
				DateTime dateTime4 = DateTime.UtcNow.AddSeconds(10.0);
				while ((highlightWebcamBuffer.Running || !highlightWebcamBuffer.T0Utc.HasValue) && DateTime.UtcNow < dateTime4)
				{
					Thread.Sleep(10);
				}
				Thread.Sleep(100);
				dateTime = highlightWebcamBuffer.T0Utc;
				object obj;
				if (dateTime.HasValue)
				{
					DateTime valueOrDefault3 = dateTime.GetValueOrDefault();
					obj = highlightWebcamBuffer.SaveAsync(new WebcamDevices.Segment[1]
					{
						new WebcamDevices.Segment(valueOrDefault3.AddSeconds(2.4), 3.9)
					}, Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvV())).GetAwaiter().GetResult();
				}
				else
				{
					obj = null;
				}
				HighlightWebcamBuffer.SavedClip savedClip = (HighlightWebcamBuffer.SavedClip)obj;
				string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvv();
				int num4;
				if ((object)savedClip != null && WebcamDevices.FileHasMediaData(savedClip.Path))
				{
					dateTime = highlightWebcamBuffer.T0Utc;
					if (dateTime.HasValue)
					{
						DateTime valueOrDefault4 = dateTime.GetValueOrDefault();
						num4 = ((Math.Abs((savedClip.CamT0Utc - valueOrDefault4).TotalSeconds - 2.0) < 0.001) ? 1 : 0);
						goto IL_1302;
					}
				}
				num4 = 0;
				goto IL_1302;
				IL_1302:
				R(name3, (byte)num4 != 0, highlightWebcamBuffer.LastSaveError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				string text8 = HighlightWebcamBuffer.WorkDirectoryFor(Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvV()));
				string text9 = Path.Combine(text8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvW());
				if (Directory.Exists(text8))
				{
					File.WriteAllBytes(text9, new byte[3] { 1, 2, 3 });
				}
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvw(), Directory.Exists(text8) && (File.GetAttributes(text8) & FileAttributes.Hidden) != 0 && !Directory.EnumerateFiles(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvX(), SearchOption.TopDirectoryOnly).Any((string f) => Path.GetFileName(f).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBb())) && !Directory.EnumerateFiles(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvx(), SearchOption.TopDirectoryOnly).Contains(text9), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				try
				{
					File.Delete(text9);
				}
				catch
				{
				}
				string composite;
				(int X, int Y, int W, int H) box;
				if ((object)savedClip != null)
				{
					dateTime = highlightWebcamBuffer.T0Utc;
					if (dateTime.HasValue)
					{
						DateTime valueOrDefault5 = dateTime.GetValueOrDefault();
						string text10 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvY());
						composite = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvy());
						int result4 = FfmpegRunner.RunAsync(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvZ() + text10 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk()).GetAwaiter().GetResult();
						WebcamDevices.Layout @default = WebcamDevices.Layout.Default;
						string timeline8 = WebcamDevices.TimelineFilter(new WebcamDevices.Segment[1]
						{
							new WebcamDevices.Segment(valueOrDefault5.AddSeconds(2.4), 3.9)
						}, savedClip.CamT0Utc);
						string filter = WebcamDevices.CompositeFilter(@default, 640, 360, timeline8);
						int result5 = FfmpegRunner.RunAsync(exe, WebcamDevices.CompositeArgs(text10, savedClip.Path, null, filter, WebcamDevices.CaptureVideoArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd()), hwDecode: false, composite)).GetAwaiter().GetResult();
						box = WebcamDevices.BoxPixels(@default, 640, 360);
						R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvz(), result4 == 0 && result5 == 0 && Pixel(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWA()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWa() && Pixel(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWB()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
						R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWC(), WebcamDevices.FileHasMediaData(text10) && WebcamDevices.FileHasMediaData(savedClip.Path), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
				}
				byte[] array5 = (((object)savedClip != null) ? File.ReadAllBytes(savedClip.Path) : Array.Empty<byte>());
				dateTime = highlightWebcamBuffer.T0Utc;
				object obj3;
				if (dateTime.HasValue)
				{
					DateTime valueOrDefault6 = dateTime.GetValueOrDefault();
					obj3 = highlightWebcamBuffer.SaveAsync(new WebcamDevices.Segment[1]
					{
						new WebcamDevices.Segment(valueOrDefault6.AddSeconds(2.4), 3.9)
					}, Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvV())).GetAwaiter().GetResult();
				}
				else
				{
					obj3 = null;
				}
				HighlightWebcamBuffer.SavedClip savedClip2 = (HighlightWebcamBuffer.SavedClip)obj3;
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWc(), (object)savedClip2 == null && array5.Length != 0 && File.ReadAllBytes(Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvV())).AsSpan().SequenceEqual(array5), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				highlightWebcamBuffer.StopAsync().GetAwaiter().GetResult();
				string Pixel(string sec)
				{
					string text11 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWn() + sec + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy());
					string ffmpegExe2 = exe;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(57, 3);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWO());
					defaultInterpolatedStringHandler2.AppendFormatted(sec);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTP());
					defaultInterpolatedStringHandler2.AppendFormatted(composite);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWo());
					defaultInterpolatedStringHandler2.AppendFormatted(text11);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
					FfmpegRunner.RunAsync(ffmpegExe2, defaultInterpolatedStringHandler2.ToStringAndClear()).GetAwaiter().GetResult();
					if (!File.Exists(text11))
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSs();
					}
					using Bitmap bitmap = new Bitmap(text11);
					Color pixel = bitmap.GetPixel(box.X + box.W / 2, box.Y + box.H / 2);
					if (pixel.R > 150 && pixel.B < 100)
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWa();
					}
					return (pixel.B > 150 && pixel.R < 100) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO();
				}
			}
			using (HighlightWebcamBuffer highlightWebcamBuffer2 = new HighlightWebcamBuffer())
			{
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWD(), highlightWebcamBuffer2.StartTestSource(exe, options, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWd()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				Thread.Sleep(500);
				Stopwatch stopwatch = Stopwatch.StartNew();
				Task.WhenAll(highlightWebcamBuffer2.StopAsync(), highlightWebcamBuffer2.StopAsync()).GetAwaiter().GetResult();
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWE(), stopwatch.Elapsed.TotalSeconds < 5.0 && highlightWebcamBuffer2.CapacityMb == 0.0 && !highlightWebcamBuffer2.Running, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			using (HighlightWebcamBuffer highlightWebcamBuffer3 = new HighlightWebcamBuffer())
			{
				highlightWebcamBuffer3.StartTestSource(exe, options, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWd());
				DateTime dateTime5 = DateTime.UtcNow.AddSeconds(5.0);
				while (!highlightWebcamBuffer3.T0Utc.HasValue && DateTime.UtcNow < dateTime5)
				{
					Thread.Sleep(10);
				}
				DateTime t0Utc = highlightWebcamBuffer3.T0Utc ?? DateTime.UtcNow;
				Task<HighlightWebcamBuffer.SavedClip> task = highlightWebcamBuffer3.SaveAsync(new WebcamDevices.Segment[1]
				{
					new WebcamDevices.Segment(t0Utc, 20.0)
				}, Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWe()));
				Thread.Sleep(100);
				Stopwatch stopwatch2 = Stopwatch.StartNew();
				highlightWebcamBuffer3.StopAsync().GetAwaiter().GetResult();
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWF(), (object)task.GetAwaiter().GetResult() == null && stopwatch2.Elapsed.TotalSeconds < 5.0 && highlightWebcamBuffer3.CapacityMb == 0.0 && !File.Exists(Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWe())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			using (HighlightWebcamBuffer highlightWebcamBuffer4 = new HighlightWebcamBuffer())
			{
				highlightWebcamBuffer4.StartTestSource(exe, options, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWf());
				Thread.Sleep(250);
				Stopwatch stopwatch3 = Stopwatch.StartNew();
				highlightWebcamBuffer4.StopAsync().GetAwaiter().GetResult();
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWG(), stopwatch3.Elapsed.TotalSeconds < 5.0 && highlightWebcamBuffer4.CapacityMb == 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			using (HighlightWebcamBuffer highlightWebcamBuffer5 = new HighlightWebcamBuffer())
			{
				highlightWebcamBuffer5.StartTestSource(exe, options, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWd());
				DateTime dateTime6 = DateTime.UtcNow.AddSeconds(5.0);
				while (!highlightWebcamBuffer5.T0Utc.HasValue && DateTime.UtcNow < dateTime6)
				{
					Thread.Sleep(10);
				}
				DateTime t0Utc2 = highlightWebcamBuffer5.T0Utc ?? DateTime.UtcNow;
				Task<HighlightWebcamBuffer.SavedClip> task2 = highlightWebcamBuffer5.SaveAsync(new WebcamDevices.Segment[1]
				{
					new WebcamDevices.Segment(t0Utc2, 20.0)
				}, Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWg()));
				highlightWebcamBuffer5.TestSourceClockJump();
				highlightWebcamBuffer5.StopAsync().GetAwaiter().GetResult();
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWH(), (object)task2.GetAwaiter().GetResult() == null && highlightWebcamBuffer5.LastSaveError == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWh() && highlightWebcamBuffer5.SourceClockChanged && !File.Exists(Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWg())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				bool flag2 = highlightWebcamBuffer5.StartTestSource(exe, options, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWd());
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWI(), flag2 && !highlightWebcamBuffer5.SourceClockChanged, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				highlightWebcamBuffer5.StopAsync().GetAwaiter().GetResult();
			}
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWi(), HighlightWebcamPolicy.ShouldRun(enabled: true, armed: true, running: false, recovering: true, gaveUp: false, gameExpected: true, recordingBusy: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWJ(), !HighlightWebcamPolicy.ShouldRun(enabled: true, armed: false, running: false, recovering: true, gaveUp: false, gameExpected: true, recordingBusy: false) && !HighlightWebcamPolicy.ShouldRun(enabled: true, armed: false, running: false, recovering: false, gaveUp: false, gameExpected: true, recordingBusy: false) && !HighlightWebcamPolicy.ShouldRun(enabled: true, armed: true, running: false, recovering: true, gaveUp: false, gameExpected: true, recordingBusy: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWj(), !HighlightWebcamPolicy.ShouldRun(enabled: true, armed: true, running: false, recovering: true, gaveUp: true, gameExpected: true, recordingBusy: false) && !HighlightWebcamPolicy.ShouldRun(enabled: false, armed: true, running: true, recovering: false, gaveUp: false, gameExpected: true, recordingBusy: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWK(), !HighlightWebcamPolicy.ShouldRun(enabled: true, armed: true, running: true, recovering: false, gaveUp: false, gameExpected: false, recordingBusy: false) && !HighlightWebcamPolicy.ShouldRun(enabled: true, armed: true, running: true, recovering: false, gaveUp: false, gameExpected: true, recordingBusy: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			HighlightWebcamSettingsSelftest.Run(exe, dir, R);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWk() + ((_fail == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWL() : (_fail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI())));
			return (_fail != 0) ? 1 : 0;
		}
		catch (Exception ex)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWl() + ex);
			return 1;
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
		int ClockRace(bool legacy)
		{
			using FfmpegRunner ffmpegRunner2 = new FfmpegRunner
			{
				TestAcceptStaleStderr = legacy
			};
			ManualResetEventSlim blocked = new ManualResetEventSlim();
			try
			{
				ManualResetEventSlim release = new ManualResetEventSlim();
				try
				{
					int calls = 0;
					int epochs = 0;
					ffmpegRunner2.TestBeforeStderr = delegate
					{
						if (Interlocked.Increment(ref calls) == 1)
						{
							blocked.Set();
							release.Wait(5000);
						}
					};
					ffmpegRunner2.CaptureEpochUtc += delegate
					{
						Interlocked.Increment(ref epochs);
					};
					string args3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWm() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bve().TrimStart(',') + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWN();
					try
					{
						if (!ffmpegRunner2.Start(exe, args3) || !blocked.Wait(5000))
						{
							return -1;
						}
						DateTime dateTime7 = DateTime.UtcNow.AddSeconds(5.0);
						while (ffmpegRunner2.IsRunning && DateTime.UtcNow < dateTime7)
						{
							Thread.Sleep(5);
						}
						if (!ffmpegRunner2.Start(exe, args3))
						{
							return -2;
						}
						dateTime7 = DateTime.UtcNow.AddSeconds(5.0);
						while (Volatile.Read(ref epochs) == 0 && DateTime.UtcNow < dateTime7)
						{
							Thread.Sleep(5);
						}
						release.Set();
						Thread.Sleep(100);
						return Volatile.Read(ref epochs);
					}
					finally
					{
						release.Set();
						ffmpegRunner2.TestBeforeStderr = null;
					}
				}
				finally
				{
					if (release != null)
					{
						((IDisposable)release).Dispose();
					}
				}
			}
			finally
			{
				if (blocked != null)
				{
					((IDisposable)blocked).Dispose();
				}
			}
		}
	}

	private static void Feed(ReplayRingBuffer ring, byte[] data)
	{
		int num;
		for (int i = 0; i < data.Length; i += num)
		{
			num = Math.Min(997, data.Length - i);
			ring.Append(data, i, num);
		}
	}

	private static (byte[] Header, List<Fragment> Fragments) Split(byte[] data)
	{
		int i = 0;
		int num = data.Length;
		List<Fragment> list = new List<Fragment>();
		int num2;
		for (; i + 8 <= data.Length; i += num2)
		{
			checked
			{
				num2 = (int)unchecked((uint)checked((data[i] << 24) | (data[i + 1] << 16) | (data[i + 2] << 8) | data[i + 3]));
			}
			if (num2 < 8 || num2 > data.Length - i)
			{
				break;
			}
			if (Encoding.ASCII.GetString(data, i + 4, 4) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWM())
			{
				num = Math.Min(num, i);
				list.Add(new Fragment(data[i..(i + num2)]));
			}
		}
		return (Header: data[..num], Fragments: list);
	}
}
