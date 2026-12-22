using System;

namespace ONYX.App.Services;

public sealed class PowerInputs
{
	public Func<double?> GpuW { get; init; } = () => (double?)null;


	public Func<double?> CpuW { get; init; } = () => (double?)null;


	public Func<bool> GameActive { get; init; } = () => false;


	public Func<int?> IdleSeconds { get; init; } = () => (int?)null;


	public Action Kick { get; init; } = delegate
	{
	};

}
