using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class RtssSetup
{
	public static async Task<string> PrepareAsync(bool launch)
	{
		RtssInstall.LaunchResult start = (launch ? RtssInstall.Start() : ((!RtssInstall.IsRunning(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHx())) ? RtssInstall.LaunchResult.Failed : RtssInstall.LaunchResult.AlreadyRunning));
		RtssInstall.LaunchResult launchResult = start;
		if ((launchResult == RtssInstall.LaunchResult.NotInstalled || (uint)(launchResult - 4) <= 1u) ? true : false)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glp());
			defaultInterpolatedStringHandler.AppendFormatted(start);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		for (int i = 0; i < 40; i++)
		{
			if (RtssInstall.IsRunning(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHx()))
			{
				break;
			}
			await Task.Delay(250).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (!RtssInstall.IsRunning(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHx()))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(37, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glp());
			defaultInterpolatedStringHandler2.AppendFormatted(start);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlQ());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		bool? flag = RtssHooks.OsdOn();
		string text = ((!flag.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlS() : ((!flag.GetValueOrDefault()) ? (RtssHooks.TurnOsdOn() ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlR()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glq()));
		string text2 = text;
		object arg = start;
		object arg2 = text2;
		text = await StatsOffAsync(null).ConfigureAwait(continueOnCapturedContext: false);
		return string.Format(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gls(), arg, arg2, text);
	}

	public static async Task<string> StatsOffAsync(string? exe)
	{
		if (!RtssInstall.OwnStatsOn(exe).GetValueOrDefault())
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlT();
		}
		var (flag, value, text) = await new NetworkHelperClient().RtssStatOffAsync(exe).ConfigureAwait(continueOnCapturedContext: false);
		if (!flag)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glt() + (text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlU()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
		}
		RtssHooks.UpdateProfiles();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glu());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlV());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}
}
