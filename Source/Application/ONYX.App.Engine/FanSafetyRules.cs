using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.App.Engine;

/// <summary>
/// Pure safety and shaping rules for the Fan Control tab. No hardware, no
/// services and no UI: FanControlHub feeds these helpers with the values it
/// discovered, and the fan selftests exercise them directly.
///
/// The rules are deliberately conservative:
///  - a pump is never stopped and never goes below <see cref="PumpFloorPct"/>;
///  - stopping a fan requires an explicit opt-in AND a calibration that
///    observed the fan coming back from a stop;
///  - a critical temperature always wins and snaps to full speed;
///  - the only duty window is the hardware control range — ONYX applies no
///    minimum/maximum limits of its own.
/// </summary>
internal static class FanSafetyRules
{
	internal const double PumpFloorPct = 30.0;
	internal const double EmergencyTempC = 92.0;
	internal const double MinValidTempC = 1.0;
	internal const double MaxValidTempC = 130.0;
	internal const int MinCurvePoints = 2;
	internal const int MaxCurvePoints = 12;

	internal const string RolePump = "pump";
	internal const string RoleCpu = "cpu";
	internal const string RoleGpu = "gpu";
	internal const string RoleCase = "case";

	internal enum DutyReason
	{
		Normal,
		Floor,
		Cap,
		FullSpeed,
		Emergency,
		Stop,
		PumpFloor
	}

	internal readonly record struct DutyDecision(double Duty, DutyReason Reason)
	{
		public bool IsStopped => Duty <= 0.0;
	}

	internal static bool IsPump(string role)
	{
		return string.Equals(role, RolePump, StringComparison.OrdinalIgnoreCase);
	}

	internal static double Clamp(double value, double min, double max)
	{
		if (double.IsNaN(value))
		{
			return min;
		}
		return Math.Max(min, Math.Min(max, value));
	}

	internal static bool IsValidTemp(double? value)
	{
		return value.HasValue && value.Value > MinValidTempC && value.Value < MaxValidTempC;
	}

	/// <summary>Classifies a fan/header name into a control role.</summary>
	internal static string RoleOf(string name)
	{
		string text = (name ?? string.Empty).ToUpperInvariant();
		if (text.Contains("PUMP") || text.Contains("AIO") || text.Contains("WATER") ||
		    text.Contains("W_PUMP") || text.Contains("WC_") || text.Contains("_WC"))
		{
			return RolePump;
		}
		if (text.Contains("GPU"))
		{
			return RoleGpu;
		}
		if (text.Contains("CPU"))
		{
			return RoleCpu;
		}
		return RoleCase;
	}

	/// <summary>Classifies a LibreHardwareMonitor hardware type name for the UI.</summary>
	internal static string KindOf(string hardwareType)
	{
		string text = (hardwareType ?? string.Empty).ToUpperInvariant();
		if (text.Contains("CPU"))
		{
			return "cpu";
		}
		if (text.Contains("GPU"))
		{
			return "gpu";
		}
		if (text.Contains("MOTHERBOARD"))
		{
			return "motherboard";
		}
		if (text.Contains("CONTROLLER") || text.Contains("EMBEDDED"))
		{
			return "controller";
		}
		if (text.Contains("STORAGE"))
		{
			return "storage";
		}
		return "other";
	}

	/// <summary>
	/// Startup assist only: a calibrated start duty is used to get the fan
	/// spinning, never as a permanent running floor. Once the fan reports RPM
	/// the normal target applies.
	/// </summary>
	internal static double StartupKick(double desired, double startDuty, double controlMax, bool alreadyRunning)
	{
		if (alreadyRunning || desired <= 0.0 || startDuty <= 0.0)
		{
			return desired;
		}
		return Math.Min(Clamp(controlMax, 0.0, 100.0), Math.Max(desired, startDuty));
	}

	internal static bool StartupConfirmed(double? rpm)
	{
		return rpm.HasValue && rpm.Value > 0.5;
	}

