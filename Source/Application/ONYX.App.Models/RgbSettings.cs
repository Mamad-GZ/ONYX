using System.Text.Json.Serialization;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed class RgbSettings
{
	[JsonPropertyName("scene")]
	public RgbSceneDto? Scene { get; set; }

	[JsonPropertyName("configured")]
	// a fresh install ships with the default scene (On = true) and the UI master
	// toggle shows ON — the install must behave as if the user had committed the
	// default scene once, otherwise the toggle lies: no scene is ever applied on
	// first launch until the user cycles the toggle (see RgbCoordinator.Start /
	// SendIfDue / LeaseWantedLocked gates). Persisted settings files already carry
	// an explicit "configured" value, so only fresh installs pick this default.
	public bool Configured { get; set; } = true;

	[JsonPropertyName("ram_consent")]
	public bool RamConsent { get; set; }

	[JsonPropertyName("aura_lighting_consent")]
	public bool AuraLightingConsent { get; set; }

	[JsonPropertyName("conflict_block")]
	public bool ConflictBlock { get; set; }

	[JsonPropertyName("pause_in_game")]
	public bool PauseInGame { get; set; }

	[JsonPropertyName("off_on_exit")]
	public bool OffOnExit { get; set; } = true;

	[JsonPropertyName("sapphire_source")]
	public string SapphireSource { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg();


	[JsonPropertyName("sapphire_source_selected")]
	public bool SapphireSourceSelected { get; set; }

	[JsonIgnore]
	public string SapphireIntent
	{
		get
		{
			if (!(SapphireSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN()))
			{
				if (!SapphireSourceSelected || !(SapphireSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg()))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN();
		}
	}

	[JsonPropertyName("last_sub")]
	public string LastSub { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExK();


	[JsonPropertyName("lcd_sys")]
	public RgbLcdSysSettings? LcdSys { get; set; }
}
