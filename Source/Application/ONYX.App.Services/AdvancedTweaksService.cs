using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class AdvancedTweaksService
{
	public sealed record HagsState(bool Supported, bool Enabled, bool HelperAvailable)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSR());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSr());
			builder.Append(Supported.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lJ());
			builder.Append(Enabled.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSS());
			builder.Append(HelperAvailable.ToString());
			return true;
		}
	}

	public sealed record MsiState(bool Supported, int? Value, int DeviceCount, bool HelperAvailable)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSs());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSr());
			builder.Append(Supported.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cl());
			builder.Append(Value.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fST());
			builder.Append(DeviceCount.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSS());
			builder.Append(HelperAvailable.ToString());
			return true;
		}
	}

	private readonly NetworkHelperClient _helper = new NetworkHelperClient();

	public static DateTime LastBootUtc => DateTime.UtcNow - TimeSpan.FromMilliseconds(Environment.TickCount64);

	public async Task<HagsState> GetHagsAsync()
	{
		bool item = (await _helper.HagsGetAsync()).Item1;
		D3dKmt.HagsCaps hagsCaps = D3dKmt.QueryHags();
		if ((object)hagsCaps != null)
		{
			return new HagsState(hagsCaps.Supported, hagsCaps.Enabled, item);
		}
		int? num = GpuInfo.ReadHagsMode();
		return new HagsState(num.HasValue, num.GetValueOrDefault() == 2, item);
	}

	public async Task<(bool Ok, string? Error)> SetHagsAsync(bool enable)
	{
		var (flag, code) = await _helper.HagsSetAsync((!enable) ? 1 : 2);
		if (flag)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSt() + (enable ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSU());
			return (Ok: true, Error: null);
		}
		return (Ok: false, Error: MapError(code));
	}

	public async Task<MsiState> GetMsiAsync()
	{
		var (flag, value, num) = await _helper.MsiGpuGetAsync();
		return new MsiState(flag && num > 0, value, num, flag);
	}

	public async Task<(bool Ok, int Count, string? Error)> SetMsiAsync(bool enable)
	{
		var (flag, num, code) = await _helper.MsiGpuSetAsync(enable ? 1 : 0);
		if (flag)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSu());
			defaultInterpolatedStringHandler.AppendFormatted(enable ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRw());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSV());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return (Ok: true, Count: num, Error: null);
		}
		return (Ok: false, Count: 0, Error: MapError(code));
	}

	public static bool IsPendingReboot(string changedAtUtcIso)
	{
		if (DateTime.TryParse(changedAtUtcIso, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
		{
			return result > LastBootUtc;
		}
		return false;
	}

	private static string MapError(string? code)
	{
		if (!(code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMC()))
		{
			if (!(code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu()))
			{
				if (!(code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMc()))
				{
					if (code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMD())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMF();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMf();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMe();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DME();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMd();
	}
}
