using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed record PerformancePayload([property: JsonPropertyName("avg_fps")] double AvgFps, [property: JsonPropertyName("one_percent_low_fps")] double OnePercentLowFps, [property: JsonPropertyName("zero_one_percent_low_fps")] double ZeroOnePercentLowFps, [property: JsonPropertyName("avg_frame_time_ms")] double AvgFrameTimeMs, [property: JsonPropertyName("p95_frame_time_ms")] double P95FrameTimeMs, [property: JsonPropertyName("p99_frame_time_ms")] double P99FrameTimeMs, [property: JsonPropertyName("stutter_count")] long StutterCount, [property: JsonPropertyName("sample_seconds")] long SampleSeconds, [property: JsonPropertyName("sample_frames")] long SampleFrames, [property: JsonPropertyName("status")] string Status)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBC());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBc());
		builder.Append(AvgFps.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBD());
		builder.Append(OnePercentLowFps.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBd());
		builder.Append(ZeroOnePercentLowFps.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBE());
		builder.Append(AvgFrameTimeMs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBe());
		builder.Append(P95FrameTimeMs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBF());
		builder.Append(P99FrameTimeMs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBf());
		builder.Append(StutterCount.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBG());
		builder.Append(SampleSeconds.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBg());
		builder.Append(SampleFrames.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExN());
		builder.Append((object?)Status);
		return true;
	}
}
