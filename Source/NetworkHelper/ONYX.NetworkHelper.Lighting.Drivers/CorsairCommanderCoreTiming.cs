using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class CorsairCommanderCoreTiming
{
	private readonly IRgbClock _clock;

	private readonly string _id;

	private long _lastSummary = long.MinValue;

	private long _transactions;

	private long _transactionMs;

	private long _maxTransactionMs;

	private long _operations;

	private long _maxOperationMs;

	private string _failedStage = "none";

	internal CorsairCommanderCoreTiming(IRgbClock clock, string id)
	{
		_clock = clock;
		_id = id;
	}

	internal bool Send(HidPort port, byte[] packet, string stage, out byte[] payload, out string reason)
	{
		long nowMs = _clock.NowMs;
		bool flag = CorsairCommanderCoreExchange.Send(port, packet, out payload, out reason);
		long num = Math.Max(0L, _clock.NowMs - nowMs);
		_transactions++;
		_transactionMs += num;
		_maxTransactionMs = Math.Max(_maxTransactionMs, num);
		if (!flag)
		{
			_failedStage = stage + ":" + packet[2].ToString("X2");
		}
		if (!flag || num >= 50)
		{
			RgbLog.Once("commander-core:transaction:" + _id + ":" + stage + ":" + packet[2] + ":" + flag, "commander_core transaction id=" + _id + " stage=" + stage + " cmd=" + packet[2].ToString("X2") + " elapsed_ms=" + num + " result=" + reason);
		}
		return flag;
	}

	internal void Summary(string operation, long started, bool completed, bool force = false)
	{
		long nowMs = _clock.NowMs;
		long val = Math.Max(0L, nowMs - started);
		_operations++;
		_maxOperationMs = Math.Max(_maxOperationMs, val);
		if (force || _lastSummary == long.MinValue || nowMs - _lastSummary >= 30000)
		{
			string text = "commander_core timing id=" + _id + " operation=" + operation + " completed=" + completed + " elapsed_ms=" + val + " operations=" + _operations + " max_operation_ms=" + _maxOperationMs + " transactions=" + _transactions + " transaction_ms=" + _transactionMs + " max_transaction_ms=" + _maxTransactionMs + " failed_stage=" + _failedStage + " target_fps=30";
			if (force)
			{
				RgbLog.Once("commander-core:timing:" + _id + ":" + operation + ":" + completed, text);
			}
			else
			{
				RgbLog.Info(text);
			}
			_lastSummary = nowMs;
			_transactions = (_transactionMs = (_maxTransactionMs = (_operations = (_maxOperationMs = 0L))));
			_failedStage = "none";
		}
	}
}
