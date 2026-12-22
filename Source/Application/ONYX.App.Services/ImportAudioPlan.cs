using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed record ImportAudioPlan(string Arguments, bool Blocked, bool SpatialOmitted)
{
	internal static readonly ImportAudioPlan Unreadable = new ImportAudioPlan(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Blocked: true, SpatialOmitted: false);

	internal static ImportAudioPlan Parse(string probe)
	{
		if (!Regex.IsMatch(probe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyk()))
		{
			return Unreadable;
		}
		var array = (from m in Regex.Matches(probe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyL())
			select new
			{
				Index = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture),
				Codec = m.Groups[2].Value,
				Detail = m.Groups[3].Value
			}).ToArray();
		if (Regex.Matches(probe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyl()).Count != array.Length)
		{
			return Unreadable;
		}
		bool flag = array.Any(s => s.Codec == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO());
		bool spatialOmitted = false;
		List<string> list = new List<string>();
		var array2 = array;
		foreach (var anon in array2)
		{
			string codec = anon.Codec;
			if (codec == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() || ((codec == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()) ? true : false))
			{
				if (!flag || !Regex.IsMatch(anon.Detail, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyM()))
				{
					return Unreadable;
				}
				spatialOmitted = true;
			}
			else
			{
				list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dym() + anon.Index.ToString(CultureInfo.InvariantCulture));
			}
		}
		return new ImportAudioPlan((list.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyn() : (string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyN()), Blocked: false, spatialOmitted);
	}

	internal string Notice(bool english)
	{
		if (!Blocked)
		{
			if (!SpatialOmitted)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			if (!english)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyO();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyo();
		}
		if (!english)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyP();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyp();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyQ());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyq());
		builder.Append((object?)Arguments);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyR());
		builder.Append(Blocked.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyr());
		builder.Append(SpatialOmitted.ToString());
		return true;
	}

	[CompilerGenerated]
	private ImportAudioPlan(ImportAudioPlan original)
	{
		Arguments = original.Arguments;
		Blocked = original.Blocked;
		SpatialOmitted = original.SpatialOmitted;
	}
}
