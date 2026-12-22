using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed record AgentTickRequest([property: JsonPropertyName("action")] string Action, [property: JsonPropertyName("device_uuid")] string DeviceUuid, [property: JsonPropertyName("device_token")] string DeviceToken, [property: JsonPropertyName("app_version")] string AppVersion, [property: JsonPropertyName("last_power_rev")] long LastPowerRev, [property: JsonPropertyName("last_gaming_rev")] long LastGamingRev, [property: JsonPropertyName("last_network_rev")] long LastNetworkRev, [property: JsonPropertyName("last_config_rev")] long LastConfigRev, [property: JsonPropertyName("paired")] int Paired, [property: JsonPropertyName("game_active")] int GameActive, [property: JsonPropertyName("gaming_mode_active")] int GamingModeActive, [property: JsonPropertyName("network_scope_always_on")] int NetworkScopeAlwaysOn, [property: JsonPropertyName("network_helper_available")] int NetworkHelperAvailable, [property: JsonPropertyName("network_control_available")] int NetworkControlAvailable) : IHasAction
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTH());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWx());
		builder.Append((object?)Action);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdO());
		builder.Append((object?)DeviceUuid);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSi());
		builder.Append((object?)DeviceToken);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frU());
		builder.Append((object?)AppVersion);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTh());
		builder.Append(LastPowerRev.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTI());
		builder.Append(LastGamingRev.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTi());
		builder.Append(LastNetworkRev.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTJ());
		builder.Append(LastConfigRev.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTj());
		builder.Append(Paired.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTK());
		builder.Append(GameActive.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTk());
		builder.Append(GamingModeActive.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTL());
		builder.Append(NetworkScopeAlwaysOn.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTl());
		builder.Append(NetworkHelperAvailable.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTG());
		builder.Append(NetworkControlAvailable.ToString());
		return true;
	}
}