	/// <summary>
	/// A calibrated start duty is only usable when it leaves a real control
	/// range. 100% (or anything at the top of the range) would pin the fan and
	/// disable every preset, so it is treated as an invalid measurement.
	/// </summary>
	internal static bool IsPlausibleStartDuty(double start, double controlMin, double controlMax)
	{
		if (double.IsNaN(start) || start <= 0.0 || start >= 95.0)
		{
			return false;
		}
		double max = Clamp(controlMax, 1.0, 100.0);
		return start < max && start <= 90.0;
	}

	/// <summary>Validation for a calibration record restored from disk.</summary>
	internal static bool IsAcceptableCalibration(double start, double controlMin, double controlMax)
	{
		return start >= 0.0 && IsPlausibleStartDuty(start, controlMin, controlMax);
	}

	internal static bool IsPlausibleStopDuty(double stop, double controlMin, double controlMax)
	{
		if (double.IsNaN(stop) || stop <= 0.0 || stop >= 95.0)
		{
			return false;
		}
		double max = Clamp(controlMax, 1.0, 100.0);
		return stop < max && stop <= 90.0;
	}

	/// <summary>
	/// Resolves the duty actually written to hardware for one tick. This is the
	/// single place where stops, floors, caps and rescue speeds are ordered.
	/// </summary>
	internal static DutyDecision ResolveDuty(
		double desired,
		double controlMin,
		double controlMax,
		double stopPct,
		bool allowStop,
		string role,
		bool emergency)
	{
		double min = Clamp(controlMin, 0.0, 100.0);
		double max = Clamp(controlMax, 0.0, 100.0);
		if (max < min)
		{
			max = min;
		}
		bool pump = IsPump(role);
		if (emergency)
		{
			return new DutyDecision(Clamp(100.0, min, max), DutyReason.Emergency);
		}
		if (pump)
		{
			allowStop = false;
		}
		// A stop is only honored when stop capability has been confirmed and
		// the selected curve actually asks for zero.
		if (allowStop && desired <= 0.5)
		{
			return new DutyDecision(0.0, DutyReason.Stop);
		}
		double duty = Clamp(desired, min, max);
		double runningFloor = Clamp(stopPct, min, max);
		if (pump)
		{
			runningFloor = Math.Max(runningFloor, Math.Min(max, PumpFloorPct));
		}
		// Stop% is only a running boundary while stopping is not allowed. With
		// Allow Fan Stop the curve is free to go lower or stop entirely.
		if (!allowStop && duty < runningFloor)
		{
			return new DutyDecision(runningFloor, pump && runningFloor >= PumpFloorPct ? DutyReason.PumpFloor : DutyReason.Floor);
		}
		return new DutyDecision(duty, DutyReason.Normal);
	}
	/// <summary>
	/// Normalizes a curve: drops malformed points, clamps ranges, sorts by
	/// temperature and collapses duplicate temperatures (last wins).
	/// </summary>
	internal static List<double[]> SanitizeCurve(IEnumerable<double[]>? points)
	{
		List<double[]> clean = new List<double[]>();
		if (points == null)
		{
			return clean;
		}
		foreach (double[] p in points)
		{
			if (p == null || p.Length < 2 || double.IsNaN(p[0]) || double.IsNaN(p[1]))
			{
				continue;
			}
			double t = Clamp(p[0], 0.0, MaxValidTempC);
			double d = Clamp(p[1], 0.0, 100.0);
			double[]? existing = clean.FirstOrDefault(x => Math.Abs(x[0] - t) < 0.25);
			if (existing != null)
			{
				existing[1] = d;
			}
			else
			{
				clean.Add(new double[] { t, d });
			}
		}
		clean.Sort((a, b) => a[0].CompareTo(b[0]));
		if (clean.Count > MaxCurvePoints)
		{
			clean = clean.Take(MaxCurvePoints).ToList();
		}
		return clean;
	}

