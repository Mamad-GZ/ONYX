using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.Win32.SafeHandles;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public static class TlLcdCaptureService
{
	internal sealed class CaptureJob : SafeHandleZeroOrMinusOneIsInvalid
	{
		public CaptureJob()
			: base(ownsHandle: true)
		{
			SetHandle(WorkerRunner.CreateJob(8192u));
		}

		protected override bool ReleaseHandle()
		{
			WorkerRunner.CloseJob(handle);
			return true;
		}
	}

	public const int MaxSeconds = 600;

	public const long MaxBytes = 1073741824L;

	public static TlLcdCaptureFile CaptureImage(Rectangle region)
	{
		region = ValidateRegion(region);
		TlLcdCaptureFile tlLcdCaptureFile = TlLcdCaptureFile.Create(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy());
		try
		{
			using Bitmap bitmap = new Bitmap(region.Width, region.Height, PixelFormat.Format24bppRgb);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.CopyFromScreen(region.Location, Point.Empty, region.Size);
			}
			bitmap.Save(tlLcdCaptureFile.Path, ImageFormat.Png);
			return tlLcdCaptureFile;
		}
		catch
		{
			tlLcdCaptureFile.Dispose();
			throw;
		}
	}

	public static TlLcdCaptureRecording StartRecording(Rectangle region, int fps = 15)
	{
		region = ValidateRegion(region);
		if (fps != 15 && fps != 30)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN());
		}
		string text = ResolveEncoder(AppContext.BaseDirectory);
		if (text == null)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYT());
		}
		TlLcdCaptureFile tlLcdCaptureFile = TlLcdCaptureFile.Create(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
		Process process = new Process
		{
			StartInfo = CreateStartInfo(text, tlLcdCaptureFile.Path, region, fps)
		};
		CaptureJob captureJob = null;
		try
		{
			captureJob = new CaptureJob();
			if (captureJob.IsInvalid)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYt());
			}
			if (!process.Start())
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYU());
			}
			bool success = false;
			try
			{
				captureJob.DangerousAddRef(ref success);
				if (!WorkerRunner.AssignToJob(captureJob.DangerousGetHandle(), process))
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYt());
				}
			}
			finally
			{
				if (success)
				{
					captureJob.DangerousRelease();
				}
			}
			return new TlLcdCaptureRecording(process, captureJob, tlLcdCaptureFile);
		}
		catch
		{
			try
			{
				if (!process.HasExited)
				{
					process.Kill(entireProcessTree: true);
				}
			}
			catch
			{
			}
			captureJob?.Dispose();
			process.Dispose();
			tlLcdCaptureFile.Dispose();
			throw;
		}
	}

	internal static Rectangle ValidateRegion(Rectangle region)
	{
		bool flag = region.Width < 8 || region.Height < 8 || region.Width > 16384 || region.Height > 16384 || (long)region.Width * (long)region.Height > 67108864;
		if (!flag)
		{
			int x = region.X;
			flag = ((x < -65536 || x > 65536) ? true : false);
		}
		bool flag2 = flag;
		if (!flag2)
		{
			int y = region.Y;
			flag2 = ((y < -65536 || y > 65536) ? true : false);
		}
		if (flag2)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYu());
		}
		return new Rectangle(region.X, region.Y, region.Width & -2, region.Height & -2);
	}

	internal static string? ResolveEncoder(string applicationDirectory)
	{
		string[] array = new string[2]
		{
			Path.Combine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc()),
			Path.Combine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc())
		};
		foreach (string path in array)
		{
			string fullPath = Path.GetFullPath(Path.Combine(applicationDirectory, path));
			if (File.Exists(fullPath))
			{
				return fullPath;
			}
		}
		return null;
	}

	internal static ProcessStartInfo CreateStartInfo(string encoder, string output, Rectangle region, int fps)
	{
		region = ValidateRegion(region);
		if (fps != 15 && fps != 30)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN());
		}
		ProcessStartInfo processStartInfo = new ProcessStartInfo
		{
			FileName = encoder,
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardInput = true,
			RedirectStandardError = true,
			WorkingDirectory = Path.GetDirectoryName(output)
		};
		string[] obj = new string[34]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evr(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evs(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvT(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYV(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVR(),
			fps.ToString(CultureInfo.InvariantCulture),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYv(),
			region.X.ToString(CultureInfo.InvariantCulture),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYW(),
			region.Y.ToString(CultureInfo.InvariantCulture),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVq(),
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(region.Width);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		defaultInterpolatedStringHandler.AppendFormatted(region.Height);
		obj[13] = defaultInterpolatedStringHandler.ToStringAndClear();
		obj[14] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYw();
		obj[15] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk();
		obj[16] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvV();
		obj[17] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzR();
		obj[18] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYX();
		obj[19] = 600.ToString(CultureInfo.InvariantCulture);
		obj[20] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWB();
		obj[21] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evx();
		obj[22] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd();
		obj[23] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYx();
		obj[24] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyh();
		obj[25] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYY();
		obj[26] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYy();
		obj[27] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvY();
		obj[28] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYZ();
		obj[29] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYz();
		obj[30] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyA();
		obj[31] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWC();
		obj[32] = 1073741824L.ToString(CultureInfo.InvariantCulture);
		obj[33] = output;
		string[] array = obj;
		foreach (string item in array)
		{
			processStartInfo.ArgumentList.Add(item);
		}
		return processStartInfo;
	}
}
