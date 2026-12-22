using System;
using System.Threading.Tasks;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class FakeAccountApi : AccountLoginFlow.IAccountApi
{
	public bool HasPassword { get; set; }

	public string NextStep { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM();


	public string? FailWith { get; set; }

	public bool NoRoute { get; set; }

	public int StartCalls { get; set; }

	public int ThrottleRetryAfter { get; set; }

	public bool TimeoutStartOnce { get; set; }

	public bool TimeoutStartAlways { get; set; }

	public string FailMessage { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZK();


	public AccountLoginVerifyRequest? LastVerify { get; private set; }

	public AccountLoginPasswordRequest? LastPassword { get; private set; }

	public Task<ApiResult<AccountLoginStartResponse>> StartAsync(AccountLoginStartRequest r)
	{
		StartCalls++;
		if (TimeoutStartAlways)
		{
			return Task.FromResult(ApiResult<AccountLoginStartResponse>.Fail(ApiFailKind.Timeout));
		}
		if (TimeoutStartOnce)
		{
			TimeoutStartOnce = false;
			return Task.FromResult(ApiResult<AccountLoginStartResponse>.Fail(ApiFailKind.Timeout));
		}
		if (ThrottleRetryAfter > 0)
		{
			return Task.FromResult(ApiResult<AccountLoginStartResponse>.Success(new AccountLoginStartResponse
			{
				Ok = false,
				Message = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giB(),
				CodeLen = 5,
				RetryAfter = ThrottleRetryAfter
			}));
		}
		return Task.FromResult(ApiResult<AccountLoginStartResponse>.Success(new AccountLoginStartResponse
		{
			Ok = true,
			HasPassword = (HasPassword && !r.ForceSms),
			CodeLen = 5,
			ResendIn = 60
		}));
	}

	public Task<ApiResult<AccountStateResponse>> PasswordAsync(AccountLoginPasswordRequest r)
	{
		LastPassword = r;
		return State();
	}

	public Task<ApiResult<AccountStateResponse>> VerifyAsync(AccountLoginVerifyRequest r)
	{
		LastVerify = r;
		return State();
	}

	public Task<ApiResult<AccountStateResponse>> NameAsync(AccountSignupNameRequest r)
	{
		return State();
	}

	public Task<ApiResult<AccountStateResponse>> MethodAsync(AccountSignupMethodRequest r)
	{
		return State();
	}

	public Task<ApiResult<AccountStateResponse>> SetPasswordAsync(AccountSignupPasswordRequest r)
	{
		return State();
	}

	private Task<ApiResult<AccountStateResponse>> State()
	{
		if (NoRoute)
		{
			return Task.FromResult(ApiResult<AccountStateResponse>.Fail(ApiFailKind.NoRoute));
		}
		if (FailWith != null)
		{
			return Task.FromResult(ApiResult<AccountStateResponse>.Success(new AccountStateResponse
			{
				Ok = false,
				Error = FailWith,
				Message = FailMessage
			}));
		}
		return Task.FromResult(ApiResult<AccountStateResponse>.Success(new AccountStateResponse
		{
			Ok = true,
			NextStep = NextStep,
			Token = new string('t', 64),
			ExpiresAt = DateTimeOffset.UtcNow.AddDays(180.0).ToUnixTimeSeconds(),
			User = new AccountUser
			{
				CallName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wk(),
				Phone = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yc()
			}
		}));
	}
}
