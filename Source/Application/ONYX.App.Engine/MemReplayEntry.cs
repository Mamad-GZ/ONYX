using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal sealed record MemReplayEntry(MemObserved Observation, int? RequestedOffsetKhz, int? SeatedOffsetKhz, int? Seconds, string? Phase, string? Levers, bool ExplicitContext)
{
	internal static MemReplayEntry Read(JsonElement row, string intent, MemObserved observation, string? precedingLevers, int? precedingSeatedOffsetKhz)
	{
		if (row.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eke(), out var value))
		{
			try
			{
				JsonElement value2;
				MemBenchContext memBenchContext = ((value.ValueKind == JsonValueKind.Object && value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erN(), out value2) && value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ern(), out value2) && value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erO(), out value2) && value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ero(), out value2) && value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erP(), out value2)) ? value.Deserialize<MemBenchContext>() : null);
				if ((object)memBenchContext != null && memBenchContext.SeatedOffsetKhz.HasValue && memBenchContext.Seconds > 0 && memBenchContext.Phase != null && !string.IsNullOrEmpty(memBenchContext.RequestedLevers) && ((object)memBenchContext.Evidence == null || (memBenchContext.Evidence.RequestedOffsetKhz == memBenchContext.RequestedOffsetKhz && memBenchContext.Evidence.SeatedOffsetKhz == memBenchContext.SeatedOffsetKhz && memBenchContext.Evidence.Seconds == memBenchContext.Seconds && memBenchContext.Evidence.Phase == memBenchContext.Phase)))
				{
					return new MemReplayEntry(observation with
					{
						Evidence = memBenchContext.Evidence
					}, memBenchContext.RequestedOffsetKhz, memBenchContext.SeatedOffsetKhz, memBenchContext.Seconds, memBenchContext.Phase, memBenchContext.RequestedLevers, ExplicitContext: true);
				}
			}
			catch (JsonException)
			{
			}
			return new MemReplayEntry(observation, null, null, null, null, null, ExplicitContext: true);
		}
		Match match = Regex.Match(precedingLevers ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erp());
		Match match2 = Regex.Match(intent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erQ());
		int result;
		int? requestedOffsetKhz = ((match.Success && int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) && result >= -20000 && result <= 20000) ? new int?(result * 1000) : null);
		int result2;
		int? seconds = ((match2.Success && int.TryParse(match2.Groups[1].Success ? match2.Groups[1].Value : match2.Groups[2].Value, out result2) && result2 > 0) ? new int?(result2) : null);
		return new MemReplayEntry(observation, requestedOffsetKhz, precedingSeatedOffsetKhz, seconds, null, precedingLevers, ExplicitContext: false);
	}

	internal bool Matches(LeverSet requested, LeverSet actual, int seconds, string phase)
	{
		if (RequestedOffsetKhz == requested.MemOffsetKhz && Seconds == seconds && SeatedOffsetKhz.HasValue && SeatedOffsetKhz == actual.MemOffsetKhz && string.Equals(Levers, requested.Brief(), StringComparison.Ordinal))
		{
			if (ExplicitContext)
			{
				return string.Equals(Phase, phase, StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erq());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erR());
		builder.Append(Observation.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.err());
		builder.Append(RequestedOffsetKhz.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erf());
		builder.Append(SeatedOffsetKhz.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erB());
		builder.Append(Seconds.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erG());
		builder.Append((object?)Phase);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erS());
		builder.Append((object?)Levers);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ers());
		builder.Append(ExplicitContext.ToString());
		return true;
	}
}
