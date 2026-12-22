using System;
using System.Diagnostics;
using System.Drawing;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using SharpGen.Runtime;
using Vortice.DXGI;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.Mathematics;
using WinRT;
using Windows.Graphics;
using Windows.Graphics.Capture;
using Windows.Graphics.DirectX;
using Windows.Graphics.DirectX.Direct3D11;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class WgcCaptureService : IDisposable
{
	[ComImport]
	[Guid("3628E81B-3CAC-4C60-B7F4-23CE0E0C3356")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	internal interface IGraphicsCaptureItemInterop
	{
		nint CreateForWindow(nint window, ref Guid iid);

		nint CreateForMonitor(nint monitor, ref Guid iid);
	}

	[ComImport]
	[Guid("A9B3D012-3DF2-4EE3-B8D1-8695F457D3C1")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	internal interface IDirect3DDxgiInterfaceAccess
	{
		nint GetInterface(ref Guid iid);
	}

	private readonly string _pipeName;

	private ID3D11Device? _device;

	private ID3D11DeviceContext? _ctx;

	private readonly object _ctxLock = new object();

	private IDirect3DDevice? _winrtDevice;

	private GraphicsCaptureItem? _item;

	private Direct3D11CaptureFramePool? _pool;

	private GraphicsCaptureSession? _session;

	private ID3D11Texture2D? _latest;

	private ID3D11Texture2D?[] _staging = new ID3D11Texture2D[2];

	private volatile bool _haveFrame;

	private volatile bool _sizeChanged;

	private NamedPipeServerStream? _pipe;

	private Thread? _pump;

	private volatile bool _running;

	private int _fps;

	private long _receivedFrames;

	internal static readonly Guid IidGraphicsCaptureItem = new Guid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuE());

	internal static readonly Guid IidD3D11Texture2D = new Guid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eue());

	public static bool Supported
	{
		get
		{
			try
			{
				return OperatingSystem.IsWindowsVersionAtLeast(10, 0, 18362) && GraphicsCaptureSession.IsSupported();
			}
			catch
			{
				return false;
			}
		}
	}

	public string? LastError { get; private set; }

	public string PipePath => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUw() + _pipeName;

	public int Width { get; private set; }

	public int Height { get; private set; }

	public long ReceivedFrames => Interlocked.Read(ref _receivedFrames);

	public WgcCaptureService(string pipeName)
	{
		_pipeName = pipeName;
	}

	[DllImport("d3d11.dll", ExactSpelling = true)]
	internal static extern int CreateDirect3D11DeviceFromDXGIDevice(nint dxgiDevice, out nint graphicsDevice);

	[DllImport("user32.dll")]
	private static extern nint MonitorFromPoint(Point pt, uint flags);

	[DllImport("winmm.dll")]
	private static extern uint timeBeginPeriod(uint ms);

	[DllImport("winmm.dll")]
	private static extern uint timeEndPeriod(uint ms);

	public bool Start(int cx, int cy, int fps, bool cursor = true)
	{
		return StartTarget(MonitorFromPoint(new Point(cx, cy), 2u), window: false, fps, cursor);
	}

	public bool StartWindow(nint hwnd, int fps, bool cursor = true)
	{
		return StartTarget(hwnd, window: true, fps, cursor);
	}

	private bool StartTarget(nint target, bool window, int fps, bool cursor)
	{
		LastError = null;
		_haveFrame = false;
		_sizeChanged = false;
		_fps = Math.Clamp(fps, 15, 240);
		Interlocked.Exchange(ref _receivedFrames, 0L);
		try
		{
			if (target == IntPtr.Zero)
			{
				LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUX();
				return false;
			}
			Result result = D3D11.D3D11CreateDevice((IDXGIAdapter?)null, DriverType.Hardware, DeviceCreationFlags.BgraSupport, (FeatureLevel[])null, out _device, out _ctx);
			if (result.Failure || (object)_device == null || (object)_ctx == null)
			{
				LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUx() + result.Code;
				return false;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			using (IDXGIDevice iDXGIDevice = _device.QueryInterface<IDXGIDevice>())
			{
				nint graphicsDevice;
				int num = CreateDirect3D11DeviceFromDXGIDevice(iDXGIDevice.NativePointer, out graphicsDevice);
				if (num < 0)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ela());
					defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
					LastError = defaultInterpolatedStringHandler.ToStringAndClear();
					return false;
				}
				_winrtDevice = MarshalInspectable<IDirect3DDevice>.FromAbi(graphicsDevice);
				Marshal.Release(graphicsDevice);
			}
			IGraphicsCaptureItemInterop graphicsCaptureItemInterop = GraphicsCaptureItem.As<IGraphicsCaptureItemInterop>();
			Guid iid = IidGraphicsCaptureItem;
			nint num2 = (window ? graphicsCaptureItemInterop.CreateForWindow(target, ref iid) : graphicsCaptureItemInterop.CreateForMonitor(target, ref iid));
			_item = GraphicsCaptureItem.FromAbi(num2);
			Marshal.Release(num2);
			Width = _item.Size.Width & -2;
			Height = _item.Size.Height & -2;
			if (Width < 2 || Height < 2)
			{
				LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUY();
				return false;
			}
			ID3D11Device? device = _device;
			Texture2DDescription description = new Texture2DDescription
			{
				Width = (uint)Width,
				Height = (uint)Height,
				MipLevels = 1u,
				ArraySize = 1u,
				Format = Format.B8G8R8A8_UNorm,
				SampleDescription = new SampleDescription(1u, 0u),
				Usage = ResourceUsage.Default,
				BindFlags = BindFlags.None
			};
			_latest = device.CreateTexture2D(in description);
			for (int i = 0; i < _staging.Length; i++)
			{
				ID3D11Texture2D?[] staging = _staging;
				int num3 = i;
				ID3D11Device? device2 = _device;
				description = new Texture2DDescription
				{
					Width = (uint)Width,
					Height = (uint)Height,
					MipLevels = 1u,
					ArraySize = 1u,
					Format = Format.B8G8R8A8_UNorm,
					SampleDescription = new SampleDescription(1u, 0u),
					Usage = ResourceUsage.Staging,
					CPUAccessFlags = CpuAccessFlags.Read,
					BindFlags = BindFlags.None
				};
				staging[num3] = device2.CreateTexture2D(in description);
			}
			_pool = Direct3D11CaptureFramePool.CreateFreeThreaded(_winrtDevice, DirectXPixelFormat.B8G8R8A8UIntNormalized, 2, new SizeInt32(Width, Height));
			_pool.FrameArrived += OnFrameArrived;
			_session = _pool.CreateCaptureSession(_item);
			if (!cursor)
			{
				if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 19041))
				{
					try
					{
						_session.IsCursorCaptureEnabled = false;
					}
					catch (Exception ex)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUy() + ex.GetType().Name);
					}
				}
				else
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUZ());
				}
			}
			_item.Closed += delegate
			{
				if (LastError == null)
				{
					string text2 = (LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuF());
				}
				_sizeChanged = true;
			};
			_session.StartCapture();
			_pipe = new NamedPipeServerStream(_pipeName, PipeDirection.Out, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous, 0, 8388608);
			_running = true;
			_pump = new Thread(Pump)
			{
				IsBackground = true,
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUz(),
				Priority = ThreadPriority.AboveNormal
			};
			_pump.Start();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuA());
			defaultInterpolatedStringHandler.AppendFormatted(window ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eua());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(Width);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			defaultInterpolatedStringHandler.AppendFormatted(Height);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
			defaultInterpolatedStringHandler.AppendFormatted(_fps);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
			defaultInterpolatedStringHandler.AppendFormatted(PipePath);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return true;
		}
		catch (Exception ex2)
		{
			LastError = ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex2.Message;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eub() + LastError);
			Dispose();
			return false;
		}
	}

	private void OnFrameArrived(Direct3D11CaptureFramePool sender, object args)
	{
		try
		{
			using Direct3D11CaptureFrame direct3D11CaptureFrame = sender.TryGetNextFrame();
			if ((object)direct3D11CaptureFrame == null)
			{
				return;
			}
			if (direct3D11CaptureFrame.ContentSize.Width != _item.Size.Width || direct3D11CaptureFrame.ContentSize.Height != _item.Size.Height || (_item.Size.Width & -2) != Width || (_item.Size.Height & -2) != Height)
			{
				_sizeChanged = true;
				return;
			}
			IDirect3DDxgiInterfaceAccess direct3DDxgiInterfaceAccess = CastExtensions.As<IDirect3DDxgiInterfaceAccess>(direct3D11CaptureFrame.Surface);
			Guid iid = IidD3D11Texture2D;
			using ID3D11Texture2D srcResource = new ID3D11Texture2D(direct3DDxgiInterfaceAccess.GetInterface(ref iid));
			lock (_ctxLock)
			{
				_ctx.CopySubresourceRegion(_latest, 0u, 0u, 0u, 0u, srcResource, 0u, new Box(0, 0, 0, Width, Height, 1));
			}
			Interlocked.Increment(ref _receivedFrames);
			_haveFrame = true;
		}
		catch (Exception ex)
		{
			if (LastError == null)
			{
				string text2 = (LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuC() + ex.GetType().Name);
			}
			_sizeChanged = true;
		}
	}

	private unsafe void Pump()
	{
		timeBeginPeriod(1u);
		try
		{
			try
			{
				_pipe.WaitForConnection();
			}
			catch
			{
				return;
			}
			long tickCount = Environment.TickCount64;
			while (_running && !_haveFrame && Environment.TickCount64 - tickCount < 3000)
			{
				Thread.Sleep(5);
			}
			if (!_haveFrame)
			{
				if (LastError == null)
				{
					string text2 = (LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euc());
				}
				return;
			}
			long num = Stopwatch.Frequency / _fps;
			long num2 = Stopwatch.GetTimestamp();
			int num3 = Width * 4;
			byte[] array = new byte[num3 * Height];
			int num4 = 0;
			while (_running && !_sizeChanged)
			{
				num2 += num;
				long timestamp = Stopwatch.GetTimestamp();
				long num5 = (num2 - timestamp) * 1000 / Stopwatch.Frequency;
				if (num5 > 0)
				{
					Thread.Sleep((int)num5);
				}
				else if (num5 < -2000 * num / Stopwatch.Frequency)
				{
					num2 = Stopwatch.GetTimestamp();
				}
				ID3D11Texture2D iD3D11Texture2D = _staging[num4];
				num4 = (num4 + 1) % _staging.Length;
				MappedSubresource mappedSubresource;
				lock (_ctxLock)
				{
					_ctx.CopyResource(iD3D11Texture2D, _latest);
					mappedSubresource = _ctx.Map(iD3D11Texture2D, 0u);
				}
				try
				{
					byte* dataPointer = (byte*)mappedSubresource.DataPointer;
					fixed (byte* ptr = array)
					{
						for (int i = 0; i < Height; i++)
						{
							Buffer.MemoryCopy(dataPointer + i * mappedSubresource.RowPitch, ptr + (long)i * (long)num3, num3, num3);
						}
					}
				}
				finally
				{
					lock (_ctxLock)
					{
						_ctx.Unmap(iD3D11Texture2D, 0u);
					}
				}
				try
				{
					_pipe.Write(array, 0, array.Length);
				}
				catch
				{
					break;
				}
			}
			if (_sizeChanged && LastError == null)
			{
				string text2 = (LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuD());
			}
		}
		finally
		{
			timeEndPeriod(1u);
			try
			{
				_pipe?.Dispose();
			}
			catch
			{
			}
		}
	}

	public void Dispose()
	{
		_running = false;
		try
		{
			_pipe?.Dispose();
		}
		catch
		{
		}
		try
		{
			_pump?.Join(1000);
		}
		catch
		{
		}
		if (_pump != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eud());
			defaultInterpolatedStringHandler.AppendFormatted(ReceivedFrames);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em());
			defaultInterpolatedStringHandler.AppendFormatted(LastError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		_pump = null;
		try
		{
			_session?.Dispose();
		}
		catch
		{
		}
		try
		{
			_pool?.Dispose();
		}
		catch
		{
		}
		_session = null;
		_pool = null;
		_item = null;
		Span<ID3D11Texture2D> span = _staging.AsSpan();
		for (int i = 0; i < span.Length; i++)
		{
			ref ID3D11Texture2D reference = ref span[i];
			try
			{
				reference?.Dispose();
			}
			catch
			{
			}
			reference = null;
		}
		try
		{
			_latest?.Dispose();
		}
		catch
		{
		}
		_latest = null;
		try
		{
			_ctx?.Dispose();
		}
		catch
		{
		}
		_ctx = null;
		try
		{
			_device?.Dispose();
		}
		catch
		{
		}
		_device = null;
		_winrtDevice = null;
		try
		{
			_pipe?.Dispose();
		}
		catch
		{
		}
		_pipe = null;
	}
}
