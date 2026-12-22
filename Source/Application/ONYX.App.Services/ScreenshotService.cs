using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SharpGen.Runtime;
using Vortice;
using Vortice.DXGI;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using WinRT;
using Windows.Graphics.Capture;
using Windows.Graphics.DirectX;
using Windows.Graphics.DirectX.Direct3D11;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class ScreenshotService
{
	public sealed record Result(bool Ok, string? Path, string? Error, int Width, int Height, bool Float16, string Backend, long GrabMs, long SaveMs, float SdrWhiteNits, float WhiteL)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHD());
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrR());
			builder.Append(Ok.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyt());
			builder.Append((object?)Path);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QM());
			builder.Append((object?)Error);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHh());
			builder.Append(Width.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eys());
			builder.Append(Height.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMJ());
			builder.Append(Float16.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eH());
			builder.Append((object?)Backend);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMj());
			builder.Append(GrabMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMK());
			builder.Append(SaveMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMk());
			builder.Append(SdrWhiteNits.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GML());
			builder.Append(WhiteL.ToString());
			return true;
		}
	}

	private sealed record Grabbed(Bitmap Bitmap, bool Float16, string Backend, float SdrWhiteNits, float WhiteL)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMl());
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMM());
			builder.Append(Bitmap);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMJ());
			builder.Append(Float16.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eH());
			builder.Append((object?)Backend);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMk());
			builder.Append(SdrWhiteNits.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GML());
			builder.Append(WhiteL.ToString());
			return true;
		}
	}

	private struct Luid32
	{
		public uint Low;

		public int High;
	}

	private struct PathSourceInfo
	{
		public Luid32 AdapterId;

		public uint Id;

		public uint ModeInfoIdx;

		public uint StatusFlags;
	}

	private struct PathTargetInfo
	{
		public Luid32 AdapterId;

		public uint Id;

		public uint ModeInfoIdx;

		public uint OutputTechnology;

		public uint Rotation;

		public uint Scaling;

		public uint RefreshNum;

		public uint RefreshDen;

		public uint ScanLineOrdering;

		public int TargetAvailable;

		public uint StatusFlags;
	}

	private struct PathInfo
	{
		public PathSourceInfo Source;

		public PathTargetInfo Target;

		public uint Flags;
	}

	[StructLayout(LayoutKind.Sequential, Size = 64)]
	private struct ModeInfo
	{
		public int InfoType;

		public uint Id;

		public Luid32 AdapterId;
	}

	private struct DeviceInfoHeader
	{
		public int Type;

		public int Size;

		public Luid32 AdapterId;

		public uint Id;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct SourceDeviceName
	{
		public DeviceInfoHeader Header;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string ViewGdiDeviceName;
	}

	private struct SdrWhiteLevel
	{
		public DeviceInfoHeader Header;

		public uint Level;
	}

	private struct Rect32
	{
		public int L;

		public int T;

		public int R;

		public int B;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct MonitorInfoEx
	{
		public int Size;

		public Rect32 Monitor;

		public Rect32 Work;

		public uint Flags;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string Device;
	}

	private static readonly object CaptureLock = new object();

	private static readonly object DevLock = new object();

	private static ID3D11Device? _dev;

	private static ID3D11DeviceContext? _ctx;

	private static long _devLuid;

	internal const float WhiteBin = 0.0625f;

	private static readonly byte[] SrgbLut = BuildSrgbLut();

	private const uint QdcOnlyActivePaths = 2u;

	private const int DeviceInfoGetSourceName = 1;

	private const int DeviceInfoGetSdrWhiteLevel = 11;

	[DllImport("user32.dll")]
	private static extern nint MonitorFromPoint(Point pt, uint flags);

	internal static nint MonitorAt(int x, int y)
	{
		return MonitorFromPoint(new Point(x, y), 2u);
	}

	public static Result Capture(nint hmon, string dir, string? fallbackDir = null, string? force = null)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		Grabbed grabbed = null;
		List<string> list = new List<string>();
		lock (CaptureLock)
		{
			if (force != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ug())
			{
				try
				{
					grabbed = GrabDda(hmon);
				}
				catch (Exception ex)
				{
					list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELS() + Brief(ex));
					if (!(ex is TimeoutException) && !(ex is NotSupportedException))
					{
						DropDevice();
					}
				}
			}
			if ((object)grabbed == null && force != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uG())
			{
				try
				{
					grabbed = GrabWgc(hmon);
				}
				catch (Exception ex2)
				{
					list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELs() + Brief(ex2));
				}
			}
		}
		long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
		if ((object)grabbed == null)
		{
			return new Result(Ok: false, null, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), list), 0, 0, Float16: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), elapsedMilliseconds, 0L, 0f, 0f);
		}
		using (grabbed.Bitmap)
		{
			try
			{
				Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
			}
			catch
			{
			}
			long elapsedMilliseconds2 = stopwatch.ElapsedMilliseconds;
			(string, string)[] array = ((fallbackDir == null) ? new(string, string)[1] { (dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELT()) } : new(string, string)[2]
			{
				(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELT()),
				(fallbackDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELt())
			});
			for (int i = 0; i < array.Length; i++)
			{
				var (dir2, text) = array[i];
				try
				{
					string path = SaveTo(grabbed.Bitmap, dir2);
					return new Result(Ok: true, path, (list.Count > 0) ? string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), list) : null, grabbed.Bitmap.Width, grabbed.Bitmap.Height, grabbed.Float16, grabbed.Backend, elapsedMilliseconds, stopwatch.ElapsedMilliseconds - elapsedMilliseconds2, grabbed.SdrWhiteNits, grabbed.WhiteL);
				}
				catch (Exception ex3)
				{
					list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELU() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkZ() + Brief(ex3));
				}
			}
			return new Result(Ok: false, null, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), list), grabbed.Bitmap.Width, grabbed.Bitmap.Height, grabbed.Float16, grabbed.Backend, elapsedMilliseconds, stopwatch.ElapsedMilliseconds - elapsedMilliseconds2, grabbed.SdrWhiteNits, grabbed.WhiteL);
		}
	}

	private static string SaveTo(Bitmap bmp, string dir)
	{
		Directory.CreateDirectory(dir);
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(5, 1, invariantCulture);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELu());
		handler.AppendFormatted(DateTime.Now, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGf());
		string text = string.Create(invariantCulture, ref handler);
		string text2 = Path.Combine(dir, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy());
		int num = 2;
		while (File.Exists(text2))
		{
			handler = new DefaultInterpolatedStringHandler(7, 2);
			handler.AppendFormatted(text);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			handler.AppendFormatted(num);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELV());
			text2 = Path.Combine(dir, handler.ToStringAndClear());
			num++;
		}
		string text3 = text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU();
		try
		{
			bmp.Save(text3, ImageFormat.Png);
			File.Move(text3, text2);
			return text2;
		}
		catch
		{
			try
			{
				File.Delete(text3);
			}
			catch
			{
			}
			throw;
		}
	}

	private static string Brief(Exception ex)
	{
		return ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message.Split('\n')[0].Trim();
	}

	private static (ID3D11Device Dev, ID3D11DeviceContext Ctx) DeviceFor(IDXGIAdapter1 adapter)
	{
		Luid luid = adapter.Description1.Luid;
		long num = ((long)luid.HighPart << 32) | luid.LowPart;
		lock (DevLock)
		{
			if ((object)_dev != null && (object)_ctx != null && _devLuid == num && _dev.DeviceRemovedReason.Success)
			{
				return (Dev: _dev, Ctx: _ctx);
			}
			DropDeviceLocked();
			ID3D11Device device;
			ID3D11DeviceContext immediateContext;
			SharpGen.Runtime.Result result = D3D11.D3D11CreateDevice((IDXGIAdapter?)adapter, DriverType.Unknown, DeviceCreationFlags.BgraSupport, (FeatureLevel[])null, out device, out immediateContext);
			if (result.Failure || (object)device == null || (object)immediateContext == null)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELv() + result);
			}
			_dev = device;
			_ctx = immediateContext;
			_devLuid = num;
			return (Dev: device, Ctx: immediateContext);
		}
	}

	private static void DropDevice()
	{
		lock (DevLock)
		{
			DropDeviceLocked();
		}
	}

	private static void DropDeviceLocked()
	{
		try
		{
			_ctx?.Dispose();
		}
		catch
		{
		}
		try
		{
			_dev?.Dispose();
		}
		catch
		{
		}
		_ctx = null;
		_dev = null;
		_devLuid = 0L;
	}

	private static Grabbed GrabDda(nint hmon)
	{
		using IDXGIFactory1 iDXGIFactory = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
		IDXGIAdapter1 adapterOut;
		for (uint num = 0u; iDXGIFactory.EnumAdapters1(num, out adapterOut).Success; num++)
		{
			using (adapterOut)
			{
				IDXGIOutput outputOut;
				for (uint num2 = 0u; adapterOut.EnumOutputs(num2, out outputOut).Success; num2++)
				{
					using (outputOut)
					{
						OutputDescription description = outputOut.Description;
						if (description.Monitor != hmon)
						{
							continue;
						}
						if ((uint)description.Rotation > 1u)
						{
							throw new NotSupportedException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELW() + description.Rotation.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						}
						Stopwatch stopwatch = Stopwatch.StartNew();
						(ID3D11Device Dev, ID3D11DeviceContext Ctx) tuple = DeviceFor(adapterOut);
						ID3D11Device item = tuple.Dev;
						ID3D11DeviceContext item2 = tuple.Ctx;
						long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
						IDXGIOutputDuplication iDXGIOutputDuplication;
						using (IDXGIOutput5 iDXGIOutput = outputOut.QueryInterfaceOrNull<IDXGIOutput5>())
						{
							if ((object)iDXGIOutput != null)
							{
								iDXGIOutputDuplication = iDXGIOutput.DuplicateOutput1(item, new Format[2]
								{
									Format.R16G16B16A16_Float,
									Format.B8G8R8A8_UNorm
								});
							}
							else
							{
								using IDXGIOutput1 iDXGIOutput2 = outputOut.QueryInterface<IDXGIOutput1>();
								iDXGIOutputDuplication = iDXGIOutput2.DuplicateOutput(item);
							}
						}
						long elapsedMilliseconds2 = stopwatch.ElapsedMilliseconds;
						using (iDXGIOutputDuplication)
						{
							long tickCount = Environment.TickCount64;
							SharpGen.Runtime.Result result;
							while (true)
							{
								long num3 = 250 - (Environment.TickCount64 - tickCount);
								if (num3 <= 0)
								{
									DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 1);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELw());
									defaultInterpolatedStringHandler.AppendFormatted(250);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELX());
									throw new TimeoutException(defaultInterpolatedStringHandler.ToStringAndClear());
								}
								result = iDXGIOutputDuplication.AcquireNextFrame((uint)num3, out var frameInfo, out var desktopResource);
								if (result == Vortice.DXGI.ResultCode.WaitTimeout)
								{
									continue;
								}
								if (result.Failure)
								{
									break;
								}
								try
								{
									if (frameInfo.LastPresentTime == 0L)
									{
										continue;
									}
									using ID3D11Texture2D iD3D11Texture2D = desktopResource.QueryInterface<ID3D11Texture2D>();
									Texture2DDescription description2 = iD3D11Texture2D.Description;
									uint width = description2.Width;
									uint height = description2.Height;
									DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(42, 3);
									defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELY());
									defaultInterpolatedStringHandler2.AppendFormatted(elapsedMilliseconds);
									defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELy());
									defaultInterpolatedStringHandler2.AppendFormatted(elapsedMilliseconds2 - elapsedMilliseconds);
									defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELZ());
									defaultInterpolatedStringHandler2.AppendFormatted(stopwatch.ElapsedMilliseconds - elapsedMilliseconds2);
									defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drq());
									return Readback(item, item2, iD3D11Texture2D, (int)width, (int)height, hmon, defaultInterpolatedStringHandler2.ToStringAndClear());
								}
								finally
								{
									desktopResource?.Dispose();
									iDXGIOutputDuplication.ReleaseFrame();
								}
							}
							throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELx() + result);
						}
					}
				}
			}
		}
		throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELz());
	}

	private static Grabbed GrabWgc(nint hmon)
	{
		if (!WgcCaptureService.Supported)
		{
			throw new NotSupportedException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElA());
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		bool flag = IsHdrOutput(hmon);
		ID3D11Device device;
		ID3D11DeviceContext immediateContext;
		SharpGen.Runtime.Result result = D3D11.D3D11CreateDevice((IDXGIAdapter?)null, DriverType.Hardware, DeviceCreationFlags.BgraSupport, (FeatureLevel[])null, out device, out immediateContext);
		if (result.Failure || (object)device == null || (object)immediateContext == null)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELv() + result);
		}
		using (device)
		{
			using (immediateContext)
			{
				IDirect3DDevice device2;
				using (IDXGIDevice iDXGIDevice = device.QueryInterface<IDXGIDevice>())
				{
					nint graphicsDevice;
					int num = WgcCaptureService.CreateDirect3D11DeviceFromDXGIDevice(iDXGIDevice.NativePointer, out graphicsDevice);
					if (num < 0)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ela());
						defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
						throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear());
					}
					device2 = MarshalInspectable<IDirect3DDevice>.FromAbi(graphicsDevice);
					Marshal.Release(graphicsDevice);
				}
				WgcCaptureService.IGraphicsCaptureItemInterop graphicsCaptureItemInterop = GraphicsCaptureItem.As<WgcCaptureService.IGraphicsCaptureItemInterop>();
				Guid iid = WgcCaptureService.IidGraphicsCaptureItem;
				nint num2 = graphicsCaptureItemInterop.CreateForMonitor(hmon, ref iid);
				GraphicsCaptureItem graphicsCaptureItem = GraphicsCaptureItem.FromAbi(num2);
				Marshal.Release(num2);
				long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
				using Direct3D11CaptureFramePool direct3D11CaptureFramePool = Direct3D11CaptureFramePool.CreateFreeThreaded(device2, flag ? DirectXPixelFormat.R16G16B16A16Float : DirectXPixelFormat.B8G8R8A8UIntNormalized, 1, graphicsCaptureItem.Size);
				using GraphicsCaptureSession graphicsCaptureSession = direct3D11CaptureFramePool.CreateCaptureSession(graphicsCaptureItem);
				if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 19041))
				{
					try
					{
						graphicsCaptureSession.IsCursorCaptureEnabled = false;
					}
					catch
					{
					}
				}
				Direct3D11CaptureFrame frame = null;
				object gate = new object();
				ManualResetEventSlim arrived = new ManualResetEventSlim(initialState: false);
				try
				{
					direct3D11CaptureFramePool.FrameArrived += delegate(Direct3D11CaptureFramePool s, object _)
					{
						lock (gate)
						{
							if ((object)frame == null)
							{
								frame = s.TryGetNextFrame();
								if ((object)frame != null)
								{
									arrived.Set();
								}
							}
						}
					};
					graphicsCaptureSession.StartCapture();
					if (!arrived.Wait(2000))
					{
						throw new TimeoutException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElB());
					}
					using (frame)
					{
						WgcCaptureService.IDirect3DDxgiInterfaceAccess direct3DDxgiInterfaceAccess = CastExtensions.As<WgcCaptureService.IDirect3DDxgiInterfaceAccess>(frame.Surface);
						Guid iid2 = WgcCaptureService.IidD3D11Texture2D;
						using ID3D11Texture2D iD3D11Texture2D = new ID3D11Texture2D(direct3DDxgiInterfaceAccess.GetInterface(ref iid2));
						Texture2DDescription description = iD3D11Texture2D.Description;
						int w = Math.Min((int)description.Width, frame.ContentSize.Width);
						int h = Math.Min((int)description.Height, frame.ContentSize.Height);
						ID3D11Device dev = device;
						ID3D11DeviceContext ctx = immediateContext;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(27, 2);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elb());
						defaultInterpolatedStringHandler2.AppendFormatted(elapsedMilliseconds);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELZ());
						defaultInterpolatedStringHandler2.AppendFormatted(stopwatch.ElapsedMilliseconds - elapsedMilliseconds);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drq());
						return Readback(dev, ctx, iD3D11Texture2D, w, h, hmon, defaultInterpolatedStringHandler2.ToStringAndClear());
					}
				}
				finally
				{
					if (arrived != null)
					{
						((IDisposable)arrived).Dispose();
					}
				}
			}
		}
	}

	private static bool IsHdrOutput(nint hmon)
	{
		using IDXGIFactory1 iDXGIFactory = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
		IDXGIAdapter1 adapterOut;
		for (uint num = 0u; iDXGIFactory.EnumAdapters1(num, out adapterOut).Success; num++)
		{
			using (adapterOut)
			{
				IDXGIOutput outputOut;
				for (uint num2 = 0u; adapterOut.EnumOutputs(num2, out outputOut).Success; num2++)
				{
					using (outputOut)
					{
						if (outputOut.Description.Monitor != hmon)
						{
							continue;
						}
						using IDXGIOutput6 iDXGIOutput = outputOut.QueryInterfaceOrNull<IDXGIOutput6>();
						return (object)iDXGIOutput != null && iDXGIOutput.Description1.ColorSpace == ColorSpaceType.RgbFullG2084NoneP2020;
					}
				}
			}
		}
		return false;
	}

	private static Grabbed Readback(ID3D11Device dev, ID3D11DeviceContext ctx, ID3D11Texture2D tex, int w, int h, nint hmon, string backend)
	{
		Texture2DDescription description = tex.Description;
		Texture2DDescription texture2DDescription = default(Texture2DDescription);
		texture2DDescription.Width = description.Width;
		texture2DDescription.Height = description.Height;
		texture2DDescription.MipLevels = 1u;
		texture2DDescription.ArraySize = 1u;
		texture2DDescription.Format = description.Format;
		texture2DDescription.SampleDescription = new SampleDescription(1u, 0u);
		texture2DDescription.Usage = ResourceUsage.Staging;
		texture2DDescription.CPUAccessFlags = CpuAccessFlags.Read;
		texture2DDescription.BindFlags = BindFlags.None;
		Texture2DDescription description2 = texture2DDescription;
		using ID3D11Texture2D iD3D11Texture2D = dev.CreateTexture2D(in description2);
		ctx.CopyResource(iD3D11Texture2D, tex);
		MappedSubresource mappedSubresource = ctx.Map(iD3D11Texture2D, 0u);
		try
		{
			if (description.Format == Format.B8G8R8A8_UNorm)
			{
				return new Grabbed(FromBgra8(mappedSubresource.DataPointer, (int)mappedSubresource.RowPitch, w, h), Float16: false, backend, 0f, 0f);
			}
			if (description.Format == Format.R16G16B16A16_Float)
			{
				float num = (IsHdrOutput(hmon) ? SdrWhiteNits(hmon) : 80f);
				if (num <= 0f)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElC());
					num = 80f;
				}
				var (bitmap, whiteL) = FromHalf(mappedSubresource.DataPointer, (int)mappedSubresource.RowPitch, w, h, 80f / num);
				return new Grabbed(bitmap, Float16: true, backend, num, whiteL);
			}
			throw new NotSupportedException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elc() + description.Format);
		}
		finally
		{
			ctx.Unmap(iD3D11Texture2D, 0u);
		}
	}

	private unsafe static Bitmap FromBgra8(nint data, int rowPitch, int w, int h)
	{
		Bitmap bitmap = new Bitmap(w, h, PixelFormat.Format24bppRgb);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
		try
		{
			long src0 = data;
			long dst0 = bitmapData.Scan0;
			int stride = bitmapData.Stride;
			Parallel.For(0, h, delegate(int y)
			{
				byte* ptr = (byte*)(src0 + (long)y * (long)rowPitch);
				byte* ptr2 = (byte*)(dst0 + (long)y * (long)stride);
				int num = 0;
				while (num < w)
				{
					*ptr2 = *ptr;
					ptr2[1] = ptr[1];
					ptr2[2] = ptr[2];
					num++;
					ptr += 4;
					ptr2 += 3;
				}
			});
		}
		finally
		{
			bitmap.UnlockBits(bitmapData);
		}
		return bitmap;
	}

	private unsafe static (Bitmap, float) FromHalf(nint data, int rowPitch, int w, int h, float sdrScale)
	{
		long src0 = data;
		float[] array = new float[(h + 3) / 4 * ((w + 3) / 4)];
		int length = 0;
		for (int i = 0; i < h; i += 4)
		{
			Half* ptr = (Half*)(src0 + (long)i * (long)rowPitch);
			for (int j = 0; j < w; j += 4)
			{
				Half* ptr2 = ptr + j * 4;
				array[length++] = Luma((float)(*ptr2) * sdrScale, (float)ptr2[1] * sdrScale, (float)ptr2[2] * sdrScale);
			}
		}
		float whiteL = EstimateWhite(array.AsSpan(0, length));
		Bitmap bitmap = new Bitmap(w, h, PixelFormat.Format24bppRgb);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
		try
		{
			long dst0 = bitmapData.Scan0;
			int stride = bitmapData.Stride;
			Parallel.For(0, h, delegate(int y)
			{
				Half* ptr3 = (Half*)(src0 + (long)y * (long)rowPitch);
				byte* ptr4 = (byte*)(dst0 + (long)y * (long)stride);
				int num = 0;
				while (num < w)
				{
					ToneMap((float)(*ptr3), (float)ptr3[1], (float)ptr3[2], sdrScale, whiteL, out var R, out var G, out var B);
					*ptr4 = B;
					ptr4[1] = G;
					ptr4[2] = R;
					num++;
					ptr3 += 4;
					ptr4 += 3;
				}
			});
		}
		finally
		{
			bitmap.UnlockBits(bitmapData);
		}
		return (bitmap, whiteL);
	}

	internal static float Luma(float r, float g, float b)
	{
		return 0.2126f * r + 0.7152f * g + 0.0722f * b;
	}

	internal static float EstimateWhite(ReadOnlySpan<float> luma)
	{
		Span<int> span = stackalloc int[1024];
		int num = 0;
		ReadOnlySpan<float> readOnlySpan = luma;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			float num2 = readOnlySpan[i];
			int num3 = (int)(((num2 > 0f) ? num2 : 0f) / 0.0625f);
			span[(num3 < 1024) ? num3 : 1023]++;
			num++;
		}
		if (num == 0)
		{
			return 1f;
		}
		int num4 = (int)Math.Ceiling((double)num * 0.999);
		int num5 = 0;
		for (int j = 0; j < 1024; j++)
		{
			num5 += span[j];
			if (num5 >= num4)
			{
				return (float)(j + 1) * 0.0625f;
			}
		}
		return 64f;
	}

	internal static void ToneMap(float r, float g, float b, float sdrScale, float whiteL, out byte R, out byte G, out byte B)
	{
		r = ((r > 0f) ? (r * sdrScale) : 0f);
		g = ((g > 0f) ? (g * sdrScale) : 0f);
		b = ((b > 0f) ? (b * sdrScale) : 0f);
		if (whiteL > 1.0625f)
		{
			float num = Luma(r, g, b);
			if (num > 0.8f)
			{
				float num2 = (num - 0.8f) / 0.19999999f;
				float num3 = (whiteL - 0.8f) / 0.19999999f;
				float x = num2 * (1f + num2 / (num3 * num3)) / (1f + num2);
				float num4 = (0.8f + 0.19999999f * MathF.Min(x, 1f)) / num;
				r *= num4;
				g *= num4;
				b *= num4;
			}
		}
		R = Encode(r);
		G = Encode(g);
		B = Encode(b);
	}

	private static byte[] BuildSrgbLut()
	{
		byte[] array = new byte[4097];
		for (int i = 0; i <= 4096; i++)
		{
			double num = (double)i / 4096.0;
			double num2 = ((num <= 0.0031308) ? (12.92 * num) : (1.055 * Math.Pow(num, 5.0 / 12.0) - 0.055));
			array[i] = (byte)Math.Clamp(Math.Round(num2 * 255.0), 0.0, 255.0);
		}
		return array;
	}

	private static byte Encode(float c)
	{
		if (!(c <= 0f))
		{
			if (!(c >= 1f))
			{
				return SrgbLut[(int)(c * 4096f + 0.5f)];
			}
			return byte.MaxValue;
		}
		return 0;
	}

	internal static float DecodeSrgb(byte code)
	{
		double num = (double)(int)code / 255.0;
		return (float)((num <= 0.04045) ? (num / 12.92) : Math.Pow((num + 0.055) / 1.055, 2.4));
	}

	[DllImport("user32.dll")]
	private static extern int GetDisplayConfigBufferSizes(uint flags, out uint paths, out uint modes);

	[DllImport("user32.dll")]
	private static extern int QueryDisplayConfig(uint flags, ref uint paths, [Out] PathInfo[] pathArray, ref uint modes, [Out] ModeInfo[] modeArray, nint topologyId);

	[DllImport("user32.dll")]
	private static extern int DisplayConfigGetDeviceInfo(ref SourceDeviceName req);

	[DllImport("user32.dll")]
	private static extern int DisplayConfigGetDeviceInfo(ref SdrWhiteLevel req);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern bool GetMonitorInfoW(nint hmon, ref MonitorInfoEx info);

	internal static float SdrWhiteNits(nint hmon)
	{
		try
		{
			MonitorInfoEx monitorInfoEx = default(MonitorInfoEx);
			monitorInfoEx.Size = Marshal.SizeOf<MonitorInfoEx>();
			MonitorInfoEx info = monitorInfoEx;
			if (!GetMonitorInfoW(hmon, ref info))
			{
				return 0f;
			}
			if (GetDisplayConfigBufferSizes(2u, out var paths, out var modes) != 0)
			{
				return 0f;
			}
			PathInfo[] array = new PathInfo[paths];
			ModeInfo[] modeArray = new ModeInfo[modes];
			if (QueryDisplayConfig(2u, ref paths, array, ref modes, modeArray, IntPtr.Zero) != 0)
			{
				return 0f;
			}
			for (int i = 0; i < paths; i++)
			{
				SourceDeviceName sourceDeviceName = default(SourceDeviceName);
				sourceDeviceName.Header = new DeviceInfoHeader
				{
					Type = 1,
					Size = Marshal.SizeOf<SourceDeviceName>(),
					AdapterId = array[i].Source.AdapterId,
					Id = array[i].Source.Id
				};
				SourceDeviceName req = sourceDeviceName;
				if (DisplayConfigGetDeviceInfo(ref req) == 0 && string.Equals(req.ViewGdiDeviceName, info.Device, StringComparison.OrdinalIgnoreCase))
				{
					SdrWhiteLevel sdrWhiteLevel = default(SdrWhiteLevel);
					sdrWhiteLevel.Header = new DeviceInfoHeader
					{
						Type = 11,
						Size = Marshal.SizeOf<SdrWhiteLevel>(),
						AdapterId = array[i].Target.AdapterId,
						Id = array[i].Target.Id
					};
					SdrWhiteLevel req2 = sdrWhiteLevel;
					return (DisplayConfigGetDeviceInfo(ref req2) == 0) ? ((float)req2.Level / 1000f * 80f) : 0f;
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElD() + ex.GetType().Name);
		}
		return 0f;
	}
}
