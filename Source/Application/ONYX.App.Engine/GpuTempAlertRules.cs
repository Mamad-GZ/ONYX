using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class GpuTempAlertRules
{
	internal readonly record struct Input(float? Core, float? Hotspot, float? Vram, bool CoreOn, bool HotspotOn, bool VramOn, int CoreWarnC, int CoreCritC, int HotspotWarnC, int HotspotCritC, int VramWarnC, int VramCritC)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlW());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaP());
			builder.Append(Core.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdP());
			builder.Append(Hotspot.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQs());
			builder.Append(Vram.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdp());
			builder.Append(CoreOn.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdQ());
			builder.Append(HotspotOn.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdq());
			builder.Append(VramOn.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdR());
			builder.Append(CoreWarnC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdr());
			builder.Append(CoreCritC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdS());
			builder.Append(HotspotWarnC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gds());
			builder.Append(HotspotCritC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdT());
			builder.Append(VramWarnC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdt());
			builder.Append(VramCritC.ToString());
			return true;
		}
	}

	internal readonly record struct Candidate(string Type, double Value, int ThresholdC, string Severity, string Tested)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsW());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EG());
			builder.Append((object?)Type);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cl());
			builder.Append(Value.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdU());
			builder.Append(ThresholdC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gsv());
			builder.Append((object?)Severity);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdu());
			builder.Append((object?)Tested);
			return true;
		}
	}

	internal const string TypeCore = "gpu_temp";

	internal const string TypeHotspot = "gpu_hotspot";

	internal const string TypeVram = "gpu_vram";

	internal static readonly string[] Types = new string[3]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Su(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SV()
	};

	internal static bool Enabled(in Input x, string type)
	{
		if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU()))
		{
			if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Su()))
			{
				if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SV())
				{
					return x.VramOn;
				}
				return false;
			}
			return x.HotspotOn;
		}
		return x.CoreOn;
	}

	internal static List<Candidate> Candidates(in Input x)
	{
		List<Candidate> list = new List<Candidate>(3);
		Add(list, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt(), x.Core, x.CoreOn, x.CoreWarnC, x.CoreCritC);
		Add(list, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Su(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVR(), x.Hotspot, x.HotspotOn, x.HotspotWarnC, x.HotspotCritC);
		Add(list, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), x.Vram, x.VramOn, x.VramWarnC, x.VramCritC);
		return list;
	}

	private static void Add(List<Candidate> into, string type, string label, float? value, bool on, int warnC, int critC)
	{
		if (on && value.HasValue)
		{
			float valueOrDefault = value.GetValueOrDefault();
			string severity = ((valueOrDefault >= (float)critC) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			double value2 = valueOrDefault;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
			defaultInterpolatedStringHandler.AppendFormatted(label);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRF());
			defaultInterpolatedStringHandler.AppendFormatted(warnC);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
			into.Add(new Candidate(type, value2, warnC, severity, defaultInterpolatedStringHandler.ToStringAndClear()));
		}
	}
}
