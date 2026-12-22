using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class NoiseGate
{
	internal static bool Usable(double scoreSdPct, EngineTuning.NoiseT t)
	{
		return scoreSdPct <= t.MaxScoreSdPct;
	}

	internal static bool Usable(double scoreSdPct)
	{
		return Usable(scoreSdPct, EngineTuning.Builtin.Noise);
	}

	internal static string StopNote(double scoreSdPct)
	{
		return StopNote(scoreSdPct, EngineTuning.Builtin.Noise);
	}

	internal static string StopNote(double scoreSdPct, EngineTuning.NoiseT t)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erT());
		defaultInterpolatedStringHandler.AppendFormatted(scoreSdPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ert());
		defaultInterpolatedStringHandler.AppendFormatted(t.MaxScoreSdPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erU());
		return defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eru();
	}
}
