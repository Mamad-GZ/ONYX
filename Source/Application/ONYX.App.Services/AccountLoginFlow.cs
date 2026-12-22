using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class AccountLoginFlow
{
	public interface IAccountApi
	{
		Task<ApiResult<AccountLoginStartResponse>> StartAsync(AccountLoginStartRequest r);

		Task<ApiResult<AccountStateResponse>> PasswordAsync(AccountLoginPasswordRequest r);

		Task<ApiResult<AccountStateResponse>> VerifyAsync(AccountLoginVerifyRequest r);

		Task<ApiResult<AccountStateResponse>> NameAsync(AccountSignupNameRequest r);

		Task<ApiResult<AccountStateResponse>> MethodAsync(AccountSignupMethodRequest r);

		Task<ApiResult<AccountStateResponse>> SetPasswordAsync(AccountSignupPasswordRequest r);
	}

	public sealed class View
	{
		public string ViewName { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA();


		public string Phone { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public int CodeLen { get; set; } = 5;


		public int ResendIn { get; set; }

		public bool Busy { get; set; }

		public string Error { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public string CallName { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public bool Uncertain { get; set; }
	}

	public sealed record DeviceIdentity(string Uuid, string Name, string Cpu, string Gpu, string Os, string AppVersion)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frs());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frT());
			builder.Append((object?)Uuid);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwp());
			builder.Append((object?)Cpu);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwP());
			builder.Append((object?)Gpu);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frt());
			builder.Append((object?)Os);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frU());
			builder.Append((object?)AppVersion);
			return true;
		}
	}

	private readonly IAccountApi _api;

	private readonly Func<DeviceIdentity> _identity;

	private readonly Func<DeviceTokenStore.Saved, bool> _seal;

	private string _phone = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private string _token = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private string _uuid = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	public View State { get; } = new View();


	public AccountLoginFlow(IAccountApi api, Func<DeviceIdentity> identity, Func<DeviceTokenStore.Saved, bool>? seal = null)
	{
		_api = api;
		_identity = identity;
		_seal = seal ?? new Func<DeviceTokenStore.Saved, bool>(DeviceTokenStore.Save);
	}

	public static string Mask(string phone)
	{
		if (phone.Length != 11)
		{
			return phone;
		}
		string text = phone.Substring(0, 4);
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlq();
		int length = phone.Length;
		int num = length - 3;
		return text + text2 + phone.Substring(num, length - num);
	}

	public async Task<View> HandleAsync(string key, string? text, string? first, string? last)
	{
		State.Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (key != null)
		{
			switch (key.Length)
			{
			case 5:
				switch (key[0])
				{
				case 'p':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA())
					{
						await StartAsync(text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), forceSms: false);
					}
					break;
				case 'r':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sQ())
					{
						State.ViewName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA();
					}
					break;
				}
				break;
			case 8:
				switch (key[0])
				{
				case 'a':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yG())
					{
						await AuthPickAsync(text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wm());
					}
					break;
				case 'p':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wm())
					{
						await PasswordAsync(text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
					break;
				}
				break;
			case 3:
			{
				char c2 = key[0];
				if (c2 == 's' && key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yh())
				{
					goto IL_067a;
				}
				break;
			}
			case 6:
			{
				char c = key[0];
				if (c != 'm')
				{
					if (c != 'r' || !(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fru()))
					{
						break;
					}
					goto IL_067a;
				}
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yK())
				{
					await MethodAsync(text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wm());
				}
				break;
			}
			case 4:
				switch (key[0])
				{
				case 'c':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd())
					{
						await VerifyAsync(text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
					break;
				case 'n':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw())
					{
						await NameAsync(first ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), last ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
					break;
				case 'b':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKq())
					{
						_phone = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
						_token = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
						State.ViewName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA();
					}
					break;
				}
				break;
			case 7:
				{
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yl())
					{
						await SetPassAsync(first ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), last ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
					break;
				}
				IL_067a:
				await StartAsync(_phone, forceSms: true);
				break;
			}
		}
		return State;
	}

	private async Task StartAsync(string phone, bool forceSms)
	{
		bool isGlobal = InstallationIdentity.Current.IsGlobal;
		string text = (isGlobal ? InstallationIdentity.NormalizeEmail(phone) : NormalizePhone(phone));
		if (text == null)
		{
			State.Error = (isGlobal ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frV());
			State.ViewName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA();
			return;
		}
		_phone = text;
		State.Phone = (isGlobal ? text : Mask(text));
		AccountLoginStartRequest req = new AccountLoginStartRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wi(), text, forceSms);
		ApiResult<AccountLoginStartResponse> apiResult = await Busy(() => _api.StartAsync(req));
		if (apiResult.FailKind == ApiFailKind.Timeout)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frW());
			apiResult = await Busy(() => _api.StartAsync(req));
		}
		if (!Ok(apiResult, out AccountLoginStartResponse data))
		{
			if (apiResult.FailKind == ApiFailKind.Timeout)
			{
				State.ViewName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd();
				State.Uncertain = true;
				State.Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				if (State.ResendIn <= 0)
				{
					State.ResendIn = 60;
				}
			}
			else if (data != null && data.RetryAfter > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frw());
				defaultInterpolatedStringHandler.AppendFormatted(data.RetryAfter);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frX());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frx());
				if (data.CodeLen > 0)
				{
					State.CodeLen = data.CodeLen;
				}
				State.ResendIn = data.RetryAfter;
				State.Uncertain = false;
				State.ViewName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd();
			}
			else
			{
				State.ViewName = (forceSms ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA());
			}
			return;
		}
		State.Uncertain = false;
		if (data.HasPassword && !forceSms)
		{
			State.ViewName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yG();
			return;
		}
		if (data.CodeLen > 0)
		{
			State.CodeLen = data.CodeLen;
		}
		State.ResendIn = data.ResendIn;
		State.ViewName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd();
	}

	private Task AuthPickAsync(string method)
	{
		if (method == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yh())
		{
			return StartAsync(_phone, forceSms: true);
		}
		State.ViewName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wm();
		return Task.CompletedTask;
	}

	private async Task VerifyAsync(string code)
	{
		DeviceIdentity id = _identity();
		Land(await Busy(() => _api.VerifyAsync(new AccountLoginVerifyRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGy(), _phone, code, id.Uuid, id.Name, id.Cpu, id.Gpu, id.Os, id.AppVersion, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yz()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd());
	}

	private async Task PasswordAsync(string pass)
	{
		DeviceIdentity id = _identity();
		Land(await Busy(() => _api.PasswordAsync(new AccountLoginPasswordRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGZ(), _phone, pass, id.Uuid, id.Name, id.Cpu, id.Gpu, id.Os, id.AppVersion, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yz()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wm());
	}

	private async Task NameAsync(string first, string last)
	{
		Land(await Busy(() => _api.NameAsync(new AccountSignupNameRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wj(), _uuid, _token, first, last))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw());
	}

	private async Task MethodAsync(string method)
	{
		Land(await Busy(() => _api.MethodAsync(new AccountSignupMethodRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WM(), _uuid, _token, method))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yK());
	}

	private async Task SetPassAsync(string p1, string p2)
	{
		Land(await Busy(() => _api.SetPasswordAsync(new AccountSignupPasswordRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wn(), _uuid, _token, p1, p2))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yl());
	}

	private void Land(ApiResult<AccountStateResponse> r, string fallback)
	{
		if (!Ok(r, out AccountStateResponse data))
		{
			State.ViewName = ((r.Data?.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yq()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yR() : fallback);
			return;
		}
		string nextStep = data.NextStep;
		string text = ((nextStep == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yz()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uc() : ((nextStep == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw() : ((!(nextStep == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yK())) ? ((!(nextStep == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wm())) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yl()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yK())));
		string text2 = text;
		if (!string.IsNullOrWhiteSpace(data.Token))
		{
			_uuid = _identity().Uuid;
			_token = data.Token;
			_seal(new DeviceTokenStore.Saved(_uuid, _token, data.ExpiresAt, data.User?.CallName, data.User?.Phone, text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM(), data.User?.Id ?? 0));
		}
		if (!string.IsNullOrWhiteSpace(data.User?.CallName))
		{
			State.CallName = data.User.CallName;
		}
		State.ViewName = text2;
	}

	private async Task<ApiResult<T>> Busy<T>(Func<Task<ApiResult<T>>> call) where T : class
	{
		State.Busy = true;
		try
		{
			return await call().ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			State.Busy = false;
		}
	}

	private bool Ok<T>(ApiResult<T> r, out T? data) where T : class
	{
		data = r.Data;
		if (!r.TransportOk || r.Data == null)
		{
			State.Error = ((r.FailKind == ApiFailKind.NoRoute) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlR());
			return false;
		}
		if (r.Data is SimpleResponse { Ok: false } simpleResponse)
		{
			State.Error = (string.IsNullOrWhiteSpace(simpleResponse.Message) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlS() : simpleResponse.Message);
			return false;
		}
		return true;
	}

	public static string? NormalizePhone(string raw)
	{
		string text = new string((raw ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Select(delegate(char c)
		{
			switch (c)
			{
			case '۰':
			case '۱':
			case '۲':
			case '۳':
			case '۴':
			case '۵':
			case '۶':
			case '۷':
			case '۸':
			case '۹':
				return (char)(48 + (c - 1776));
			case '٠':
			case '١':
			case '٢':
			case '٣':
			case '٤':
			case '٥':
			case '٦':
			case '٧':
			case '٨':
			case '٩':
				return (char)(48 + (c - 1632));
			default:
				return c;
			}
		}).Where(char.IsDigit).ToArray());
		if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dls()))
		{
			string text2 = text;
			text = text2.Substring(4, text2.Length - 4);
		}
		else if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlT()) && text.Length == 12)
		{
			string text3 = text;
			text = text3.Substring(2, text3.Length - 2);
		}
		if (text.Length == 10 && text[0] == '9')
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs() + text;
		}
		if (text.Length != 11 || !text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlt()))
		{
			return null;
		}
		return text;
	}
}
