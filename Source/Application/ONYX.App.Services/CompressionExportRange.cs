using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed record CompressionExportRange(double Start, double Duration, bool Selected)
{
	internal string Key
	{
		get
		{
			if (!Selected)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			return Number(Start) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + Number(Duration);
		}
	}

	internal static CompressionExportRange Full(double duration)
	{
		return new CompressionExportRange(0.0, duration, Selected: false);
	}

	internal static bool TrySelection(double sourceDuration, double start, double end, out CompressionExportRange range)
	{
		range = Full(0.0);
		if (!double.IsFinite(sourceDuration) || sourceDuration <= 0.0 || !double.IsFinite(start) || !double.IsFinite(end) || start < 0.0 || end > sourceDuration || end - start < 0.5)
		{
			return false;
		}
		range = new CompressionExportRange(start, end - start, Selected: true);
		return true;
	}

	internal double At(double relativePosition)
	{
		return Start + relativePosition;
	}

	internal string InputArguments(string source, double relativeStart = 0.0, double? sampleDuration = null)
	{
		if (double.IsFinite(Start) && !(Start < 0.0) && double.IsFinite(relativeStart) && !(relativeStart < 0.0) && double.IsFinite(Duration) && !(Duration < 0.0))
		{
			if (sampleDuration.HasValue)
			{
				double valueOrDefault = sampleDuration.GetValueOrDefault();
				if (!double.IsFinite(valueOrDefault) || valueOrDefault <= 0.0)
				{
					goto IL_0199;
				}
			}
			double num = sampleDuration ?? (Selected ? Duration : 0.0);
			if (Duration > 0.0 && num > 0.0)
			{
				num = Math.Min(num, Duration - relativeStart);
			}
			if (num < 0.0 || (Selected && num <= 0.0))
			{
				throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsp());
			}
			return ((At(relativeStart) > 0.0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DER() + Number(At(relativeStart)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + ((num > 0.0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsQ() + Number(num) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJg() + Quote(source) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET();
		}
		goto IL_0199;
		IL_0199:
		throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsp());
	}

	internal static string Number(double value)
	{
		return value.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsq(), CultureInfo.InvariantCulture);
	}

	internal static string Quote(string path)
	{
		if (string.IsNullOrWhiteSpace(path) || path.IndexOfAny(new char[4] { '"', '\r', '\n', '\0' }) >= 0)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsr());
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk() + path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsS());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dss());
		builder.Append(Start.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsT());
		builder.Append(Duration.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dst());
		builder.Append(Selected.ToString());
		return true;
	}
}