	internal static bool CurveIsUsable(IEnumerable<double[]>? points)
	{
		List<double[]> clean = SanitizeCurve(points);
		return clean.Count >= MinCurvePoints;
	}

	/// <summary>
	/// Per-fan quick presets. The pump shape keeps a high idle duty so the
	/// loop keeps moving even when the CPU is cold.
	/// </summary>
	/// <summary>
	/// Per-fan quick presets migrated from the reference fan card. The shapes
	/// differ by control kind (case, GPU, CPU/AIO pump) and by preset. They are
	/// four-point curves by design; ONYX's editor can still extend them to 12.
	/// </summary>
	internal static (double T, double P)[] PresetCurve(string preset, string role)
	{
		string p = (preset ?? string.Empty).ToLowerInvariant();
		if (p == "performance")
		{
			p = "cool";
		}
		if (IsPump(role))
		{
			return p switch
			{
				"silent" => new[] { (50.0, 30.0), (60.0, 35.0), (80.0, 60.0), (100.0, 100.0) },
				"cool" => new[] { (45.0, 35.0), (55.0, 45.0), (65.0, 75.0), (100.0, 100.0) },
				_ => new[] { (45.0, 30.0), (55.0, 35.0), (65.0, 60.0), (100.0, 100.0) }
			};
		}
		if (string.Equals(role, RoleGpu, StringComparison.OrdinalIgnoreCase))
		{
			return p switch
			{
				"silent" => new[] { (60.0, 0.0), (65.0, 30.0), (70.0, 60.0), (100.0, 100.0) },
				"cool" => new[] { (60.0, 30.0), (65.0, 40.0), (70.0, 75.0), (100.0, 100.0) },
				_ => new[] { (60.0, 0.0), (65.0, 35.0), (70.0, 70.0), (100.0, 100.0) }
			};
		}
		if (string.Equals(role, RoleCpu, StringComparison.OrdinalIgnoreCase))
		{
			return p switch
			{
				"silent" => new[] { (50.0, 30.0), (60.0, 35.0), (80.0, 60.0), (100.0, 100.0) },
				"cool" => new[] { (45.0, 35.0), (55.0, 45.0), (65.0, 75.0), (100.0, 100.0) },
				_ => new[] { (45.0, 30.0), (55.0, 35.0), (65.0, 60.0), (100.0, 100.0) }
			};
		}
		return p switch
		{
			"silent" => new[] { (50.0, 0.0), (60.0, 30.0), (80.0, 60.0), (100.0, 100.0) },
			"cool" => new[] { (45.0, 30.0), (60.0, 50.0), (75.0, 80.0), (100.0, 100.0) },
			_ => new[] { (45.0, 0.0), (60.0, 35.0), (70.0, 60.0), (100.0, 100.0) }
		};
	}

	/// <summary>Structural equality for the fan settings snapshot.</summary>
	internal static bool SettingsEqual(
		bool aEnabled, string aMode, string aPreset, string aSource,
		double aMinTemp, double aMinPct, double aMaxTemp, double aMaxPct, double aFixedPct,
		bool aAllowStop, double aStartPct, double aStopPct,
		double aSpinUp, double aSpinDown, double aResponse, double aHysteresis, IReadOnlyList<double[]> aCurve,
		bool bEnabled, string bMode, string bPreset, string bSource,
		double bMinTemp, double bMinPct, double bMaxTemp, double bMaxPct, double bFixedPct,
		bool bAllowStop, double bStartPct, double bStopPct,
		double bSpinUp, double bSpinDown, double bResponse, double bHysteresis, IReadOnlyList<double[]> bCurve)
	{
		if (aEnabled != bEnabled || aMode != bMode || aPreset != bPreset || aSource != bSource ||
		    aMinTemp != bMinTemp || aMinPct != bMinPct || aMaxTemp != bMaxTemp || aMaxPct != bMaxPct ||
		    aFixedPct != bFixedPct ||
		    aAllowStop != bAllowStop || aStartPct != bStartPct || aStopPct != bStopPct || aSpinUp != bSpinUp || aSpinDown != bSpinDown ||
		    aResponse != bResponse || aHysteresis != bHysteresis || aCurve.Count != bCurve.Count)
		{
			return false;
		}
		for (int i = 0; i < aCurve.Count; i++)
		{
			if (aCurve[i].Length != bCurve[i].Length || aCurve[i][0] != bCurve[i][0] || aCurve[i][1] != bCurve[i][1])
			{
				return false;
			}
		}
		return true;
	}

