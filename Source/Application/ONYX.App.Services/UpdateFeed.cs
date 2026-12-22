using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ONYX.App.Services;

// Signed update manifest hosted in the GitHub repository:
//   https://raw.githubusercontent.com/Mamad-GZ/ONYX/main/updates/latest.json
//
// latest.json structure:
//   {
//     "schema": "onyx-release-manifest/1",
//     "version": "1.0.0",
//     "sequence": 42,
//     "key_id": "feed-1",
//     "assets": [
//       {"name": "ONYX-Installer-x64.exe", "url": "...", "size": 12345, "sha256": "..."}
//     ],
//     "signature": "<RSA PKCS#1 v1.5 / SHA-256 signature over the manifest bytes, base64>"
//   }
//
// The signature is computed over the exact UTF-8 bytes of the manifest
// WITHOUT the "signature" field. The client verifies the signature BEFORE
// parsing anything; hashes come ONLY from the signed manifest; no checksum
// files are published or consumed.
//
// Manifest fields:
//   schema, version, sequence, key_id, assets [{name, url, size, sha256}]
//
// Rollback protection: a manifest whose sequence is lower than the installed
// build's sequence is rejected.
public static class UpdateFeed
{
	public const string ReleaseManifestSchema = "onyx-release-manifest/1";

	// Assets may only be downloaded from the project's GitHub Release downloads.
	public const string AllowedDownloadPrefix = "https://github.com/Mamad-GZ/ONYX/releases/download/";

	// Update manifest hosted in the repository (raw GitHub content).
	public const string LatestJsonUrl = "https://raw.githubusercontent.com/Mamad-GZ/ONYX/main/updates/latest.json";

	public sealed record FeedAsset(string Name, string Url, long Size, string Sha256);

	public sealed record Feed(
		string Schema,
		string Version,
		long Sequence,
		string KeyId,
		FeedAsset Setup);

	// RSA PKCS#1 v1.5 / SHA-256 over the exact manifest bytes.
	public static bool VerifySignature(byte[] body, byte[] signature, string publicKeyXml)
	{
		if (body == null || body.Length == 0 || signature == null || signature.Length == 0)
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(publicKeyXml))
		{
			return false;
		}
		try
		{
			using RSA rsa = RSA.Create();
			rsa.FromXmlString(publicKeyXml);
			return rsa.VerifyData(body, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
		}
		catch (CryptographicException)
		{
			return false;
		}
		catch (FormatException)
		{
			return false;
		}
	}

	// Extracts the signature from latest.json and reconstructs the manifest
	// bytes (everything except the "signature" field, in original order).
	// Returns false if the signature field is missing or not valid base64.
	public static bool TryExtractSignature(string jsonText, out byte[] signature, out string? reason)
	{
		signature = null!;
		reason = null;
		try
		{
			using JsonDocument doc = JsonDocument.Parse(jsonText);
			JsonElement root = doc.RootElement;
			if (root.ValueKind != JsonValueKind.Object)
			{
				reason = "manifest is not an object";
				return false;
			}
			string? sigB64 = null;
			foreach (var prop in root.EnumerateObject())
			{
				if (prop.Name == "signature")
				{
					sigB64 = prop.Value.GetString();
					break;
				}
			}
			if (sigB64 == null)
			{
				reason = "signature field missing";
				return false;
			}
			signature = Convert.FromBase64String(sigB64);
			return true;
		}
		catch (JsonException)
		{
			reason = "manifest is not valid JSON";
			return false;
		}
		catch (FormatException ex)
		{
			reason = "signature is not valid base64: " + ex.Message;
			return false;
		}
	}

