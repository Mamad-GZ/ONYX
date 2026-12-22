using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class AccountHubWire
{
	internal static JsonElement Get(JsonElement value, string name)
	{
		if (value.ValueKind != JsonValueKind.Object || !value.TryGetProperty(name, out var value2))
		{
			return default(JsonElement);
		}
		return value2;
	}

	internal static string Text(JsonElement value, string name)
	{
		JsonElement jsonElement = Get(value, name);
		if (jsonElement.ValueKind != JsonValueKind.String)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return jsonElement.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	internal static long Number(JsonElement value, string name)
	{
		JsonElement jsonElement = Get(value, name);
		if (jsonElement.ValueKind != JsonValueKind.Number || !jsonElement.TryGetInt64(out var value2))
		{
			return 0L;
		}
		return value2;
	}

	internal static bool Flag(JsonElement value, string name)
	{
		JsonElement jsonElement = Get(value, name);
		if (jsonElement.ValueKind != JsonValueKind.True)
		{
			if (jsonElement.ValueKind == JsonValueKind.Number && jsonElement.TryGetInt32(out var value2))
			{
				return value2 != 0;
			}
			return false;
		}
		return true;
	}

	internal static IEnumerable<JsonElement> Rows(JsonElement value)
	{
		if (value.ValueKind != JsonValueKind.Array)
		{
			return Array.Empty<JsonElement>();
		}
		return value.EnumerateArray().ToArray();
	}

	internal static object State(AccountHubResponse d, string selfUuid)
	{
		return new
		{
			available = true,
			name = Text(d.Profile, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw()),
			phone = Text(d.Profile, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA()),
			email = Text(d.Profile, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGz()),
			hasPassword = Flag(d.Profile, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlo()),
			passwordMin = Math.Max(8L, Number(d.Profile, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlP())),
			devices = (from v in Rows(d.Devices)
				select new
				{
					id = Text(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frP()),
					name = Text(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw()),
					self = (Text(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frP()) == selfUuid),
					model = Text(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frQ()),
					lastSeenLabel = Text(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frq()),
					online = Flag(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frR())
				}).ToArray(),
			capabilities = ((d.Capabilities.ValueKind == JsonValueKind.Object) ? ((object)d.Capabilities) : new { })
		};
	}

	internal static bool IsRevoked(SimpleResponse? d, string? reason)
	{
		bool flag = d != null && !d.Ok && d.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP();
		if (flag)
		{
			flag = ((reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlp() || reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlQ()) ? true : false);
		}
		return flag;
	}
}