	internal readonly record struct CalibrationStep(double Duty, int HoldMs, bool Ascending = false);

	/// <summary>
	/// A conservative calibration walk: verify the tachometer at full speed,
	/// step down to the driver minimum, then step back up to find the restart
	/// duty. It never goes below the driver minimum, so it cannot stop a fan
	/// that the hardware did not already allow to stop.
	/// </summary>
	internal static List<CalibrationStep> CalibrationPlan(double currentPct, double controlMin, double controlMax)
	{
		double max = Clamp(controlMax, 1.0, 100.0);
		double min = Clamp(controlMin, 0.0, max);
		List<CalibrationStep> steps = new List<CalibrationStep>();
		steps.Add(new CalibrationStep(max, 2500));
		double down = Math.Max(min, Math.Min(max, Math.Round(currentPct)));
		for (double d = down; d > min + 0.5; d -= 10.0)
		{
			steps.Add(new CalibrationStep(Math.Max(min, d), 2200));
		}
		steps.Add(new CalibrationStep(min, 3000));
		for (double d = min; d < max - 0.5; d += 5.0)
		{
			steps.Add(new CalibrationStep(Math.Min(max, d + 5.0), 2500, Ascending: true));
		}
		return steps;
	}

	internal enum CalibrationOutcome
	{
		Success,
		NoTachometer,
		DidNotStart,
		Inconclusive,
		HighStartUnverified
	}

	internal readonly record struct CalibrationResult(bool Tachometer, bool ObservedStop, double StartDuty, double MinDuty, CalibrationOutcome Outcome)
	{
		public bool Usable => Outcome == CalibrationOutcome.Success;
	}

	/// <summary>
	/// One calibration step: the duty that was written and every fresh tach
	/// read taken while the fan settled at that duty. A read that could not be
	/// taken (missing sensor value, failed update) is simply absent, so a stale
	/// or non-updated reading is never counted as an independent sample.
	/// </summary>
	internal readonly record struct CalibrationSample(double Duty, IReadOnlyList<double> Reads);

	internal enum RpmState
	{
		Unknown = 0,
		Stopped = 1,
		Running = 2
	}

	/// <summary>
	/// Classifies one step from its fresh reads. A step counts as stopped only
	/// when every fresh read is below the stop level (sustained zeros), as
	/// running when a majority of the reads is at or above the run threshold
	/// (a single dropout zero inside the window does not un-confirm it), and as
	/// unknown otherwise. Unknown steps are excluded from the evaluation
	/// instead of being guessed as running or stopped.
	/// </summary>
	internal static RpmState Classify(CalibrationSample sample, double rpmThreshold)
	{
		if (sample.Reads == null || sample.Reads.Count == 0)
		{
			return RpmState.Unknown;
		}
		double threshold = Math.Max(1.0, rpmThreshold);
		double stopLevel = Math.Max(1.0, threshold * 0.5);
		int stopped = 0;
		int running = 0;
		for (int i = 0; i < sample.Reads.Count; i++)
		{
			double v = Math.Max(0.0, sample.Reads[i]);
			if (v < stopLevel)
			{
				stopped++;
			}
			else if (v >= threshold)
			{
				running++;
			}
		}
		if (stopped == sample.Reads.Count)
		{
			return RpmState.Stopped;
		}
		if (running * 2 > sample.Reads.Count)
		{
			return RpmState.Running;
		}
		return RpmState.Unknown;
	}

