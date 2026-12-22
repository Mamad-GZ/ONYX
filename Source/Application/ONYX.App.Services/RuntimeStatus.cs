using System;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class RuntimeStatus
{
	public static volatile bool BenchmarkRunning;

	public static volatile bool TuneRunning;

	private static bool _accountLoggedIn;

	public static string ActiveGameName { get; set; } = string.Empty;


	public static string LastHealthAlertDisplay { get; set; } = string.Empty;


	public static DateTime? LastHealthAlertAtUtc { get; set; }

	public static string FpsDisplay { get; set; } = string.Empty;


	public static string ActiveGameOrDash
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(ActiveGameName))
			{
				return ActiveGameName;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
		}
	}

	public static string FpsOrDash
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(FpsDisplay))
			{
				return FpsDisplay;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.csb();
		}
	}

	public static string LastAlertOrDash
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(LastHealthAlertDisplay))
			{
				return LastHealthAlertDisplay;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
		}
	}


	public static bool? NetworkControlAvailable { get; set; }

	public static Version? AvailableUpdate { get; set; }

	public static bool AccountLoggedIn
	{
		get
		{
			return _accountLoggedIn;
		}
		set
		{
			if (_accountLoggedIn != value)
			{
				_accountLoggedIn = value;
				AccountEpoch++;
			}
		}
	}

	public static int AccountEpoch { get; private set; }

	public static int AccountFailStreak { get; set; }

	public static int TelegramFailStreak { get; set; }

	public static string TelegramLastFailureDetail { get; set; } = string.Empty;


	public static string TelegramLastContactUtc { get; set; } = string.Empty;


	public static string TelegramService { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh();

}
