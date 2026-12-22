using System.Collections.Generic;
using ONYX.App.Engine;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class EngineTuningFactory
{
	internal static EngineTuning From(TuneRecipeService.Values v)
	{
		EngineTuning engineTuning = EngineTuning.Builtin;
		if (v.StepKhz > 0 && v.StepKhz != engineTuning.Scan.StepKhz)
		{
			engineTuning = engineTuning with
			{
				Scan = engineTuning.Scan with
				{
					StepKhz = v.StepKhz
				}
			};
		}
		IReadOnlyDictionary<string, double> tune = v.Tune;
		if (tune != null && tune.Count > 0)
		{
			EngineTuningEnvelope.Bound bound = EngineTuningEnvelope.Bind(engineTuning, v.Tune);
			if (!bound.Ok)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duy() + bound.Error + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuZ());
				return EngineTuning.Builtin;
			}
			engineTuning = bound.Tuning;
		}
		return engineTuning;
	}
}