	/// <summary>
	/// Representative settled RPM for a step (median of its fresh reads), used
	/// for the run-threshold estimate. A spike in one read cannot inflate it.
	/// </summary>
	internal static double SampleRpm(CalibrationSample sample)
	{
		if (sample.Reads == null || sample.Reads.Count == 0)
		{
			return 0.0;
		}
		List<double> sorted = new List<double>(sample.Reads);
		sorted.Sort();
		return Math.Max(0.0, sorted[sorted.Count / 2]);
	}

	internal static double MaxSampleRpm(IReadOnlyList<CalibrationSample> samples)
	{
		double max = 0.0;
		if (samples == null)
		{
			return max;
		}
		for (int i = 0; i < samples.Count; i++)
		{
			max = Math.Max(max, SampleRpm(samples[i]));
		}
		return max;
	}

	/// <summary>
	/// Legacy entry point: one settled RPM value per step. Kept so existing
	/// callers and tests keep working; each value becomes a single-read sample.
	/// </summary>
	internal static CalibrationResult EvaluateCalibration(IReadOnlyList<double> duties, IReadOnlyList<double> rpms, double rpmThreshold)
	{
		if (duties == null || rpms == null || duties.Count != rpms.Count)
		{
			return new CalibrationResult(false, false, 0.0, 0.0, CalibrationOutcome.Inconclusive);
		}
		List<CalibrationSample> samples = new List<CalibrationSample>(duties.Count);
		for (int i = 0; i < duties.Count; i++)
		{
			samples.Add(new CalibrationSample(duties[i], new List<double> { rpms[i] }));
		}
		return EvaluateCalibration(samples, rpmThreshold);
	}

