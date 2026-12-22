using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class GpuIdentityWatch : IDisposable
{
	internal enum WatchAct
	{
		Wait,
		Defer,
		Restart
	}

	internal readonly record struct WatchInput(bool FreshKnown, string FreshSig, string? PrevKnownSig, bool VendorReady, bool StampThisBoot, long SinceStampMs, bool StartedByRestart, bool SuccessorFailed, string? Blocker, bool WindowVisible = false)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZR());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZr());
			builder.Append(FreshKnown.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZS());
			builder.Append((object?)FreshSig);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZs());
			builder.Append((object?)PrevKnownSig);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZT());
			builder.Append(VendorReady.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZt());
			builder.Append(StampThisBoot.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZU());
			builder.Append(SinceStampMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZu());
			builder.Append(StartedByRestart.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZV());
			builder.Append(SuccessorFailed.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZv());
			builder.Append((object?)Blocker);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZW());
			builder.Append(WindowVisible.ToString());
			return true;
		}
	}

	internal sealed record WatchView(bool FreshKnown, string FreshSig, string FreshWhy, string DeferWhy, bool SuccessorFailed)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZw());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZr());
			builder.Append(FreshKnown.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZS());
			builder.Append((object?)FreshSig);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZX());
			builder.Append((object?)FreshWhy);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZx());
			builder.Append((object?)DeferWhy);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZV());
			builder.Append(SuccessorFailed.ToString());
			return true;
		}
	}

	internal const long RestartSpacingMs = 1800000L;

	private static readonly object WarnGate = new object();

	private static long _warnBootSec;

	private static Action<long>? _saveWarnStamp;

	private static WatchView? _view;

	private static readonly long ProcessStartTick = Environment.TickCount64;

	internal const string TextWaiting = "درایور کارت گرافیکت هنوز کامل بالا نیومده، برای همین فعلا تنظیمات کارت اعمال نمی\u200cشن. چیزی پاک نشده.";

	internal const string TextReady = "کارت گرافیکت آماده\u200cست. برای اعمال تنظیماتش برنامه باید یه بار بسته و باز بشه.";

	internal const string TextAgain = "کارت گرافیکت الان آماده\u200cست. برای اعمال تنظیماتش برنامه رو یه بار ببند و دوباره باز کن.";

	internal const string TextStuckDriver = "کارت گرافیکت هنوز جواب نمی\u200cده. یه بار ویندوز رو ری\u200cاستارت کن، اگه بازم درست نشد درایور کارت رو دوباره نصب کن. تنظیماتت سر جاشه.";

	internal const string TextListed = "ویندوز کارت گرافیکت رو می\u200cبینه ولی برنامه بهش دسترسی نداره، برای همین نه تنظیمات کارت اعمال می\u200cشن نه تستش اجرا می\u200cشه. چیزی پاک نشده.";

	internal const string TextWmi = "ویندوز مشخصات کارت گرافیکت رو به برنامه نمی\u200cده، برای همین نه تنظیمات کارت اعمال می\u200cشن نه تستش اجرا می\u200cشه. چیزی پاک نشده.";

	internal const string TextAbsent = "کارت گرافیکی که براش تست گرفتی الان دیده نمی\u200cشه، برای همین تنظیماتش اعمال نمی\u200cشن. چیزی پاک نشده.";

	internal const string TextRefuseWaiting = "درایور کارت گرافیکت هنوز کامل بالا نیومده و اگه الان تست بگیری عددها غلط درمیان. چند لحظه صبر کن و دوباره بزن.";

	internal const string TextRefuseReady = "کارت گرافیکت همین الان آماده شد. اول برنامه رو یه بار ببند و دوباره باز کن، بعد تست رو شروع کن.";

	internal const string TextReloadButton = "همین الان";

	internal const string TextPausedChip = "متوقف";

	internal const string TextExpiredBlind = "تست قبلی وقتی گرفته شد که درایور کارتت هنوز کامل بالا نیومده بود، برای همین نتیجه\u200cش پاک شد. یه بار دیگه تست بگیر.";

	internal const string TextExpiredCardChanged = "یه کارت گرافیک دیگه روی سیستمت دیدم، برای همین تنظیمات کارت قبلی پاک شد. برای کارت جدید یه بار تست بگیر.";

	internal const string TextLevelHeld = "برنامه الان به کارت گرافیکت دسترسی نداره، برای همین سطح پایداری عوض نشد.";

	private readonly string _storedSig;

	private readonly Func<(string? Blocker, bool WindowVisible)> _blocker;

	private readonly Func<bool> _suspendProbe;

	private readonly Action<string> _restart;

	private readonly Func<(long BootSec, long Tick)> _stamp;

	private readonly CancellationTokenSource _cts = new CancellationTokenSource();

	private volatile TaskCompletionSource<bool> _kick = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

	private readonly long _startTick = Environment.TickCount64;

	private volatile bool _successorFailed;

	private string _deferWhy = string.Empty;

	internal static WatchView? View => Volatile.Read(ref _view);

	internal static bool StartedByRestart { get; set; }

	internal static string PredecessorSig { get; set; } = string.Empty;


	internal static string CarriedDebloatPopup { get; set; } = string.Empty;


	internal static (WatchAct Act, string Why) Decide(WatchInput i)
	{
		if (!i.FreshKnown)
		{
			return (Act: WatchAct.Wait, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfD());
		}
		if (!string.Equals(i.PrevKnownSig, i.FreshSig, StringComparison.Ordinal))
		{
			return (Act: WatchAct.Wait, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfd());
		}
		if (i.SuccessorFailed)
		{
			return (Act: WatchAct.Defer, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfE());
		}
		if (i.StartedByRestart)
		{
			return (Act: WatchAct.Defer, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfe());
		}
		if (i.StampThisBoot && i.SinceStampMs >= 0 && i.SinceStampMs < 1800000)
		{
			return (Act: WatchAct.Defer, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFM());
		}
		string blocker = i.Blocker;
		if (blocker != null && blocker.Length > 0)
		{
			return (Act: WatchAct.Defer, Why: blocker);
		}
		if (i.WindowVisible)
		{
			return (Act: WatchAct.Defer, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TT());
		}
		if (!i.VendorReady)
		{
			return (Act: WatchAct.Wait, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfF());
		}
		return (Act: WatchAct.Restart, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	internal static string? StillBlocked((string? Blocker, bool WindowVisible) b)
	{
		var (text, _) = b;
		if (text == null || text.Length <= 0)
		{
			if (!b.WindowVisible)
			{
				return null;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TT();
		}
		return text;
	}

	internal static TimeSpan NextDelay(TimeSpan up)
	{
		if (!(up < TimeSpan.FromMinutes(5.0)))
		{
			if (!(up < TimeSpan.FromMinutes(30.0)))
			{
				return TimeSpan.FromMinutes(5.0);
			}
			return TimeSpan.FromSeconds(60.0);
		}
		return TimeSpan.FromSeconds(10.0);
	}

	internal static bool SameBoot(long stampBootSec, long stampTick, long nowBootSec, long nowTick)
	{
		if (stampBootSec > 0 && stampTick > 0 && stampTick <= nowTick)
		{
			return Math.Abs(stampBootSec - nowBootSec) <= 120;
		}
		return false;
	}

	internal static long BootSec()
	{
		return (long)Math.Round((DateTime.UtcNow.AddMilliseconds(-Environment.TickCount64) - DateTime.UnixEpoch).TotalSeconds);
	}

	internal static bool UiBusy(bool ourWindowForeground, int? idleSec)
	{
		if (ourWindowForeground)
		{
			if (idleSec.HasValue)
			{
				return idleSec < 60;
			}
			return true;
		}
		return false;
	}

	internal static void InitWarnStamp(long stampBootSec, Action<long> save)
	{
		lock (WarnGate)
		{
			_warnBootSec = stampBootSec;
			_saveWarnStamp = save;
		}
	}

	internal static bool WarnedThisBoot(long stampBootSec, long nowBootSec)
	{
		if (stampBootSec > 0)
		{
			return Math.Abs(stampBootSec - nowBootSec) <= 120;
		}
		return false;
	}

	internal static void WarnOncePerBoot(string line)
	{
		long num = BootSec();
		Action<long> saveWarnStamp;
		lock (WarnGate)
		{
			if (WarnedThisBoot(_warnBootSec, num))
			{
				LogService.Info(line + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dff());
				return;
			}
			_warnBootSec = num;
			saveWarnStamp = _saveWarnStamp;
		}
		LogService.Warn(line);
		saveWarnStamp?.Invoke(num);
	}

	private static void Publish(WatchView v)
	{
		Volatile.Write(ref _view, v);
	}

	internal static string PhaseOf(bool held, bool standInHold, bool freshKnown, string deferWhy, long heldMs)
	{
		if (!held)
		{
			if (!standInHold)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFO();
		}
		if (freshKnown)
		{
			return (deferWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFM() || deferWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfe() || ((deferWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfE()) ? true : false)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFm() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk();
		}
		return (heldMs >= 600000) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFI();
	}

	internal static string PhaseNow(bool standInHold = false)
	{
		WatchView view = View;
		return PhaseOf(GpuInfo.CurrentIdentity.Held, standInHold, view?.FreshKnown ?? false, view?.DeferWhy ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Environment.TickCount64 - ProcessStartTick);
	}

	internal static string? NeutralText(string why, bool vendorDriverListed)
	{
		if (!why.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfG(), StringComparison.Ordinal))
		{
			if (!vendorDriverListed)
			{
				return null;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfB();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfb();
	}

	internal static string HoldText(string phase, string why, bool vendorDriverListed)
	{
		if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFI()))
		{
			if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk()))
			{
				if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFm()))
				{
					if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFJ()))
					{
						if (phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFO())
						{
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfm();
						}
						return string.Empty;
					}
					return NeutralText(why, vendorDriverListed) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfM();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfl();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfc();
		}
		return NeutralText(why, vendorDriverListed) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfC();
	}

	internal static string RefusalText(string phase, string why, bool vendorDriverListed = false)
	{
		if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk()) && !(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFm()))
		{
			if (phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFJ())
			{
				return NeutralText(why, vendorDriverListed) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfM();
			}
			return NeutralText(why, vendorDriverListed) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfN();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfA();
	}

	internal GpuIdentityWatch(string storedSig, Func<(string? Blocker, bool WindowVisible)> blocker, Func<bool> suspendProbe, Action<string> restart, Func<(long BootSec, long Tick)> stamp)
	{
		_storedSig = storedSig;
		_blocker = blocker;
		_suspendProbe = suspendProbe;
		_restart = restart;
		_stamp = stamp;
	}

	public void Start()
	{
		Task.Run(() => LoopAsync(_cts.Token));
	}

	public void Kick()
	{
		_kick.TrySetResult(result: true);
	}

	internal void NoteDeferred(string why)
	{
		_deferWhy = why;
		WatchView view = View;
		if ((object)view != null)
		{
			Publish(view with
			{
				DeferWhy = why
			});
		}
	}

	internal void NoteSuccessorFailed()
	{
		_successorFailed = true;
		NoteDeferred(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfE());
	}

	public void Dispose()
	{
		try
		{
			_cts.Cancel();
		}
		catch (ObjectDisposedException)
		{
		}
		_kick.TrySetResult(result: true);
	}

	private async Task LoopAsync(CancellationToken ct)
	{
		string prevKnown = null;
		HashSet<string> saidWhy = new HashSet<string>(StringComparer.Ordinal);
		HashSet<string> saidDefer = new HashSet<string>(StringComparer.Ordinal);
		bool saidLong = false;
		bool confirmed = false;
		long vendorWaitSince = -1L;
		while (!ct.IsCancellationRequested)
		{
			TimeSpan up = TimeSpan.FromMilliseconds(Environment.TickCount64 - _startTick);
			TimeSpan delay = NextDelay(up);
			try
			{
				if (_suspendProbe())
				{
					if (saidDefer.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZY()))
					{
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZy());
					}
					delay = TimeSpan.FromSeconds(10.0);
					continue;
				}
				if (confirmed)
				{
					string text = StillBlocked(_blocker());
					if (text != null)
					{
						NoteDeferred(text);
						delay = TimeSpan.FromSeconds(10.0);
						continue;
					}
				}
				saidDefer.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZY());
				confirmed = false;
				GpuInfo.Identity fresh = GpuInfo.ProbeFresh(_storedSig, TimeSpan.FromSeconds(10.0));
				Publish(new WatchView(fresh.Known, fresh.Signature, fresh.Why, _deferWhy, _successorFailed));
				if (!fresh.Known)
				{
					prevKnown = null;
					vendorWaitSince = -1L;
					if (saidWhy.Add(fresh.Why))
					{
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZZ() + fresh.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					}
					if (!saidLong && up >= TimeSpan.FromMinutes(30.0))
					{
						saidLong = true;
						WarnOncePerBoot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZz() + fresh.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzA());
					}
				}
				else
				{
					(long, long) tuple = _stamp();
					long item = tuple.Item1;
					long item2 = tuple.Item2;
					long tickCount = Environment.TickCount64;
					WatchInput input2 = new WatchInput(FreshKnown: true, fresh.Signature, prevKnown, VendorReady: true, SameBoot(item, item2, BootSec(), tickCount), tickCount - item2, StartedByRestart, _successorFailed, null);
					(WatchAct, string) tuple2 = Decide(input2);
					if (tuple2.Item1 == WatchAct.Restart)
					{
						(string, bool) tuple3 = _blocker();
						string item3 = tuple3.Item1;
						bool item4 = tuple3.Item2;
						input2 = input2 with
						{
							Blocker = item3,
							WindowVisible = item4
						};
						tuple2 = Decide(input2);
						if (tuple2.Item1 == WatchAct.Restart)
						{
							(bool, string) obj = await VendorReadyAsync(fresh).ConfigureAwait(continueOnCapturedContext: false);
							bool item5 = obj.Item1;
							string item6 = obj.Item2;
							tuple2 = Decide(input2 with
							{
								VendorReady = item5
							});
							if (!item5 && saidDefer.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fza() + item6))
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(74, 2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzB());
								defaultInterpolatedStringHandler.AppendFormatted(fresh.Signature);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzb());
								defaultInterpolatedStringHandler.AppendFormatted(item6);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzC());
								LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
							}
						}
					}
					prevKnown = fresh.Signature;
					if (tuple2.Item2 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfF())
					{
						vendorWaitSince = -1L;
					}
					switch (tuple2.Item1)
					{
					case WatchAct.Wait:
						if (tuple2.Item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfd())
						{
							LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzc() + fresh.Signature + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzD());
							delay = TimeSpan.FromSeconds(10.0);
						}
						else if (tuple2.Item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfF())
						{
							if (vendorWaitSince < 0)
							{
								vendorWaitSince = Environment.TickCount64;
							}
							delay = NextDelay(TimeSpan.FromMilliseconds(Environment.TickCount64 - vendorWaitSince));
						}
						else
						{
							delay = TimeSpan.FromSeconds(10.0);
						}
						break;
					case WatchAct.Defer:
					{
						NoteDeferred(tuple2.Item2);
						if (saidDefer.Add(tuple2.Item2))
						{
							LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzd() + fresh.Signature + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzE() + tuple2.Item2);
						}
						string item7 = tuple2.Item2;
						bool flag = ((item7 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFM() || item7 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfe() || item7 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfE()) ? true : false);
						confirmed = !flag;
						delay = (confirmed ? TimeSpan.FromSeconds(10.0) : NextDelay(up));
						break;
					}
					case WatchAct.Restart:
						NoteDeferred(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fze());
						_restart(fresh.Signature);
						delay = TimeSpan.FromSeconds(60.0);
						break;
					}
				}
			}
			catch (Exception ex)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(35, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzF());
				defaultInterpolatedStringHandler2.AppendFormatted(ex.GetType().Name);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
				defaultInterpolatedStringHandler2.AppendFormatted(ex.Message);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
			await SleepAsync(delay, ct).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task SleepAsync(TimeSpan delay, CancellationToken ct)
	{
		TaskCompletionSource<bool> kick = _kick;
		await Task.WhenAny(Task.Delay(delay, ct), kick.Task).ConfigureAwait(continueOnCapturedContext: false);
		if (kick.Task.IsCompleted)
		{
			_kick = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		}
	}

	private static async Task<(bool Ok, string Why)> VendorReadyAsync(GpuInfo.Identity fresh)
	{
		_ = 2;
		try
		{
			if (fresh.Primary == GpuVendor.Nvidia)
			{
				var (flag, _, _, _, _, text) = await new NetworkHelperClient().GpuClockGetAsync().ConfigureAwait(continueOnCapturedContext: false);
				return (Ok: flag, Why: flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzg() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzf() + (text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzG())));
			}
			if (fresh.Primary == GpuVendor.Amd)
			{
				string processPath = Environment.ProcessPath;
				if (string.IsNullOrEmpty(processPath))
				{
					return (Ok: false, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzH());
				}
				ProcessStartInfo processStartInfo = new ProcessStartInfo(processPath)
				{
					UseShellExecute = false,
					CreateNoWindow = true,
					RedirectStandardOutput = true,
					WorkingDirectory = (Path.GetDirectoryName(processPath) ?? string.Empty)
				};
				processStartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vE());
				processStartInfo.ArgumentList.Add(GpuIdentity.Card(fresh.NameDriver));
				using Process p = Process.Start(processStartInfo);
				if (p == null)
				{
					return (Ok: false, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzh());
				}
				Task<string> outTask = p.StandardOutput.ReadToEndAsync();
				using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(20.0));
				try
				{
					await p.WaitForExitAsync(cts.Token).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (OperationCanceledException)
				{
					try
					{
						p.Kill(entireProcessTree: true);
					}
					catch (Exception ex)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzI() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					}
					return (Ok: false, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzi());
				}
				string text2 = (await outTask.ConfigureAwait(continueOnCapturedContext: false)).Trim();
				bool item = p.ExitCode == 0;
				string item2;
				if (text2.Length <= 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVV());
					defaultInterpolatedStringHandler.AppendFormatted(p.ExitCode);
					item2 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					item2 = text2;
				}
				return (Ok: item, Why: item2);
			}
			return (Ok: false, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzJ() + fresh.Primary);
		}
		catch (Exception ex3)
		{
			return (Ok: false, Why: ex3.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex3.Message);
		}
	}

	internal static (bool Ok, string Why) AdlReadyProbe(string wantName)
	{
		nint context = IntPtr.Zero;
		try
		{
			int num = AmdAdl.ADL2_Main_Control_Create(AmdAdl.AllocDelegate, 1, out context);
			if (num != 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfg());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				return (Ok: false, Why: defaultInterpolatedStringHandler.ToStringAndClear());
			}
			num = AmdAdl.ADL2_Adapter_NumberOfAdapters_Get(context, out var num2);
			if (num != 0 || num2 <= 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(19, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfH());
				defaultInterpolatedStringHandler2.AppendFormatted(num);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTk());
				defaultInterpolatedStringHandler2.AppendFormatted(num2);
				return (Ok: false, Why: defaultInterpolatedStringHandler2.ToStringAndClear());
			}
			int num3 = Marshal.SizeOf<AmdAdl.AdapterInfo>();
			nint num4 = Marshal.AllocHGlobal(num3 * num2);
			try
			{
				num = AmdAdl.ADL2_Adapter_AdapterInfo_Get(context, num4, num3 * num2);
				if (num != 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(20, 1);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfh());
					defaultInterpolatedStringHandler3.AppendFormatted(num);
					return (Ok: false, Why: defaultInterpolatedStringHandler3.ToStringAndClear());
				}
				string want = GpuInfo.NormalizeAdapterName(wantName);
				List<string> list = new List<string>();
				for (int i = 0; i < num2; i++)
				{
					AmdAdl.AdapterInfo adapterInfo = Marshal.PtrToStructure<AmdAdl.AdapterInfo>(num4 + i * num3);
					if (adapterInfo.VendorID == 1002 && adapterInfo.Exist != 0 && AmdAdl.ADL2_Adapter_Active_Get(context, adapterInfo.AdapterIndex, out var active) == 0 && active != 0)
					{
						list.Add(adapterInfo.AdapterName ?? string.Empty);
					}
				}
				if (list.Count == 0)
				{
					return (Ok: false, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfI());
				}
				if (want.Length > 0 && !list.Any((string a) => GpuInfo.NormalizeAdapterName(a) == want))
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(39, 2);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
					defaultInterpolatedStringHandler4.AppendFormatted(wantName);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfi());
					defaultInterpolatedStringHandler4.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list.Distinct()));
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					return (Ok: false, Why: defaultInterpolatedStringHandler4.ToStringAndClear());
				}
				return (Ok: true, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfJ() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list.Distinct()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
			finally
			{
				Marshal.FreeHGlobal(num4);
			}
		}
		catch (Exception ex)
		{
			return (Ok: false, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfj() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
		}
		finally
		{
			if (context != IntPtr.Zero)
			{
				AmdAdl.ADL2_Main_Control_Destroy(context);
			}
		}
	}

	[DllImport("user32.dll")]
	private static extern nint GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint hWnd, out uint processId);

	internal static bool OurWindowIsForeground()
	{
		nint foregroundWindow = GetForegroundWindow();
		if (foregroundWindow == IntPtr.Zero)
		{
			return false;
		}
		GetWindowThreadProcessId(foregroundWindow, out var processId);
		return processId == (uint)Environment.ProcessId;
	}
}
