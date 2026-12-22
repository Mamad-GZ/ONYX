using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class RgbConflictCloser
{
	public const int GracefulWaitMs = 5000;

	public const int PollMs = 250;

	public const int PendingPollMs = 1000;

	public const int PendingMaxMs = 35000;

	public static readonly int[] RescanAtMs = new int[2] { 3000, 10000 };

	private readonly Func<IRgbWindowCloser> _closer;

	private readonly Func<int, Task<NetworkHelperClient.RgbReply>> _helperClose;

	private readonly Action _rescan;

	private readonly Func<int, Task> _delay;

	private readonly Action<int, bool>? _onResult;

	private readonly Func<Task<NetworkHelperClient.RgbReply>>? _status;

	private int _busy;

	public RgbConflictCloser(Func<IRgbWindowCloser> closer, Func<int, Task<NetworkHelperClient.RgbReply>> helperClose, Action rescan, Func<int, Task>? delay = null, Action<int, bool>? onResult = null, Func<Task<NetworkHelperClient.RgbReply>>? status = null)
	{
		_closer = closer;
		_helperClose = helperClose;
		_rescan = rescan;
		_delay = delay ?? ((Func<int, Task>)((int ms) => Task.Delay(ms)));
		_onResult = onResult;
		_status = status;
	}

	public bool Start(int closeId)
	{
		RgbCloseDef def = RgbConflictTable.Close(closeId);
		if ((object)def == null)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwT() + closeId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewt() + closeId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwU());
			return false;
		}
		if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
		{
			return false;
		}
		Task.Run(async delegate
		{
			try
			{
				await RunAsync(def).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJp() + closeId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQQ() + closeId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJQ() + ex.GetType().Name);
			}
			finally
			{
				Interlocked.Exchange(ref _busy, 0);
			}
		});
		return true;
	}

	internal async Task<string> RunAsync(RgbCloseDef def)
	{
		IRgbWindowCloser closer = _closer();
		if (def.FlashNames.Count > 0 && closer.AnyRunningAnySession(def.FlashNames))
		{
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQQ() + def.SourceId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQq());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQR();
		}
		int asked = closer.RequestClose(def.Processes);
		int waited = 0;
		while (asked > 0 && waited < 5000 && closer.AnyAlive(def.Processes))
		{
			await _delay(250).ConfigureAwait(continueOnCapturedContext: false);
			waited += 250;
		}
		bool flag = closer.AnyAlive(def.Processes);
		string outcome;
		if (def.Services.Count == 0 && asked > 0 && !flag)
		{
			outcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQr() + asked + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQS();
		}
		else
		{
			NetworkHelperClient.RgbReply r = await _helperClose(def.Id).ConfigureAwait(continueOnCapturedContext: false);
			RgbCloseResultDto rgbCloseResultDto = r.Close;
			string text = null;
			if (r.Reached && r.Ok && rgbCloseResultDto == null)
			{
				(rgbCloseResultDto, text) = await WaitPendingAsync(def.Id).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (r.Reached && r.Ok && rgbCloseResultDto != null)
			{
				_onResult?.Invoke(def.Id, rgbCloseResultDto.CameBack);
			}
			outcome = ((!r.Reached) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQV() : (r.OldHelper ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQu() : ((!r.Ok) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQU() + (r.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : ((text == null) ? ((rgbCloseResultDto?.Refused == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHn()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQt() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCT() + Join(rgbCloseResultDto?.Found) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewn() + Join(rgbCloseResultDto?.Stopped) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQs() + Join(rgbCloseResultDto?.Terminated) + ((rgbCloseResultDto != null && rgbCloseResultDto.CameBack) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))) : text))));
		}
		RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQQ() + def.SourceId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + outcome);
		int num = 0;
		int[] rescanAtMs = RescanAtMs;
		int[] array = rescanAtMs;
		foreach (int ms in array)
		{
			await _delay(ms - num).ConfigureAwait(continueOnCapturedContext: false);
			num = ms;
			_rescan();
		}
		return outcome;
	}

	private async Task<(RgbCloseResultDto? Result, string? Note)> WaitPendingAsync(int id)
	{
		if (_status == null)
		{
			return (Result: null, Note: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQv());
		}
		long seq = -1L;
		for (int waited = 0; waited < 35000; waited += 1000)
		{
			await _delay(1000).ConfigureAwait(continueOnCapturedContext: false);
			NetworkHelperClient.RgbReply rgbReply;
			try
			{
				rgbReply = await _status().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
				continue;
			}
			RgbLastCloseDto rgbLastCloseDto = rgbReply.Status?.LastClose;
			if (!rgbReply.Reached || !rgbReply.Ok || rgbLastCloseDto == null || rgbLastCloseDto.Id != id)
			{
				continue;
			}
			if (seq < 0)
			{
				seq = rgbLastCloseDto.Seq;
			}
			if (rgbLastCloseDto.Seq != seq)
			{
				return (Result: null, Note: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQW());
			}
			if (rgbLastCloseDto.Done)
			{
				if (rgbLastCloseDto.Error != null)
				{
					return (Result: null, Note: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQw() + rgbLastCloseDto.Error + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				}
				return (Result: rgbLastCloseDto.Result ?? new RgbCloseResultDto(), Note: null);
			}
		}
		return (Result: null, Note: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQX() + 35 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVv());
	}

	private static string Join(List<string>? xs)
	{
		if (xs != null && xs.Count != 0)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), xs);
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw();
	}
}
