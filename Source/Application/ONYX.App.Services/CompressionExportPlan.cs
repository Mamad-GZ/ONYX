using System;
using System.IO;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class CompressionExportPlan
{
	internal static string Arguments(string source, string output, CompressionExportRange range, string device, string filters, string audio, string video)
	{
		if (string.Equals(Path.GetFullPath(source), Path.GetFullPath(output), StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lC());
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(74, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vf());
		defaultInterpolatedStringHandler.AppendFormatted(device);
		defaultInterpolatedStringHandler.AppendFormatted(range.InputArguments(source));
		defaultInterpolatedStringHandler.AppendFormatted(filters);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsu());
		defaultInterpolatedStringHandler.AppendFormatted(audio);
		defaultInterpolatedStringHandler.AppendFormatted(video);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsV());
		defaultInterpolatedStringHandler.AppendFormatted(CompressionExportRange.Quote(output));
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}
}
