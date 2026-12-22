using System;
using System.Runtime.CompilerServices;
using Vortice.DXGI;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class GpuRenderDevice
{
	private static readonly FeatureLevel[] Levels = new FeatureLevel[2]
	{
		FeatureLevel.Level_11_0,
		FeatureLevel.Level_10_0
	};

	private static string _loggedAdapter = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	internal static string LastError { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal static bool TryCreate(out ID3D11Device? device, out ID3D11DeviceContext? context)
	{
		device = null;
		context = null;
		LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		GpuVendor primary = GpuInfo.Primary;
		int primaryAdapterIndex = GpuInfo.PrimaryAdapterIndex;
		IDXGIAdapter1 iDXGIAdapter = null;
		try
		{
			if (primaryAdapterIndex >= 0)
			{
				try
				{
					using IDXGIFactory1 iDXGIFactory = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
					if (iDXGIFactory.EnumAdapters1((uint)primaryAdapterIndex, out var adapterOut).Success)
					{
						iDXGIAdapter = adapterOut;
					}
				}
				catch
				{
				}
			}
			if ((((object)iDXGIAdapter != null) ? D3D11.D3D11CreateDevice((IDXGIAdapter?)iDXGIAdapter, DriverType.Unknown, DeviceCreationFlags.None, Levels, out device, out context) : D3D11.D3D11CreateDevice((IDXGIAdapter?)null, DriverType.Hardware, DeviceCreationFlags.None, Levels, out device, out context)).Failure || (object)device == null || (object)context == null)
			{
				Dispose(ref device, ref context);
				LastError = (((object)iDXGIAdapter != null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgg() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgG());
				return false;
			}
			if (!VerifyAdapter(device, primary, out var got))
			{
				Dispose(ref device, ref context);
				LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgH();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(133, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgh());
				defaultInterpolatedStringHandler.AppendFormatted(got);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgI());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgi());
				defaultInterpolatedStringHandler.AppendFormatted(primary);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgJ());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			Dispose(ref device, ref context);
			LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgg();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(44, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgj());
			defaultInterpolatedStringHandler2.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler2.AppendFormatted(ex.Message);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
			return false;
		}
		finally
		{
			iDXGIAdapter?.Dispose();
		}
	}

	private static void Dispose(ref ID3D11Device? device, ref ID3D11DeviceContext? context)
	{
		try
		{
			context?.Dispose();
		}
		catch
		{
		}
		try
		{
			device?.Dispose();
		}
		catch
		{
		}
		device = null;
		context = null;
	}

	private static bool VerifyAdapter(ID3D11Device device, GpuVendor target, out string got)
	{
		got = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		bool flag;
		try
		{
			using IDXGIDevice iDXGIDevice = device.QueryInterface<IDXGIDevice>();
			using IDXGIAdapter iDXGIAdapter = iDXGIDevice.GetAdapter();
			AdapterDescription description = iDXGIAdapter.Description;
			got = description.Description ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 4);
			defaultInterpolatedStringHandler.AppendFormatted(got);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgK());
			defaultInterpolatedStringHandler.AppendFormatted(description.DedicatedVideoMemory / 1048576u);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgk());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgL());
			defaultInterpolatedStringHandler.AppendFormatted(description.VendorId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgl());
			defaultInterpolatedStringHandler.AppendFormatted(description.DeviceId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			if (text != _loggedAdapter)
			{
				_loggedAdapter = text;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgM() + text);
			}
			flag = (uint)(target - 1) <= 1u;
			if (!flag)
			{
				flag = true;
			}
			else if (GpuInfo.VendorOfId(description.VendorId) != target)
			{
				flag = false;
			}
			else
			{
				string text2 = GpuInfo.NormalizeAdapterName(GpuInfo.PrimaryDescription);
				string text3 = GpuInfo.NormalizeAdapterName(got);
				if (text2.Length > 0 && text3.Length > 0 && text2 != text3)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(94, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgm());
					defaultInterpolatedStringHandler.AppendFormatted(got);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgN());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
					defaultInterpolatedStringHandler.AppendFormatted(GpuInfo.PrimaryDescription);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgn());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgO());
					flag = false;
				}
				else
				{
					flag = true;
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgo() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			flag = true;
		}
		return flag;
	}
}
