using System;

namespace ONYX.App.Services;

public sealed class ConditionInputs
{
	public Func<double?> NetDownMbps { get; init; } = () => (double?)null;


	public Func<double?> NetUpMbps { get; init; } = () => (double?)null;


	public Func<float?> CpuLoadPct { get; init; } = () => (float?)null;


	public Func<float?> GpuLoadPct { get; init; } = () => (float?)null;


	public Func<int?> IdleSeconds { get; init; } = () => (int?)null;


	public Func<bool> GameActive { get; init; } = () => false;


	public Func<bool> RecordingActive { get; init; } = () => false;

}
