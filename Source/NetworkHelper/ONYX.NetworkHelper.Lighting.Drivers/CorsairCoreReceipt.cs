using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed record CorsairCoreReceipt([property: JsonPropertyName("Version")] int Version, [property: JsonPropertyName("DeviceKey")] string DeviceKey, [property: JsonPropertyName("Firmware")] string Firmware, [property: JsonPropertyName("Epoch")] string Epoch, [property: JsonPropertyName("OwnerPid")] int OwnerPid, [property: JsonPropertyName("OwnerTicks")] long OwnerTicks, [property: JsonPropertyName("Original")] byte[]? Original, [property: JsonPropertyName("ModePending")] bool ModePending, [property: JsonPropertyName("TopologyPending")] bool TopologyPending)
{
	[JsonIgnore]
	public bool Pending
	{
		get
		{
			if (!ModePending)
			{
				return TopologyPending;
			}
			return true;
		}
	}

	internal static string Key(string path)
	{
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path.ToLowerInvariant()))).ToLowerInvariant();
	}

	internal void Validate(string key)
	{
		if (Version != 1 || DeviceKey != key || key.Length != 64 || key.Any((char c) => !char.IsAsciiHexDigit(c)) || Firmware != "2.11.221" || !Guid.TryParseExact(Epoch, "N", out var _) || OwnerPid <= 0 || OwnerTicks <= 0 || (Original != null && !CorsairCommanderCoreProtocol.ValidOriginalTopology(Original)) || (TopologyPending && (Original == null || !ModePending)))
		{
			throw new InvalidDataException("commander_core_journal_invalid");
		}
	}
}
