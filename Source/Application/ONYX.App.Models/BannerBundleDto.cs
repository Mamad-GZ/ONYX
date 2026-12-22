using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class BannerBundleDto
{
	[JsonPropertyName("subscribed")]
	public int Subscribed { get; set; }

	[JsonPropertyName("slots")]
	public Dictionary<string, List<BannerCreativeDto>>? Slots { get; set; }

	[JsonIgnore]
	public int Count
	{
		get
		{
			if (Slots != null)
			{
				return Slots.Values.Sum((List<BannerCreativeDto> v) => v?.Count ?? 0);
			}
			return 0;
		}
	}
}
