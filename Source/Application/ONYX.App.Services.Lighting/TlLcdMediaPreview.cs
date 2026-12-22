using System.Collections.Generic;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdMediaPreview
{
	[JsonPropertyName("key")]
	public string Key { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("positionMs")]
	public long PositionMs { get; set; }

	[JsonPropertyName("tiles")]
	public List<TlLcdPreviewTile> Tiles { get; set; } = new List<TlLcdPreviewTile>();

}
