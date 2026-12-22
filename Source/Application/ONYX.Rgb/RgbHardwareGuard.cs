using System.Threading;

namespace ONYX.Rgb;

public static class RgbHardwareGuard
{
	private static volatile bool _selftestRunning;

	private static int _constructed;

	private static int _blocked;

	public static bool SelftestRunning
	{
		get
		{
			return _selftestRunning;
		}
		set
		{
			_selftestRunning = value;
		}
	}

	public static int Constructed => Volatile.Read(ref _constructed);

	public static int BlockedAttempts => Volatile.Read(ref _blocked);

	public static void OnConstruct(string kind)
	{
		if (_selftestRunning)
		{
			Interlocked.Increment(ref _blocked);
			throw new RgbHardwareGuardException(kind);
		}
		Interlocked.Increment(ref _constructed);
	}
}
