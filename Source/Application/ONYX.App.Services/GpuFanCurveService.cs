using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Engine;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class GpuFanCurveService
{
	private readonly struct FanCommandScope : IDisposable
	{
		private readonly GpuFanCurveService _svc;

		public FanCommandScope(GpuFanCurveService svc)
		{
			_svc = svc;
			Interlocked.Increment(ref svc._fanCmdInFlight);
		}

		public void Dispose()
		{
			Interlocked.Exchange(ref _svc._fanCmdEndMs, Environment.TickCount64);
			Interlocked.Decrement(ref _svc._fanCmdInFlight);
		}
	}

	public sealed record FanProfileSpec(string Key, double TargetOffsetC, bool HasFanStop, double StartOffsetC, double StopDeadbandC, int MinOffSec, int MinOnSec, int PminPct, int PholdPct, int PmaxPct, double EmaSec, double HystUpC, double HystDownC, double DwellSec, double RateUpPctPerSec, double RateDownPctPerSec, int StepPct, double StartOffsetMeasuredC, int CalmCapPct)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvW());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.El());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvw());
			builder.Append(TargetOffsetC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvX());
			builder.Append(HasFanStop.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvx());
			builder.Append(StartOffsetC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvY());
			builder.Append(StopDeadbandC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvy());
			builder.Append(MinOffSec.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvZ());
			builder.Append(MinOnSec.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvz());
			builder.Append(PminPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWA());
			builder.Append(PholdPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWa());
			builder.Append(PmaxPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWB());
			builder.Append(EmaSec.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWb());
			builder.Append(HystUpC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWC());
			builder.Append(HystDownC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWc());
			builder.Append(DwellSec.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWD());
			builder.Append(RateUpPctPerSec.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWd());
			builder.Append(RateDownPctPerSec.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWE());
			builder.Append(StepPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWe());
			builder.Append(StartOffsetMeasuredC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWF());
			builder.Append(CalmCapPct.ToString());
			return true;
		}
	}

	public readonly record struct ScanAnchors(double IdleC, double IdleMaxC, double LoadC, double SlopeCPerPct, double DefPct = 0.0, bool DefSettled = true, FanKnee.Set? Knee = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWf());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWG());
			builder.Append(IdleC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWg());
			builder.Append(IdleMaxC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWH());
			builder.Append(LoadC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWh());
			builder.Append(SlopeCPerPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWI());
			builder.Append(DefPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWi());
			builder.Append(DefSettled.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWJ());
			builder.Append(Knee.ToString());
			return true;
		}
	}

	public readonly record struct FanZones(double StartC, double StopC, double HoldEndC, double RecoverEndC, int MinPct, bool FanStop, (double t, double p)[] Points, bool Measured = false)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWj());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWK());
			builder.Append(StartC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWk());
			builder.Append(StopC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWL());
			builder.Append(HoldEndC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWl());
			builder.Append(RecoverEndC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWM());
			builder.Append(MinPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWm());
			builder.Append(FanStop.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWN());
			builder.Append(Points);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWn());
			builder.Append(Measured.ToString());
			return true;
		}
	}

	internal sealed class ProbeStallWatch
	{
		private readonly bool _pctFallback;

		private readonly List<(long AtMs, double? Pct, double? Rpm)> _s = new List<(long AtMs, double? Pct, double? Rpm)>();

		public bool Stalled => FanScanRules.ProbeFanStalled(_s, _pctFallback).GetValueOrDefault();

		public bool Spun => FanScanRules.ProbeFanStalled(_s, _pctFallback) == false;

		public ProbeStallWatch(bool pctFallback)
		{
			_pctFallback = pctFallback;
		}

		public void Add(long atMs, float? pct, float? rpm)
		{
			_s.Add((atMs, pct, rpm));
		}

		public string Describe()
		{
			List<(long AtMs, double? Pct, double? Rpm)> list = _s.Where(((long AtMs, double? Pct, double? Rpm) x) => x.AtMs >= 3000).ToList();
			if (list.Count == 0)
			{
				list = _s;
			}
			List<double> list2 = (from x in list.Where<(long AtMs, double? Pct, double? Rpm)>(delegate((long AtMs, double? Pct, double? Rpm) x)
				{
					double? item2 = x.Rpm;
					return item2.HasValue;
				})
				select x.Rpm.Value).ToList();
			List<double> list3 = (from x in list.Where<(long AtMs, double? Pct, double? Rpm)>(delegate((long AtMs, double? Pct, double? Rpm) x)
				{
					double? item = x.Pct;
					return item.HasValue;
				})
				select x.Pct.Value).ToList();
			string text;
			DefaultInterpolatedStringHandler handler;
			if (list2.Count <= 0)
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWO();
			}
			else
			{
				handler = new DefaultInterpolatedStringHandler(6, 2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWo());
				handler.AppendFormatted(list2.Min(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
				handler.AppendFormatted(list2.Max(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				text = handler.ToStringAndClear();
			}
			string value = text;
			string text2;
			if (list3.Count <= 0)
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWP();
			}
			else
			{
				handler = new DefaultInterpolatedStringHandler(3, 2);
				handler.AppendFormatted(list3.Min(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
				handler.AppendFormatted(list3.Max(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				text2 = handler.ToStringAndClear();
			}
			string value2 = text2;
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			handler = new DefaultInterpolatedStringHandler(2, 2, invariantCulture);
			handler.AppendFormatted(value);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			handler.AppendFormatted(value2);
			return string.Create(invariantCulture, ref handler);
		}
	}

	internal sealed class ScanRecorder
	{
		internal readonly record struct Sample(long Ms, double? T, double? Hs, double? Fs, double? Pct, double? Rpm, double? W)
		{
			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frK());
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
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gig());
				builder.Append(Ms.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbE());
				builder.Append(T.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giH());
				builder.Append(Hs.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gih());
				builder.Append(Fs.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fah());
				builder.Append(Pct.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QI());
				builder.Append(Rpm.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjA());
				builder.Append(W.ToString());
				return true;
			}
		}

		internal const string Tag = "FanScanRec|v1";

		internal const int MaxDiagKeys = 16;

		internal const int MaxDiagValue = 190;

		private long _phaseStart = -1L;

		private readonly List<Sample> _s = new List<Sample>();

		private readonly Dictionary<string, string> _diag = new Dictionary<string, string>();

		internal const int MaxDiagBytes = 2048;

		public string Run { get; } = Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 8);


		public void Add(double? t, double? hs, double? fs, double? pct, double? rpm, double? w)
		{
			long tickCount = Environment.TickCount64;
			if (_phaseStart < 0)
			{
				_phaseStart = tickCount;
			}
			_s.Add(new Sample(tickCount - _phaseStart, t, hs, fs, pct, rpm, w));
		}

		public string Flush(string phase, int? pin, string tail)
		{
			string result = FormatPhase(Run, phase, pin, _s, tail);
			_s.Clear();
			_phaseStart = -1L;
			return result;
		}

		public void Set(string key, string value)
		{
			if (_diag.ContainsKey(key) || _diag.Count < 16)
			{
				_diag[key] = ((value.Length > 190) ? value.Substring(0, 190) : value);
			}
		}

		public string DiagJson()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(_diag);
			string text = JsonSerializer.Serialize(dictionary);
			while (Encoding.UTF8.GetByteCount(text) > 2048 && dictionary.Count > 0)
			{
				dictionary.Remove(dictionary.Keys.Last());
				text = JsonSerializer.Serialize(dictionary);
			}
			return text;
		}

		public string EndLine()
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWp() + Run + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWQ() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), _diag.Select((KeyValuePair<string, string> kv) => kv.Key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + kv.Value));
		}

		internal static string FormatPhase(string run, string phase, int? pin, IReadOnlyList<Sample> s, string tail)
		{
			CultureInfo ci = CultureInfo.InvariantCulture;
			int bins = ((s.Count != 0) ? ((int)(s.Max((Sample x) => x.Ms) / 1000) + 1) : 0);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 11);
			defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWq());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWR());
			defaultInterpolatedStringHandler.AppendFormatted(run);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWr());
			defaultInterpolatedStringHandler.AppendFormatted(phase);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWS());
			defaultInterpolatedStringHandler.AppendFormatted((!pin.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh() : pin.GetValueOrDefault().ToString(ci));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWs());
			defaultInterpolatedStringHandler.AppendFormatted(bins.ToString(ci));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWT());
			defaultInterpolatedStringHandler.AppendFormatted(Series((Sample x) => x.T, 10.0));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWt());
			defaultInterpolatedStringHandler.AppendFormatted(Series((Sample x) => x.Hs, 10.0));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWU());
			defaultInterpolatedStringHandler.AppendFormatted(Series((Sample x) => x.Fs, 1.0));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWu());
			defaultInterpolatedStringHandler.AppendFormatted(Series((Sample x) => x.Pct, 1.0));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWV());
			defaultInterpolatedStringHandler.AppendFormatted(Series((Sample x) => x.Rpm, 1.0));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWv());
			defaultInterpolatedStringHandler.AppendFormatted(Series((Sample x) => x.W, 1.0));
			return defaultInterpolatedStringHandler.ToStringAndClear() + ((tail.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + tail) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string Series(Func<Sample, double?> pick, double scale)
			{
				StringBuilder stringBuilder = new StringBuilder();
				int i;
				for (i = 0; i < bins; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(',');
					}
					List<double> list = s.Where((Sample x) => x.Ms / 1000 == i).Select(pick).Where(delegate(double? v)
					{
						double? num2 = v;
						return num2.HasValue;
					})
						.Select(delegate(double? v)
						{
							double? num = v;
							return num.Value;
						})
						.ToList();
					if (list.Count > 0)
					{
						stringBuilder.Append(Math.Round(list.Average() * scale).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), ci));
					}
				}
				return stringBuilder.ToString();
			}
		}
	}

	public sealed class FanHold
	{
		private readonly GpuFanCurveService _svc;

		private readonly bool _restoreLoop;

		private readonly string _restoreProfile;

		private int _released;

		internal const int KeepAliveMs = 20000;

		private CancellationTokenSource? _kaCts;

		private Task? _kaTask;

		private int _kaWarned;

		public bool Pinned { get; }

		public int Pct { get; private set; }

		public string Why { get; }

		internal FanHold(GpuFanCurveService svc, bool pinned, int pct, string why, bool restoreLoop, string restoreProfile)
		{
			_svc = svc;
			Pinned = pinned;
			Pct = pct;
			Why = why;
			_restoreLoop = restoreLoop;
			_restoreProfile = restoreProfile;
		}

		internal void StartKeepAlive()
		{
			if (Pinned && _kaCts == null)
			{
				_kaCts = new CancellationTokenSource();
				CancellationToken ct = _kaCts.Token;
				_kaTask = Task.Run(() => KeepAliveLoopAsync(ct));
			}
		}

		internal void StopKeepAlive()
		{
			try
			{
				_kaCts?.Cancel();
			}
			catch
			{
			}
		}

		private async Task KeepAliveLoopAsync(CancellationToken ct)
		{
			while (!ct.IsCancellationRequested)
			{
				try
				{
					await Task.Delay(20000, ct).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (OperationCanceledException)
				{
					break;
				}
				if (!ct.IsCancellationRequested)
				{
					bool flag;
					try
					{
						flag = await _svc.FanSetAsync(Pct).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch
					{
						flag = false;
					}
					if (!flag && Interlocked.Exchange(ref _kaWarned, 1) == 0)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giI());
					}
					continue;
				}
				break;
			}
		}

		public async Task<bool> RaiseToAsync(int pct)
		{
			if (!Pinned || Volatile.Read(ref _released) != 0)
			{
				return false;
			}
			pct = Math.Min(pct, 85);
			if (pct <= Pct)
			{
				return false;
			}
			bool flag;
			try
			{
				flag = await _svc.FanSetAsync(pct).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
				flag = false;
			}
			if (!flag)
			{
				return false;
			}
			Pct = pct;
			return true;
		}

		internal async Task<bool> ReassertAsync()
		{
			if (!Pinned || Volatile.Read(ref _released) != 0)
			{
				return false;
			}
			try
			{
				return await _svc.FanSetAsync(Pct).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
				return false;
			}
		}

		public string Describe()
		{
			if (!Pinned)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWW() + Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWw());
			defaultInterpolatedStringHandler.AppendFormatted(Pct);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		public async Task ReleaseAsync()
		{
			if (Interlocked.Exchange(ref _released, 1) != 0)
			{
				return;
			}
			StopKeepAlive();
			Task kaTask = _kaTask;
			if (kaTask != null)
			{
				try
				{
					await kaTask.ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
				}
			}
			_kaCts?.Dispose();
			try
			{
				if (Pinned)
				{
					await _svc.FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch
			{
			}
			lock (_svc._gate)
			{
				_svc._measHold = Math.Max(0, _svc._measHold - 1);
			}
			_svc.LeaveScanOwnership();
			if (_restoreLoop)
			{
				_svc.SetActive(active: true, _restoreProfile, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gii());
			}
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giJ();
			string text2;
			if (!Pinned)
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gij();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giK());
				defaultInterpolatedStringHandler.AppendFormatted(Pct);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			LogService.Info(text + text2 + (_restoreLoop ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gik() + _restoreProfile) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	public readonly record struct FanTick(string Action, int Pct, int Zone, double Ema, string Note)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWX());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWx());
			builder.Append((object?)Action);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fah());
			builder.Append(Pct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWY());
			builder.Append(Zone.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faI());
			builder.Append(Ema.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTD());
			builder.Append((object?)Note);
			return true;
		}
	}

	internal readonly record struct FanLoopRules(bool DwellOnRise, bool BlindHysteresis, bool CurveOnEmaOnly, bool FixedTickEma, bool StallsNeverAge, bool BigGapAfterCurveRise = false, bool RiseOnSingleReading = false)
	{
		public static FanLoopRules Before => new FanLoopRules(DwellOnRise: true, BlindHysteresis: true, CurveOnEmaOnly: true, FixedTickEma: true, StallsNeverAge: true, BigGapAfterCurveRise: true, RiseOnSingleReading: true);

		public static FanLoopRules PreReview => new FanLoopRules(DwellOnRise: false, BlindHysteresis: false, CurveOnEmaOnly: false, FixedTickEma: false, StallsNeverAge: false, BigGapAfterCurveRise: true, RiseOnSingleReading: true);

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWy());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWZ());
			builder.Append(DwellOnRise.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWz());
			builder.Append(BlindHysteresis.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwA());
			builder.Append(CurveOnEmaOnly.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwa());
			builder.Append(FixedTickEma.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwB());
			builder.Append(StallsNeverAge.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwb());
			builder.Append(BigGapAfterCurveRise.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwC());
			builder.Append(RiseOnSingleReading.ToString());
			return true;
		}
	}

	public sealed class FanLoopState
	{
		private readonly FanProfileSpec _spec;

		private readonly FanZones _zones;

		private readonly int _minDuty;

		private double? _ema;

		private double _lastChangeTemp;

		private double _pendingSince = -1.0;

		private int _pendingTarget = -1;

		private int _sent = -1;

		private double _lastSentAt = -1.0;

		private bool _fanOn;

		private double _lastTransition = -999.0;

		private double _kickUntil = -1.0;

		private double _stallSince = -1.0;

		private bool _offAsserted;

		private readonly FanLoopRules _rules;

		private double _lastTickAt = -1.0;

		private double _lastStallKickAt = -1.0;

		private bool _lastSetWasCurveRise;

		private bool _prevReadingOverEma;

		private bool _prevReadingStepAboveEma;

		private bool _fromSeed;

		private int StartKickPct => Math.Min(100, Math.Max(60, _minDuty + 10));

		public int? LiveTarget { get; private set; }

		public int Zone { get; private set; } = 1;


		public double Ema => _ema.GetValueOrDefault();

		public int StallKicks { get; private set; }

		public bool StalledRepeatedly => StallKicks >= 2;

		public FanLoopState(FanProfileSpec spec, FanZones zones, int learnedMinDuty)
			: this(spec, zones, learnedMinDuty, default(FanLoopRules))
		{
		}

		internal FanLoopState(FanProfileSpec spec, FanZones zones, int learnedMinDuty, FanLoopRules rules)
		{
			_spec = spec;
			_zones = zones;
			_minDuty = Math.Max(zones.MinPct, learnedMinDuty);
			_fanOn = !zones.FanStop;
			_rules = rules;
		}

		public FanTick Tick(double now, double tempC, double? rpm, double? livePct = null)
		{
			double num = ((_lastTickAt < 0.0) ? 1.5 : (now - _lastTickAt));
			_lastTickAt = now;
			if (tempC >= 85.0)
			{
				_ema = tempC;
				Zone = 3;
				LiveTarget = 100;
				_sent = 100;
				_lastSentAt = now;
				_lastChangeTemp = tempC;
				_fanOn = true;
				_fromSeed = false;
				_lastSetWasCurveRise = false;
				_prevReadingOverEma = false;
				_prevReadingStepAboveEma = false;
				return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU(), 100, 3, tempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyi());
			}
			double num2 = (_rules.FixedTickEma ? 1.5 : num);
			double? ema = _ema;
			double num3 = ((!ema.HasValue) ? 1.0 : Math.Clamp(num2 / Math.Max(_spec.EmaSec, 1.5), 0.05, 1.0));
			ema = _ema;
			_ema = ((!ema.HasValue) ? new double?(tempC) : (_ema + num3 * (tempC - _ema.Value)));
			double value = _ema.Value;
			Zone = ZoneOf(_zones, value);
			bool flag = tempC > value;
			bool flag2 = tempC >= value + 1.0;
			bool flag3 = flag && _prevReadingOverEma;
			bool flag4 = flag2 && _prevReadingStepAboveEma;
			_prevReadingOverEma = flag;
			_prevReadingStepAboveEma = flag2;
			bool flag5 = false;
			if (_zones.FanStop)
			{
				double num4 = now - _lastTransition;
				if (!_fanOn && value >= _zones.StartC && num4 >= (double)_spec.MinOffSec)
				{
					_fanOn = true;
					flag5 = true;
					_lastTransition = now;
					if (!rpm.HasValue || !(rpm.GetValueOrDefault() > 0.0) || !livePct.HasValue || !(livePct.GetValueOrDefault() >= 30.0) || (!_zones.Measured && Math.Ceiling(livePct.Value / (double)Math.Max(_spec.StepPct, 1) - 1E-09) * (double)Math.Max(_spec.StepPct, 1) <= (double)StartKickPct))
					{
						_kickUntil = now + 2.0;
					}
				}
				else if (_fanOn && value <= _zones.StopC && num4 >= (double)_spec.MinOnSec)
				{
					_fanOn = false;
					_lastTransition = now;
					_sent = 0;
					_lastSentAt = now;
					_pendingTarget = -1;
					_pendingSince = -1.0;
					_lastSetWasCurveRise = false;
					_fromSeed = false;
					_offAsserted = true;
					LiveTarget = 0;
					return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU(), 0, 0, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwc());
				}
				if (!_fanOn)
				{
					// Fan-stop zone: the fan is HELD at 0% and re-asserted about every
					// 20s like the ramp path. Regression: this used to emit "release",
					// so the loop handed the fan back to the driver and "silent" /
					// "balanced" behaved like fan-stop curves that were never applied -
					// on cards without a 0dB idle the fan kept spinning at the driver's
					// speed while the tab claimed ONYX was in control.
					if (!_offAsserted || now - _lastSentAt >= 20.0)
					{
						_offAsserted = true;
						_sent = 0;
						_lastSentAt = now;
						LiveTarget = 0;
						return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU(), 0, 0, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwD());
					}
					LiveTarget = 0;
					return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kz(), 0, 0, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
				}
				_offAsserted = false;
				if (Zone == 0)
				{
					Zone = 1;
				}
			}
			if (now < _kickUntil)
			{
				int startKickPct = StartKickPct;
				LiveTarget = startKickPct;
				_fromSeed = false;
				_sent = startKickPct;
				_lastSentAt = now;
				_lastChangeTemp = -999.0;
				_pendingTarget = -1;
				_pendingSince = -1.0;
				_lastSetWasCurveRise = false;
				return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU(), startKickPct, Zone, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgj());
			}
			if (rpm.HasValue && rpm.GetValueOrDefault() <= 0.0 && _sent > 0)
			{
				if (_stallSince < 0.0)
				{
					_stallSince = now;
				}
				else if (now - _stallSince >= 3.0)
				{
					_stallSince = -1.0;
					_kickUntil = now + 2.0;
					bool flag6 = !_rules.StallsNeverAge && _lastStallKickAt >= 0.0 && now - _lastStallKickAt > 600.0;
					StallKicks = (flag6 ? 1 : (StallKicks + 1));
					_lastStallKickAt = now;
					int startKickPct2 = StartKickPct;
					LiveTarget = startKickPct2;
					_fromSeed = false;
					_sent = startKickPct2;
					_lastSentAt = now;
					_lastChangeTemp = -999.0;
					_lastSetWasCurveRise = false;
					return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU(), startKickPct2, Zone, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgS());
				}
			}
			else
			{
				_stallSince = -1.0;
			}
			double num5 = (_rules.CurveOnEmaOnly ? value : ((!_rules.RiseOnSingleReading) ? (flag4 ? tempC : value) : Math.Max(value, tempC)));
			int num6 = (_fanOn ? OnDuty(_zones, num5, _minDuty) : EvalCurve(_zones.Points, num5));
			if (flag5 && _sent < 0 && rpm.HasValue && rpm.GetValueOrDefault() > 0.0 && livePct.HasValue)
			{
				double valueOrDefault = livePct.GetValueOrDefault();
				if (valueOrDefault >= 30.0)
				{
					int num7 = Math.Max(_spec.StepPct, 1);
					int value2 = (int)(Math.Ceiling(valueOrDefault / (double)num7 - 1E-09) * (double)num7);
					value2 = Math.Clamp(value2, Math.Max(num6, _minDuty), 100);
					if (value2 > num6)
					{
						_fromSeed = true;
						_sent = value2;
						_lastSentAt = now;
						_lastChangeTemp = num5;
						_pendingTarget = -1;
						_pendingSince = -1.0;
						_lastSetWasCurveRise = false;
						LiveTarget = value2;
						return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU(), value2, Zone, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgJ());
					}
				}
			}
			bool flag7 = num6 > _sent;
			double num8 = (flag7 ? _spec.HystUpC : _spec.HystDownC);
			int num9 = Math.Abs(num6 - _sent);
			bool flag8 = _sent >= 0 && num9 > _spec.StepPct * 2;
			if (flag8 && !flag7 && _lastSetWasCurveRise && !_rules.BigGapAfterCurveRise)
			{
				flag8 = num9 > _spec.StepPct * 8;
			}
			double num10 = ((!_rules.BlindHysteresis && !(_lastChangeTemp <= -999.0)) ? (flag7 ? (num5 - _lastChangeTemp) : (_lastChangeTemp - num5)) : Math.Abs(num5 - _lastChangeTemp));
			bool flag9 = _sent < 0 || flag8 || num10 >= num8;
			if (flag9 && flag7 && !_rules.RiseOnSingleReading && _sent >= 0 && _lastChangeTemp > -999.0 && !flag3)
			{
				flag9 = false;
			}
			if (!flag9)
			{
				_pendingTarget = -1;
				_pendingSince = -1.0;
				return ReassertOrHold(now, value);
			}
			if (_pendingTarget < 0 || Math.Abs(num6 - _pendingTarget) > _spec.StepPct)
			{
				_pendingTarget = num6;
				_pendingSince = now;
			}
			if (now - _pendingSince < _spec.DwellSec && _sent >= 0 && (!flag7 || _rules.DwellOnRise))
			{
				return ReassertOrHold(now, value);
			}
			int num11 = num6;
			if (_sent >= 0 && _lastSentAt >= 0.0)
			{
				double num12 = Math.Clamp(now - _lastSentAt, 1.5, 4.0);
				double num13 = ((num6 > _sent) ? _spec.RateUpPctPerSec : _spec.RateDownPctPerSec) * num12;
				num11 = (int)Math.Round(Math.Clamp(num6, (double)_sent - num13, (double)_sent + num13));
			}
			int num14 = Math.Max(_spec.StepPct, 1);
			num11 = (int)(Math.Round((double)num11 / (double)num14) * (double)num14);
			num11 = Math.Clamp(num11, _fanOn ? _minDuty : 0, 100);
			if (_fromSeed && num11 < _sent && num10 < num8)
			{
				num11 = Math.Min(_sent, Math.Max(num11, RestAbove(num6, num14)));
			}
			if (num11 > _sent || (num11 < _sent && num10 >= num8))
			{
				_fromSeed = false;
			}
			if (num11 < 30)
			{
				if (_sent != -1)
				{
					_sent = -1;
					_lastSentAt = now;
					_lastChangeTemp = value;
					_lastSetWasCurveRise = false;
					LiveTarget = null;
					return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh(), 0, Zone, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwd());
				}
				LiveTarget = null;
				return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kz(), 0, Zone, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwd());
			}
			if (num11 == _sent)
			{
				return ReassertOrHold(now, value);
			}
			_lastSetWasCurveRise = num11 > _sent;
			_sent = num11;
			_lastSentAt = now;
			_lastChangeTemp = num5;
			_pendingTarget = -1;
			_pendingSince = -1.0;
			LiveTarget = num11;
			return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU(), num11, Zone, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azc());
		}

		private static int RestAbove(int raw, int step)
		{
			return (int)(Math.Floor(((double)raw + 2.0 * (double)step) / (double)step) * (double)step);
		}

		private FanTick ReassertOrHold(double now, double ema)
		{
			if (_sent >= 0 && now - _lastSentAt >= 20.0)
			{
				_lastSentAt = now;
				LiveTarget = _sent;
				return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU(), _sent, Zone, ema, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwE());
			}
			LiveTarget = ((_sent >= 0) ? new int?(_sent) : null);
			return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kz(), Math.Max(_sent, 0), Zone, ema, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kz());
		}
	}

	public sealed class FanTargetState
	{
		public const double DeadbandC = 1.0;

		private const double IntegralDeadbandC = 0.35;

		private const double TiSec = 25.0;

		private const double EmaSec = 6.0;

		private const double RateUpPctPerSec = 6.0;

		private const double RateDownPctPerSec = 1.5;

		private const int StepPct = 2;

		private const double SatSec = 90.0;

		private readonly double _target;

		private readonly double _kp;

		private readonly int _minDuty;

		private double? _ema;

		private double _ePrev;

		private double _u;

		private double _lastAt = -1.0;

		private double _satSince = -1.0;

		private int _sent = -1;

		public int? LiveTarget { get; private set; }

		public bool Unreachable { get; private set; }

		public FanTargetState(double targetC, double slopeCPerPct, int minDuty, double startDuty)
		{
			_target = targetC;
			double num = Math.Clamp(Math.Abs(slopeCPerPct), 0.05, 0.6);
			_kp = Math.Clamp(0.45 / num, 1.0, 9.0);
			_minDuty = Math.Max(minDuty, 30);
			_u = Math.Clamp(startDuty, _minDuty, 100.0);
		}

		public FanTick Tick(double now, double tempC)
		{
			if (tempC >= 85.0)
			{
				_u = 100.0;
				_sent = 100;
				_lastAt = now;
				_ema = tempC;
				LiveTarget = 100;
				return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU(), 100, 3, tempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyi());
			}
			double num = ((_lastAt < 0.0) ? 2.0 : Math.Clamp(now - _lastAt, 2.0, 8.0));
			double? ema = _ema;
			double num2 = ((!ema.HasValue) ? 1.0 : Math.Clamp(num / 6.0, 0.05, 1.0));
			ema = _ema;
			_ema = ((!ema.HasValue) ? new double?(tempC) : (_ema + num2 * (tempC - _ema.Value)));
			double value = _ema.Value;
			double num3 = value - _target;
			bool num4 = Math.Abs(num3) <= 1.0;
			double num5 = ((Math.Abs(num3) <= 0.35) ? 0.0 : num3);
			double num6 = (num4 ? 0.0 : (_kp * (num3 - _ePrev))) + _kp * num / 25.0 * num5;
			_ePrev = num3;
			_u = Math.Clamp(_u + num6, _minDuty, 100.0);
			if (num4)
			{
				_satSince = -1.0;
				Unreachable = false;
				return Emit(now, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwe());
			}
			if (_u >= 99.5 && num3 > 1.0)
			{
				if (_satSince < 0.0)
				{
					_satSince = now;
				}
				else if (now - _satSince >= 90.0)
				{
					Unreachable = true;
				}
			}
			else
			{
				_satSince = -1.0;
				Unreachable = false;
			}
			return Emit(now, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwF());
		}

		private FanTick Emit(double now, double ema, string note)
		{
			double num = ((_lastAt < 0.0) ? 2.0 : Math.Clamp(now - _lastAt, 2.0, 8.0));
			double num2 = _u;
			if (_sent >= 0)
			{
				double num3 = ((num2 > (double)_sent) ? 6.0 : 1.5) * num;
				num2 = Math.Clamp(num2, (double)_sent - num3, (double)_sent + num3);
			}
			int value = (int)(Math.Round(num2 / 2.0) * 2.0);
			value = Math.Clamp(value, _minDuty, 100);
			int zone = ((ema >= 85.0) ? 3 : ((!(ema > _target + 2.0)) ? 1 : 2));
			if (value < 30)
			{
				if (_sent != -1)
				{
					_sent = -1;
					_lastAt = now;
					LiveTarget = null;
					return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh(), 0, zone, ema, note);
				}
				LiveTarget = null;
				return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kz(), 0, zone, ema, note);
			}
			if (value == _sent)
			{
				LiveTarget = _sent;
				return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kz(), _sent, zone, ema, note);
			}
			_sent = value;
			_lastAt = now;
			LiveTarget = value;
			return new FanTick(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU(), value, zone, ema, note);
		}
	}

	private readonly HealthMonitorService _health;

	private readonly NetworkHelperClient _helper = new NetworkHelperClient();

	private readonly AgentSettingsService _settings;

	public const int SafetyTempC = 85;

	private const int ReassertSec = 20;

	private const int ProbeMs = 80000;

	private const int ProbeAutoMs = 25000;

	private const int FanProbePct = 50;

	private const int BurnSeconds = 1020;

	private const int PowerL4DelayMs = 1500;

	private const int PowerL4SampleMs = 9000;

	private const int BurnRampOffsetSec = 3;

	private readonly object _gate = new object();

	private CancellationTokenSource? _loopCts;

	private Task? _loopTask;

	private IDisposable? _scanOwnership;

	private IDisposable? _smartOwnership;

	private string _loopProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private string _loopProfileRaw = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private volatile bool _scanning;

	private int _lastSentPct = -1;

	private DateTime _lastReassertUtc = DateTime.MinValue;

	private int _fanCmdInFlight;

	private long _fanCmdEndMs = -4611686018427387904L;

	private const int ScanBasis = 2;

	private static (string Sig, bool Ok) _nvFanProbe = (Sig: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Ok: false);

	internal static float? LastFanPctSeen;

	internal const string NoDiscreteGpuFanText = "کنترل فن فقط روی کارت گرافیک مجزا کار می\u200cکنه. گرافیک داخلی پردازنده فن جدا نداره.";

	internal const string OdnFanNotOfferedText = "کنترل فن روی کارت\u200cهای AMD سری RX 400/500 و وگا فعال نیست. اگه فن رو دستی تنظیم کنیم روی همون دور قفل می\u200cمونه و تا ری\u200cاستارت بعدی به حالت خودکار برنمی\u200cگرده، برای همین ریسکش رو نمی\u200cکنیم.";

	private int? _ourPinPct;

	internal const double HotCardAloneC = 79.5;

	internal const double CoolCardAloneC = 58.0;

	internal const double LiftWorthSlopeCPerPct = 0.1;

	internal const double MaxedOwnFanPct = 90.0;

	private const double LiftRampPctPerC = 4.0;

	private const double LiftRampMaxC = 4.0;

	private const double CalmRampPctPerC = 3.0;

	internal const double TargetCeilC = 82.0;

	private const int ScanAbortHotspotC = 110;

	internal const int BlindProbeSamplesAbort = 3;

	private const double BurnSatTdpPct = 85.0;

	private const int SettleCapMs = 30000;

	internal const int HelperFanDeadmanMs = 45000;

	internal const int ProbeFanTolPct = 10;

	internal const int ProbeFanGraceMs = 10000;

	internal const int ProbeFanLostMs = 5000;

	private ScanRecorder? _rec;

	private const double MaxCorrectionC = 4.0;

	private int _measHold;
	private long _blockedLogMs;

	internal const int MeasurementFanCeilingPct = 85;

	internal const int MeasurementFanUnknownPct = 70;

	private const int MeasurementFanScannedFloorPct = 55;

	private const int StaleSamplesForFailsafe = 5;

	public const int AutoBelowPct = 30;

	private const int KickPct = 60;

	private const double KickSec = 2.0;

	private const double StallDetectSec = 3.0;

	internal const double StallRepeatWindowSec = 600.0;

	private const int StallKicksToLearn = 2;

	private const double RateBudgetMaxSec = 4.0;

	private const double ForgetChangeTempC = -999.0;

	private const double SensorStepC = 1.0;

	private const int CurveRiseReleaseSteps = 8;

	public const double TickSec = 1.5;

	public const string TargetKey = "target";

	public const double TargetTickSec = 2.0;

	private const double LoopLogSec = 120.0;

	private const double LoopLogIdleSec = 600.0;

	private const double LoopFirstLogSec = 30.0;

	internal static int BurnSecondsForTest => 1020;

	internal static double RampAndPowerSecForTest => 29.5;

	public bool Scanning => _scanning;

	public int? LiveTargetPct { get; private set; }

	public int LiveZone { get; private set; } = 1;


	public bool LoopActive
	{
		get
		{
			lock (_gate)
			{
				return _loopCts != null;
			}
		}
	}

	public bool TargetUnreachable { get; private set; }

	public bool ScanDone => _settings.Settings.FanScanDone;

	private static bool AmdFan
	{
		get
		{
			if (GpuInfo.Primary == GpuVendor.Amd && AmdGpuService.SupportsFanCurve)
			{
				return AmdGpuService.WriteSupported;
			}
			return false;
		}
	}

	public static bool ControlSupported
	{
		get
		{
			if (!AmdFan)
			{
				return NvidiaFanReadable;
			}
			return true;
		}
	}

	private static bool NvidiaFanReadable
	{
		get
		{
			if (!GpuInfo.HasNvidia)
			{
				return false;
			}
			string primarySignature = GpuInfo.PrimarySignature;
			if (_nvFanProbe.Sig == primarySignature && _nvFanProbe.Ok)
			{
				return true;
			}
			if (!HealthMonitorService.GpuSensorsSampled)
			{
				return true;
			}
			float? lastGpuFanPctStatic = HealthMonitorService.LastGpuFanPctStatic;
			bool hasValue = lastGpuFanPctStatic.HasValue;
			LastFanPctSeen = lastGpuFanPctStatic;
			if (hasValue && _nvFanProbe.Sig != primarySignature)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFP());
				defaultInterpolatedStringHandler.AppendFormatted(lastGpuFanPctStatic, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + ((lastGpuFanPctStatic <= 0f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFp() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFQ());
			}
			_nvFanProbe = (Sig: primarySignature, Ok: hasValue || (_nvFanProbe.Sig == primarySignature && _nvFanProbe.Ok));
			return _nvFanProbe.Ok;
		}
	}

	public static string LastFanPctSeenText
	{
		get
		{
			float? lastFanPctSeen = LastFanPctSeen;
			if (lastFanPctSeen.HasValue)
			{
				float valueOrDefault = lastFanPctSeen.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFq();
		}
	}

	public static bool FanOwnedByVendorTool
	{
		get
		{
			if (GpuInfo.HasNvidia)
			{
				return !NvidiaFanReadable;
			}
			return false;
		}
	}

	public static bool AmdWriteBlocked
	{
		get
		{
			if (GpuInfo.Primary == GpuVendor.Amd && AmdGpuService.SupportsFanCurve)
			{
				return !AmdGpuService.WriteSupported;
			}
			return false;
		}
	}

	public static bool AmdFanUnsafe
	{
		get
		{
			if (GpuInfo.Primary == GpuVendor.Amd)
			{
				return !FanStartOffered(isAmd: true, AmdGpuService.IsOverdriveN);
			}
			return false;
		}
	}

	public static bool AmdFanNotOfferedForPage
	{
		get
		{
			if (GpuInfo.Primary == GpuVendor.Amd)
			{
				return !FanOfferedForPage(isAmd: true, AmdGpuService.OverdriveNIfKnown);
			}
			return false;
		}
	}

	private bool ControlTaken
	{
		get
		{
			long fanControlTakenBootSec = _settings.Settings.FanControlTakenBootSec;
			if (fanControlTakenBootSec <= 0)
			{
				return false;
			}
			if (AmdFan)
			{
				return true;
			}
			return Math.Abs(BootSec() - fanControlTakenBootSec) <= 120;
		}
		set
		{
			long fanControlTakenBootSec = _settings.Settings.FanControlTakenBootSec;
			if (value != ControlTaken || (!value && fanControlTakenBootSec != 0L))
			{
				_settings.Settings.FanControlTakenBootSec = (value ? BootSec() : 0);
				_settings.Save();
			}
		}
	}

	public bool HoldingControl => ControlTaken;

	public string? LastAbortReason { get; private set; }

	internal FanScanRules.AbortKind LastAbortKind { get; private set; }

	public double LoadForDisplay => LoadForDisplayOf(_settings.Settings);

	private bool SensorsGone => !_health.SensorsRunning;

	private static int ScanAbortEdgeC
	{
		get
		{
			if (GpuInfo.Primary != GpuVendor.Amd)
			{
				return 86;
			}
			return 92;
		}
	}

	internal static int ProbePinResendMs => 20000;

	internal static (int ProbeMs, int SettleCapMs) ProbeTimingMs => (ProbeMs: 80000, SettleCapMs: 30000);

	internal static (int AutoMs, double KickSec, int KickPct) ProbeRetryTiming => (AutoMs: 25000, KickSec: 2.0, KickPct: 60);

	private int FloorDutyNow => FloorDuty(_settings.Settings.FanMinDutyLearned, _settings.Settings.FanScanMinSpinPct);

	public string? LastScanDiagJson { get; private set; }

	internal static int RetryKickPct(int newLow)
	{
		return Math.Min(100, Math.Max(60, newLow + 10));
	}

	internal static int NextScanMinSpin(int prev, int finalLowPct, int stepUps, bool finalLowSpun)
	{
		if (stepUps <= 0)
		{
			if (finalLowSpun && prev > 0)
			{
				if (finalLowPct > 30)
				{
					return Math.Min(prev, finalLowPct);
				}
				return 0;
			}
			return Math.Max(0, prev);
		}
		if (!finalLowSpun)
		{
			return Math.Max(prev, finalLowPct);
		}
		return finalLowPct;
	}

	internal static string CardNameOf(string signature)
	{
		return (signature ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Split('|')[0].Trim();
	}

	internal static bool FloorsBelongToAnotherCard(string? storedSig, string? currentSig, bool currentKnown)
	{
		if (currentKnown && GpuIdentity.Known(storedSig) && GpuIdentity.Known(currentSig) && !string.Equals(CardNameOf(storedSig ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), CardNameOf(currentSig ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), StringComparison.OrdinalIgnoreCase))
		{
			return !GpuIdentity.StandIn(storedSig, currentSig);
		}
		return false;
	}

	public bool FanCommandWithin(int quietMs)
	{
		return FanCommandWithin(Volatile.Read(ref _fanCmdInFlight), Interlocked.Read(ref _fanCmdEndMs), Environment.TickCount64, quietMs);
	}

	internal static bool FanCommandWithin(int inFlight, long endMs, long nowMs, int quietMs)
	{
		if (inFlight <= 0)
		{
			return nowMs - endMs < quietMs;
		}
		return true;
	}

	public GpuFanCurveService(HealthMonitorService health, AgentSettingsService settings)
	{
		_health = health;
		_settings = settings;
		if (_settings.Settings.FanScanDone && _settings.Settings.FanScanBasisV < 2)
		{
			_settings.Settings.FanScanDone = false;
			ForgetCardAlone(_settings.Settings);
			_settings.Save();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFE());
		}
		string primarySignature = GpuInfo.PrimarySignature;
		bool currentIdentityKnown = GpuTuneService.CurrentIdentityKnown;
		string fanScanGpuSignature = _settings.Settings.FanScanGpuSignature;
		if (_settings.Settings.FanScanDone)
		{
			var (fanScanAct, text) = GpuIdentity.JudgeFanScan(fanScanGpuSignature, primarySignature, currentIdentityKnown);
			switch (fanScanAct)
			{
			case GpuIdentity.FanScanAct.Invalidate:
			{
				_settings.Settings.FanScanDone = false;
				ForgetCardAlone(_settings.Settings);
				_settings.Save();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(76, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFe());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				defaultInterpolatedStringHandler2.AppendFormatted(fanScanGpuSignature);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFB());
				defaultInterpolatedStringHandler2.AppendFormatted(primarySignature);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFF());
				defaultInterpolatedStringHandler2.AppendFormatted(text);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFf());
				LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
				break;
			}
			case GpuIdentity.FanScanAct.Rekey:
			{
				_settings.Settings.FanScanGpuSignature = primarySignature;
				_settings.Save();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(61, 2);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFG());
				defaultInterpolatedStringHandler3.AppendFormatted(fanScanGpuSignature);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFB());
				defaultInterpolatedStringHandler3.AppendFormatted(primarySignature);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFg());
				LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
				break;
			}
			default:
				if ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAe() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaI()) ? true : false)) && GpuTuneService.SayOnce(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFH()))
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(81, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFh());
					defaultInterpolatedStringHandler.AppendFormatted(text);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
					defaultInterpolatedStringHandler.AppendFormatted(fanScanGpuSignature);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFI());
					defaultInterpolatedStringHandler.AppendFormatted(primarySignature);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				break;
			}
		}
		AgentSettings settings2 = _settings.Settings;
		string value = CardNameOf(settings2.FanScanGpuSignature);
		string value2 = CardNameOf(primarySignature);
		if (FloorsBelongToAnotherCard(settings2.FanScanGpuSignature, primarySignature, currentIdentityKnown) && (settings2.FanScanMinSpinPct > 0 || settings2.FanMinDutyLearned > 0))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(81, 4);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFi());
			defaultInterpolatedStringHandler4.AppendFormatted(value);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFB());
			defaultInterpolatedStringHandler4.AppendFormatted(value2);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFJ());
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFj());
			defaultInterpolatedStringHandler4.AppendFormatted(settings2.FanScanMinSpinPct);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFK());
			defaultInterpolatedStringHandler4.AppendFormatted(settings2.FanMinDutyLearned);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
			LogService.Info(defaultInterpolatedStringHandler4.ToStringAndClear());
			settings2.FanScanMinSpinPct = 0;
			settings2.FanMinDutyLearned = 0;
			_settings.Save();
		}
		if (_settings.Settings.FanScanDone)
		{
			AgentSettings settings3 = _settings.Settings;
			double num = CapTargetToRange(settings3.FanTargetTempC, settings3.FanTargetMinC, settings3.FanTargetMaxC);
			if (num != settings3.FanTargetTempC)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(59, 4);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFk());
				defaultInterpolatedStringHandler5.AppendFormatted(settings3.FanTargetTempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFL());
				defaultInterpolatedStringHandler5.AppendFormatted(settings3.FanTargetMinC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
				defaultInterpolatedStringHandler5.AppendFormatted(settings3.FanTargetMaxC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czW());
				defaultInterpolatedStringHandler5.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
				LogService.Info(defaultInterpolatedStringHandler5.ToStringAndClear());
				settings3.FanTargetTempC = num;
				_settings.Save();
			}
		}
		TryRepairFanAfterUncleanExit();
	}

	private void TryRepairFanAfterUncleanExit()
	{
		try
		{
			if (ControlTaken && RunMarkerService.Previous != 0)
			{
				bool flag = AmdFan && RestoreOrResetAmdFan();
				bool flag2 = _settings.Settings.AmdFanSnapshot.Length == 0 && flag;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(83, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFM());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
				defaultInterpolatedStringHandler.AppendFormatted(RunMarkerService.Previous);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFm());
				defaultInterpolatedStringHandler.AppendFormatted(flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFn() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFN());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFO());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + (flag ? string.Empty : TuningConflictService.LogSuffix()));
				if (flag)
				{
					ControlTaken = false;
				}
			}
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFo(), ex);
		}
	}

	internal static bool FanStartOffered(bool isAmd, bool isOverdriveN)
	{
		return !(isAmd && isOverdriveN);
	}

	internal static bool FanOfferedForPage(bool isAmd, bool? isOverdriveNKnown)
	{
		if (isOverdriveNKnown.HasValue)
		{
			bool valueOrDefault = isOverdriveNKnown.GetValueOrDefault();
			return FanStartOffered(isAmd, valueOrDefault);
		}
		return true;
	}

	internal static bool FanOfferedForVendor(GpuVendor primary)
	{
		if ((uint)(primary - 1) <= 1u)
		{
			return true;
		}
		return false;
	}

	internal static bool StructurallyUnsupported(bool controlSupported, bool amdWriteBlocked, bool fanOwnedByVendorTool)
	{
		if (!controlSupported && !amdWriteBlocked)
		{
			return !fanOwnedByVendorTool;
		}
		return false;
	}

	private static long BootSec()
	{
		return (long)Math.Round((DateTime.UtcNow.AddMilliseconds(-Environment.TickCount64) - DateTime.UnixEpoch).TotalSeconds);
	}

	internal static string LastAbortHeadline(GpuFanCurveService? svc)
	{
		FanScanRules.AbortKind abortKind = svc?.LastAbortKind ?? FanScanRules.AbortKind.None;
		if (abortKind == FanScanRules.AbortKind.NoSteadyTemp)
		{
			IReadOnlyList<string> readOnlyList = TuningConflictService.BlockingRunning();
			if (readOnlyList != null && readOnlyList.Count > 0)
			{
				return FanScanRules.RivalTunerHeadline(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFR(), readOnlyList));
			}
		}
		return FanScanRules.UserHeadline(abortKind);
	}

	private void CaptureUserFanCurve()
	{
		if (AmdFan && !ControlTaken && _settings.Settings.AmdFanSnapshot.Length <= 0)
		{
			string text = LeverIo.AmdSnapshotFan();
			if (text.Length == 0)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFr());
				return;
			}
			_settings.Settings.AmdFanSnapshot = text;
			_settings.Save();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFS() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	private double? LivePinPct()
	{
		return LivePin(FanSensorNow(), AmdFan, _settings.Settings.FanPinSensorMap);
	}

	private double? FanSensorNow()
	{
		float? num;
		if (!AmdFan)
		{
			num = _health.LastGpuFanPct;
		}
		else
		{
			AmdGpuService.Sensors sensors = AmdGpuService.ReadSensors();
			if ((object)sensors != null)
			{
				int fanRpm = sensors.FanRpm;
				if (fanRpm > 0 && fanRpm < 20000)
				{
					num = sensors.FanRpm;
					goto IL_0049;
				}
			}
			num = null;
		}
		goto IL_0049;
		IL_0049:
		return num;
	}

	internal static double? TailMedian(IReadOnlyList<(long AtMs, double Pct)> fan, long windowMs)
	{
		if (fan.Count == 0)
		{
			return null;
		}
		long last = fan[fan.Count - 1].AtMs;
		List<double> list = (from x in fan
			where x.AtMs >= last - windowMs
			select x.Pct into x
			orderby x
			select x).ToList();
		return (list.Count % 2 == 1) ? list[list.Count / 2] : ((list[list.Count / 2 - 1] + list[list.Count / 2]) / 2.0);
	}

	internal static double? LivePin(double? sensorPct, bool amd, string? map)
	{
		if (sensorPct.HasValue)
		{
			double valueOrDefault = sensorPct.GetValueOrDefault();
			if (!(valueOrDefault < 0.0))
			{
				if (TryDecodePinMap(map, out (int, double, int, double) m) && FanScanRules.PinMapUsable(m.Item1, m.Item2, m.Item3, m.Item4))
				{
					return FanScanRules.PinFromSensor(valueOrDefault, m.Item1, m.Item2, m.Item3, m.Item4);
				}
				if (!amd)
				{
					return valueOrDefault;
				}
				return null;
			}
		}
		return null;
	}

	private static void ForgetCardAlone(AgentSettings s)
	{
		s.FanCardAloneTempC = 0.0;
		s.FanCardAlonePct = 0.0;
		s.FanCardAloneSettled = false;
		s.FanPinSensorMap = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.FanProbePoints = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	internal static string EncodePinMap(int lowPin, double lowSensor, int highPin, double highSensor)
	{
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(3, 4, invariantCulture);
		handler.AppendFormatted(lowPin);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		handler.AppendFormatted(lowSensor, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ());
		handler.AppendFormatted(highPin);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		handler.AppendFormatted(highSensor, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		return string.Create(invariantCulture, ref handler);
	}

	internal static bool TryDecodePinMap(string? text, out (int LowPin, double LowSensor, int HighPin, double HighSensor) m)
	{
		m = default((int, double, int, double));
		string[] array = (text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Split(';');
		if (array.Length != 2)
		{
			return false;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string[] array2 = array[0].Split(':');
		string[] array3 = array[1].Split(':');
		if (array2.Length != 2 || array3.Length != 2 || !int.TryParse(array2[0], NumberStyles.Integer, invariantCulture, out var result) || !double.TryParse(array2[1], NumberStyles.Float, invariantCulture, out var result2) || !int.TryParse(array3[0], NumberStyles.Integer, invariantCulture, out var result3) || !double.TryParse(array3[1], NumberStyles.Float, invariantCulture, out var result4))
		{
			return false;
		}
		m = (LowPin: result, LowSensor: result2, HighPin: result3, HighSensor: result4);
		return true;
	}

	private async Task<bool> FanSetAsync(int percent)
	{
		using (new FanCommandScope(this))
		{
			if (GpuInfo.Primary == GpuVendor.Amd && !AmdGpuService.WriteProbed)
			{
				await Task.Run((Action)AmdGpuService.EnsureWriteProbed).ConfigureAwait(continueOnCapturedContext: false);
			}
			CaptureUserFanCurve();
			bool flag = (AmdFan ? (await Task.Run(() => LeverIo.AmdSetFanFlatPct(percent)).ConfigureAwait(continueOnCapturedContext: false)) : (await LeverIo.PinFanAsync(_helper, percent).ConfigureAwait(continueOnCapturedContext: false)));
			if (flag)
			{
				ControlTaken = true;
				_ourPinPct = percent;
				NvManualHoldActive = !AmdFan && _helper.LastFanSetViaNvapi;
			}
			else
			{
				NvManualHoldActive = false;
			}
			return flag;
		}
	}

	private async Task<bool> FanResetAsync()
	{
		NvManualHoldActive = false;
		if (!ControlTaken)
		{
			_ourPinPct = null;
			return true;
		}
		using (new FanCommandScope(this))
		{
			bool flag = (AmdFan ? (await Task.Run((Func<bool>)RestoreOrResetAmdFan).ConfigureAwait(continueOnCapturedContext: false)) : (await LeverIo.ReleaseFanAsync(_helper).ConfigureAwait(continueOnCapturedContext: false)));
			if (flag)
			{
				ControlTaken = false;
				_ourPinPct = null;
			}
			return flag;
		}
	}

	private bool RestoreOrResetAmdFan()
	{
		string amdFanSnapshot = _settings.Settings.AmdFanSnapshot;
		if (amdFanSnapshot.Length > 0 && LeverIo.AmdRestoreFan(amdFanSnapshot))
		{
			_settings.Settings.AmdFanSnapshot = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			_settings.Save();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFs() + amdFanSnapshot + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return true;
		}
		if (amdFanSnapshot.Length > 0)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFT() + TuningConflictService.LogSuffix());
		}
		bool num = LeverIo.AmdResetFan();
		if (num)
		{
			_settings.Settings.AmdFanSnapshot = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			_settings.Save();
		}
		return num;
	}

	public static FanProfileSpec Spec(string profile)
	{
		if (!(profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()))
		{
			if (!(profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()))
			{
				if (profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu())
				{
					return new FanProfileSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu(), -8.0, HasFanStop: false, 8.0, 8.0, 45, 25, 42, 65, 100, 4.0, 1.0, 3.0, 2.0, 15.0, 3.0, 2, 8.0, 90);
				}
				return new FanProfileSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), 0.0, HasFanStop: false, 0.0, 0.0, 0, 0, 0, 0, 0, 8.0, 2.0, 4.0, 4.0, 8.0, 2.0, 5, 0.0, 0);
			}
			return new FanProfileSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(), 0.0, HasFanStop: true, 8.0, 8.0, 45, 25, 30, 45, 85, 8.0, 2.0, 4.0, 4.0, 8.0, 2.0, 5, 8.0, 85);
		}
		return new FanProfileSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), 6.0, HasFanStop: true, 6.0, 8.0, 60, 30, 30, 38, 72, 15.0, 2.0, 5.0, 8.0, 4.0, 1.0, 5, 12.0, 72);
	}

	public static bool IsProfileKey(string k)
	{
		if (k == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt() || k == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU() || k == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu())
		{
			return true;
		}
		return false;
	}

	private ScanAnchors Anchors()
	{
		return AnchorsFrom(_settings.Settings);
	}

	internal static double LoadForDisplayOf(AgentSettings s)
	{
		ScanAnchors scanAnchors = AnchorsFrom(s);
		if (!(scanAnchors.DefPct > 0.0))
		{
			return s.FanLoadTempC;
		}
		return scanAnchors.LoadC;
	}

	internal static ScanAnchors AnchorsFrom(AgentSettings s)
	{
		ScanAnchors scanAnchors = AnchorsCore(s);
		if (string.IsNullOrEmpty(s.FanProbePoints) || !s.FanSlopeTrusted)
		{
			return scanAnchors;
		}
		FanKnee.Set? set = FanKnee.Profiles(FanKnee.ParseProbes(s.FanProbePoints), s.FanScanMinSpinPct, s.FanCardAlonePct);
		if (set.HasValue)
		{
			FanKnee.Set valueOrDefault = set.GetValueOrDefault();
			return scanAnchors with
			{
				Knee = valueOrDefault with
				{
					OwnC = s.FanCardAloneTempC
				}
			};
		}
		return scanAnchors;
	}

	private static ScanAnchors AnchorsCore(AgentSettings s)
	{
		ScanAnchors result = SanitizeAnchors(s.FanIdleTempC, s.FanIdleMaxTempC, s.FanLoadTempC, s.FanCoolSlopeCPerPct);
		if (s.FanCardAloneTempC <= 0.0 || s.FanCardAlonePct <= 0.0 || !s.FanSlopeTrusted)
		{
			return result;
		}
		if (s.FanCardAloneTempC > 79.5)
		{
			return result;
		}
		if (s.FanCardAloneTempC < 58.0)
		{
			return result;
		}
		if (FanNotWorthIt(s.FanCoolSlopeCPerPct, s.FanCardAlonePct))
		{
			return result;
		}
		ScanAnchors scanAnchors = SanitizeAnchors(s.FanIdleTempC, s.FanIdleMaxTempC, s.FanCardAloneTempC, s.FanCoolSlopeCPerPct);
		if (scanAnchors.LoadC != s.FanCardAloneTempC || scanAnchors.SlopeCPerPct != s.FanCoolSlopeCPerPct)
		{
			return result;
		}
		return scanAnchors with
		{
			DefPct = s.FanCardAlonePct,
			DefSettled = s.FanCardAloneSettled
		};
	}

	internal static bool FanNotWorthIt(double slopeCPerPct, double ownFanPct)
	{
		if (slopeCPerPct > -0.1)
		{
			return ownFanPct >= 90.0;
		}
		return false;
	}

	internal static string RecFor(AgentSettings s, double? unroundedLoad = null, bool hotJunction = false)
	{
		ScanAnchors scanAnchors = AnchorsFrom(s);
		return FanScanRules.Recommend(s.FanSlopeTrusted, (scanAnchors.DefPct > 0.0) ? scanAnchors.LoadC : (unroundedLoad ?? s.FanLoadTempC), hotJunction);
	}

	internal static ScanAnchors ScanAnchorsForTest(double idle, double idleMax, double load, double slope)
	{
		return SanitizeAnchors(idle, idleMax, load, slope);
	}

	private static ScanAnchors SanitizeAnchors(double idle, double idleMax, double load, double slope)
	{
		if (idle < 20.0 || idle > 70.0)
		{
			idle = 40.0;
		}
		if (idleMax < idle)
		{
			idleMax = idle + 4.0;
		}
		if (idleMax > idle + 20.0)
		{
			idleMax = idle + 20.0;
		}
		if (load < idle + 6.0 || load > 92.0)
		{
			load = Math.Min(85.0, idle + 30.0);
		}
		if (slope >= 0.0 || slope < -1.0)
		{
			slope = -0.18;
		}
		return new ScanAnchors(idle, idleMax, load, slope);
	}

	public static FanZones BuildZones(FanProfileSpec spec, ScanAnchors a)
	{
		bool flag = a.DefPct > 0.0 && a.SlopeCPerPct <= -0.05 && !FanNotWorthIt(a.SlopeCPerPct, a.DefPct) && a.LoadC <= 79.5 && a.LoadC >= 58.0;
		FanKnee.Set? knee = a.Knee;
		FanKnee.Point? point;
		if (knee.HasValue)
		{
			FanKnee.Set valueOrDefault = knee.GetValueOrDefault();
			string key = spec.Key;
			FanKnee.Point value = ((!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt())) ? ((!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu())) ? valueOrDefault.Balanced : valueOrDefault.Cool) : valueOrDefault.Silent);
			point = value;
		}
		else
		{
			point = null;
		}
		FanKnee.Point? point2 = point;
		if (point2.HasValue)
		{
			flag = true;
		}
		double num = a.Knee?.Balanced.TempC ?? a.LoadC;
		double num2 = Math.Clamp(a.LoadC + spec.TargetOffsetC, 58.0, 79.0);
		double num3 = spec.CalmCapPct;
		double num4 = num2;
		if (point2.HasValue)
		{
			num2 = Math.Clamp(point2.GetValueOrDefault().TempC, 50.0, 79.0);
			num4 = num2;
			num3 = 100.0;
		}
		else if (flag)
		{
			string key2 = spec.Key;
			if (!(key2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()))
			{
				if (!(key2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()))
				{
					if (key2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu())
					{
						num2 = Math.Min(num2, a.LoadC - 2.0);
						num4 = num2;
						num3 = Math.Min(100.0, a.DefPct + 10.0);
					}
				}
				else
				{
					num4 = a.LoadC + spec.TargetOffsetC;
					num3 = Math.Min(spec.CalmCapPct, a.DefPct);
				}
			}
			else
			{
				num2 = Math.Clamp(a.LoadC, 50.0, 79.0);
				num4 = num2;
				num3 = spec.CalmCapPct;
			}
		}
		if (flag && spec.HasFanStop && a.IdleMaxC + 5.0 <= 66.0)
		{
			double num5 = Math.Min(Math.Max(num2, a.IdleMaxC + (double)((point2.HasValue && spec.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()) ? 11 : 7)), 79.0);
			num4 = Math.Max(num4, num5);
			num2 = num5;
		}
		double num6 = Math.Min(num2 + 12.0, 83.0);
		double num7 = Math.Min(num2 + 2.0, num6 - 2.0);
		bool flag2 = spec.HasFanStop;
		double num8 = num2 - (flag ? spec.StartOffsetMeasuredC : spec.StartOffsetC);
		if (flag && spec.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt())
		{
			num8 = Math.Max(num8, Math.Clamp(num, 50.0, 79.0) - 8.0);
		}
		if (flag && spec.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt())
		{
			num8 = Math.Max(num8, a.IdleMaxC + 9.0);
		}
		if (flag && spec.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt())
		{
			num8 = Math.Max(num8, Math.Min(num - 2.0, 60.0));
		}
		if (point2.HasValue && flag2 && a.Knee.Value.OwnC > 0.0)
		{
			num8 = Math.Min(num8, Math.Max(a.Knee.Value.OwnC - 2.0, (spec.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()) ? (a.IdleMaxC + 9.0) : double.MinValue));
		}
		double num9 = a.IdleMaxC + 5.0;
		if (flag2 && num8 < num9)
		{
			num8 = num9;
		}
		num8 = Math.Clamp(num8, 48.0, 66.0);
		if (flag2 && num8 < num9)
		{
			flag2 = false;
		}
		if (num8 > num7 - 4.0)
		{
			num8 = num7 - 4.0;
		}
		double num10 = num8 - spec.StopDeadbandC;
		if (flag && flag2)
		{
			num10 = Math.Max(num10, Math.Min(a.IdleMaxC + 1.0, num8 - 4.0));
		}
		int pminPct = spec.PminPct;
		if (flag)
		{
			double num11 = (double)spec.PminPct + (double)(spec.PholdPct - spec.PminPct) * (num2 - num8) / Math.Max(num7 - num8, 0.1);
			double num12;
			if (point2.HasValue)
			{
				FanKnee.Point valueOrDefault2 = point2.GetValueOrDefault();
				num12 = ((num2 > valueOrDefault2.TempC + 0.05) ? a.Knee.Value.Curve.FanFor(num2) : valueOrDefault2.Pct);
			}
			else
			{
				num12 = Math.Min(Need(num4), num3);
			}
			double num13 = num12;
			double num14 = ((spec.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() || (!a.DefSettled && !point2.HasValue)) ? Math.Max(0.0, num13 - num11) : (Math.Max(spec.PminPct, num13) - num11));
			if (spec.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() && !point2.HasValue)
			{
				num14 = Math.Min(num14, Math.Max(0.0, num3 - (double)spec.PholdPct));
			}
			if (Math.Abs(num14) > 0.05)
			{
				double num15 = Math.Min(100.0, num11 + num14);
				double num16 = Math.Min(100.0, (double)spec.PholdPct + num14);
				List<(double, double)> list = new List<(double, double)>(8);
				if (flag2)
				{
					double val = (double)(spec.PholdPct - spec.PminPct) / Math.Max(num7 - num8, 0.1);
					double item = Math.Max(spec.PminPct, num15 - Math.Max(val, 3.0) * (num2 - num8));
					list.Add((num8 - 0.1, 0.0));
					list.Add((num8, item));
				}
				else
				{
					double num17 = Math.Min(a.IdleC - 5.0, num8 - 0.2);
					double num18 = Math.Max(Math.Max(num8 - Math.Max(num14, 0.0) / 4.0, num8 - 4.0), num17 + 0.1);
					list.Add((num17, pminPct));
					if (num18 < num8)
					{
						list.Add((num18, pminPct));
					}
					list.Add((num8, Math.Min(100.0, Math.Max(pminPct, (double)spec.PminPct + num14))));
				}
				list.Add((num2, num15));
				list.Add((num7, num16));
				double num19 = (double)spec.PmaxPct + num14;
				int val2 = ((spec.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() && point2.HasValue) ? Math.Max(spec.PmaxPct - spec.PholdPct, Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()).PmaxPct - Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()).PholdPct) : (spec.PmaxPct - spec.PholdPct));
				if (num19 <= 100.0)
				{
					list.Add((num6, num19));
				}
				else if (num16 < 100.0)
				{
					list.Add((num7 + (100.0 - num16) * (num6 - num7) / (double)Math.Max(val2, 1), 100.0));
				}
				list.Add((85.0, 100.0));
				return new FanZones(num8, num10, num7, num6, pminPct, flag2, list.ToArray(), Measured: true);
			}
		}
		(double, double)[] points = (flag2 ? new(double, double)[5]
		{
			(num8 - 0.1, 0.0),
			(num8, pminPct),
			(num7, spec.PholdPct),
			(num6, spec.PmaxPct),
			(85.0, 100.0)
		} : new(double, double)[5]
		{
			(Math.Min(a.IdleC - 5.0, num8 - 0.1), pminPct),
			(num8, pminPct),
			(num7, spec.PholdPct),
			(num6, spec.PmaxPct),
			(85.0, 100.0)
		});
		return new FanZones(num8, num10, num7, num6, pminPct, flag2, points, flag);
		double Need(double t)
		{
			return a.DefPct + (t - a.LoadC) / a.SlopeCPerPct;
		}
	}

	internal static int OnDuty(FanZones z, double tempC, int minDuty)
	{
		int num = Math.Max(EvalCurve(z.Points, tempC), minDuty);
		if (!z.FanStop || tempC >= z.StartC)
		{
			return num;
		}
		for (int i = 0; i + 1 < z.Points.Length; i++)
		{
			var (num2, num3) = z.Points[i];
			if (!(num3 <= 0.0) && !(Math.Abs(num2 - z.StartC) > 1E-09))
			{
				(double t, double p) tuple2 = z.Points[i + 1];
				double item = tuple2.t;
				double item2 = tuple2.p;
				double num4 = Math.Max((item > num2) ? Math.Max(0.0, (item2 - num3) / (item - num2)) : 0.0, (num3 - (double)minDuty) / Math.Max(z.StartC - z.StopC, 0.5));
				return Math.Max(num, (int)Math.Round(Math.Max(0.0, num3 - num4 * (z.StartC - tempC))));
			}
		}
		return num;
	}

	public FanZones ZonesFor(string profile)
	{
		return FloorZones(LoopZones(profile), FloorDutyNow);
	}

	private FanZones LoopZones(string profile)
	{
		return BuildZones(Spec(profile), Anchors());
	}

	internal static FanZones FloorZones(FanZones z, int floor)
	{
		if (floor > z.MinPct)
		{
			return z with
			{
				MinPct = floor,
				Points = FloorPoints(z.Points, floor)
			};
		}
		return z;
	}

	internal static (double t, double p)[] FloorPoints((double t, double p)[] pts, int floor)
	{
		if (floor <= 0 || pts.Length == 0)
		{
			return pts;
		}
		List<(double, double)> list = new List<(double, double)>(pts.Length + 2);
		for (int i = 0; i < pts.Length; i++)
		{
			var (num, num2) = pts[i];
			if (num2 <= 0.0)
			{
				list.Add(pts[i]);
				continue;
			}
			if (i > 0)
			{
				var (num3, num4) = pts[i - 1];
				if (num4 > 0.0 && (num4 - (double)floor) * (num2 - (double)floor) < 0.0)
				{
					list.Add((num3 + (num - num3) * ((double)floor - num4) / (num2 - num4), floor));
				}
			}
			list.Add((num, Math.Max(num2, floor)));
		}
		return list.ToArray();
	}

	public static (double t, double p)[] BuildCurve(string profile, double idleC, double loadC)
	{
		return BuildZones(Spec(profile), SanitizeAnchors(idleC, idleC + 4.0, loadC, -0.18)).Points;
	}

	public static int ZoneOf(FanZones z, double tempC)
	{
		if (z.FanStop && tempC < z.StartC)
		{
			return 0;
		}
		if (tempC <= z.HoldEndC)
		{
			return 1;
		}
		if (!(tempC < 85.0))
		{
			return 3;
		}
		return 2;
	}

	public static int EvalCurve((double t, double p)[] curve, double tempC)
	{
		if (curve.Length == 0)
		{
			return 0;
		}
		if (tempC <= curve[0].t)
		{
			return (int)Math.Round(curve[0].p);
		}
		for (int i = 1; i < curve.Length; i++)
		{
			if (tempC <= curve[i].t)
			{
				(double t, double p) tuple = curve[i - 1];
				double item = tuple.t;
				double item2 = tuple.p;
				(double t, double p) tuple2 = curve[i];
				double item3 = tuple2.t;
				double item4 = tuple2.p;
				double num = ((item3 > item) ? ((tempC - item) / (item3 - item)) : 0.0);
				return (int)Math.Round(Math.Clamp(item2 + (item4 - item2) * num, 0.0, 100.0));
			}
		}
		return (int)Math.Round(curve[^1].p);
	}

	public (double tempC, int fanPct) PredictEquilibrium(string profile)
	{
		return PredictFor(_settings.Settings, profile, FloorDutyNow);
	}

	internal static (double tempC, int fanPct) PredictFor(AgentSettings s, string profile, int floor)
	{
		if (s.FanLoadTempC <= 0.0)
		{
			return (tempC: 0.0, fanPct: 0);
		}
		ScanAnchors a = AnchorsFrom(s);
		return PredictOn(defPct: (!(a.DefPct > 0.0)) ? ((s.FanDefaultPctAtLoad > 0.0) ? s.FanDefaultPctAtLoad : 55.0) : a.DefPct, z: FloorZones(BuildZones(Spec(profile), a), floor), a: a);
	}

	internal static (double tempC, int fanPct) PredictOn(FanZones z, ScanAnchors a, double defPct)
	{
		double load = a.LoadC;
		double slope = a.SlopeCPerPct;
		if (a.DefPct > 0.0 && z.FanStop && load <= z.StopC)
		{
			return (tempC: Math.Round(load), fanPct: (int)Math.Round(defPct));
		}
		double num = ((!z.FanStop) ? a.IdleC : ((a.DefPct > 0.0) ? z.StopC : z.StartC));
		double num2 = 90.0;
		if (num - Model(Duty(num)) >= 0.0)
		{
			return (tempC: Math.Round(num), fanPct: Duty(num));
		}
		for (int i = 0; i < 60; i++)
		{
			double num3 = (num + num2) / 2.0;
			if (num3 - Model(Duty(num3)) > 0.0)
			{
				num2 = num3;
			}
			else
			{
				num = num3;
			}
		}
		double num4 = (num + num2) / 2.0;
		return (tempC: Math.Round(num4), fanPct: Math.Clamp(Duty(num4), 0, 100));
		int Duty(double t)
		{
			return OnDuty(z, t, z.MinPct);
		}
		double Model(double pct)
		{
			FanKnee.Set? knee = a.Knee;
			if (!knee.HasValue)
			{
				return Math.Clamp(load + slope * (pct - defPct), a.IdleC, 90.0);
			}
			return Math.Clamp(knee.GetValueOrDefault().Curve.T(pct), a.IdleC, 90.0);
		}
	}

	private async Task<float?> SampleTempAsync(CancellationToken ct)
	{
		_health.KickGpuSensors(600);
		await Task.Delay(500, ct).ConfigureAwait(continueOnCapturedContext: false);
		return _health.LastGpuTempC;
	}

	private async Task<(float? TempC, long AtMs)> SampleTempAtAsync(CancellationToken ct)
	{
		_health.KickGpuSensors(600);
		await Task.Delay(500, ct).ConfigureAwait(continueOnCapturedContext: false);
		return _health.LastGpuTempSample;
	}

	private async Task RetireOnSensorLossAsync(CancellationToken ct)
	{
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXb());
		try
		{
			await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
		}
		_lastSentPct = -1;
		LiveTargetPct = null;
		lock (_gate)
		{
			CancellationTokenSource loopCts = _loopCts;
			if (loopCts != null && loopCts.Token == ct)
			{
				string loopProfile = _loopProfile;
				try
				{
					loopCts.Cancel();
				}
				catch
				{
				}
				loopCts.Dispose();
				_loopCts = null;
				_loopTask = null;
				_loopProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				_loopProfileRaw = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfB() + loopProfile + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXC());
			}
		}
	}

	private FanScanRules.ProbeEnd? ScanCutNow(double edgeC)
	{
		return FanScanRules.CutOf(edgeC, _health.LastGpuThermalMaxC, ScanAbortEdgeC, 110);
	}

	private string? ScanAbortReason(double edgeC)
	{
		switch (ScanCutNow(edgeC))
		{
		case FanScanRules.ProbeEnd.Edge:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 1);
			defaultInterpolatedStringHandler2.AppendFormatted(edgeC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		case FanScanRules.ProbeEnd.Hotspot:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFt());
			defaultInterpolatedStringHandler.AppendFormatted(_health.LastGpuThermalMaxC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		default:
			return null;
		}
	}

	private async Task<(double temp, double fanPct, double maxTemp)> SoakAsync(int holdMs, CancellationToken ct)
	{
		long end = Environment.TickCount64 + holdMs;
		double lastTemp = 0.0;
		double lastFan = 0.0;
		double maxTemp = 0.0;
		double tempSum = 0.0;
		int i = 0;
		while (Environment.TickCount64 < end && !ct.IsCancellationRequested)
		{
			float? num = await SampleTempAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
			float? lastGpuFanPct = _health.LastGpuFanPct;
			if (num.HasValue)
			{
				float valueOrDefault = num.GetValueOrDefault();
				lastTemp = valueOrDefault;
				tempSum += (double)valueOrDefault;
				i++;
				if ((double)valueOrDefault > maxTemp)
				{
					maxTemp = valueOrDefault;
				}
			}
			if (lastGpuFanPct.HasValue)
			{
				float valueOrDefault2 = lastGpuFanPct.GetValueOrDefault();
				lastFan = valueOrDefault2;
			}
			string text = ScanAbortReason(lastTemp);
			if (text != null)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZi() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZJ());
				break;
			}
		}
		return (temp: Math.Max((i > 0) ? (tempSum / (double)i) : lastTemp, lastTemp), fanPct: lastFan, maxTemp: maxTemp);
	}

	private async Task<FanScanRules.SettleEnd> SettleBeforeProbeAsync(int pct, CancellationToken ct, string? what = null, bool junctionCut = false)
	{
		long t0 = Environment.TickCount64;
		double last = 0.0;
		long seenAt = -1L;
		List<FanScanRules.SettleSample> samples = new List<FanScanRules.SettleSample>();
		FanScanRules.SettleEnd? settleEnd = null;
		long num = 0L;
		while (!ct.IsCancellationRequested)
		{
			var (num2, num3) = await SampleTempAtAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
			RecSample(num2);
			num = Environment.TickCount64 - t0;
			bool fresh = num2.HasValue && num3 != seenAt;
			seenAt = num3;
			if (num2.HasValue)
			{
				float valueOrDefault = num2.GetValueOrDefault();
				last = valueOrDefault;
			}
			samples.Add(new FanScanRules.SettleSample(num, num2, _health.LastGpuThermalMaxC, fresh));
			settleEnd = FanScanRules.SettleVerdict(samples, num, 30000, ScanAbortEdgeC, 110, junctionCut, 3);
			if (settleEnd.HasValue)
			{
				break;
			}
		}
		if (settleEnd.HasValue)
		{
			FanScanRules.SettleEnd valueOrDefault2 = settleEnd.GetValueOrDefault();
			if (num > 1500 || valueOrDefault2 != 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyV());
				string text = what;
				if (text == null)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(11, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxJ());
					defaultInterpolatedStringHandler2.AppendFormatted(pct);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYm());
					text = defaultInterpolatedStringHandler2.ToStringAndClear();
				}
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
				defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIg());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgd());
				defaultInterpolatedStringHandler.AppendFormatted(last, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyv());
				defaultInterpolatedStringHandler.AppendFormatted(ScanAbortEdgeC);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyW());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2.ToString().ToLowerInvariant());
				string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
				string text3;
				if (valueOrDefault2 != FanScanRules.SettleEnd.HotspotStuck)
				{
					text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyw());
					defaultInterpolatedStringHandler.AppendFormatted(_health.LastGpuThermalMaxC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyX());
					text3 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				LogService.Info(text2 + text3);
			}
			if (_rec != null)
			{
				ScanRecorder? rec = _rec;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(8, 1);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyx());
				defaultInterpolatedStringHandler3.AppendFormatted(pct);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				LogService.Info(rec.Flush(defaultInterpolatedStringHandler3.ToStringAndClear(), pct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyY() + valueOrDefault2.ToString().ToLowerInvariant()));
			}
			return valueOrDefault2;
		}
		return FanScanRules.SettleEnd.Stuck;
	}

	internal static bool ProbePinResendDue(long nowMs, long? lastSendMs)
	{
		if (lastSendMs.HasValue)
		{
			long valueOrDefault = lastSendMs.GetValueOrDefault();
			return nowMs - valueOrDefault >= ProbePinResendMs;
		}
		return true;
	}

	internal static async Task<(long? LastSendMs, bool? Sent)> KeepProbePinAsync(int pinPct, long nowMs, long? lastSendMs, Func<int, Task<bool>> send)
	{
		if (!ProbePinResendDue(nowMs, lastSendMs))
		{
			return (LastSendMs: lastSendMs, Sent: null);
		}
		bool value;
		try
		{
			value = await send(pinPct).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
			value = false;
		}
		return (LastSendMs: nowMs, Sent: value);
	}

	internal static bool? ProbeFanHeld(int commandedPct, IReadOnlyList<(long AtMs, double Pct)> fan)
	{
		bool flag = false;
		long? num = null;
		foreach (var (num2, num3) in fan)
		{
			if (num2 < 10000)
			{
				continue;
			}
			flag = true;
			if (Math.Abs(num3 - (double)commandedPct) <= 10.0)
			{
				num = null;
				continue;
			}
			long valueOrDefault = num.GetValueOrDefault();
			if (!num.HasValue)
			{
				valueOrDefault = num2;
				num = valueOrDefault;
			}
			if (num2 - num.Value < 5000)
			{
				continue;
			}
			return false;
		}
		if (!flag)
		{
			return null;
		}
		return true;
	}

	internal static bool? ProbeFanHeldOnPath(bool helperPin, int commandedPct, IReadOnlyList<(long AtMs, double Pct)> fan)
	{
		if (!helperPin)
		{
			return null;
		}
		if (NvManualHoldActive)
		{
			return true;
		}
		return ProbeFanHeld(commandedPct, fan);
	}

	internal static bool NvManualHoldActive;

	internal static double TempAt30FromLowProbe(double tLow, int lowPct, double slope)
	{
		return tLow + slope * (double)(30 - lowPct);
	}

	internal static double CapTargetToRange(double target, double min, double max)
	{
		if (!(target <= 0.0) && !(min <= 0.0))
		{
			return Math.Min(target, Math.Max(min, max));
		}
		return target;
	}

	internal static int FloorDuty(int learnedMinDuty, int scanMinSpinPct)
	{
		return Math.Max(learnedMinDuty, scanMinSpinPct);
	}

	internal static string ScanTuneState(bool? held, bool? onCard)
	{
		if (held.HasValue)
		{
			if (held.GetValueOrDefault())
			{
				if (onCard.GetValueOrDefault())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSY();
				}
				return (onCard == false) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSZ();
			}
			if (onCard == false)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSz();
			}
			return onCard.GetValueOrDefault() ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.csA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.csa();
		}
		if (onCard.GetValueOrDefault())
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSw();
		}
		return (onCard == false) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSx();
	}

	internal static string ScanTuneAdminText(string tuneState)
	{
		if (!(tuneState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSY()))
		{
			if (!(tuneState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSz()))
			{
				if (!(tuneState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSy()))
				{
					if (!(tuneState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSZ()))
					{
						if (!(tuneState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.csA()))
						{
							if (tuneState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.csa())
							{
								return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFw();
							}
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
						}
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFW();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFv();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFV();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFu();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFU();
	}

	private void RecSample(double? t)
	{
		if (_rec == null)
		{
			return;
		}
		try
		{
			_rec.Add(t, _health.LastGpuHotspotC, FanSensorNow(), _health.LastGpuFanPct, _health.LastGpuFanRpm, _health.LastGpuPowerW);
		}
		catch
		{
		}
	}

	private async Task<(double eq, double last, double fanPct, bool aborted, FanScanRules.ProbeEnd ended)> SoakToEqAsync(int holdMs, string label, CancellationToken ct, int? pinPct = null, List<(long AtMs, double Pct)>? fanTrace = null, ProbeStallWatch? stallWatch = null)
	{
		long end = Environment.TickCount64 + holdMs;
		long soakStart = end - holdMs;
		long earlyFrom = soakStart + Math.Min(holdMs, 30000);
		List<double> samples = new List<double>();
		double lastFan = 0.0;
		double lastTemp = 0.0;
		bool hitSafety = false;
		FanScanRules.ProbeEnd ended = FanScanRules.ProbeEnd.Clean;
		int overCut = 0;
		long? overSince = null;
		long seenAt = -1L;
		int blind = 0;
		long? lastPinSendMs = null;
		bool pinResendWarned = false;
		DefaultInterpolatedStringHandler handler;
		while (Environment.TickCount64 < end && !ct.IsCancellationRequested)
		{
			if (pinPct.HasValue)
			{
				(long?, bool?) obj = await KeepProbePinAsync(pinPct.Value, Environment.TickCount64, lastPinSendMs, FanSetAsync).ConfigureAwait(continueOnCapturedContext: false);
				long? item = obj.Item1;
				bool? item2 = obj.Item2;
				lastPinSendMs = item;
				if (item2 == false && !pinResendWarned)
				{
					pinResendWarned = true;
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZk() + label + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZL());
				}
			}
			(float?, long) obj2 = await SampleTempAtAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
			float? item3 = obj2.Item1;
			long item4 = obj2.Item2;
			bool fresh = item3.HasValue && item4 != seenAt;
			seenAt = item4;
			float? lastGpuFanPct = _health.LastGpuFanPct;
			if (lastGpuFanPct.HasValue)
			{
				float valueOrDefault = lastGpuFanPct.GetValueOrDefault();
				lastFan = valueOrDefault;
			}
			double? num = FanSensorNow();
			if (num.HasValue)
			{
				double valueOrDefault2 = num.GetValueOrDefault();
				fanTrace?.Add((Environment.TickCount64 - soakStart, valueOrDefault2));
			}
			RecSample(item3);
			if (item3.HasValue)
			{
				float valueOrDefault3 = item3.GetValueOrDefault();
				lastTemp = valueOrDefault3;
				samples.Add(valueOrDefault3);
				blind = 0;
			}
			else
			{
				blind++;
			}
			string text = ScanAbortReason(lastTemp);
			if (text != null)
			{
				long tickCount = Environment.TickCount64;
				overSince.GetValueOrDefault();
				if (!overSince.HasValue)
				{
					long value = tickCount;
					overSince = value;
				}
				overCut = FanScanRules.ConfirmRun(overCut, over: true, fresh);
				if (FanScanRules.CutConfirmed(overCut, tickCount - overSince.Value))
				{
					handler = new DefaultInterpolatedStringHandler(50, 2);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZk());
					handler.AppendFormatted(label);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZl());
					handler.AppendFormatted(text);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZJ());
					LogService.Warn(handler.ToStringAndClear());
					hitSafety = true;
					ended = ScanCutNow(lastTemp).GetValueOrDefault(FanScanRules.ProbeEnd.Edge);
					break;
				}
			}
			else
			{
				overCut = 0;
				overSince = null;
			}
			if (blind >= 3)
			{
				handler = new DefaultInterpolatedStringHandler(119, 2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZk());
				handler.AppendFormatted(label);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZM());
				handler.AppendFormatted(blind);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZm());
				LogService.Warn(handler.ToStringAndClear());
				hitSafety = true;
				ended = FanScanRules.ProbeEnd.Blind;
				break;
			}
			// A pinned-speed phase that has already settled does not need the
			// full fixed window; the flatness/slope thresholds keep accuracy.
			if (pinPct.HasValue && Environment.TickCount64 >= earlyFrom && FanScanSampling.Settled(samples))
			{
				LogService.Info("FanScan: " + label + " settled early after " + samples.Count + " samples");
				break;
			}
			if (stallWatch != null)
			{
				stallWatch.Add(Environment.TickCount64 - soakStart, _health.LastGpuFanPct, _health.LastGpuFanRpm);
				if (stallWatch.Stalled)
				{
					handler = new DefaultInterpolatedStringHandler(84, 2);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZk());
					handler.AppendFormatted(label);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZN());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
					handler.AppendFormatted(stallWatch.Describe());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZn());
					LogService.Warn(handler.ToStringAndClear());
					break;
				}
			}
		}
		if (_rec != null)
		{
			ScanRecorder? rec = _rec;
			int? pin = pinPct;
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			handler = new DefaultInterpolatedStringHandler(17, 3, invariantCulture);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZO());
			handler.AppendFormatted(hitSafety ? lastTemp : ExtrapolateEquilibrium(samples, lastTemp), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZo());
			handler.AppendFormatted(lastTemp, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZP());
			handler.AppendFormatted(hitSafety ? 1 : 0);
			LogService.Info(rec.Flush(label, pin, string.Create(invariantCulture, ref handler) + (hitSafety ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZp() + CutCode(ended)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())));
		}
		if (hitSafety)
		{
			return (eq: lastTemp, last: lastTemp, fanPct: lastFan, aborted: true, ended: ended);
		}
		return (eq: ExtrapolateEquilibrium(samples, lastTemp), last: lastTemp, fanPct: lastFan, aborted: false, ended: ended);
	}

	private void RecLo(int lowPct, double tLow, double tLowLast, List<string> cuts)
	{
		ScanRecorder rec = _rec;
		if (rec != null)
		{
			string key = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFX();
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(2, 4, invariantCulture);
			handler.AppendFormatted(lowPct);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			handler.AppendFormatted(tLow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			handler.AppendFormatted(tLowLast, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			handler.AppendFormatted((cuts.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFx() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), cuts)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rec.Set(key, string.Create(invariantCulture, ref handler));
		}
	}

	internal static string CutCode(FanScanRules.ProbeEnd e)
	{
		return e switch
		{
			FanScanRules.ProbeEnd.Edge => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baD(), 
			FanScanRules.ProbeEnd.Hotspot => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bT(), 
			FanScanRules.ProbeEnd.Blind => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJw(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 
		};
	}

	private async Task<bool> SoakCardAloneAsync(List<(long AtMs, double TempC, double? FanPct)> trace, long origin, double fanPerPin, IProgress<int> progress, CancellationToken ct)
	{
		long t0 = Environment.TickCount64;
		int blind = 0;
		int overCut = 0;
		long? overSince = null;
		long seenAt = -1L;
		double lastTemp = 0.0;
		int shown = -1;
		while (!ct.IsCancellationRequested && Environment.TickCount64 - t0 < 60000)
		{
			if (FanScanRules.CardAloneSettled(trace, Environment.TickCount64 - origin, fanPerPin))
			{
				return true;
			}
			int num = 86 + (int)((double)(4 * (Environment.TickCount64 - t0)) / 60000.0);
			if (num != shown)
			{
				shown = num;
				progress.Report(Math.Min(89, num));
			}
			(float?, long) obj = await SampleTempAtAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
			float? item = obj.Item1;
			long item2 = obj.Item2;
			bool fresh = item.HasValue && item2 != seenAt;
			seenAt = item2;
			RecSample(item);
			if (item.HasValue)
			{
				float valueOrDefault = item.GetValueOrDefault();
				blind = 0;
				lastTemp = valueOrDefault;
				trace.Add((Environment.TickCount64 - origin, valueOrDefault, FanSensorNow()));
			}
			else
			{
				blind++;
			}
			string text = ScanAbortReason(lastTemp);
			if (text != null)
			{
				long tickCount = Environment.TickCount64;
				overSince.GetValueOrDefault();
				if (!overSince.HasValue)
				{
					long value = tickCount;
					overSince = value;
				}
				overCut = FanScanRules.ConfirmRun(overCut, over: true, fresh);
				if (FanScanRules.CutConfirmed(overCut, tickCount - overSince.Value))
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZj() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZK());
					break;
				}
			}
			else
			{
				overCut = 0;
				overSince = null;
			}
			if (blind >= 3)
			{
				break;
			}
		}
		return FanScanRules.CardAloneSettled(trace, Environment.TickCount64 - origin, fanPerPin);
	}

	private static double? ProbeSensorMedian(List<(long AtMs, double Pct)> fan)
	{
		List<double> list = (from x in fan
			where x.AtMs >= 10000
			select x.Pct into x
			orderby x
			select x).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		return (list.Count % 2 == 1) ? list[list.Count / 2] : ((list[list.Count / 2 - 1] + list[list.Count / 2]) / 2.0);
	}

	public static double ExtrapolateEquilibrium(List<double> s, double fallback)
	{
		if (s.Count < 16)
		{
			if (s.Count <= 0)
			{
				return fallback;
			}
			return s[s.Count - 1];
		}
		int count = s.Count;
		double[] array = new double[count];
		for (int i = 0; i < count; i++)
		{
			int num = Math.Max(0, i - 6);
			int num2 = Math.Min(count - 1, i + 6);
			double num3 = 0.0;
			for (int j = num; j <= num2; j++)
			{
				num3 += s[j];
			}
			array[i] = num3 / (double)(num2 - num + 1);
		}
		double num4 = array[^1];
		if (array.Max() - array.Min() < 1.2)
		{
			return num4;
		}
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		int num9 = 0;
		for (int k = 13; k < count - 6 - 7; k++)
		{
			double num10 = array[k];
			double num11 = (array[k + 7] - array[k - 7]) / 14.0;
			num5 += num10;
			num6 += num11;
			num7 += num10 * num10;
			num8 += num10 * num11;
			num9++;
		}
		if (num9 < 6)
		{
			return num4;
		}
		double num12 = (double)num9 * num7 - num5 * num5;
		if (Math.Abs(num12) < 1E-09)
		{
			return num4;
		}
		double num13 = ((double)num9 * num8 - num5 * num6) / num12;
		double num14 = (num6 - num13 * num5) / (double)num9;
		if (num13 > -0.0001)
		{
			return num4;
		}
		double num15 = (0.0 - num14) / num13;
		if (double.IsNaN(num15) || double.IsInfinity(num15))
		{
			return num4;
		}
		bool flag = array[^1] > array[0];
		if (flag && num15 < num4)
		{
			return num4;
		}
		if (!flag && num15 > num4)
		{
			return num4;
		}
		return Math.Clamp(num15, num4 - 4.0, num4 + 4.0);
	}

	public async Task<bool> RunScanAsync(IProgress<int> progress, CancellationToken ct, string tuneState = "none")
	{
		string text = GpuTuneService.IdentityBlockReason();
		if (text != null)
		{
			LastAbortReason = text;
			LastAbortKind = FanScanRules.AbortKind.None;
			LastScanDiagJson = null;
			return false;
		}
		if (RuntimeStatus.TuneRunning || RuntimeStatus.BenchmarkRunning)
		{
			LastAbortReason = "یک عملیات تیونینگ دیگر در حال اجراست؛ اول آن را تمام کن.";
			LastAbortKind = FanScanRules.AbortKind.Unexpected;
			LastScanDiagJson = null;
			return false;
		}
		if (!ControlSupported)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXc() + (AmdFanUnsafe ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXD()));
			return false;
		}
		RunMarkerService.SetPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXE());
		LastAbortReason = null;
		LastAbortKind = FanScanRules.AbortKind.None;
		LastScanDiagJson = null;
		bool flag = AmdFan;
		if (flag)
		{
			flag = !(await Task.Run(() => AmdGpuService.CanWrite(force: true)).ConfigureAwait(continueOnCapturedContext: false));
		}
		if (flag)
		{
			LastAbortReason = AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXe();
			LastAbortKind = FanScanRules.AbortKind.DriverRefused;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXF() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return false;
		}
		_scanning = true;
		EnterScanOwnership();
		GpuLiveJournal.NoteRun(start: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzm());
		_rec = new ScanRecorder();
		_rec.Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk());
		_rec.Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _rec.Run);
		_rec.Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biv(), AmdFan ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dX());
		_rec.Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.csE(), tuneState);
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(32, 5);
		handler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWq());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWR());
		handler.AppendFormatted(_rec.Run);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXf());
		handler.AppendFormatted(AmdFan ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXg() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXG());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWU());
		handler.AppendFormatted(AmdFan ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXH());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXh());
		handler.AppendFormatted(tuneState);
		LogService.Info(handler.ToStringAndClear());
		RuntimeStatus.BenchmarkRunning = true;
		StopLoopInternal(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXI());
		FanScanLoadSession loadSession = null;
		bool result;
		try
		{
			_ = 0;
			try
			{
				progress.Report(2);
				bool fanProbe = await FanSetAsync(50).ConfigureAwait(continueOnCapturedContext: false);
				await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
				if (!fanProbe)
				{
					LastAbortReason = (AmdFan ? (AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXJ()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXi());
					LastAbortKind = FanScanRules.AbortKind.DriverRefused;
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXj() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					result = false;
				}
				else
				{
					progress.Report(3);
					await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
					var (idleTemp, _, idleMax) = await SoakAsync(8000, ct).ConfigureAwait(continueOnCapturedContext: false);
					if (idleTemp <= 0.0)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXK());
						LastAbortReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXk();
						LastAbortKind = FanScanRules.AbortKind.SensorUnreadable;
						result = false;
					}
					else
					{
						progress.Report(8);
						loadSession = new FanScanLoadSession(ct, (CancellationToken loadTok) => Task.Run(delegate
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(11, 1);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwf());
							defaultInterpolatedStringHandler2.AppendFormatted(1020);
							return WorkerRunner.RunEx(defaultInterpolatedStringHandler2.ToStringAndClear(), 1040000, loadTok, dieWithApp: true);
						}, loadTok), (CancellationToken loadTok) => Task.Run(delegate
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doY());
							defaultInterpolatedStringHandler.AppendFormatted(1020);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwG());
							return WorkerRunner.RunEx(defaultInterpolatedStringHandler.ToStringAndClear(), 1040000, loadTok, dieWithApp: true);
						}, loadTok), async delegate
						{
							await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
						});
						Task<WorkerRunner.WorkerResult> loadTask = loadSession.Graphics;
						Task<WorkerRunner.WorkerResult> vramTask = loadSession.Memory;
						int levelSec = 6;
						long rampUntil = Environment.TickCount64 + (levelSec * 2 + 3) * 1000;
						double bs0 = 0.0;
						while (true)
						{
							if (Environment.TickCount64 < rampUntil)
							{
								ct.ThrowIfCancellationRequested();
								MeasurementFailure startupFailure = loadSession.StartupFailure;
								if (startupFailure.Present)
								{
									LastAbortKind = FanScanRules.AbortKind.LoadDidNotLand;
									LastAbortReason = GpuTuneService.MeasurementStopText(startupFailure);
									LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXL() + startupFailure.Key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXl());
									result = false;
									break;
								}
								await Task.Delay(100, ct).ConfigureAwait(continueOnCapturedContext: false);
								continue;
							}
							double p3 = (await SamplePowerAsync((levelSec - 2) * 1000, ct).ConfigureAwait(continueOnCapturedContext: false)).Item1;
							progress.Report(22);
							await Task.Delay(1500, ct).ConfigureAwait(continueOnCapturedContext: false);
							(double, int?, bool) tuple2 = await SamplePowerAsync(9000, ct).ConfigureAwait(continueOnCapturedContext: false);
							double p4 = tuple2.Item1;
							int? item = tuple2.Item2;
							bool item2 = tuple2.Item3;
							double valueOrDefault = ReadPowerLimitW().GetValueOrDefault();
							double powerPct = ((valueOrDefault > 0.0 && p4 > 0.0) ? (p4 / valueOrDefault * 100.0) : 0.0);
							double valueOrDefault2 = NvmlQuery.PowerDefaultLimitW().GetValueOrDefault(valueOrDefault);
							double num = ((valueOrDefault2 > 0.0 && p4 > 0.0) ? (p4 / valueOrDefault2 * 100.0) : 0.0);
							flag = ((!item.HasValue || item.GetValueOrDefault() >= 90) ? true : false);
							bool num2 = flag;
							bool? flag2 = ((!item2) ? null : new bool?(p4 > 0.0 && (p3 <= 0.0 || p4 >= p3 * 0.9)));
							bool flag3 = num2 && flag2 != false;
							bool saturated = flag2.GetValueOrDefault() && valueOrDefault2 > 0.0 && (num >= 85.0 || (p3 > 0.0 && p4 > 0.0 && (p4 - p3) / p3 < 0.02));
							bool flag4 = (loadTask?.IsCompleted ?? false) && !loadTask.Result.Ok;
							bool flag5 = (vramTask?.IsCompleted ?? false) && !vramTask.Result.Ok;
							if (flag4 || flag5)
							{
								LastAbortKind = FanScanRules.AbortKind.LoadDidNotLand;
								GpuFanCurveService gpuFanCurveService = this;
								string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXM();
								handler = new DefaultInterpolatedStringHandler(12, 3);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
								handler.AppendFormatted(flag4 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXm() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
								handler.AppendFormatted((flag4 && flag5) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
								handler.AppendFormatted(flag5 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXN() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXn());
								gpuFanCurveService.LastAbortReason = text2 + handler.ToStringAndClear();
								MeasurementFailure failure = ((!flag4 || !loadTask.Result.Failure.Present) ? (flag5 ? vramTask.Result.Failure : default(MeasurementFailure)) : loadTask.Result.Failure);
								if (failure.Present)
								{
									LastAbortReason = GpuTuneService.MeasurementStopText(failure);
								}
								handler = new DefaultInterpolatedStringHandler(78, 2);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXO());
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXo());
								handler.AppendFormatted(flag4 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNE());
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXp());
								handler.AppendFormatted(flag5 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNE());
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
								LogService.Warn(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXQ());
								result = false;
								break;
							}
							string value = ((!flag3) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCX() : ((!saturated) ? ((!flag2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCT()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCu()));
							handler = new DefaultInterpolatedStringHandler(81, 7);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXR());
							string value2;
							DefaultInterpolatedStringHandler handler2;
							if (!item2)
							{
								value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
							}
							else
							{
								handler2 = new DefaultInterpolatedStringHandler(1, 1);
								handler2.AppendFormatted(p3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
								handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
								value2 = handler2.ToStringAndClear();
							}
							handler.AppendFormatted(value2);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXr());
							string value3;
							if (!item2)
							{
								value3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXS();
							}
							else
							{
								handler2 = new DefaultInterpolatedStringHandler(1, 1);
								handler2.AppendFormatted(p4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
								handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
								value3 = handler2.ToStringAndClear();
							}
							handler.AppendFormatted(value3);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXs());
							handler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPr());
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arH());
							handler.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efR());
							handler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXT());
							handler.AppendFormatted(item);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIt());
							handler.AppendFormatted(value);
							LogService.Info(handler.ToStringAndClear());
							ScanRecorder rec = _rec;
							if (rec != null)
							{
								string key = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dev();
								IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
								IFormatProvider provider = invariantCulture;
								handler = new DefaultInterpolatedStringHandler(7, 3, invariantCulture);
								string value4;
								if (!item2)
								{
									value4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw();
								}
								else
								{
									handler2 = new DefaultInterpolatedStringHandler(0, 1);
									handler2.AppendFormatted(p4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
									value4 = handler2.ToStringAndClear();
								}
								handler.AppendFormatted(value4);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPr());
								handler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXt());
								handler.AppendFormatted(value);
								rec.Set(key, string.Create(provider, ref handler));
							}
							if (!flag3)
							{
								LastAbortReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXU();
								LastAbortKind = FanScanRules.AbortKind.LoadDidNotLand;
								string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXu();
								handler = new DefaultInterpolatedStringHandler(16, 3);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXV());
								handler.AppendFormatted(item);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXv());
								handler.AppendFormatted(p3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXW());
								handler.AppendFormatted(p4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
								LogService.Warn(text3 + handler.ToStringAndClear());
								result = false;
								break;
							}
							progress.Report(38);
							await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
							List<(long AtMs, double Pct)> baseFan = new List<(long, double)>();
							(double, double, double, bool, FanScanRules.ProbeEnd) tuple3 = await SoakToEqAsync(25000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXw(), ct, null, baseFan).ConfigureAwait(continueOnCapturedContext: false);
							double loadTemp = tuple3.Item1;
							double defPct = tuple3.Item3;
							bool item3 = tuple3.Item4;
							FanScanRules.ProbeEnd item4 = tuple3.Item5;
							float? lastGpuThermalMaxC = _health.LastGpuThermalMaxC;
							ScanRecorder rec2 = _rec;
							if (rec2 != null)
							{
								string key2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXX();
								IFormatProvider invariantCulture2 = CultureInfo.InvariantCulture;
								IFormatProvider provider2 = invariantCulture2;
								handler = new DefaultInterpolatedStringHandler(1, 2, invariantCulture2);
								handler.AppendFormatted(loadTemp, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
								handler.AppendFormatted(defPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
								rec2.Set(key2, string.Create(provider2, ref handler));
							}
							if (lastGpuThermalMaxC.HasValue)
							{
								float valueOrDefault3 = lastGpuThermalMaxC.GetValueOrDefault();
								ScanRecorder rec3 = _rec;
								if (rec3 != null)
								{
									string key3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXx();
									IFormatProvider invariantCulture3 = CultureInfo.InvariantCulture;
									IFormatProvider provider3 = invariantCulture3;
									handler = new DefaultInterpolatedStringHandler(0, 1, invariantCulture3);
									handler.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
									rec3.Set(key3, string.Create(provider3, ref handler));
								}
							}
							float? baseJunction = _health.LastGpuHotspotC;
							double? baseSensor = TailMedian(baseFan, 10000L);
							if (item3)
							{
								(LastAbortKind, LastAbortReason) = item4 switch
								{
									FanScanRules.ProbeEnd.Blind => (FanScanRules.AbortKind.SensorDropped, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXY()), 
									FanScanRules.ProbeEnd.Hotspot => (FanScanRules.AbortKind.HotspotAtLimit, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXy()), 
									_ => (FanScanRules.AbortKind.CardTooHot, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXZ()), 
								};
								LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXz() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
								result = false;
								break;
							}
							progress.Report(52);
							handler = new DefaultInterpolatedStringHandler(88, 5);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxA());
							handler.AppendFormatted(loadTemp, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxa());
							handler.AppendFormatted(defPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUq());
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxB());
							float? lastGpuThermalMaxC2 = _health.LastGpuThermalMaxC;
							string value5;
							if (lastGpuThermalMaxC2.HasValue)
							{
								float valueOrDefault4 = lastGpuThermalMaxC2.GetValueOrDefault();
								handler2 = new DefaultInterpolatedStringHandler(2, 1);
								handler2.AppendFormatted(valueOrDefault4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
								handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
								value5 = handler2.ToStringAndClear();
							}
							else
							{
								value5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cq();
							}
							handler.AppendFormatted(value5);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMk());
							handler.AppendFormatted(ScanAbortEdgeC);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxb());
							handler.AppendFormatted((double)ScanAbortEdgeC - loadTemp, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAb());
							LogService.Info(handler.ToStringAndClear());
							double? baselineFanPct = defPct;
							int scanAbortEdgeC = ScanAbortEdgeC;
							double? hotspotHeadroomC;
							if (lastGpuThermalMaxC.HasValue)
							{
								float valueOrDefault5 = lastGpuThermalMaxC.GetValueOrDefault();
								hotspotHeadroomC = 110f - valueOrDefault5;
							}
							else
							{
								hotspotHeadroomC = null;
							}
							(int, int)? tuple5 = FanScanRules.ProbePair(loadTemp, baselineFanPct, scanAbortEdgeC, hotspotHeadroomC);
							if (tuple5.HasValue)
							{
								var (lowPct, highPct) = tuple5.GetValueOrDefault();
								if (lowPct != 30 || highPct != 90)
								{
									string text6;
									if (!((double)ScanAbortEdgeC - loadTemp < 8.0))
									{
										handler = new DefaultInterpolatedStringHandler(50, 2);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxF());
										handler.AppendFormatted(defPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxf());
										handler.AppendFormatted((double)ScanAbortEdgeC - loadTemp, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
										string text4 = handler.ToStringAndClear();
										string text5;
										if (lastGpuThermalMaxC.HasValue)
										{
											float valueOrDefault6 = lastGpuThermalMaxC.GetValueOrDefault();
											handler = new DefaultInterpolatedStringHandler(22, 1);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxG());
											handler.AppendFormatted(110f - valueOrDefault6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAb());
											text5 = handler.ToStringAndClear();
										}
										else
										{
											text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
										}
										text6 = text4 + text5;
									}
									else
									{
										handler = new DefaultInterpolatedStringHandler(19, 1);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxg());
										handler.AppendFormatted((double)ScanAbortEdgeC - loadTemp, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAb());
										text6 = handler.ToStringAndClear();
									}
									string value6 = text6;
									handler = new DefaultInterpolatedStringHandler(61, 3);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwH());
									handler.AppendFormatted(value6);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxH());
									handler.AppendFormatted(lowPct);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjK());
									handler.AppendFormatted(highPct);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxh());
									LogService.Info(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxI());
								}
								if (!(await FanSetAsync(lowPct).ConfigureAwait(continueOnCapturedContext: false)))
								{
									LastAbortReason = (AmdFan ? (AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXJ()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXi());
									LastAbortKind = FanScanRules.AbortKind.DriverRefused;
									LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxi() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
									result = false;
									break;
								}
								List<(long AtMs, double Pct)> lowFan = new List<(long, double)>();
								ProbeStallWatch stall = new ProbeStallWatch(!AmdFan);
								int stallStepUps = 0;
								int ceilingSteps = 0;
								List<(int Pct, bool Stalled, bool Spun)> lowAttempts = new List<(int, bool, bool)>();
								List<string> cuts = new List<string>();
								int? edgeTripMaxPct = null;
								while (true)
								{
									long lowStartMs2 = Environment.TickCount64;
									GpuFanCurveService gpuFanCurveService2 = this;
									handler = new DefaultInterpolatedStringHandler(5, 1);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwo());
									handler.AppendFormatted(lowPct);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
									var (tLow, tLowLast, fLowLast, abortedLow, lowEnd) = await gpuFanCurveService2.SoakToEqAsync(80000, handler.ToStringAndClear(), ct, lowPct, lowFan, stall).ConfigureAwait(continueOnCapturedContext: false);
									ct.ThrowIfCancellationRequested();
									lowAttempts.Add((lowPct, stall.Stalled, stall.Spun));
									RecLo(lowPct, tLow, tLowLast, cuts);
									bool flag6 = FanScanRules.IsBound(lowEnd) && !ct.IsCancellationRequested;
									IFormatProvider invariantCulture4;
									if (flag6 || (!(!stall.Stalled || abortedLow) && !ct.IsCancellationRequested))
									{
										if (flag6)
										{
											int trippedPct = lowPct;
											long value7 = (Environment.TickCount64 - lowStartMs2) / 1000;
											invariantCulture4 = CultureInfo.InvariantCulture;
											IFormatProvider provider4 = invariantCulture4;
											handler = new DefaultInterpolatedStringHandler(1, 3, invariantCulture4);
											handler.AppendFormatted(trippedPct);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
											handler.AppendFormatted(value7);
											handler.AppendFormatted(CutCode(lowEnd));
											cuts.Add(string.Create(provider4, ref handler));
											RecLo(lowPct, tLow, tLowLast, cuts);
											if (lowEnd == FanScanRules.ProbeEnd.Edge)
											{
												edgeTripMaxPct = Math.Max(edgeTripMaxPct.GetValueOrDefault(), trippedPct);
											}
											tuple5 = FanScanRules.CeilingStepUp(trippedPct, stallStepUps + ceilingSteps, ceilingSteps == 0);
											if (!tuple5.HasValue)
											{
												GpuFanCurveService gpuFanCurveService3 = this;
												handler = new DefaultInterpolatedStringHandler(111, 4);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxJ());
												handler.AppendFormatted(trippedPct);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxj());
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxK());
												handler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), cuts));
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxk());
												handler.AppendFormatted(stallStepUps);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxL());
												handler.AppendFormatted(ceilingSteps);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
												gpuFanCurveService3.LastAbortReason = handler.ToStringAndClear();
												GpuFanCurveService gpuFanCurveService4 = this;
												FanScanRules.AbortKind lastAbortKind = ((stallStepUps < 3) ? ((lowEnd == FanScanRules.ProbeEnd.Hotspot) ? FanScanRules.AbortKind.HotspotAtLimit : FanScanRules.AbortKind.HotEvenAtHighFan) : FanScanRules.AbortKind.FanStallsAtLowSpeed);
												gpuFanCurveService4.LastAbortKind = lastAbortKind;
												LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxl() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxM());
												result = false;
												break;
											}
											(int Low, int High) up = tuple5.GetValueOrDefault();
											handler = new DefaultInterpolatedStringHandler(141, 6);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxm());
											handler.AppendFormatted(trippedPct);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxN());
											handler.AppendFormatted(value7);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxn());
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxO());
											handler.AppendFormatted(up.Low);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxo());
											handler.AppendFormatted(up.High);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxP());
											handler.AppendFormatted(stallStepUps + ceilingSteps + 1);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
											handler.AppendFormatted(3);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
											LogService.Warn(handler.ToStringAndClear());
											if (!(await FanSetAsync(100).ConfigureAwait(continueOnCapturedContext: false)))
											{
												LastAbortReason = (AmdFan ? (AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXJ()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXi());
												LastAbortKind = FanScanRules.AbortKind.DriverRefused;
												LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxp() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
												result = false;
												break;
											}
											GpuFanCurveService gpuFanCurveService5 = this;
											CancellationToken ct2 = ct;
											handler = new DefaultInterpolatedStringHandler(14, 1);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxJ());
											handler.AppendFormatted(up.Low);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxQ());
											FanScanRules.SettleEnd settleEnd = await gpuFanCurveService5.SettleBeforeProbeAsync(100, ct2, handler.ToStringAndClear(), lowEnd == FanScanRules.ProbeEnd.Hotspot).ConfigureAwait(continueOnCapturedContext: false);
											ct.ThrowIfCancellationRequested();
											switch (settleEnd)
											{
											case FanScanRules.SettleEnd.Blind:
											{
												GpuFanCurveService gpuFanCurveService6 = this;
												handler = new DefaultInterpolatedStringHandler(91, 1);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxq());
												handler.AppendFormatted(trippedPct);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxR());
												gpuFanCurveService6.LastAbortReason = handler.ToStringAndClear();
												LastAbortKind = FanScanRules.AbortKind.SensorDropped;
												LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxl() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxM());
												result = false;
												goto end_IL_171d;
											}
											case FanScanRules.SettleEnd.Stuck:
											case FanScanRules.SettleEnd.HotspotStuck:
												flag = true;
												break;
											default:
												flag = false;
												break;
											}
											if (flag)
											{
												bool flag7 = settleEnd == FanScanRules.SettleEnd.HotspotStuck;
												GpuFanCurveService gpuFanCurveService7 = this;
												string lastAbortReason;
												if (!flag7)
												{
													handler = new DefaultInterpolatedStringHandler(114, 4);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxr());
													handler.AppendFormatted(trippedPct);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxS());
													handler.AppendFormatted(30);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxs());
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxT());
													handler.AppendFormatted(ScanAbortEdgeC - 2);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxt());
													handler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), cuts));
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
													lastAbortReason = handler.ToStringAndClear();
												}
												else
												{
													handler = new DefaultInterpolatedStringHandler(101, 3);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxr());
													handler.AppendFormatted(trippedPct);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxS());
													handler.AppendFormatted(30);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxU());
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxu());
													handler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), cuts));
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
													lastAbortReason = handler.ToStringAndClear();
												}
												gpuFanCurveService7.LastAbortReason = lastAbortReason;
												LastAbortKind = (flag7 ? FanScanRules.AbortKind.HotspotAtLimit : FanScanRules.AbortKind.HotEvenAtHighFan);
												LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxl() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxM());
												result = false;
												break;
											}
											ceilingSteps++;
											(lowPct, highPct) = up;
											progress.Report(Math.Min(70, 52 + 5 * (stallStepUps + ceilingSteps)));
											if (!(await FanSetAsync(lowPct).ConfigureAwait(continueOnCapturedContext: false)))
											{
												LastAbortReason = (AmdFan ? (AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXJ()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXi());
												LastAbortKind = FanScanRules.AbortKind.DriverRefused;
												LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxV() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
												result = false;
												break;
											}
											lowFan = new List<(long, double)>();
											stall = new ProbeStallWatch(!AmdFan);
										}
										else
										{
											int value8 = lowPct;
											tuple5 = FanScanRules.StallStepUp(lowPct, highPct, defPct, stallStepUps + ceilingSteps);
											if (!tuple5.HasValue)
											{
												GpuFanCurveService gpuFanCurveService8 = this;
												handler = new DefaultInterpolatedStringHandler(104, 4);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxv());
												handler.AppendFormatted(value8);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxW());
												handler.AppendFormatted(stall.Describe());
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxw());
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxX());
												handler.AppendFormatted(stallStepUps);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxx());
												handler.AppendFormatted(defPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
												gpuFanCurveService8.LastAbortReason = handler.ToStringAndClear();
												LastAbortKind = ((ceilingSteps > 0) ? FanScanRules.AbortKind.NoSteadyTemp : FanScanRules.AbortKind.FanStallsAtLowSpeed);
												LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxl() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxM());
												result = false;
												break;
											}
											(int, int) valueOrDefault7 = tuple5.GetValueOrDefault();
											stallStepUps++;
											(int, int) tuple9 = valueOrDefault7;
											lowPct = tuple9.Item1;
											highPct = tuple9.Item2;
											int trippedPct = RetryKickPct(lowPct);
											handler = new DefaultInterpolatedStringHandler(111, 7);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxm());
											handler.AppendFormatted(value8);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxY());
											handler.AppendFormatted(stall.Describe());
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHm());
											handler.AppendFormatted(trippedPct);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxy());
											handler.AppendFormatted(2.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxZ());
											handler.AppendFormatted(lowPct);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxo());
											handler.AppendFormatted(highPct);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxz());
											handler.AppendFormatted(stallStepUps);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
											LogService.Warn(handler.ToStringAndClear());
											if (!(await FanSetAsync(trippedPct).ConfigureAwait(continueOnCapturedContext: false)))
											{
												LastAbortReason = (AmdFan ? (AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXJ()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXi());
												LastAbortKind = FanScanRules.AbortKind.DriverRefused;
												handler = new DefaultInterpolatedStringHandler(72, 2);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxm());
												handler.AppendFormatted(trippedPct);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYA());
												handler.AppendFormatted(LastAbortReason);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
												LogService.Warn(handler.ToStringAndClear());
												result = false;
												break;
											}
											await Task.Delay(TimeSpan.FromSeconds(2.0), ct).ConfigureAwait(continueOnCapturedContext: false);
											await SettleBeforeProbeAsync(trippedPct, ct).ConfigureAwait(continueOnCapturedContext: false);
											progress.Report(Math.Min(70, 52 + 5 * (stallStepUps + ceilingSteps)));
											if (!(await FanSetAsync(lowPct).ConfigureAwait(continueOnCapturedContext: false)))
											{
												LastAbortReason = (AmdFan ? (AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXJ()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXi());
												LastAbortKind = FanScanRules.AbortKind.DriverRefused;
												LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYa() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
												result = false;
												break;
											}
											lowFan = new List<(long, double)>();
											stall = new ProbeStallWatch(!AmdFan);
										}
										continue;
									}
									progress.Report(72);
									bool helperPin = !AmdFan;
									bool? lowHeld = ProbeFanHeldOnPath(helperPin, lowPct, lowFan);
									int? midPct = ((ceilingSteps == 0) ? FanScanRules.MidProbe(lowPct, highPct) : FanScanRules.MidProbe(lowPct, highPct, 16));
									List<(long AtMs, double Pct)> midFan = new List<(long, double)>();
									double tMid = 0.0;
									double tMidLast = 0.0;
									bool midOk = false;
									if (midPct.HasValue)
									{
										int trippedPct = midPct.GetValueOrDefault();
										if (!abortedLow && lowHeld != false && !ct.IsCancellationRequested)
										{
											if (await FanSetAsync(trippedPct).ConfigureAwait(continueOnCapturedContext: false))
											{
												await SettleBeforeProbeAsync(trippedPct, ct).ConfigureAwait(continueOnCapturedContext: false);
												progress.Report(75);
												lowStartMs2 = Environment.TickCount64;
												GpuFanCurveService gpuFanCurveService9 = this;
												handler = new DefaultInterpolatedStringHandler(5, 1);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwo());
												handler.AppendFormatted(trippedPct);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
												var (num3, num4, _, flag8, probeEnd) = await gpuFanCurveService9.SoakToEqAsync(80000, handler.ToStringAndClear(), ct, trippedPct, midFan).ConfigureAwait(continueOnCapturedContext: false);
												ct.ThrowIfCancellationRequested();
												double num5 = num3;
												double num6 = num4;
												flag = !flag8;
												midOk = flag;
												tMidLast = num6;
												tMid = num5;
												if (!flag8)
												{
													ScanRecorder rec4 = _rec;
													if (rec4 != null)
													{
														string key4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kx();
														invariantCulture4 = CultureInfo.InvariantCulture;
														IFormatProvider provider5 = invariantCulture4;
														handler = new DefaultInterpolatedStringHandler(2, 3, invariantCulture4);
														handler.AppendFormatted(trippedPct);
														handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
														handler.AppendFormatted(num3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
														handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
														handler.AppendFormatted(num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
														rec4.Set(key4, string.Create(provider5, ref handler));
													}
												}
												if (FanScanRules.IsBound(probeEnd))
												{
													invariantCulture4 = CultureInfo.InvariantCulture;
													IFormatProvider provider6 = invariantCulture4;
													handler = new DefaultInterpolatedStringHandler(1, 3, invariantCulture4);
													handler.AppendFormatted(trippedPct);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
													handler.AppendFormatted((Environment.TickCount64 - lowStartMs2) / 1000);
													handler.AppendFormatted(CutCode(probeEnd));
													cuts.Add(string.Create(provider6, ref handler));
													RecLo(lowPct, tLow, tLowLast, cuts);
												}
												if (flag8)
												{
													handler = new DefaultInterpolatedStringHandler(88, 1);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxm());
													handler.AppendFormatted(trippedPct);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYB());
													LogService.Warn(handler.ToStringAndClear());
												}
											}
											else
											{
												handler = new DefaultInterpolatedStringHandler(77, 1);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxm());
												handler.AppendFormatted(trippedPct);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYb());
												LogService.Warn(handler.ToStringAndClear());
											}
											progress.Report(79);
											goto IL_2a7f;
										}
									}
									if (midPct.HasValue)
									{
										int valueOrDefault8 = midPct.GetValueOrDefault();
										handler = new DefaultInterpolatedStringHandler(63, 1);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYC());
										handler.AppendFormatted(valueOrDefault8);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYc());
										LogService.Info(handler.ToStringAndClear());
									}
									goto IL_2a7f;
									IL_2a7f:
									await FanSetAsync(highPct).ConfigureAwait(continueOnCapturedContext: false);
									await SettleBeforeProbeAsync(highPct, ct).ConfigureAwait(continueOnCapturedContext: false);
									List<(long AtMs, double Pct)> highFan = new List<(long, double)>();
									long highStartMs2 = Environment.TickCount64;
									int highRetakes = 0;
									GpuFanCurveService gpuFanCurveService10 = this;
									handler = new DefaultInterpolatedStringHandler(5, 1);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwo());
									handler.AppendFormatted(highPct);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
									var (tHigh, tHighLast, fHighLast, abortedHigh, highEnd) = await gpuFanCurveService10.SoakToEqAsync(80000, handler.ToStringAndClear(), ct, highPct, highFan).ConfigureAwait(continueOnCapturedContext: false);
									ct.ThrowIfCancellationRequested();
									ScanRecorder rec5 = _rec;
									if (rec5 != null)
									{
										string key5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYD();
										invariantCulture4 = CultureInfo.InvariantCulture;
										IFormatProvider provider7 = invariantCulture4;
										handler = new DefaultInterpolatedStringHandler(2, 3, invariantCulture4);
										handler.AppendFormatted(highPct);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
										handler.AppendFormatted(tHigh, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
										handler.AppendFormatted(tHighLast, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
										rec5.Set(key5, string.Create(provider7, ref handler));
									}
									if (FanScanRules.IsBound(highEnd) && !ct.IsCancellationRequested)
									{
										invariantCulture4 = CultureInfo.InvariantCulture;
										IFormatProvider provider8 = invariantCulture4;
										handler = new DefaultInterpolatedStringHandler(1, 3, invariantCulture4);
										handler.AppendFormatted(highPct);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
										handler.AppendFormatted((Environment.TickCount64 - highStartMs2) / 1000);
										handler.AppendFormatted(CutCode(highEnd));
										cuts.Add(string.Create(provider8, ref handler));
										RecLo(lowPct, tLow, tLowLast, cuts);
										bool retake = highPct < 100 && stallStepUps + ceilingSteps < 3;
										FanScanRules.SettleEnd? retakeSettle = null;
										if (retake)
										{
											handler = new DefaultInterpolatedStringHandler(76, 1);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxm());
											handler.AppendFormatted(highPct);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYd());
											LogService.Warn(handler.ToStringAndClear());
											if (!(await FanSetAsync(100).ConfigureAwait(continueOnCapturedContext: false)))
											{
												LastAbortReason = (AmdFan ? (AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXJ()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXi());
												LastAbortKind = FanScanRules.AbortKind.DriverRefused;
												LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYE() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
												result = false;
												break;
											}
											retakeSettle = await SettleBeforeProbeAsync(100, ct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYe(), highEnd == FanScanRules.ProbeEnd.Hotspot).ConfigureAwait(continueOnCapturedContext: false);
											if (retakeSettle.GetValueOrDefault() == FanScanRules.SettleEnd.Blind)
											{
												GpuFanCurveService gpuFanCurveService11 = this;
												handler = new DefaultInterpolatedStringHandler(91, 1);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxq());
												handler.AppendFormatted(highPct);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxR());
												gpuFanCurveService11.LastAbortReason = handler.ToStringAndClear();
												LastAbortKind = FanScanRules.AbortKind.SensorDropped;
												LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxl() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxM());
												result = false;
												break;
											}
											if ((retakeSettle.HasValue && (uint)retakeSettle.GetValueOrDefault() <= 1u) ? true : false)
											{
												highRetakes++;
												highPct = 100;
												highFan = new List<(long, double)>();
												highStartMs2 = Environment.TickCount64;
												GpuFanCurveService gpuFanCurveService12 = this;
												handler = new DefaultInterpolatedStringHandler(5, 1);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwo());
												handler.AppendFormatted(highPct);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
												(tHigh, tHighLast, fHighLast, abortedHigh, highEnd) = await gpuFanCurveService12.SoakToEqAsync(80000, handler.ToStringAndClear(), ct, highPct, highFan).ConfigureAwait(continueOnCapturedContext: false);
												ct.ThrowIfCancellationRequested();
												ScanRecorder rec6 = _rec;
												if (rec6 != null)
												{
													string key6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYD();
													invariantCulture4 = CultureInfo.InvariantCulture;
													IFormatProvider provider9 = invariantCulture4;
													handler = new DefaultInterpolatedStringHandler(2, 3, invariantCulture4);
													handler.AppendFormatted(highPct);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
													handler.AppendFormatted(tHigh, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
													handler.AppendFormatted(tHighLast, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
													rec6.Set(key6, string.Create(provider9, ref handler));
												}
												if (FanScanRules.IsBound(highEnd))
												{
													invariantCulture4 = CultureInfo.InvariantCulture;
													IFormatProvider provider10 = invariantCulture4;
													handler = new DefaultInterpolatedStringHandler(1, 3, invariantCulture4);
													handler.AppendFormatted(highPct);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
													handler.AppendFormatted((Environment.TickCount64 - highStartMs2) / 1000);
													handler.AppendFormatted(CutCode(highEnd));
													cuts.Add(string.Create(provider10, ref handler));
													RecLo(lowPct, tLow, tLowLast, cuts);
												}
											}
										}
										if (FanScanRules.IsBound(highEnd) && !ct.IsCancellationRequested)
										{
											bool flag9 = retakeSettle switch
											{
												FanScanRules.SettleEnd.HotspotStuck => true, 
												FanScanRules.SettleEnd.Stuck => false, 
												_ => highEnd == FanScanRules.ProbeEnd.Hotspot, 
											};
											GpuFanCurveService gpuFanCurveService13 = this;
											handler = new DefaultInterpolatedStringHandler(86, 3);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxJ());
											handler.AppendFormatted(highPct);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxR());
											string value9 = ((!retake) ? ((highPct < 100) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
											handler.AppendFormatted(value9);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxK());
											handler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), cuts));
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYf());
											gpuFanCurveService13.LastAbortReason = handler.ToStringAndClear() + (flag9 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYG() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
											LastAbortKind = (flag9 ? FanScanRules.AbortKind.HotspotAtLimit : FanScanRules.AbortKind.HotEvenAtHighFan);
											LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxl() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxM());
											result = false;
											break;
										}
									}
									progress.Report(86);
									bool? flag10 = ProbeFanHeldOnPath(helperPin, highPct, highFan);
									RecLo(lowPct, tLow, tLowLast, cuts);
									handler = new DefaultInterpolatedStringHandler(63, 7);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYg());
									handler.AppendFormatted(lowPct);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYH());
									handler.AppendFormatted(tLow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
									handler.AppendFormatted(tLowLast, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
									handler.AppendFormatted(highPct);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYH());
									handler.AppendFormatted(tHigh, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
									handler.AppendFormatted(tHighLast, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYh());
									handler.AppendFormatted(stall.Describe());
									string text7 = handler.ToStringAndClear();
									string text8;
									if (stallStepUps <= 0)
									{
										text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
									}
									else
									{
										handler = new DefaultInterpolatedStringHandler(12, 1);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYI());
										handler.AppendFormatted(stallStepUps);
										text8 = handler.ToStringAndClear();
									}
									LogService.Info(text7 + text8 + ((highRetakes > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYi() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + ((ceilingSteps > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYJ() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), cuts) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
									bool? flag11 = null;
									if (midOk && midPct.HasValue)
									{
										int valueOrDefault9 = midPct.GetValueOrDefault();
										flag11 = ProbeFanHeldOnPath(helperPin, valueOrDefault9, midFan);
									}
									string separator = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW();
									string[] array = new string[3];
									object obj;
									if (lowHeld.HasValue)
									{
										obj = null;
									}
									else
									{
										handler = new DefaultInterpolatedStringHandler(1, 1);
										handler.AppendFormatted(lowPct);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
										obj = handler.ToStringAndClear();
									}
									array[0] = (string)obj;
									object obj2;
									if (!midOk || flag11.HasValue)
									{
										obj2 = null;
									}
									else
									{
										handler = new DefaultInterpolatedStringHandler(1, 1);
										handler.AppendFormatted(midPct);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
										obj2 = handler.ToStringAndClear();
									}
									array[1] = (string)obj2;
									object obj3;
									if (flag10.HasValue)
									{
										obj3 = null;
									}
									else
									{
										handler = new DefaultInterpolatedStringHandler(1, 1);
										handler.AppendFormatted(highPct);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
										obj3 = handler.ToStringAndClear();
									}
									array[2] = (string)obj3;
									string text9 = string.Join(separator, array.OfType<string>());
									if (helperPin && text9.Length > 0 && !abortedLow && !abortedHigh)
									{
										handler = new DefaultInterpolatedStringHandler(79, 2);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYj());
										handler.AppendFormatted(text9);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYK());
										handler.AppendFormatted(10);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYk());
										LogService.Info(handler.ToStringAndClear());
									}
									bool flag12 = lowHeld == false;
									bool flag13 = flag10 == false;
									if (flag11 == false)
									{
										midOk = false;
										ScanRecorder rec7 = _rec;
										if (rec7 != null)
										{
											string key7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kx();
											invariantCulture4 = CultureInfo.InvariantCulture;
											IFormatProvider provider11 = invariantCulture4;
											handler = new DefaultInterpolatedStringHandler(11, 3, invariantCulture4);
											handler.AppendFormatted(midPct);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
											handler.AppendFormatted(tMid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
											handler.AppendFormatted(tMidLast, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYL());
											rec7.Set(key7, string.Create(provider11, ref handler));
										}
										handler = new DefaultInterpolatedStringHandler(82, 1);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxm());
										handler.AppendFormatted(midPct);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYl());
										LogService.Warn(handler.ToStringAndClear());
									}
									if (midOk && midPct.HasValue)
									{
										int valueOrDefault10 = midPct.GetValueOrDefault();
										invariantCulture4 = CultureInfo.InvariantCulture;
										IFormatProvider provider12 = invariantCulture4;
										handler = new DefaultInterpolatedStringHandler(37, 3, invariantCulture4);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYM());
										handler.AppendFormatted(valueOrDefault10);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYH());
										handler.AppendFormatted(tMid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT());
										handler.AppendFormatted(tMidLast, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
										LogService.Info(string.Create(provider12, ref handler));
										ScanRecorder rec8 = _rec;
										if (rec8 != null)
										{
											string key8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kx();
											invariantCulture4 = CultureInfo.InvariantCulture;
											IFormatProvider provider13 = invariantCulture4;
											handler = new DefaultInterpolatedStringHandler(2, 3, invariantCulture4);
											handler.AppendFormatted(valueOrDefault10);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
											handler.AppendFormatted(tMid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
											handler.AppendFormatted(tMidLast, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
											rec8.Set(key8, string.Create(provider13, ref handler));
										}
									}
									ct.ThrowIfCancellationRequested();
									if (abortedLow || abortedHigh || flag12 || flag13)
									{
										string text10;
										if (!(abortedLow && abortedHigh))
										{
											if (!abortedLow)
											{
												handler = new DefaultInterpolatedStringHandler(11, 1);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxJ());
												handler.AppendFormatted(highPct);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYm());
												text10 = handler.ToStringAndClear();
											}
											else
											{
												handler = new DefaultInterpolatedStringHandler(11, 1);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxJ());
												handler.AppendFormatted(lowPct);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYm());
												text10 = handler.ToStringAndClear();
											}
										}
										else
										{
											text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYN();
										}
										string value10 = text10;
										GpuFanCurveService gpuFanCurveService14 = this;
										handler = new DefaultInterpolatedStringHandler(71, 2);
										handler.AppendFormatted(value10);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYn());
										handler.AppendFormatted(3);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYO());
										gpuFanCurveService14.LastAbortReason = handler.ToStringAndClear();
										if (!abortedLow && !abortedHigh)
										{
											string text11;
											if (!(flag12 && flag13))
											{
												if (!flag12)
												{
													handler = new DefaultInterpolatedStringHandler(11, 1);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxJ());
													handler.AppendFormatted(highPct);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYm());
													text11 = handler.ToStringAndClear();
												}
												else
												{
													handler = new DefaultInterpolatedStringHandler(11, 1);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxJ());
													handler.AppendFormatted(lowPct);
													handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYm());
													text11 = handler.ToStringAndClear();
												}
											}
											else
											{
												text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYN();
											}
											string value11 = text11;
											string separator2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW();
											string[] array2 = new string[2];
											object obj4;
											if (!flag12)
											{
												obj4 = null;
											}
											else
											{
												handler = new DefaultInterpolatedStringHandler(14, 2);
												handler.AppendFormatted(fLowLast, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYo());
												handler.AppendFormatted(lowPct);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYP());
												obj4 = handler.ToStringAndClear();
											}
											array2[0] = (string)obj4;
											object obj5;
											if (!flag13)
											{
												obj5 = null;
											}
											else
											{
												handler = new DefaultInterpolatedStringHandler(14, 2);
												handler.AppendFormatted(fHighLast, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYo());
												handler.AppendFormatted(highPct);
												handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYP());
												obj5 = handler.ToStringAndClear();
											}
											array2[1] = (string)obj5;
											string value12 = string.Join(separator2, array2.OfType<string>());
											GpuFanCurveService gpuFanCurveService15 = this;
											handler = new DefaultInterpolatedStringHandler(133, 4);
											handler.AppendFormatted(value11);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYp());
											handler.AppendFormatted(10);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYQ());
											handler.AppendFormatted(5);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYq());
											handler.AppendFormatted(value12);
											handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYR());
											gpuFanCurveService15.LastAbortReason = handler.ToStringAndClear();
										}
										LastAbortKind = ((abortedLow || abortedHigh) ? FanScanRules.AbortKind.SensorDropped : FanScanRules.AbortKind.NoSteadyTemp);
										LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxl() + LastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxM());
										result = false;
										break;
									}
									double? lowSensor = ProbeSensorMedian(lowFan);
									double? highSensor = ProbeSensorMedian(highFan);
									bool caReleased = await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
									List<(long AtMs, double TempC, double? FanPct)> caTrace = new List<(long, double, double?)>();
									long tickCount = Environment.TickCount64;
									bool flag14 = false;
									if (caReleased)
									{
										flag14 = await SoakCardAloneAsync(caTrace, tickCount, FanScanRules.FanPerPin(lowPct, lowSensor, highPct, highSensor), progress, ct).ConfigureAwait(continueOnCapturedContext: false);
									}
									if (_rec != null)
									{
										ScanRecorder? rec9 = _rec;
										string phase = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYr();
										handler = new DefaultInterpolatedStringHandler(18, 2);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cTT());
										handler.AppendFormatted(caReleased ? 1 : 0);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYS());
										handler.AppendFormatted(flag14 ? 1 : 0);
										LogService.Info(rec9.Flush(phase, null, handler.ToStringAndClear()));
									}
									else
									{
										LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYs() + TuningConflictService.LogSuffix());
									}
									progress.Report(90);
									double num7 = (tHigh - tLow) / (double)(highPct - lowPct);
									double num8 = Math.Clamp(num7, -0.6, -0.03);
									if (double.IsNaN(num8) || tLow <= 0.0 || tHigh <= 0.0)
									{
										num8 = -0.18;
									}
									bool flag15 = Math.Abs(num7) >= 0.05;
									if (!flag15)
									{
										handler = new DefaultInterpolatedStringHandler(95, 2);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYT());
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYt());
										handler.AppendFormatted(tLow - tHigh, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYU());
										handler.AppendFormatted(highPct - lowPct);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYu());
										LogService.Warn(handler.ToStringAndClear());
									}
									if ((defPct <= 0.0 || defPct > 100.0) ? true : false)
									{
										defPct = 55.0;
									}
									double num9 = tLow + num8 * (defPct - (double)lowPct);
									if (num9 < idleTemp + 4.0 || num9 > 92.0)
									{
										num9 = loadTemp;
									}
									double num10 = tHigh + num8 * (double)(100 - highPct);
									double num11 = Math.Max(num10 + 2.0, idleTemp + 3.0);
									double a = Math.Max(num11, Math.Min(tLow, 82.0));
									if (num11 > 82.0)
									{
										handler = new DefaultInterpolatedStringHandler(112, 2);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYV());
										handler.AppendFormatted(82.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYv());
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYW());
										handler.AppendFormatted(num11, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYw());
										LogService.Warn(handler.ToStringAndClear());
									}
									ct.ThrowIfCancellationRequested();
									AgentSettings settings = _settings.Settings;
									settings.FanIdleTempC = Math.Round(idleTemp, 1);
									settings.FanIdleMaxTempC = Math.Round(Math.Max(idleMax, idleTemp), 1);
									settings.FanTempAt30C = Math.Round(FanScanRules.CensoredFloor(TempAt30FromLowProbe(tLow, lowPct, num8), 30.0, edgeTripMaxPct, ScanAbortEdgeC), 1);
									settings.FanTempAt100C = Math.Round(num10, 1);
									settings.FanTargetMinC = Math.Round(num11);
									settings.FanTargetMaxC = Math.Round(a);
									double fanTargetTempC = settings.FanTargetTempC;
									settings.FanTargetTempC = CapTargetToRange(settings.FanTargetTempC, settings.FanTargetMinC, settings.FanTargetMaxC);
									if (settings.FanTargetTempC != fanTargetTempC)
									{
										handler = new DefaultInterpolatedStringHandler(54, 2);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYX());
										handler.AppendFormatted(fanTargetTempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYx());
										handler.AppendFormatted(settings.FanTargetTempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
										LogService.Info(handler.ToStringAndClear());
									}
									int fanScanMinSpinPct = settings.FanScanMinSpinPct;
									(int, int, bool) tuple13 = FanScanRules.SpinEvidence(lowAttempts);
									settings.FanScanMinSpinPct = NextScanMinSpin(settings.FanScanMinSpinPct, tuple13.Item1, tuple13.Item2, tuple13.Item3);
									if (settings.FanScanMinSpinPct != fanScanMinSpinPct)
									{
										handler = new DefaultInterpolatedStringHandler(57, 5);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYY());
										handler.AppendFormatted(fanScanMinSpinPct);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGn());
										handler.AppendFormatted(settings.FanScanMinSpinPct);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYy());
										handler.AppendFormatted(tuple13.Item1);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYZ());
										handler.AppendFormatted(tuple13.Item2);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fYz());
										handler.AppendFormatted(tuple13.Item3);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
										LogService.Info(handler.ToStringAndClear());
									}
									settings.FanLoadTempC = Math.Round(num9, 1);
									settings.FanDefaultPctAtLoad = Math.Round(defPct, 1);
									bool flag16 = FanScanRules.PinMapUsable(lowPct, lowSensor, highPct, highSensor);
									double num12;
									if (!AmdFan)
									{
										num12 = FanScanRules.PinFromSensor(defPct, lowPct, lowSensor, highPct, highSensor);
									}
									else
									{
										int num13;
										if (baseSensor.HasValue)
										{
											bs0 = baseSensor.GetValueOrDefault();
											num13 = 1;
										}
										else
										{
											num13 = 0;
										}
										num12 = ((((uint)num13 & (flag16 ? 1u : 0u)) != 0) ? FanScanRules.PinFromSensor(bs0, lowPct, lowSensor, highPct, highSensor) : defPct);
									}
									double num14 = num12;
									double lineAtOwnFan25C = tLow + num8 * (num14 - (double)lowPct);
									(FanScanRules.CardAlone? Value, string Why) tuple14 = FanScanRules.CardAloneEval(caTrace, caReleased, flag14, AmdFan, lowPct, lowSensor, highPct, highSensor, tLow, num7, num10, lineAtOwnFan25C, idleTemp);
									FanScanRules.CardAlone? item5 = tuple14.Value;
									string item6 = tuple14.Why;
									CultureInfo invariantCulture5 = CultureInfo.InvariantCulture;
									settings.FanCardAloneTempC = item5?.TempC ?? 0.0;
									settings.FanCardAlonePct = item5?.FanPin ?? 0.0;
									settings.FanCardAloneSettled = item5?.Settled ?? false;
									settings.FanPinSensorMap = (flag16 ? EncodePinMap(lowPct, lowSensor.Value, highPct, highSensor.Value) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
									(double, double)[] probes;
									if (!midOk || !midPct.HasValue)
									{
										probes = new(double, double)[2]
										{
											(lowPct, tLow),
											(highPct, tHigh)
										};
									}
									else
									{
										int valueOrDefault11 = midPct.GetValueOrDefault();
										probes = new(double, double)[3]
										{
											(lowPct, tLow),
											(valueOrDefault11, tMid),
											(highPct, tHigh)
										};
									}
									settings.FanProbePoints = FanKnee.EncodeProbes(probes);
									double num15 = ((caTrace.Count > 1) ? ((double)(caTrace[caTrace.Count - 1].AtMs - caTrace[0].AtMs) / 1000.0) : 0.0);
									double value13 = num15;
									string value14 = (AmdFan ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwj() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
									invariantCulture4 = invariantCulture5;
									IFormatProvider provider14 = invariantCulture4;
									handler = new DefaultInterpolatedStringHandler(46, 2, invariantCulture4);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyA());
									handler.AppendFormatted(lowPct);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fya());
									string value15;
									if (lowSensor.HasValue)
									{
										double valueOrDefault12 = lowSensor.GetValueOrDefault();
										handler2 = new DefaultInterpolatedStringHandler(0, 2);
										handler2.AppendFormatted(valueOrDefault12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
										handler2.AppendFormatted(value14);
										value15 = handler2.ToStringAndClear();
									}
									else
									{
										value15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
									}
									handler.AppendFormatted(value15);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
									string text12 = string.Create(provider14, ref handler);
									invariantCulture4 = invariantCulture5;
									IFormatProvider provider15 = invariantCulture4;
									handler2 = new DefaultInterpolatedStringHandler(23, 3, invariantCulture4);
									handler2.AppendFormatted(highPct);
									handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fya());
									DefaultInterpolatedStringHandler handler3;
									string value16;
									if (highSensor.HasValue)
									{
										double valueOrDefault13 = highSensor.GetValueOrDefault();
										handler3 = new DefaultInterpolatedStringHandler(0, 2);
										handler3.AppendFormatted(valueOrDefault13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
										handler3.AppendFormatted(value14);
										value16 = handler3.ToStringAndClear();
									}
									else
									{
										value16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
									}
									handler2.AppendFormatted(value16);
									handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyB());
									handler2.AppendFormatted(flag16 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyb());
									LogService.Info(text12 + string.Create(provider15, ref handler2));
									settings.FanCoolSlopeCPerPct = Math.Round(num8, 4);
									settings.FanBurnWatts = Math.Round(p4, 1);
									settings.FanBurnPowerPct = Math.Round(powerPct, 1);
									settings.FanBurnSaturated = saturated;
									settings.FanSlopeTrusted = flag15;
									settings.FanScanDone = true;
									settings.FanScanBasisV = 2;
									settings.FanScanGpuSignature = GpuInfo.PrimarySignature;
									DefaultInterpolatedStringHandler handler4;
									DefaultInterpolatedStringHandler handler5;
									DefaultInterpolatedStringHandler handler6;
									string message;
									if (item5.HasValue)
									{
										FanScanRules.CardAlone valueOrDefault14 = item5.GetValueOrDefault();
										invariantCulture4 = invariantCulture5;
										IFormatProvider provider16 = invariantCulture4;
										handler2 = new DefaultInterpolatedStringHandler(57, 2, invariantCulture4);
										handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyd());
										handler2.AppendFormatted(valueOrDefault14.TempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
										handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyE());
										handler2.AppendFormatted(valueOrDefault14.FanPin, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
										handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fye());
										string text13 = string.Create(provider16, ref handler2);
										invariantCulture4 = invariantCulture5;
										IFormatProvider provider17 = invariantCulture4;
										handler3 = new DefaultInterpolatedStringHandler(26, 3, invariantCulture4);
										handler3.AppendFormatted(valueOrDefault14.Settled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyF());
										handler3.AppendFormatted((item6.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + item6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
										handler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVV());
										handler3.AppendFormatted(value13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
										handler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyf());
										string text14 = string.Create(provider17, ref handler3);
										invariantCulture4 = invariantCulture5;
										IFormatProvider provider18 = invariantCulture4;
										handler4 = new DefaultInterpolatedStringHandler(51, 1, invariantCulture4);
										handler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyG());
										handler4.AppendFormatted(num9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
										handler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
										string text15 = string.Create(provider18, ref handler4);
										string text17;
										if (!AnchorsFrom(settings).Knee.HasValue)
										{
											if (!(AnchorsFrom(settings).DefPct > 0.0))
											{
												string text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyg();
												object obj6;
												if (!(valueOrDefault14.TempC > 79.5))
												{
													if (!(valueOrDefault14.TempC < 58.0))
													{
														obj6 = (FanNotWorthIt(settings.FanCoolSlopeCPerPct, settings.FanCardAlonePct) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyh() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyH());
													}
													else
													{
														invariantCulture4 = invariantCulture5;
														IFormatProvider provider19 = invariantCulture4;
														handler5 = new DefaultInterpolatedStringHandler(19, 1, invariantCulture4);
														handler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyI());
														handler5.AppendFormatted(58.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
														handler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
														obj6 = string.Create(provider19, ref handler5);
													}
												}
												else
												{
													invariantCulture4 = invariantCulture5;
													IFormatProvider provider20 = invariantCulture4;
													handler6 = new DefaultInterpolatedStringHandler(17, 1, invariantCulture4);
													handler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyi());
													handler6.AppendFormatted(79.5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
													handler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
													obj6 = string.Create(provider20, ref handler6);
												}
												text17 = text16 + (string)obj6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyJ();
											}
											else
											{
												text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyj();
											}
										}
										else
										{
											text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyK();
										}
										message = text13 + text14 + text15 + text17;
									}
									else
									{
										invariantCulture4 = invariantCulture5;
										IFormatProvider provider21 = invariantCulture4;
										handler = new DefaultInterpolatedStringHandler(82, 2, invariantCulture4);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyc());
										handler.AppendFormatted(item6);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
										handler.AppendFormatted(value13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyD());
										message = string.Create(provider21, ref handler);
									}
									LogService.Info(message);
									double num16 = FanScanRules.CensoredFloor(num9, num14, edgeTripMaxPct, ScanAbortEdgeC);
									settings.FanCurveRec = RecFor(settings, flag15 ? num16 : Math.Max(num16, tHigh), FanScanRules.IsHotJunction(baseJunction));
									_settings.Save();
									progress.Report(100);
									string[] array3 = new string[10];
									invariantCulture4 = invariantCulture5;
									IFormatProvider provider22 = invariantCulture4;
									handler = new DefaultInterpolatedStringHandler(38, 2, invariantCulture4);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyk());
									handler.AppendFormatted(settings.FanIdleTempC);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyL());
									handler.AppendFormatted(settings.FanLoadTempC);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duD());
									array3[0] = string.Create(provider22, ref handler);
									invariantCulture4 = invariantCulture5;
									IFormatProvider provider23 = invariantCulture4;
									handler2 = new DefaultInterpolatedStringHandler(26, 3, invariantCulture4);
									handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyl());
									handler2.AppendFormatted(settings.FanIdleMaxTempC);
									handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyM());
									handler2.AppendFormatted(settings.FanTempAt30C);
									handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fym());
									handler2.AppendFormatted(settings.FanTempAt100C);
									handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duD());
									array3[1] = string.Create(provider23, ref handler2);
									invariantCulture4 = invariantCulture5;
									IFormatProvider provider24 = invariantCulture4;
									handler3 = new DefaultInterpolatedStringHandler(17, 2, invariantCulture4);
									handler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyN());
									handler3.AppendFormatted(settings.FanTargetMinC);
									handler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
									handler3.AppendFormatted(settings.FanTargetMaxC);
									handler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duD());
									array3[2] = string.Create(provider24, ref handler3);
									invariantCulture4 = invariantCulture5;
									IFormatProvider provider25 = invariantCulture4;
									handler4 = new DefaultInterpolatedStringHandler(25, 3, invariantCulture4);
									handler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyn());
									handler4.AppendFormatted(settings.FanDefaultPctAtLoad);
									handler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyO());
									handler4.AppendFormatted(settings.FanCoolSlopeCPerPct);
									handler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyo());
									handler4.AppendFormatted(settings.FanCurveRec);
									handler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
									array3[3] = string.Create(provider25, ref handler4);
									string text18;
									if (settings.FanScanMinSpinPct <= 0)
									{
										text18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
									}
									else
									{
										handler5 = new DefaultInterpolatedStringHandler(10, 1);
										handler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyP());
										handler5.AppendFormatted(settings.FanScanMinSpinPct);
										handler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUq());
										text18 = handler5.ToStringAndClear();
									}
									array3[4] = text18;
									invariantCulture4 = invariantCulture5;
									IFormatProvider provider26 = invariantCulture4;
									handler5 = new DefaultInterpolatedStringHandler(26, 3, invariantCulture4);
									handler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyp());
									handler5.AppendFormatted(settings.FanBurnWatts);
									handler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efR());
									handler5.AppendFormatted(settings.FanBurnPowerPct);
									handler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyQ());
									handler5.AppendFormatted(settings.FanBurnSaturated);
									handler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
									array3[5] = string.Create(provider26, ref handler5);
									invariantCulture4 = invariantCulture5;
									IFormatProvider provider27 = invariantCulture4;
									handler6 = new DefaultInterpolatedStringHandler(14, 2, invariantCulture4);
									handler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyq());
									handler6.AppendFormatted(settings.FanCardAloneTempC);
									handler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czv());
									handler6.AppendFormatted(settings.FanCardAlonePct);
									handler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
									array3[6] = string.Create(provider27, ref handler6);
									array3[7] = ((settings.FanPinSensorMap.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyR() + settings.FanPinSensorMap) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
									array3[8] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aru();
									array3[9] = tuneState;
									LogService.Info(string.Concat(array3));
									ScanRecorder rec10 = _rec;
									if (rec10 != null)
									{
										string key9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyr();
										invariantCulture4 = invariantCulture5;
										IFormatProvider provider28 = invariantCulture4;
										handler = new DefaultInterpolatedStringHandler(0, 2, invariantCulture4);
										handler.AppendFormatted(settings.FanCoolSlopeCPerPct);
										handler.AppendFormatted(settings.FanSlopeTrusted ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyS());
										rec10.Set(key9, string.Create(provider28, ref handler));
									}
									ScanRecorder rec11 = _rec;
									if (rec11 != null)
									{
										string key10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fys();
										invariantCulture4 = invariantCulture5;
										IFormatProvider provider29 = invariantCulture4;
										handler = new DefaultInterpolatedStringHandler(1, 3, invariantCulture4);
										handler.AppendFormatted(settings.FanCardAloneTempC);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
										handler.AppendFormatted(settings.FanCardAlonePct);
										handler.AppendFormatted(settings.FanCardAloneSettled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyT());
										rec11.Set(key10, string.Create(provider29, ref handler));
									}
									ScanRecorder rec12 = _rec;
									if (rec12 != null)
									{
										string key11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyt();
										invariantCulture4 = invariantCulture5;
										IFormatProvider provider30 = invariantCulture4;
										handler = new DefaultInterpolatedStringHandler(2, 2, invariantCulture4);
										handler.AppendFormatted(settings.FanTargetMinC);
										handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
										handler.AppendFormatted(settings.FanTargetMaxC);
										rec12.Set(key11, string.Create(provider30, ref handler));
									}
									_rec?.Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sm(), settings.FanCurveRec ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
									ScanRecorder rec13 = _rec;
									if (rec13 != null)
									{
										string key12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyU();
										invariantCulture4 = invariantCulture5;
										IFormatProvider provider31 = invariantCulture4;
										handler = new DefaultInterpolatedStringHandler(0, 1, invariantCulture4);
										handler.AppendFormatted(settings.FanScanMinSpinPct);
										rec13.Set(key12, string.Create(provider31, ref handler));
									}
									result = true;
									break;
									continue;
									end_IL_171d:
									break;
								}
								break;
							}
							GpuFanCurveService gpuFanCurveService16 = this;
							handler = new DefaultInterpolatedStringHandler(48, 1);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxC());
							handler.AppendFormatted(defPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxc());
							string text19 = handler.ToStringAndClear();
							string text20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxD();
							string text21;
							if (lastGpuThermalMaxC.HasValue)
							{
								float valueOrDefault15 = lastGpuThermalMaxC.GetValueOrDefault();
								if (defPct >= 95.0)
								{
									IFormatProvider invariantCulture6 = CultureInfo.InvariantCulture;
									handler = new DefaultInterpolatedStringHandler(40, 2, invariantCulture6);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxd());
									handler.AppendFormatted((double)ScanAbortEdgeC - loadTemp, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxE());
									handler.AppendFormatted(110f - valueOrDefault15, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAb());
									text21 = string.Create(invariantCulture6, ref handler);
									goto IL_50f0;
								}
							}
							text21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
							goto IL_50f0;
							IL_50f0:
							gpuFanCurveService16.LastAbortReason = text19 + text20 + text21;
							LastAbortKind = FanScanRules.AbortKind.FanAlreadyMaxed;
							LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fxe() + LastAbortReason);
							result = false;
							break;
						}
					}
				}
			}
			catch (OperationCanceledException)
			{
				result = false;
			}
			catch (Exception ex2)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyu(), ex2);
				LastAbortReason = ex2.GetType().Name;
				LastAbortKind = FanScanRules.AbortKind.Unexpected;
				result = false;
			}
		}
		finally
		{
			if (_rec != null)
			{
				_rec.Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pe(), LastAbortKind.ToString());
				LogService.Info(_rec.EndLine());
				LastScanDiagJson = _rec.DiagJson();
				_rec = null;
			}
			RuntimeStatus.BenchmarkRunning = false;
			if (loadSession != null)
			{
				await loadSession.DisposeAsync();
			}
			else
			{
				try
				{
					await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
				}
			}
			_scanning = false;
			LeaveScanOwnership();
			GpuLiveJournal.NoteRun(start: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzm());
			RunMarkerService.ClearPhase();
		}
		return result;
	}

	private double? ReadPowerW()
	{
		if (GpuInfo.Primary == GpuVendor.Amd)
		{
			AmdGpuService.Sensors sensors = AmdGpuService.ReadSensors();
			if ((object)sensors != null)
			{
				int powerW = sensors.PowerW;
				if (powerW > 0 && powerW < 2000)
				{
					return sensors.PowerW;
				}
			}
		}
		double? result = NvmlQuery.PowerDrawW();
		float? num;
		if (!result.HasValue)
		{
			float? lastGpuPowerW = _health.LastGpuPowerW;
			if (lastGpuPowerW.HasValue)
			{
				float valueOrDefault = lastGpuPowerW.GetValueOrDefault();
				if (valueOrDefault > 0f && valueOrDefault < 2000f)
				{
					num = _health.LastGpuPowerW;
					goto IL_008b;
				}
			}
			num = null;
			goto IL_008b;
		}
		return result;
		IL_008b:
		return num;
	}

	private int? ReadUtilPct()
	{
		if (GpuInfo.Primary == GpuVendor.Amd)
		{
			AmdGpuService.Sensors sensors = AmdGpuService.ReadSensors();
			if ((object)sensors != null)
			{
				int usagePct = sensors.UsagePct;
				if (usagePct >= 0 && usagePct <= 100)
				{
					return sensors.UsagePct;
				}
			}
		}
		int? result = NvmlQuery.UtilPct();
		if (!result.HasValue)
		{
			float? lastGpuLoadPct = _health.LastGpuLoadPct;
			if (lastGpuLoadPct.HasValue)
			{
				float valueOrDefault = lastGpuLoadPct.GetValueOrDefault();
				if (valueOrDefault >= 0f && valueOrDefault <= 100f)
				{
					return (int)Math.Round(valueOrDefault);
				}
			}
			return null;
		}
		return result;
	}

	private static double? ReadPowerLimitW()
	{
		return NvmlQuery.PowerLimitW();
	}

	private async Task<(double watts, int? utilPct, bool powerReadable)> SamplePowerAsync(int windowMs, CancellationToken ct)
	{
		long end = Environment.TickCount64 + windowMs;
		double maxW = 0.0;
		int? maxUtil = null;
		bool sawPower = false;
		while (Environment.TickCount64 < end && !ct.IsCancellationRequested)
		{
			double? num = ReadPowerW();
			if (num.HasValue)
			{
				double valueOrDefault = num.GetValueOrDefault();
				sawPower = true;
				if (valueOrDefault > maxW)
				{
					maxW = valueOrDefault;
				}
			}
			int? num2 = ReadUtilPct();
			if (num2.HasValue)
			{
				int valueOrDefault2 = num2.GetValueOrDefault();
				if (!maxUtil.HasValue || valueOrDefault2 > maxUtil)
				{
					maxUtil = valueOrDefault2;
				}
			}
			await Task.Delay(400, ct).ConfigureAwait(continueOnCapturedContext: false);
		}
		return (watts: maxW, utilPct: maxUtil, powerReadable: sawPower);
	}

	private async Task<(double temp, double fanPct)> RampAndSoakAsync(int holdMs, CancellationToken ct)
	{
		await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
		var (item, item2, _) = await SoakAsync(holdMs, ct).ConfigureAwait(continueOnCapturedContext: false);
		return (temp: item, fanPct: item2);
	}

	public void SetActive(bool active, string profile, string source = "reconcile")
	{
		lock (_gate)
		{
			if (!active || _scanning || _measHold != 0 || !_settings.Settings.FanScanDone || !IsActiveKey(profile) || (!(profile != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZX()) && !TargetSupported()))
			{
				// say why the loop is not running (throttled): these gates used to
				// stop the loop silently, which made "the smart fan curve does
				// nothing" impossible to diagnose from the logs
				if (active && !_scanning && _loopCts == null && Environment.TickCount64 - _blockedLogMs > 30000)
				{
					_blockedLogMs = Environment.TickCount64;
					LogService.Info("FanCurve: control loop NOT started for " + profile + " (from " + source + "): measHold=" + _measHold + " scanDone=" + _settings.Settings.FanScanDone + " activeKey=" + IsActiveKey(profile) + " targetNeedsSupport=" + (profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZX() && !TargetSupported()));
				}
				StopLoopInternal(source);
				return;
			}
			string text;
			if (!(profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZX()))
			{
				text = profile;
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZX());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				defaultInterpolatedStringHandler.AppendFormatted(_settings.Settings.FanTargetTempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string text2 = text;
			if (_loopCts == null || !(_loopProfile == text2))
			{
				StopLoopInternal(source);
				_loopProfile = text2;
				_loopProfileRaw = profile;
				_loopCts = new CancellationTokenSource();
				CancellationToken ct = _loopCts.Token;
				_loopTask = Task.Run(() => ControlLoopAsync(profile, ct), ct);
				EnterSmartOwnership();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(41, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFY());
				defaultInterpolatedStringHandler2.AppendFormatted(text2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFy());
				defaultInterpolatedStringHandler2.AppendFormatted(source);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
		}
	}

	public void Stop()
	{
		bool flag;
		Task loop;
		lock (_gate)
		{
			flag = _loopCts != null;
			loop = _loopTask;
			StopLoopInternal(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFZ(), resetFan: false);
		}
		if (!flag)
		{
			return;
		}
		Task.Run(async delegate
		{
			if (loop != null)
			{
				try
				{
					await loop.WaitAsync(TimeSpan.FromMilliseconds(1200.0)).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
				}
			}
			try
			{
				await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
		});
	}

	public bool StopForExit(int timeoutMs = 2500)
	{
		Task loopTask;
		lock (_gate)
		{
			loopTask = _loopTask;
			StopLoopInternal(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFz(), resetFan: false);
		}
		try
		{
			loopTask?.Wait(Math.Min(1000, timeoutMs));
		}
		catch
		{
		}
		if (!ControlTaken)
		{
			return true;
		}
		Task<bool> task = Task.Run(async delegate
		{
			try
			{
				return await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
				return false;
			}
		});
		bool flag = task.Wait(timeoutMs) && task.Result;
		string message;
		if (!flag)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfA());
			defaultInterpolatedStringHandler.AppendFormatted(timeoutMs);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
			message = defaultInterpolatedStringHandler.ToStringAndClear();
			LogService.Warn(message);
		}
		else
		{
			message = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfa();
			LogService.Info(message);
		}
		return flag;
	}

	private int MeasurementFanPct()
	{
		double fanDefaultPctAtLoad = _settings.Settings.FanDefaultPctAtLoad;
		return Math.Clamp((fanDefaultPctAtLoad > 0.0) ? Math.Max((int)Math.Round(fanDefaultPctAtLoad), 55) : 70, 55, 85);
	}

	private void EnterSmartOwnership()
	{
		if (_smartOwnership == null)
		{
			_smartOwnership = GpuFanOwnership.Shared.Acquire(GpuFanTarget.Primary, GpuFanOwner.SmartFanCurve, "Smart Fan Curve");
		}
	}

	private void LeaveSmartOwnership()
	{
		IDisposable? smartOwnership = _smartOwnership;
		_smartOwnership = null;
		smartOwnership?.Dispose();
	}

	internal void EnterScanOwnership()
	{
		if (_scanOwnership == null)
		{
			_scanOwnership = GpuFanOwnership.Shared.Acquire(GpuFanTarget.Primary, GpuFanOwner.TemporarilySuspended, "GPU tuning scan");
		}
	}

	internal void LeaveScanOwnership()
	{
		IDisposable? scanOwnership = _scanOwnership;
		_scanOwnership = null;
		scanOwnership?.Dispose();
	}

	internal void AbortMeasurementOwnership()
	{
		lock (_gate)
		{
			_measHold = Math.Max(0, _measHold - 1);
		}
		LeaveScanOwnership();
	}

	public async Task<FanHold> HoldForMeasurementAsync()
	{
		bool restoreLoop;
		string restoreProfile;
		lock (_gate)
		{
			restoreLoop = _loopCts != null;
			restoreProfile = _loopProfileRaw;
			_measHold++;
			StopLoopInternal(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwV(), resetFan: false);
		}
		EnterScanOwnership();
		if (!ControlSupported || AmdWriteBlocked)
		{
			string text = ((!AmdFanUnsafe) ? ((!ControlSupported) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwW() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwv()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fww());
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwX() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwx());
			return new FanHold(this, pinned: false, 0, text, restoreLoop, restoreProfile);
		}
		int pct = MeasurementFanPct();
		bool flag;
		try
		{
			flag = await FanSetAsync(pct).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
			flag = false;
		}
		if (!flag)
		{
			string text2 = (AmdFan ? (AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFO()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwY());
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwy() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwZ());
			return new FanHold(this, pinned: false, 0, text2, restoreLoop, restoreProfile);
		}
		string value;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		try
		{
			await Task.Delay(3000).ConfigureAwait(continueOnCapturedContext: false);
			if (AmdFan)
			{
				AmdGpuService.Sensors sensors = AmdGpuService.ReadSensors();
				string text3;
				if ((object)sensors == null)
				{
					text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
					defaultInterpolatedStringHandler.AppendFormatted(sensors.FanPct);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjK());
					defaultInterpolatedStringHandler.AppendFormatted(sensors.FanRpm);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diX());
					text3 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				value = text3;
			}
			else
			{
				_health.KickGpuSensors(0);
				await Task.Delay(700).ConfigureAwait(continueOnCapturedContext: false);
				float? lastGpuFanPct = _health.LastGpuFanPct;
				string text4;
				if (lastGpuFanPct.HasValue)
				{
					float valueOrDefault = lastGpuFanPct.GetValueOrDefault();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
					text4 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
				}
				value = text4;
			}
		}
		catch
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(67, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwz());
		defaultInterpolatedStringHandler.AppendFormatted(pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXA());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkV());
		defaultInterpolatedStringHandler.AppendFormatted(restoreLoop ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj() + restoreProfile + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXB()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		FanHold fanHold = new FanHold(this, pinned: true, pct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), restoreLoop, restoreProfile);
		fanHold.StartKeepAlive();
		return fanHold;
	}

	private void StopLoopInternal(string reason, bool resetFan = true)
	{
		if (_loopCts == null)
		{
			return;
		}
		string loopProfile = _loopProfile;
		try
		{
			_loopCts.Cancel();
		}
		catch
		{
		}
		_loopCts.Dispose();
		_loopCts = null;
		_loopTask = null;
		LeaveSmartOwnership();
		_loopProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		_loopProfileRaw = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		_lastSentPct = -1;
		LiveTargetPct = null;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfB());
		defaultInterpolatedStringHandler.AppendFormatted(loopProfile);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFy());
		defaultInterpolatedStringHandler.AppendFormatted(reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!resetFan)
		{
			return;
		}
		Task.Run(async delegate
		{
			try
			{
				await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
		});
	}

	public static bool IsActiveKey(string k)
	{
		if (!IsProfileKey(k))
		{
			return k == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZX();
		}
		return true;
	}

	public (int min, int max) TargetRange()
	{
		AgentSettings settings = _settings.Settings;
		return (min: (int)Math.Round(settings.FanTargetMinC), max: (int)Math.Round(settings.FanTargetMaxC));
	}

	public bool TargetSupported()
	{
		var (num, num2) = TargetRange();
		if (_settings.Settings.FanScanDone && _settings.Settings.FanSlopeTrusted)
		{
			return num2 - num >= 4;
		}
		return false;
	}

	public int EstimateFanPctFor(double targetC)
	{
		AgentSettings settings = _settings.Settings;
		ScanAnchors scanAnchors = Anchors();
		if (settings.FanTempAt30C <= 0.0)
		{
			return 0;
		}
		return (int)Math.Clamp(Math.Round(((scanAnchors.DefPct > 0.0) ? (scanAnchors.DefPct + (targetC - scanAnchors.LoadC) / scanAnchors.SlopeCPerPct) : (30.0 + (targetC - settings.FanTempAt30C) / scanAnchors.SlopeCPerPct)) / 5.0) * 5.0, Math.Max(30, FloorDutyNow), 100.0);
	}

	private async Task ControlLoopAsync(string profile, CancellationToken ct)
	{
		_ = 7;
		try
		{
			if (profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZX())
			{
				await TargetLoopAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			FanZones zones = LoopZones(profile);
			FanLoopState state = new FanLoopState(Spec(profile), LoopZones(profile), FloorDutyNow);
			Stopwatch sw = Stopwatch.StartNew();
			int nullSamples = 0;
			bool failsafe = false;
			int kicksSeen = 0;
			CultureInfo ci = CultureInfo.InvariantCulture;
			double nextLogAt = 120.0;
			int takeovers = 0;
			int safetyTicks = 0;
			double lastSafetyLog = double.NegativeInfinity;
			bool rebuilt = false;
			double lastRebuildLog = double.NegativeInfinity;
			double onSec = 0.0;
			double onTempSum = 0.0;
			double onTempMax = 0.0;
			double onCmdSum = 0.0;
			int onCmdMax = 0;
			double prevNow = 0.0;
			DefaultInterpolatedStringHandler handler;
			DefaultInterpolatedStringHandler handler2;
			DefaultInterpolatedStringHandler handler3;
			try
			{
				while (!ct.IsCancellationRequested)
				{
					float? num = await SampleTempAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
					double now = sw.Elapsed.TotalSeconds;
					float valueOrDefault;
					double? livePct;
					float? lastGpuFanRpm;
					int? liveTarget;
					int num2;
					if (num.HasValue)
					{
						valueOrDefault = num.GetValueOrDefault();
						if (failsafe)
						{
							LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwg());
							failsafe = false;
						}
						nullSamples = 0;
						livePct = ((!state.LiveTarget.HasValue && zones.FanStop && (double)valueOrDefault >= zones.StartC - 2.0) ? LivePinPct() : null);
						lastGpuFanRpm = _health.LastGpuFanRpm;
						liveTarget = state.LiveTarget;
						int? ourPinPct = _ourPinPct;
						if (ourPinPct.HasValue)
						{
							int valueOrDefault2 = ourPinPct.GetValueOrDefault();
							if (livePct.HasValue)
							{
								num2 = ((Math.Abs(livePct.GetValueOrDefault() - (double)valueOrDefault2) <= 5.0) ? 1 : 0);
								goto IL_053a;
							}
						}
						num2 = 0;
						goto IL_053a;
					}
					if (SensorsGone)
					{
						await RetireOnSensorLossAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
						return;
					}
					nullSamples++;
					if ((!failsafe && nullSamples >= 5) || (failsafe && (DateTime.UtcNow - _lastReassertUtc).TotalSeconds >= 20.0))
					{
						if (!failsafe)
						{
							LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwR());
						}
						failsafe = true;
						LiveTargetPct = null;
						if (await FanSetAsync(100).ConfigureAwait(continueOnCapturedContext: false))
						{
							_lastSentPct = 100;
						}
						else
						{
							try
							{
								await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
							}
							catch
							{
							}
							_lastSentPct = -1;
						}
						_lastReassertUtc = DateTime.UtcNow;
					}
					goto IL_0f8c;
					IL_053a:
					bool flag = (byte)num2 != 0;
					FanTick tick = state.Tick(now, valueOrDefault, lastGpuFanRpm, livePct);
					LiveTargetPct = state.LiveTarget;
					LiveZone = state.Zone;
					if (tick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh())
					{
						rebuilt = false;
					}
					if (tick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU() && !liveTarget.HasValue && rebuilt)
					{
						rebuilt = false;
					}
					else if (tick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU() && !liveTarget.HasValue)
					{
						if (!flag)
						{
							takeovers++;
						}
						IFormatProvider formatProvider = ci;
						IFormatProvider provider = formatProvider;
						handler = new DefaultInterpolatedStringHandler(37, 5, formatProvider);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwH());
						handler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pU() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgJ());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
						handler.AppendFormatted(profile);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgv());
						handler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwh());
						handler.AppendFormatted(tick.Ema, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwI());
						handler.AppendFormatted(zones.StartC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TK());
						string text = string.Create(provider, ref handler);
						formatProvider = ci;
						IFormatProvider provider2 = formatProvider;
						handler2 = new DefaultInterpolatedStringHandler(21, 4, formatProvider);
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwi());
						string value;
						if (livePct.HasValue)
						{
							double valueOrDefault3 = livePct.GetValueOrDefault();
							handler3 = new DefaultInterpolatedStringHandler(1, 1);
							handler3.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							handler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
							value = handler3.ToStringAndClear();
						}
						else
						{
							value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
						}
						handler2.AppendFormatted(value);
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ask());
						string value2;
						if (lastGpuFanRpm.HasValue)
						{
							float valueOrDefault4 = lastGpuFanRpm.GetValueOrDefault();
							handler3 = new DefaultInterpolatedStringHandler(4, 1);
							handler3.AppendFormatted(valueOrDefault4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							handler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwj());
							value2 = handler3.ToStringAndClear();
						}
						else
						{
							value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwJ();
						}
						handler2.AppendFormatted(value2);
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
						handler2.AppendFormatted(tick.Pct);
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgL());
						handler2.AppendFormatted(tick.Note);
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						LogService.Info(text + string.Create(provider2, ref handler2));
						nextLogAt = Math.Min(nextLogAt, now + 30.0);
					}
					if (tick.Note == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyi())
					{
						safetyTicks++;
						if (now - lastSafetyLog >= 300.0)
						{
							lastSafetyLog = now;
							nextLogAt = Math.Min(nextLogAt, now + 30.0);
							IFormatProvider provider3 = ci;
							handler = new DefaultInterpolatedStringHandler(61, 4, provider3);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwK());
							handler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwk());
							handler.AppendFormatted(85);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwL());
							handler.AppendFormatted(profile);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
							handler.AppendFormatted(safetyTicks);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwl());
							LogService.Warn(string.Create(provider3, ref handler));
						}
					}
					double num3 = Math.Max(0.0, now - prevNow);
					prevNow = now;
					if (tick.Zone > 0)
					{
						int? liveTarget2 = state.LiveTarget;
						if (liveTarget2.HasValue)
						{
							int valueOrDefault5 = liveTarget2.GetValueOrDefault();
							onSec += num3;
							onTempSum += num3 * (double)valueOrDefault;
							onTempMax = Math.Max(onTempMax, valueOrDefault);
							onCmdSum += num3 * (double)valueOrDefault5;
							onCmdMax = Math.Max(onCmdMax, valueOrDefault5);
						}
					}
					if (now >= nextLogAt)
					{
						nextLogAt = now + ((!state.LiveTarget.HasValue || tick.Ema < zones.StartC) ? 600.0 : 120.0);
						IFormatProvider formatProvider2 = ci;
						IFormatProvider provider4 = formatProvider2;
						handler = new DefaultInterpolatedStringHandler(43, 5, formatProvider2);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwM());
						handler.AppendFormatted(profile);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
						handler.AppendFormatted(now / 60.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwm());
						handler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwN());
						handler.AppendFormatted(tick.Ema, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwn());
						handler.AppendFormatted(tick.Zone);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
						string text2 = string.Create(provider4, ref handler);
						formatProvider2 = ci;
						IFormatProvider provider5 = formatProvider2;
						handler2 = new DefaultInterpolatedStringHandler(11, 2, formatProvider2);
						int? liveTarget3 = state.LiveTarget;
						string value3;
						if (liveTarget3.HasValue)
						{
							int valueOrDefault6 = liveTarget3.GetValueOrDefault();
							handler3 = new DefaultInterpolatedStringHandler(5, 1);
							handler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwo());
							handler3.AppendFormatted(valueOrDefault6);
							handler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
							value3 = handler3.ToStringAndClear();
						}
						else
						{
							value3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwO();
						}
						handler2.AppendFormatted(value3);
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwP());
						float? lastGpuFanPct = _health.LastGpuFanPct;
						string value4;
						if (lastGpuFanPct.HasValue)
						{
							float valueOrDefault7 = lastGpuFanPct.GetValueOrDefault();
							handler3 = new DefaultInterpolatedStringHandler(1, 1);
							handler3.AppendFormatted(valueOrDefault7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							handler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
							value4 = handler3.ToStringAndClear();
						}
						else
						{
							value4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
						}
						handler2.AppendFormatted(value4);
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
						string text3 = string.Create(provider5, ref handler2);
						formatProvider2 = ci;
						IFormatProvider provider6 = formatProvider2;
						handler3 = new DefaultInterpolatedStringHandler(10, 2, formatProvider2);
						string value5;
						if (lastGpuFanRpm.HasValue)
						{
							float valueOrDefault8 = lastGpuFanRpm.GetValueOrDefault();
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
							defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwj());
							value5 = defaultInterpolatedStringHandler.ToStringAndClear();
						}
						else
						{
							value5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwJ();
						}
						handler3.AppendFormatted(value5);
						handler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwp());
						lastGpuFanPct = _health.LastGpuPowerW;
						string value6;
						if (lastGpuFanPct.HasValue)
						{
							float valueOrDefault9 = lastGpuFanPct.GetValueOrDefault();
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
							defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
							value6 = defaultInterpolatedStringHandler2.ToStringAndClear();
						}
						else
						{
							value6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
						}
						handler3.AppendFormatted(value6);
						LogService.Info(text2 + text3 + string.Create(provider6, ref handler3));
					}
					string action = tick.Action;
					if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU()))
					{
						bool flag2 = action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh();
						if (flag2)
						{
							flag2 = await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
						}
						if (flag2)
						{
							_lastSentPct = -1;
						}
					}
					else if (await FanSetAsync(tick.Pct).ConfigureAwait(continueOnCapturedContext: false))
					{
						_lastSentPct = tick.Pct;
					}
					if (state.StallKicks > kicksSeen)
					{
						kicksSeen = state.StallKicks;
						if (state.StalledRepeatedly)
						{
							int floorDutyNow = FloorDutyNow;
							int num4 = Math.Clamp(Math.Max(floorDutyNow, 30) + 5, 0, 80);
							if (num4 > floorDutyNow)
							{
								_settings.Settings.FanMinDutyLearned = num4;
								_settings.Save();
								handler = new DefaultInterpolatedStringHandler(48, 1);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwQ());
								handler.AppendFormatted(num4);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
								LogService.Warn(handler.ToStringAndClear());
							}
							kicksSeen = 0;
							state = new FanLoopState(Spec(profile), LoopZones(profile), FloorDutyNow);
							rebuilt = true;
							if (now - lastRebuildLog >= 300.0)
							{
								lastRebuildLog = now;
								IFormatProvider provider7 = ci;
								handler = new DefaultInterpolatedStringHandler(56, 2, provider7);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwq());
								handler.AppendFormatted(FloorDutyNow);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGm());
								handler.AppendFormatted(profile);
								LogService.Info(string.Create(provider7, ref handler));
							}
						}
					}
					goto IL_0f8c;
					IL_0f8c:
					await Task.Delay(1500, ct).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			finally
			{
				double totalMinutes = sw.Elapsed.TotalMinutes;
				if (totalMinutes >= 1.0)
				{
					IFormatProvider formatProvider3 = ci;
					IFormatProvider provider8 = formatProvider3;
					handler = new DefaultInterpolatedStringHandler(39, 3, formatProvider3);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwr());
					handler.AppendFormatted(profile);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					handler.AppendFormatted(totalMinutes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwS());
					handler.AppendFormatted(onSec / 60.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bu());
					string text4 = string.Create(provider8, ref handler);
					string text5;
					if (!(onSec > 0.0))
					{
						text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					}
					else
					{
						formatProvider3 = ci;
						IFormatProvider provider9 = formatProvider3;
						handler2 = new DefaultInterpolatedStringHandler(36, 4, formatProvider3);
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fws());
						handler2.AppendFormatted(onTempSum / onSec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAH());
						handler2.AppendFormatted(onTempMax, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwT());
						handler2.AppendFormatted(onCmdSum / onSec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAH());
						handler2.AppendFormatted(onCmdMax);
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
						text5 = string.Create(provider9, ref handler2);
					}
					formatProvider3 = ci;
					IFormatProvider provider10 = formatProvider3;
					handler3 = new DefaultInterpolatedStringHandler(29, 2, formatProvider3);
					handler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwt());
					handler3.AppendFormatted(takeovers);
					handler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwU());
					handler3.AppendFormatted(safetyTicks);
					LogService.Info(text4 + text5 + string.Create(provider10, ref handler3));
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwu() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	private async Task TargetLoopAsync(CancellationToken ct)
	{
		AgentSettings settings = _settings.Settings;
		double startDuty = ((double?)LiveTargetPct) ?? Math.Max(settings.FanDefaultPctAtLoad, 30.0);
		FanTargetState st = new FanTargetState(settings.FanTargetTempC, Anchors().SlopeCPerPct, FloorDutyNow, startDuty);
		Stopwatch sw = Stopwatch.StartNew();
		int nullSamples = 0;
		bool failsafe = false;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZQ());
		defaultInterpolatedStringHandler.AppendFormatted(settings.FanTargetTempC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		while (!ct.IsCancellationRequested)
		{
			float? num = await SampleTempAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
			double totalSeconds = sw.Elapsed.TotalSeconds;
			if (num.HasValue)
			{
				float valueOrDefault = num.GetValueOrDefault();
				if (failsafe)
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZq());
					failsafe = false;
				}
				nullSamples = 0;
				FanTick tick = st.Tick(totalSeconds, valueOrDefault);
				LiveTargetPct = st.LiveTarget;
				LiveZone = tick.Zone;
				TargetUnreachable = st.Unreachable;
				string action = tick.Action;
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU()))
				{
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh())
					{
						if (await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false))
						{
							_lastSentPct = -1;
						}
						_lastReassertUtc = DateTime.UtcNow;
					}
					else if (_lastSentPct >= 0 && (DateTime.UtcNow - _lastReassertUtc).TotalSeconds >= 20.0)
					{
						await FanSetAsync(_lastSentPct).ConfigureAwait(continueOnCapturedContext: false);
						_lastReassertUtc = DateTime.UtcNow;
					}
				}
				else
				{
					if (await FanSetAsync(tick.Pct).ConfigureAwait(continueOnCapturedContext: false))
					{
						_lastSentPct = tick.Pct;
					}
					_lastReassertUtc = DateTime.UtcNow;
				}
			}
			else
			{
				if (SensorsGone)
				{
					await RetireOnSensorLossAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
					break;
				}
				nullSamples++;
				if ((!failsafe && nullSamples >= 5) || (failsafe && (DateTime.UtcNow - _lastReassertUtc).TotalSeconds >= 20.0))
				{
					if (!failsafe)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fwR());
					}
					failsafe = true;
					LiveTargetPct = null;
					if (await FanSetAsync(100).ConfigureAwait(continueOnCapturedContext: false))
					{
						_lastSentPct = 100;
					}
					else
					{
						try
						{
							await FanResetAsync().ConfigureAwait(continueOnCapturedContext: false);
						}
						catch
						{
						}
						_lastSentPct = -1;
					}
					_lastReassertUtc = DateTime.UtcNow;
				}
			}
			await Task.Delay(2000, ct).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public static IEnumerable<string> Simulate(string profile, IEnumerable<double> temps, double idleC = 40.0, double idleMaxC = 44.0, double loadC = 71.0, double? rpm = 1200.0)
	{
		FanProfileSpec spec = Spec(profile);
		FanZones zones = BuildZones(spec, SanitizeAnchors(idleC, idleMaxC, loadC, -0.18));
		FanLoopState st = new FanLoopState(spec, zones, 0);
		double now = 0.0;
		int lastPct = -1;
		int changes = 0;
		int fanCycles = 0;
		bool wasOn = !zones.FanStop;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyy());
		defaultInterpolatedStringHandler.AppendFormatted(profile);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyZ());
		defaultInterpolatedStringHandler.AppendFormatted(zones.StopC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azF());
		defaultInterpolatedStringHandler.AppendFormatted(zones.StartC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azf());
		defaultInterpolatedStringHandler.AppendFormatted(zones.HoldEndC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azG());
		defaultInterpolatedStringHandler.AppendFormatted(zones.RecoverEndC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyz());
		defaultInterpolatedStringHandler.AppendFormatted(zones.FanStop);
		yield return defaultInterpolatedStringHandler.ToStringAndClear();
		yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZA();
		foreach (double temp in temps)
		{
			FanTick fanTick = st.Tick(now, temp, (lastPct >= 0) ? rpm : null);
			int num = ((!(fanTick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh())) ? fanTick.Pct : 0);
			if (fanTick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU())
			{
				if (num != lastPct)
				{
					changes++;
				}
				lastPct = num;
			}
			else if (fanTick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh())
			{
				lastPct = -1;
			}
			bool flag = fanTick.Zone > 0 && fanTick.Action != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh();
			if (flag != wasOn)
			{
				fanCycles++;
				wasOn = flag;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 7);
			defaultInterpolatedStringHandler.AppendFormatted(now, 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(temp, 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(fanTick.Ema, 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(fanTick.Zone, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted<string>(fanTick.Action, -8);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(num, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(fanTick.Note);
			yield return defaultInterpolatedStringHandler.ToStringAndClear();
			now += 1.5;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZa());
		defaultInterpolatedStringHandler.AppendFormatted(changes);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZB());
		defaultInterpolatedStringHandler.AppendFormatted(fanCycles);
		yield return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static IEnumerable<string> SimulateTarget(double targetC, double loadC, double slope, double defPct = 55.0, int steps = 120, double tauSec = 40.0, double deadSec = 15.0, double loadShiftAt = -1.0, double loadShiftC = 0.0, int tailWindow = 60)
	{
		FanTargetState st = new FanTargetState(targetC, slope, 0, defPct);
		double temp = loadC;
		double now = 0.0;
		Queue<double> delay = new Queue<double>();
		int num = Math.Max(1, (int)Math.Round(deadSec / 2.0));
		for (int j = 0; j < num; j++)
		{
			delay.Enqueue(defPct);
		}
		int sent = (int)defPct;
		double settleAt = -1.0;
		int changes = 0;
		double extraLoad = 0.0;
		bool crossed = false;
		bool startAbove = loadC > targetC;
		double maxOver = 0.0;
		List<int> tailPcts = new List<int>();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZb());
		defaultInterpolatedStringHandler.AppendFormatted(targetC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fyL());
		defaultInterpolatedStringHandler.AppendFormatted(loadC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZC());
		defaultInterpolatedStringHandler.AppendFormatted(slope, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZc());
		defaultInterpolatedStringHandler.AppendFormatted(tauSec);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZD());
		defaultInterpolatedStringHandler.AppendFormatted(deadSec);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
		yield return defaultInterpolatedStringHandler.ToStringAndClear();
		yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZd();
		for (int i = 0; i < steps; i++)
		{
			if (loadShiftAt > 0.0 && now >= loadShiftAt)
			{
				extraLoad = loadShiftC;
			}
			FanTick fanTick = st.Tick(now, temp);
			if (fanTick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU())
			{
				if (fanTick.Pct != sent)
				{
					changes++;
				}
				sent = fanTick.Pct;
			}
			else if (fanTick.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh())
			{
				sent = 30;
			}
			delay.Enqueue(sent);
			double num2 = delay.Dequeue();
			double num3 = loadC + extraLoad + slope * (num2 - defPct);
			temp += (num3 - temp) * (2.0 / tauSec);
			if (!crossed && (startAbove ? (temp <= targetC) : (temp >= targetC)))
			{
				crossed = true;
			}
			if (crossed)
			{
				double num4 = (startAbove ? (targetC - temp) : (temp - targetC));
				if (num4 > maxOver)
				{
					maxOver = num4;
				}
			}
			if (settleAt < 0.0 && Math.Abs(temp - targetC) <= 1.0)
			{
				settleAt = now;
			}
			if (i >= steps - tailWindow)
			{
				tailPcts.Add(sent);
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 5);
			defaultInterpolatedStringHandler.AppendFormatted(now, 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(temp, 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(fanTick.Ema, 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(sent, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(fanTick.Note);
			yield return defaultInterpolatedStringHandler.ToStringAndClear() + (st.Unreachable ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			now += 2.0;
		}
		double num5 = temp;
		int value = ((tailPcts.Count > 0) ? (tailPcts.Max() - tailPcts.Min()) : 0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(93, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZe());
		defaultInterpolatedStringHandler.AppendFormatted(num5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZF());
		defaultInterpolatedStringHandler.AppendFormatted(num5 - targetC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZf());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZG());
		defaultInterpolatedStringHandler.AppendFormatted(maxOver, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZg());
		defaultInterpolatedStringHandler.AppendFormatted((settleAt < 0.0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDS() : (settleAt.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZH());
		defaultInterpolatedStringHandler.AppendFormatted(changes);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZh());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZI());
		defaultInterpolatedStringHandler.AppendFormatted(st.Unreachable);
		yield return defaultInterpolatedStringHandler.ToStringAndClear();
	}
}
