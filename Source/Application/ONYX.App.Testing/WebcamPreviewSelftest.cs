using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class WebcamPreviewSelftest
{
	private static int _fail;

	private static void R(string name, bool ok, string detail = "")
	{
		Console.WriteLine((ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVc() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afo()) + name + ((!ok && detail.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + detail) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		if (!ok)
		{
			_fail++;
		}
	}

	private static bool Wait(Func<bool> ready, int milliseconds = 5000)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (stopwatch.ElapsedMilliseconds < milliseconds)
		{
			if (ready())
			{
				return true;
			}
			Thread.Sleep(10);
		}
		return ready();
	}

	internal static int Run(string? ffmpegExe = null, string? fixtureRoot = null)
	{
		_fail = 0;
		LogService.DivertToSelftestFile = true;
		if (ffmpegExe == null)
		{
			ffmpegExe = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc());
		}
		if (!File.Exists(ffmpegExe))
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJD());
			return 2;
		}
		string ffmpegExe2 = ffmpegExe;
		string text = Path.Combine(fixtureRoot ?? Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJd() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()));
		Directory.CreateDirectory(text);
		try
		{
			ParserChecks();
			WebcamDevices.Choice choice = new WebcamDevices.Choice(320, 180, 30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVE(), Mjpeg: false);
			WebcamDevices.Device device = new WebcamDevices.Device(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn());
			HighlightWebcamBuffer.Options options = new HighlightWebcamBuffer.Options(device, choice, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd(), 30, 0);
			string text2 = HighlightWebcamBuffer.EncodeArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd(), 1500, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJf());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJG(), text2.Split(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJg()).Length == 2 && text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJH()) && text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJh()) && text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJI()) && text2.Split(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bve().TrimStart(',')).Length == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJi(), text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJJ()) && text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJj()) && text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJK()) && !text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVV()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			HighlightWebcamBuffer capture = new HighlightWebcamBuffer();
			try
			{
				DateTime utcNow = DateTime.UtcNow;
				bool flag = capture.StartTestSource(ffmpegExe2, options, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJk());
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJL(), flag && capture.ActiveDevice == device && capture.ActiveMode == choice && capture.PreviewGeneration > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				bool num = Wait(() => (object)capture.GetPreviewFrame() != null && capture.T0Utc.HasValue);
				WebcamPreviewFrame first = capture.GetPreviewFrame();
				string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJl();
				int num2;
				if (num && (object)first != null && Color(first.Jpeg) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWa())
				{
					DateTime? t0Utc = capture.T0Utc;
					if (t0Utc.HasValue)
					{
						DateTime valueOrDefault = t0Utc.GetValueOrDefault();
						if (valueOrDefault >= utcNow.AddMilliseconds(-100.0))
						{
							num2 = ((valueOrDefault <= DateTime.UtcNow) ? 1 : 0);
							goto IL_03d3;
						}
					}
				}
				num2 = 0;
				goto IL_03d3;
				IL_02ed:
				string name2;
				int num3;
				R(name2, (byte)num3 != 0, capture.LastSaveError ?? capture.ErrTail);
				Stopwatch stopwatch = Stopwatch.StartNew();
				capture.StopAsync().GetAwaiter().GetResult();
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJq(), stopwatch.Elapsed.TotalSeconds < 5.0 && (object)capture.GetPreviewFrame() == null && capture.CapacityMb == 0.0 && (object)capture.ActiveDevice == null && (object)capture.ActiveMode == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				goto end_IL_0199;
				IL_03d3:
				R(name, (byte)num2 != 0, capture.ErrTail);
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJM(), (object)first != null && first.Jpeg.Length <= 524288, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJm(), (object)first != null && Wait(delegate
				{
					WebcamPreviewFrame previewFrame2 = capture.GetPreviewFrame();
					return (object)previewFrame2 != null && previewFrame2.Sequence > first.Sequence;
				}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				DateTime? t0Utc2 = capture.T0Utc;
				capture.SetPreviewEnabled(enabled: false);
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJN(), (object)capture.GetPreviewFrame() == null && Wait(() => capture.HeldSeconds >= 2.0, 6000) && capture.Running && capture.T0Utc == t0Utc2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				capture.SetPreviewEnabled(enabled: true);
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJn(), Wait(delegate
				{
					WebcamPreviewFrame previewFrame = capture.GetPreviewFrame();
					return (object)previewFrame != null && Color(previewFrame.Jpeg) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWb();
				}) && capture.T0Utc == t0Utc2 && capture.PreviewGeneration > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				capture.TestDisconnectPreviewAsync().GetAwaiter().GetResult();
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJO(), (object)capture.GetPreviewFrame() == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				bool flag2 = Wait(() => capture.HeldSeconds >= 7.99, 10000);
				DateTime t0Utc3 = default(DateTime);
				int num4;
				if (t0Utc2.HasValue)
				{
					t0Utc3 = t0Utc2.GetValueOrDefault();
					num4 = 1;
				}
				else
				{
					num4 = 0;
				}
				HighlightWebcamBuffer.SavedClip savedClip = ((((uint)num4 & (flag2 ? 1u : 0u)) != 0) ? capture.SaveAsync(new WebcamDevices.Segment[1]
				{
					new WebcamDevices.Segment(t0Utc3, 7.9)
				}, Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJo())).GetAwaiter().GetResult() : null);
				int[] source = (from Match m in Regex.Matches(((object)savedClip != null) ? WebcamCapture.RunCaptureAsync(ffmpegExe2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJP() + savedClip.Path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJp()).GetAwaiter().GetResult() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgS())
					select int.Parse(m.Groups[1].Value)).ToArray();
				name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJQ();
				if ((object)savedClip != null && source.LastOrDefault() == 240)
				{
					DateTime camT0Utc = savedClip.CamT0Utc;
					DateTime? dateTime = t0Utc2;
					if (camT0Utc == dateTime)
					{
						num3 = ((capture.T0Utc == t0Utc2) ? 1 : 0);
						goto IL_02ed;
					}
				}
				num3 = 0;
				goto IL_02ed;
				end_IL_0199:;
			}
			finally
			{
				if (capture != null)
				{
					((IDisposable)capture).Dispose();
				}
			}
			HighlightWebcamBuffer capture2 = new HighlightWebcamBuffer();
			try
			{
				capture2.StartTestSource(ffmpegExe2, options, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJR());
				bool flag3 = Wait(() => (object)capture2.GetPreviewFrame() != null);
				capture2.TestSourceClockJump();
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJr(), flag3 && capture2.SourceClockChanged && (object)capture2.GetPreviewFrame() == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				Stopwatch stopwatch2 = Stopwatch.StartNew();
				Task.WhenAll(capture2.StopAsync(), capture2.StopAsync()).GetAwaiter().GetResult();
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJS(), stopwatch2.Elapsed.TotalSeconds < 5.0 && capture2.CapacityMb == 0.0 && !capture2.Running, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			finally
			{
				if (capture2 != null)
				{
					((IDisposable)capture2).Dispose();
				}
			}
			using (HighlightWebcamBuffer highlightWebcamBuffer = new HighlightWebcamBuffer())
			{
				highlightWebcamBuffer.StartTestSource(ffmpegExe2, options, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJs());
				Stopwatch stopwatch3 = Stopwatch.StartNew();
				highlightWebcamBuffer.StopAsync().GetAwaiter().GetResult();
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJT(), stopwatch3.Elapsed.TotalSeconds < 5.0 && highlightWebcamBuffer.CapacityMb == 0.0 && (object)highlightWebcamBuffer.GetPreviewFrame() == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			FreshnessCheck().GetAwaiter().GetResult();
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJt() + ((_fail == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWL() : (_fail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI())));
			return (_fail != 0) ? 1 : 0;
		}
		catch (Exception ex)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJU() + ex);
			return 1;
		}
		finally
		{
			try
			{
				Directory.Delete(text, recursive: true);
			}
			catch
			{
			}
		}
	}

	private static string Color(byte[] jpeg)
	{
		try
		{
			using MemoryStream stream = new MemoryStream(jpeg, writable: false);
			using Bitmap bitmap = new Bitmap(stream);
			if (bitmap.Width > 640 || bitmap.Height > 360)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJu();
			}
			Color pixel = bitmap.GetPixel(bitmap.Width / 2, bitmap.Height / 2);
			return (pixel.R <= 150 || pixel.B >= 100) ? ((pixel.B > 150 && pixel.R < 100) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWa();
		}
		catch
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BII();
		}
	}

	private static byte[] Multipart(byte[] jpeg)
	{
		return Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJV() + jpeg.Length + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJv()).Concat(jpeg).Concat("\r\n"u8.ToArray())
			.ToArray();
	}

	private static void ParserChecks()
	{
		List<byte[]> list = new List<byte[]>();
		WebcamPreviewPump.MultipartParser multipartParser = new WebcamPreviewPump.MultipartParser(list.Add);
		byte[] array = new byte[8] { 255, 216, 3, 255, 217, 7, 255, 217 };
		byte[] array2 = Multipart(array);
		for (int i = 0; i < array2.Length; i++)
		{
			multipartParser.Append(array2.AsSpan(i, 1));
		}
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJW(), list.Count == 1 && list[0].AsSpan().SequenceEqual(array), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		multipartParser.Append(Multipart(new byte[4] { 255, 216, 0, 0 }));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJw(), list.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		multipartParser.Append(Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJX() + 524289 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJv()));
		multipartParser.Append(new byte[524289]);
		multipartParser.Append(array2);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJx(), list.Count == 2 && multipartParser.RetainedBytes <= 528384, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		multipartParser.Append(new byte[12288]);
		multipartParser.Append(array2);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJY(), list.Count == 3 && multipartParser.RetainedBytes == 4096, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static async Task FreshnessCheck()
	{
		string pipeName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frH() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co());
		WebcamPreviewPump pump = new WebcamPreviewPump(pipeName);
		using NamedPipeClientStream client = new NamedPipeClientStream(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd(), pipeName, PipeDirection.Out, PipeOptions.Asynchronous);
		try
		{
			await client.ConnectAsync(2000);
			await client.WriteAsync(Multipart(new byte[4] { 255, 216, 255, 217 }));
			await client.FlushAsync();
			bool flag = Wait(() => (object)pump.GetFrame() != null);
			Thread.Sleep(40);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frh(), flag && (object)pump.GetFrame(1) == null && (object)pump.GetFrame(5000) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			pump.Clear();
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frI(), (object)pump.GetFrame() == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			await pump.StopAsync();
		}
	}
}