	/// <summary>
	/// Interprets calibration samples. Each sample carries every fresh tach
	/// read taken at that duty; a fan is considered running at >= 
	/// <paramref name="rpmThreshold"/>. A stop needs two consecutive sustained
	/// zero steps and a restart needs a rolling majority (two running steps
	/// within a three-step window), so intermittent zero readings can neither
	/// confirm a stop nor hide a genuine restart.
	/// </summary>
	internal static CalibrationResult EvaluateCalibration(IReadOnlyList<CalibrationSample> samples, double rpmThreshold)
	{
		if (samples == null || samples.Count < 5)
		{
			return new CalibrationResult(false, false, 0.0, 0.0, CalibrationOutcome.Inconclusive);
		}
		double threshold = Math.Max(1.0, rpmThreshold);
		if (MaxSampleRpm(samples) < threshold)
		{
			return new CalibrationResult(false, false, 0.0, 0.0, CalibrationOutcome.NoTachometer);
		}
		RpmState[] state = new RpmState[samples.Count];
		for (int i = 0; i < samples.Count; i++)
		{
			state[i] = Classify(samples[i], threshold);
		}
		// Two consecutive all-zero steps are a sustained stop; a lone dropout
		// step or a step with mixed reads never is.
		int lastSustainedStop = -1;
		for (int i = 0; i < state.Length - 1; i++)
		{
			if (state[i] == RpmState.Stopped && state[i + 1] == RpmState.Stopped)
			{
				lastSustainedStop = i;
			}
		}
		bool observedStop = lastSustainedStop >= 0;
		if (!observedStop)
		{
			int running = 0;
			int stopped = 0;
			double low = double.MaxValue;
			for (int i = 0; i < state.Length; i++)
			{
				if (state[i] == RpmState.Running)
				{
					running++;
					low = Math.Min(low, samples[i].Duty);
				}
				else if (state[i] == RpmState.Stopped)
				{
					stopped++;
				}
			}
			if (running < 3 || stopped > 1)
			{
				return new CalibrationResult(true, false, 0.0, 0.0, CalibrationOutcome.Inconclusive);
			}
			return new CalibrationResult(true, false, low, low, CalibrationOutcome.Success);
		}
		// Ascending tail: the restart is the first running step confirmed by a
		// rolling majority — two running steps inside a three-step window — so
		// one dropout zero between them cannot hide a genuine restart, while a
		// lone spike still cannot fake one.
		int restartIndex = -1;
		for (int i = lastSustainedStop + 2; i < state.Length; i++)
		{
			if (state[i] != RpmState.Running)
			{
				continue;
			}
			int window = 1;
			if (i + 1 < state.Length && state[i + 1] == RpmState.Running)
			{
				window++;
			}
			if (i + 2 < state.Length && state[i + 2] == RpmState.Running)
			{
				window++;
			}
			if (window >= 2)
			{
				restartIndex = i;
				break;
			}
		}
		if (restartIndex < 0)
		{
			bool anyRun = false;
			for (int i = lastSustainedStop + 2; i < state.Length; i++)
			{
				anyRun |= state[i] == RpmState.Running;
			}
			return new CalibrationResult(true, true, 0.0, 0.0, anyRun ? CalibrationOutcome.Inconclusive : CalibrationOutcome.DidNotStart);
		}
		// A sustained stop after the restart is contradictory.
		for (int i = restartIndex + 1; i < state.Length - 1; i++)
		{
			if (state[i] == RpmState.Stopped && state[i + 1] == RpmState.Stopped)
			{
				return new CalibrationResult(true, true, 0.0, 0.0, CalibrationOutcome.Inconclusive);
			}
		}
		double minDuty = double.MaxValue;
		double maxDuty = double.MinValue;
		for (int i = 0; i < samples.Count; i++)
		{
			minDuty = Math.Min(minDuty, samples[i].Duty);
			maxDuty = Math.Max(maxDuty, samples[i].Duty);
		}
		double start = samples[restartIndex].Duty + 5.0;
		if (!IsPlausibleStartDuty(start, minDuty, maxDuty))
		{
			return new CalibrationResult(true, true, 0.0, 0.0, CalibrationOutcome.HighStartUnverified);
		}
		double runningFloor = double.MaxValue;
		for (int i = 0; i < state.Length; i++)
		{
			if (state[i] == RpmState.Running)
			{
				runningFloor = Math.Min(runningFloor, samples[i].Duty);
			}
		}
		return new CalibrationResult(true, true, start, runningFloor, CalibrationOutcome.Success);
	}

	/// <summary>
	/// First-order temperature response. <paramref name="dtSeconds"/> is the
	/// time since the previous sample; 0 response means instant.
	/// </summary>
	internal static double ResponseAlpha(double dtSeconds, double responseSeconds)
	{
		if (responseSeconds <= 0.0 || dtSeconds <= 0.0)
		{
			return 1.0;
		}
		return Clamp(dtSeconds / (responseSeconds + dtSeconds), 0.0, 1.0);
	}

	internal static double ShapedTemp(double previous, double raw, double dtSeconds, double responseSeconds)
	{
		double alpha = ResponseAlpha(dtSeconds, responseSeconds);
		if (previous <= 0.0)
		{
			return raw;
		}
		return previous + (raw - previous) * alpha;
	}

	/// <summary>
	/// True while the shaped temperature is still inside the hysteresis band
	/// around the last curve sample, so the previous duty can be held.
	/// </summary>
	internal static bool HoldsHysteresis(double shaped, double lastTemp, double? lastDuty, double hysteresis)
	{
		return lastDuty.HasValue && hysteresis > 0.0 && Math.Abs(shaped - lastTemp) < hysteresis;
	}

	/// <summary>
	/// Whether a hardware-reported duty is close enough to the commanded value
	/// to confirm that a plan actually reached the device.
	/// </summary>
	internal static bool DutyMatches(double? reported, double? commanded)
	{
		if (!reported.HasValue || !commanded.HasValue)
		{
			return false;
		}
		return Math.Abs(reported.Value - commanded.Value) <= Math.Max(5.0, commanded.Value * 0.15);
	}
}
