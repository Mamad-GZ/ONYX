using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class RgbLog
{
	private readonly record struct DeferredLine(long Order, string Line, string? Key, string? EvidenceKey, bool General, bool Failure)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etQ());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etq());
			builder.Append(Order.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etR());
			builder.Append((object?)Line);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etr());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etS());
			builder.Append((object?)EvidenceKey);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ets());
			builder.Append(General.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRj());
			builder.Append(Failure.ToString());
			return true;
		}
	}

	private readonly record struct DeferredFailure(DeferredLine First, DeferredLine Latest)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etT());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etj());
			builder.Append(First.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etK());
			builder.Append(Latest.ToString());
			return true;
		}
	}

	private static readonly object Gate = new object();

	private static readonly HashSet<string> Latches = new HashSet<string>(StringComparer.Ordinal);

	internal const int LatchLimit = 4096;

	internal const int DeferredLimit = 256;

	internal const int DeferredFailureLimit = 64;

	private static long _latchesOmitted;

	[ThreadStatic]
	private static int _deferDepth;

	[ThreadStatic]
	private static List<DeferredLine>? _deferred;

	[ThreadStatic]
	private static Dictionary<string, DeferredFailure>? _deferredFailures;

	[ThreadStatic]
	private static long _deferredOrder;

	[ThreadStatic]
	private static long _deferredOmitted;

	[ThreadStatic]
	private static long _deferredFailureAdmissionsOmitted;

	[ThreadStatic]
	private static long _deferredCoalesced;

	[ThreadStatic]
	internal static RgbDiagnosticJournal? JournalForTest = null;

	public static IRgbLogSink? Sink { get; set; }

	public static void Info(string text)
	{
		Emit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jv() + text);
	}

	public static bool Once(string key, string text)
	{
		if (!TryLatch(key))
		{
			return false;
		}
		Emit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jv() + text, key);
		return true;
	}

	public static bool Evidence(string retentionKey, string onceKey, string text, bool failure = false)
	{
		bool flag = TryLatch(onceKey);
		Emit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jv() + text, onceKey, retentionKey, flag, failure);
		return flag;
	}

	private static bool TryLatch(string key)
	{
		key = RgbDiagnosticJournal.PrivateKey(key);
		bool flag = false;
		lock (Gate)
		{
			if (Latches.Contains(key))
			{
				return false;
			}
			if (Latches.Count < 4096)
			{
				return Latches.Add(key);
			}
			flag = ++_latchesOmitted == 1;
		}
		if (flag)
		{
			Emit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JW(), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jw(), general: false);
		}
		return false;
	}

	public static void ResetLatchesForTest()
	{
		lock (Gate)
		{
			Latches.Clear();
			_latchesOmitted = 0L;
		}
	}

	public static void BeginDefer()
	{
		_deferDepth++;
		if (_deferred == null)
		{
			_deferred = new List<DeferredLine>();
		}
		if (_deferredFailures == null)
		{
			_deferredFailures = new Dictionary<string, DeferredFailure>(StringComparer.Ordinal);
		}
	}

	public static void EndDefer()
	{
		if (_deferDepth <= 0)
		{
			return;
		}
		_deferDepth--;
		if (_deferDepth > 0 || _deferred == null || _deferredFailures == null)
		{
			return;
		}
		List<DeferredLine> list = new List<DeferredLine>(_deferred);
		foreach (DeferredFailure value in _deferredFailures.Values)
		{
			list.Add(value.First);
			if (value.Latest.Order != value.First.Order)
			{
				list.Add(value.Latest);
			}
		}
		long deferredOmitted = _deferredOmitted;
		long deferredFailureAdmissionsOmitted = _deferredFailureAdmissionsOmitted;
		long deferredCoalesced = _deferredCoalesced;
		_deferred.Clear();
		_deferredFailures.Clear();
		_deferredOrder = (_deferredOmitted = (_deferredFailureAdmissionsOmitted = (_deferredCoalesced = 0L)));
		foreach (DeferredLine item in list.OrderBy((DeferredLine line) => line.Order))
		{
			Write(item.Line, item.Key, item.EvidenceKey, item.General, item.Failure);
		}
		if (deferredOmitted > 0 || deferredFailureAdmissionsOmitted > 0 || deferredCoalesced > 0)
		{
			try
			{
				(JournalForTest ?? RgbDiagnosticJournal.Current)?.DeferredCoverage(deferredOmitted, deferredFailureAdmissionsOmitted, deferredCoalesced);
			}
			catch
			{
			}
			Write(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JX() + deferredOmitted + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jx() + deferredFailureAdmissionsOmitted + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JY() + deferredCoalesced + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jy() + 256 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JZ() + 64 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jz(), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jA(), general: false, failure: false);
		}
	}

	private static void Emit(string line, string? key = null, string? evidenceKey = null, bool general = true, bool failure = false)
	{
		line = RgbDiagnosticJournal.Clean(line);
		if (key != null)
		{
			key = RgbDiagnosticJournal.PrivateKey(key);
		}
		if (evidenceKey != null)
		{
			evidenceKey = RgbDiagnosticJournal.PrivateKey(evidenceKey);
		}
		if (_deferDepth > 0 && _deferred != null)
		{
			DeferredLine deferredLine = new DeferredLine(++_deferredOrder, line, key, evidenceKey, general, failure);
			if (failure && evidenceKey != null && _deferredFailures != null)
			{
				if (_deferredFailures.TryGetValue(evidenceKey, out var value))
				{
					if (value.First.Order != value.Latest.Order)
					{
						_deferredCoalesced++;
					}
					_deferredFailures[evidenceKey] = value with
					{
						Latest = deferredLine
					};
				}
				else if (_deferredFailures.Count < 64)
				{
					_deferredFailures[evidenceKey] = new DeferredFailure(deferredLine, deferredLine);
				}
				else
				{
					_deferredFailureAdmissionsOmitted++;
				}
			}
			else if (_deferred.Count < 256)
			{
				_deferred.Add(deferredLine);
			}
			else
			{
				_deferredOmitted++;
			}
		}
		else
		{
			Write(line, key, evidenceKey, general, failure);
		}
	}

	private static void Write(string line, string? key, string? evidenceKey, bool general, bool failure)
	{
		RgbDiagnosticJournal rgbDiagnosticJournal = JournalForTest ?? RgbDiagnosticJournal.Current;
		if (evidenceKey != null)
		{
			try
			{
				rgbDiagnosticJournal?.Evidence(evidenceKey, line, failure);
			}
			catch
			{
			}
		}
		if (!general)
		{
			return;
		}
		try
		{
			rgbDiagnosticJournal?.Record(line, key);
		}
		catch
		{
		}
		try
		{
			Sink?.Line(line);
		}
		catch
		{
		}
	}
}
