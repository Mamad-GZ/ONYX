using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using SharpGen.Runtime;
using Vortice.Direct3D11;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class DriverResetCanary : IDisposable
{
	internal enum Kind
	{
		None,
		Reset,
		DriverReplaced,
		Slept
	}

	internal const int PollMs = 2000;

	internal const int SleptGapMs = 10000;

	internal const int RearmMs = 15000;

	private const int DxgiDeviceRemoved = -2005270523;

	private readonly string _where;

	private readonly Action<string> _onReset;

	private readonly CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly Thread _thread;

	internal static Kind Classify(int hr, long msSincePrevPoll)
	{
		if (hr != 0)
		{
			if (msSincePrevPoll <= 10000)
			{
				if (hr != -2005270523)
				{
					return Kind.Reset;
				}
				return Kind.DriverReplaced;
			}
			return Kind.Slept;
		}
		return Kind.None;
	}

	private DriverResetCanary(string where, Action<string> onReset)
	{
		_where = where;
		_onReset = onReset;
		_thread = new Thread(Loop)
		{
			IsBackground = true,
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtf(),
			Priority = ThreadPriority.BelowNormal
		};
		_thread.Start();
	}

	internal static DriverResetCanary Start(string where, Action<string> onReset)
	{
		return new DriverResetCanary(where, onReset);
	}

	private void Loop()
	{
		CancellationToken token = _cts.Token;
		int num = 0;
		while (!token.IsCancellationRequested)
		{
			if (!GpuRenderDevice.TryCreate(out ID3D11Device device, out ID3D11DeviceContext context) || (object)device == null)
			{
				if (++num >= 3)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(66, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtG());
					defaultInterpolatedStringHandler.AppendFormatted(_where);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtg());
					defaultInterpolatedStringHandler.AppendFormatted(GpuRenderDevice.LastError);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtH());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					break;
				}
				if (token.WaitHandle.WaitOne(15000))
				{
					break;
				}
				continue;
			}
			num = 0;
			try
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtG() + _where + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dth());
				Stopwatch stopwatch = Stopwatch.StartNew();
				long num2 = stopwatch.ElapsedMilliseconds;
				while (!token.WaitHandle.WaitOne(2000))
				{
					long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
					Result deviceRemovedReason = device.DeviceRemovedReason;
					Kind kind = Classify((!deviceRemovedReason.Success) ? deviceRemovedReason.Code : 0, elapsedMilliseconds - num2);
					num2 = elapsedMilliseconds;
					if (kind == Kind.None)
					{
						continue;
					}
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dY());
					defaultInterpolatedStringHandler2.AppendFormatted(deviceRemovedReason.Code, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
					string text = defaultInterpolatedStringHandler2.ToStringAndClear();
					if (kind == Kind.Reset)
					{
						TdrWatchService.NoteAppObservedReset(deviceRemovedReason.Code, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtI() + _where);
						defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(54, 2);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtG());
						defaultInterpolatedStringHandler2.AppendFormatted(_where);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dti());
						defaultInterpolatedStringHandler2.AppendFormatted(text);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
						try
						{
							_onReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtJ() + text);
						}
						catch (Exception ex)
						{
							defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(44, 2);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtG());
							defaultInterpolatedStringHandler2.AppendFormatted(_where);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtj());
							defaultInterpolatedStringHandler2.AppendFormatted(ex.GetType().Name);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
							LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
						}
					}
					else
					{
						defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(41, 2);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtG());
						defaultInterpolatedStringHandler2.AppendFormatted(_where);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtK());
						defaultInterpolatedStringHandler2.AppendFormatted(text);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
						LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear() + ((kind == Kind.Slept) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtk()));
					}
					break;
				}
			}
			finally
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
					device.Dispose();
				}
				catch
				{
				}
			}
			if (token.WaitHandle.WaitOne(15000))
			{
				break;
			}
		}
	}

	public void Dispose()
	{
		try
		{
			_cts.Cancel();
		}
		catch
		{
		}
	}
}