	// Reconstructs the manifest bytes (everything except "signature", in
	// original order) from the raw latest.json text. The reconstructed bytes
	// must be byte-identical to what was signed.
	public static byte[] ReconstructManifestBytes(string jsonText)
	{
		using JsonDocument doc = JsonDocument.Parse(jsonText);
		JsonElement root = doc.RootElement;
		if (root.ValueKind != JsonValueKind.Object)
		{
			throw new InvalidDataException("manifest is not an object");
		}
		var sb = new StringBuilder();
		sb.Append('{');
		bool first = true;
		foreach (var prop in root.EnumerateObject())
		{
			if (prop.Name == "signature") continue;
			if (!first) sb.Append(',');
			first = false;
			sb.Append('"');
			sb.Append(prop.Name);
			sb.Append("\":");
			sb.Append(prop.Value.GetRawText());
		}
		sb.Append('}');
		return Encoding.UTF8.GetBytes(sb.ToString());
	}

	// Parses and validates a manifest that has ALREADY passed VerifySignature.
	public static Feed? ParseReleaseManifest(byte[] manifest, long installedSequence, out string? reason)
	{
		reason = null;
		try
		{
			using JsonDocument doc = JsonDocument.Parse(manifest);
			JsonElement root = doc.RootElement;
			if (root.ValueKind != JsonValueKind.Object)
			{
				reason = "manifest is not an object";
				return null;
			}
			string schema = Str(root, "schema");
			if (schema != ReleaseManifestSchema)
			{
				reason = "unsupported schema: " + schema;
				return null;
			}
			string version = Str(root, "version");
			if (version.Length == 0 || version.Length > 32)
			{
				reason = "bad version";
				return null;
			}
			if (!root.TryGetProperty("sequence", out JsonElement seqEl) || !seqEl.TryGetInt64(out long sequence) || sequence <= 0)
			{
				reason = "bad sequence";
				return null;
			}
			if (sequence < installedSequence)
			{
				reason = "rollback rejected: manifest sequence " + sequence + " < installed " + installedSequence;
				return null;
			}
			string keyId = Str(root, "key_id");
			if (keyId.Length == 0)
			{
				reason = "missing key_id";
				return null;
			}
			if (!root.TryGetProperty("assets", out JsonElement assetsEl) || assetsEl.ValueKind != JsonValueKind.Array)
			{
				reason = "missing assets array";
				return null;
			}
			string setupName = "ONYX-Installer-x64.exe";
			FeedAsset? setup = null;
			foreach (JsonElement el in assetsEl.EnumerateArray())
			{
				FeedAsset? asset = ReadAsset(el, out string? assetErr);
				if (asset == null)
				{
					reason = assetErr ?? "bad asset";
					return null;
				}
				if (string.Equals(asset.Name, setupName, StringComparison.Ordinal)) setup = asset;
			}
			if (setup == null)
			{
				reason = "missing setup asset";
				return null;
			}
			return new Feed(ReleaseManifestSchema, version, sequence, keyId, setup);
		}
		catch (JsonException)
		{
			reason = "manifest is not valid JSON";
			return null;
		}
		catch (InvalidDataException ex)
		{
			reason = ex.Message;
			return null;
		}
	}

	private static FeedAsset? ReadAsset(JsonElement el, out string? reason)
	{
		reason = null;
		string name = Str(el, "name");
		string url = Str(el, "url");
		string sha = Str(el, "sha256");
		if (name.Length == 0 || name.Contains('/') || name.Contains('\\') || name.Contains(".."))
		{
			reason = "bad asset name";
			return null;
		}
		if (!url.StartsWith(AllowedDownloadPrefix, StringComparison.Ordinal) || !url.EndsWith(name, StringComparison.Ordinal))
		{
			reason = "url not allowed for " + name;
			return null;
		}
		if (!el.TryGetProperty("size", out JsonElement sz) || !sz.TryGetInt64(out long size) || size <= 0)
		{
			reason = "bad size for " + name;
			return null;
		}
		if (!IsHex64(sha))
		{
			reason = "bad sha256 for " + name;
			return null;
		}
		return new FeedAsset(name, url, size, sha.ToLowerInvariant());
	}

	private static string Str(JsonElement el, string key)
	{
		return el.TryGetProperty(key, out JsonElement v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
	}

	private static bool IsHex64(string s)
	{
		if (s.Length != 64)
		{
			return false;
		}
		foreach (char c in s)
		{
			if (!Uri.IsHexDigit(c))
			{
				return false;
			}
		}
		return true;
	}
}
