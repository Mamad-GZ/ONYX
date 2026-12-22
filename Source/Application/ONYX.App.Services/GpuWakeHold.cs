using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using SharpGen.Runtime;
using Vortice.DXGI;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class GpuWakeHold
{
	internal static readonly TimeSpan KeepAlive = TimeSpan.FromSeconds(45.0);

	private const uint NvidiaVendorId = 4318u;

	private static readonly FeatureLevel[] Levels = new FeatureLevel[2]
	{
		FeatureLevel.Level_11_0,
		FeatureLevel.Level_10_0
	};

	private static readonly object Gate = new object();

	private static ID3D11Device? _device;

	private static ID3D11DeviceContext? _context;

	private static Timer? _release;

	private static bool _seen;

	private static bool _unavailableLogged;

	internal static bool SeenNotPowered
	{
		get
		{
			lock (Gate)
			{
				return _seen;
			}
		}
	}

	internal static bool IsNotPowered(string? evidence)
	{
		if (evidence != null && evidence.Length > 0)
		{
			return Regex.IsMatch(evidence, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQb());
		}
		return false;
	}

	internal static bool OnNotPowered(string op)
	{
		lock (Gate)
		{
			if (!_seen)
			{
				_seen = true;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQC() + op + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQc());
			}
		}
		return Touch(op);
	}

	internal static bool Touch(string op)
	{
		lock (Gate)
		{
			if ((object)_device == null && !TryOpen(op))
			{
				return false;
			}
			if (_release == null)
			{
				_release = new Timer(delegate
				{
					Release();
				}, null, -1, -1);
			}
			_release.Change(KeepAlive, Timeout.InfiniteTimeSpan);
			return true;
		}
	}

	private static void Release()
	{
		lock (Gate)
		{
			if ((object)_device != null)
			{
				try
				{
					_context?.Dispose();
				}
				catch
				{
				}
				try
				{
					_device?.Dispose();
				}
				catch
				{
				}
				_context = null;
				_device = null;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQD());
				defaultInterpolatedStringHandler.AppendFormatted(KeepAlive.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQd());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
	}

	private static bool TryOpen(string op)
	{
		int primaryAdapterIndex = GpuInfo.PrimaryAdapterIndex;
		IDXGIAdapter1 iDXGIAdapter = null;
		try
		{
			if (primaryAdapterIndex >= 0)
			{
				using IDXGIFactory1 iDXGIFactory = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
				if (iDXGIFactory.EnumAdapters1((uint)primaryAdapterIndex, out var adapterOut).Success)
				{
					iDXGIAdapter = adapterOut;
				}
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if ((object)iDXGIAdapter == null || iDXGIAdapter.Description1.VendorId != 4318)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQE());
				defaultInterpolatedStringHandler.AppendFormatted(primaryAdapterIndex);
				LogOnce(defaultInterpolatedStringHandler.ToStringAndClear());
				return false;
			}
			Result result = D3D11.D3D11CreateDevice((IDXGIAdapter?)iDXGIAdapter, DriverType.Unknown, DeviceCreationFlags.None, Levels, out _device, out _context);
			if (result.Failure || (object)_device == null)
			{
				try
				{
					_context?.Dispose();
				}
				catch
				{
				}
				try
				{
					_device?.Dispose();
				}
				catch
				{
				}
				_context = null;
				_device = null;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQe());
				defaultInterpolatedStringHandler.AppendFormatted(iDXGIAdapter.Description1.Description);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQF());
				defaultInterpolatedStringHandler.AppendFormatted(result.Code, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
				LogOnce(defaultInterpolatedStringHandler.ToStringAndClear());
				return false;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQf());
			defaultInterpolatedStringHandler.AppendFormatted(iDXGIAdapter.Description1.Description);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQG());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQg());
			defaultInterpolatedStringHandler.AppendFormatted(op);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return true;
		}
		catch (Exception ex)
		{
			LogOnce(ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
			return false;
		}
		finally
		{
			iDXGIAdapter?.Dispose();
		}
	}

	private static void LogOnce(string why)
	{
		if (!_unavailableLogged)
		{
			_unavailableLogged = true;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQH() + why);
		}
	}
}
