namespace ONYX.NetworkHelper.Lighting.Host;

public interface IRgbCrashBreaker
{
	bool Tripped { get; }

	bool RecoveryAvailable => false;

	bool TryRecover(out string? error)
	{
		error = "recovery_unavailable";
		return false;
	}

	void MarkIoActive();

	bool TryMarkIoActive()
	{
		MarkIoActive();
		return true;
	}

	bool TryMarkPowerQuiescent()
	{
		return false;
	}

	void MarkCleanStop();

	void MarkStopBegun()
	{
	}

	void MarkIncompleteStop()
	{
	}
}
