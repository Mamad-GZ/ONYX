using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class OnyxWakeEntitlements
{
	[CompilerGenerated]
	private Func<OnyxWakeSnapshot> _003Ccapture_003EP;

	[CompilerGenerated]
	private IOnyxWakeBoundary _003Cboundary_003EP;

	private readonly SemaphoreSlim _gate;

	private string? _applied;

	private DateTime _retryAfter;

	public OnyxWakeEntitlements(Func<OnyxWakeSnapshot> capture, IOnyxWakeBoundary boundary)
	{
		_003Ccapture_003EP = capture;
		_003Cboundary_003EP = boundary;
		_gate = new SemaphoreSlim(1, 1);

	}

	private static string Fingerprint(OnyxWakeSnapshot snapshot)
	{
		return snapshot.TestPending + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + string.Join(';', snapshot.Plans.Select(delegate(OnyxWakePlan p)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
			defaultInterpolatedStringHandler.AppendFormatted(p.Id);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(p.Time);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(p.Days);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(p.Enabled);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}));
	}

	internal async Task ReconcileAsync()
	{
		if (!(await _gate.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return;
		}
		try
		{
			if (DateTime.UtcNow < _retryAfter)
			{
				return;
			}
			OnyxWakeSnapshot initial = _003Ccapture_003EP();
			string fingerprint = Fingerprint(initial);
			if (_applied == fingerprint)
			{
				return;
			}
			if (initial.Plans.Length == 0 && !initial.TestPending)
			{
				_applied = fingerprint;
				return;
			}
			_applied = null;
			bool contextChanged = false;
			if (!(await _003Cboundary_003EP.ReadyAsync().ConfigureAwait(continueOnCapturedContext: false)))
			{
				_retryAfter = DateTime.UtcNow.AddSeconds(30.0);
				return;
			}
			bool flag = true;
			OnyxWakePlan[] plans = initial.Plans;
			OnyxWakePlan[] array = plans;
			foreach (OnyxWakePlan previous in array)
			{
				OnyxWakeSnapshot onyxWakeSnapshot = Observe();
				OnyxWakePlan plan = onyxWakeSnapshot.Plans.FirstOrDefault((OnyxWakePlan p) => p.Id == previous.Id);
				if ((object)plan != null && plan.Enabled)
				{
					bool flag2 = flag;
					bool flag3 = flag2;
					flag = flag3 & await _003Cboundary_003EP.SetAsync(plan).ConfigureAwait(continueOnCapturedContext: false);
					OnyxWakeSnapshot onyxWakeSnapshot2 = Observe();
					if (onyxWakeSnapshot2.Plans.FirstOrDefault((OnyxWakePlan p) => p.Id == previous.Id) != plan)
					{
						flag2 = flag;
						flag3 = flag2;
						flag = flag3 & await _003Cboundary_003EP.DeleteAsync(previous.Id).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
				else
				{
					bool flag4 = flag;
					bool flag3 = flag4;
					flag = flag3 & await _003Cboundary_003EP.DeleteAsync(previous.Id).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			Observe();
			if (flag)
			{
				_applied = (contextChanged ? null : fingerprint);
				_retryAfter = DateTime.MinValue;
			}
			else
			{
				_retryAfter = DateTime.UtcNow.AddSeconds(30.0);
			}
			OnyxWakeSnapshot Observe()
			{
				OnyxWakeSnapshot onyxWakeSnapshot3 = _003Ccapture_003EP();
				contextChanged |= Fingerprint(onyxWakeSnapshot3) != fingerprint;
				return onyxWakeSnapshot3;
			}
		}
		catch (Exception ex)
		{
			_retryAfter = DateTime.UtcNow.AddSeconds(30.0);
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNA() + ex.GetType().Name);
		}
		finally
		{
			_gate.Release();
		}
	}
}
