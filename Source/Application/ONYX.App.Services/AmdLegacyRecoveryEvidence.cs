using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class AmdLegacyRecoveryEvidence
{
	internal static bool SettledJournal(byte[] bytes, string identity)
	{
		bool flag = identity.Length != 64 || !identity.All(Uri.IsHexDigit);
		if (!flag)
		{
			int num = bytes.Length;
			flag = ((num < 1 || num > 65536) ? true : false);
		}
		if (flag)
		{
			return false;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(bytes);
			JsonElement rootElement = jsonDocument.RootElement;
			flag = rootElement.ValueKind == JsonValueKind.Object && rootElement.EnumerateObject().Select(delegate(JsonProperty x)
			{
				JsonProperty jsonProperty = x;
				return jsonProperty.Name;
			}).Distinct<string>(StringComparer.Ordinal)
				.Count() == rootElement.EnumerateObject().Count() && rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPa()).GetInt32() == 1 && string.Equals(rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPB()).GetString(), identity, StringComparison.Ordinal) && rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPb()).ValueKind == JsonValueKind.Array && rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPb()).GetArrayLength() == 0;
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	internal static string PciKey(string? identifier)
	{
		Match match = Regex.Match(identifier ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPC(), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		if (!match.Success)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(match.Groups[1].Value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted(match.Groups[2].Value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted(match.Groups[4].Value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted(match.Groups[3].Value);
		return defaultInterpolatedStringHandler.ToStringAndClear().ToUpperInvariant();
	}
}
