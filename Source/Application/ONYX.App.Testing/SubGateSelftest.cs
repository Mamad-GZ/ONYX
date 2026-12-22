using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ONYX.App.Engine;
using ONYX.App.Forms;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class SubGateSelftest
{
	private static int _fails;

	private static int _passes;

	private static void C(string name, string got, string want, string why)
	{
		if (got == want)
		{
			_passes++;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qt());
			defaultInterpolatedStringHandler.AppendFormatted<string>(name, -34);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(why);
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else
		{
			_fails++;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(27, 4);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qs());
			defaultInterpolatedStringHandler2.AppendFormatted<string>(name, -34);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QW());
			defaultInterpolatedStringHandler2.AppendFormatted(want);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qw());
			defaultInterpolatedStringHandler2.AppendFormatted(got);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYc());
			defaultInterpolatedStringHandler2.AppendFormatted(why);
			Console.WriteLine(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
	}

	private static string B(bool v)
	{
		if (!v)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR();
	}

	public static int Run()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYD());
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYd());
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYq());
		string[] blockedKeys = new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYR() };
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYr(), B(NetworkEnforcementService.ShouldBlock(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYR(), blockedKeys, isMicrosoft: false, msAuto: false)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYS());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYt(), B(NetworkEnforcementService.ShouldBlock(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYU(), Array.Empty<string>(), isMicrosoft: true, msAuto: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYu());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYV(), B(NetworkEnforcementService.ShouldBlock(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYU(), Array.Empty<string>(), isMicrosoft: true, msAuto: false)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYv());
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYW());
		D3dKmt.HagsCaps next = new D3dKmt.HagsCaps(Supported: false, Enabled: false, EnabledByDefault: false);
		D3dKmt.HagsCaps next2 = new D3dKmt.HagsCaps(Supported: true, Enabled: true, EnabledByDefault: false);
		D3dKmt.HagsCaps next3 = new D3dKmt.HagsCaps(Supported: true, Enabled: false, EnabledByDefault: false);
		D3dKmt.HagsCaps hagsCaps = D3dKmt.Fold(D3dKmt.Fold(null, next), next2);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYw(), B(hagsCaps.Enabled), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYx(), B(hagsCaps.Supported), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYY());
		D3dKmt.HagsCaps hagsCaps2 = D3dKmt.Fold(D3dKmt.Fold(null, next2), next);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYy(), B(hagsCaps2.Enabled == hagsCaps.Enabled && hagsCaps2.Supported == hagsCaps.Supported), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYZ());
		D3dKmt.HagsCaps hagsCaps3 = D3dKmt.Fold(D3dKmt.Fold(null, next), next3);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYz(), B(hagsCaps3.Enabled), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyA());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cya(), B(hagsCaps3.Supported), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyB());
		D3dKmt.HagsCaps hagsCaps4 = D3dKmt.Fold(null, next);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyb(), B(hagsCaps4.Supported), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyC());
		GpuFanTarget ownPrimary = new GpuFanTarget("nvidia", "NVIDIA GeForce RTX 4090");
		GpuFanTarget ownSame = new GpuFanTarget("nvidia", "NVIDIA GeForce RTX 4090");
		GpuFanTarget ownOther = new GpuFanTarget("nvidia", "NVIDIA GeForce RTX 3060");
		GpuFanTarget ownAmd = new GpuFanTarget("amd", "AMD Radeon RX 7900 XTX");
		GpuFanOwnership own = GpuFanOwnership.Shared;
		IDisposable ownScan1 = own.Acquire(ownPrimary, GpuFanOwner.TemporarilySuspended, "selftest");
		C("own/scan", B(own.OwnerFor(ownSame) == GpuFanOwner.TemporarilySuspended), B(true), "scan owns the matching GPU");
		C("own/other-model", B(own.OwnerFor(ownOther) == GpuFanOwner.Normal), B(true), "another GPU of the same vendor stays normal");
		C("own/other-vendor", B(own.OwnerFor(ownAmd) == GpuFanOwner.Normal), B(true), "another vendor stays normal");
		IDisposable ownScan2 = own.Acquire(ownPrimary, GpuFanOwner.TemporarilySuspended, "selftest");
		ownScan1.Dispose();
		C("own/refcount", B(own.OwnerFor(ownSame) == GpuFanOwner.TemporarilySuspended), B(true), "a second scan lease keeps ownership");
		ownScan2.Dispose();
		C("own/released", B(own.OwnerFor(ownSame) == GpuFanOwner.Normal), B(true), "all scan leases released");
		IDisposable ownSmart = own.Acquire(ownPrimary, GpuFanOwner.SmartFanCurve, "selftest");
		C("own/smart", B(own.OwnerFor(ownSame) == GpuFanOwner.SmartFanCurve), B(true), "the curve owns the GPU");
		IDisposable ownScan3 = own.Acquire(ownPrimary, GpuFanOwner.TemporarilySuspended, "selftest");
		C("own/priority", B(own.OwnerFor(ownSame) == GpuFanOwner.TemporarilySuspended), B(true), "a scan outranks the curve");
		ownScan3.Dispose();
		C("own/back-to-smart", B(own.OwnerFor(ownSame) == GpuFanOwner.SmartFanCurve), B(true), "curve ownership resumes");
		ownSmart.Dispose();
		ownSmart.Dispose();
		C("own/idempotent", B(own.OwnerFor(ownSame) == GpuFanOwner.Normal), B(true), "double dispose is safe");
		PumpSink diedSink = new PumpSink();
		TuneOutcome diedOutcome = TunePump.Drive(new TuneCtx(), PumpIntents(), diedSink);
		C("pump/died-stops", B(!diedOutcome.Finished), B(true), "a died step stops the scan");
		C("pump/died-restores", B(diedSink.Restored), B(true), "stock is restored after a death");
		C("pump/died-recovers", B(diedSink.Recovered), B(true), "the driver is recovered after a death");
		C("pump/died-no-next-step", B(diedSink.Executed == 1), B(true), "no step runs after a death");
		PumpSink cancelSink = new PumpSink { Abort = AbortReason.Cancelled };
		TuneOutcome cancelOutcome = TunePump.Drive(new TuneCtx(), PumpIntents(), cancelSink);
		C("pump/cancel-stops", B(!cancelOutcome.Finished && cancelSink.Executed == 0 && cancelSink.Restored), B(true), "cancellation stops before the first step");
		TuneCtx timeoutCtx = new TuneCtx { RecipeTimeoutStrikes = 1 };
		PumpSink timeoutSink = new PumpSink { Timeout = true };
		TuneOutcome timeoutOutcome = TunePump.Drive(timeoutCtx, PumpIntents(), timeoutSink);
		C("pump/timeout-stops", B(!timeoutOutcome.Finished && timeoutSink.Executed == 1 && timeoutSink.Restored), B(true), "a timeout strike stops the scan");
		static IEnumerable<TuneIntent> PumpIntents()
		{
			yield return new TuneIntent.Bench(1, Sampled: true, "first");
			yield return new TuneIntent.Bench(1, Sampled: true, "second");
		}
		Console.WriteLine();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPe());
		defaultInterpolatedStringHandler.AppendFormatted(_passes);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPF());
		defaultInterpolatedStringHandler.AppendFormatted(_fails);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPf());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return (_fails != 0) ? 1 : 0;
	}

	private sealed class PumpSink : TunePump.ISink
	{
		public int Executed;

		public bool Restored;

		public bool Recovered;

		public AbortReason Abort;

		public bool Timeout;

		public TuneObs Execute(TuneIntent intent)
		{
			Executed++;
			if (Timeout)
			{
				return new TuneObs.Gate(false, false, false, "timeout", default(BenchObserved), false, default(MeasurementFailure), true);
			}
			return new TuneObs.Gate(false, true, false, "died", default(BenchObserved));
		}

		public AbortReason ShouldAbort()
		{
			return Abort;
		}

		public void RestoreStock()
		{
			Restored = true;
		}

		public void RecoverDriver()
		{
			Recovered = true;
		}

		public void PreCool()
		{
		}

		public bool CoolDown()
		{
			return true;
		}
	}
}
