using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdSavedState
{
	[JsonPropertyName("targets")]
	public List<TlLcdSavedTarget> Targets { get; set; } = new List<TlLcdSavedTarget>();


	[JsonPropertyName("order")]
	public List<string> Order { get; set; } = new List<string>();


	[JsonPropertyName("labels")]
	public Dictionary<string, int> Labels { get; set; } = new Dictionary<string, int>(StringComparer.Ordinal);


	[JsonPropertyName("groups")]
	public List<TlLcdSavedGroup> Groups { get; set; } = new List<TlLcdSavedGroup>();

}
