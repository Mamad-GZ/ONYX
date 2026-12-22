using System.Globalization;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Controls;

public sealed class GamingWebAction
{
	public string Action { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string? Key { get; init; }

	public JsonElement Value { get; init; }

	public bool ValueBool
	{
		get
		{
			bool result = false;
			if (Value.ValueKind != JsonValueKind.True)
			{
				return Value.ValueKind == JsonValueKind.String && bool.TryParse(Value.GetString(), out result) && result;
			}
			return true;
		}
	}

	public string? ValueString
	{
		get
		{
			if (Value.ValueKind != JsonValueKind.String)
			{
				return null;
			}
			return Value.GetString();
		}
	}

	public int? ValueInt
	{
		get
		{
			if (Value.ValueKind != JsonValueKind.Number || !Value.TryGetInt32(out var value))
			{
				if (Value.ValueKind != JsonValueKind.String || !int.TryParse(Value.GetString(), out var result))
				{
					return null;
				}
				return result;
			}
			return value;
		}
	}

	public double? ValueDouble
	{
		get
		{
			if (Value.ValueKind != JsonValueKind.Number || !Value.TryGetDouble(out var value))
			{
				if (Value.ValueKind != JsonValueKind.String || !double.TryParse(Value.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					return null;
				}
				return result;
			}
			return value;
		}
	}
}
