using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdComposition
{
	[JsonPropertyName("mode")]
	public string Mode { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZQ();


	[JsonPropertyName("axis")]
	public string Axis { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qa();


	[JsonPropertyName("reverse")]
	public bool Reverse { get; set; }

	[JsonPropertyName("ids")]
	public List<string> Ids { get; set; } = new List<string>();


	public static TlLcdComposition Clean(TlLcdComposition? c, IEnumerable<string> targets)
	{
		List<string> ids = targets.Distinct<string>(StringComparer.Ordinal).Take(36).ToList();
		List<string> list = c?.Ids;
		if (list != null && list.Count > 0 && (c.Ids.Count != ids.Count || c.Ids.Distinct<string>(StringComparer.Ordinal).Count() != ids.Count || c.Ids.Any((string id) => !ids.Contains(id))))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZp());
		}
		list = c?.Ids;
		List<string> list2 = ((list != null && list.Count > 0 && c.Ids.Count == ids.Count && c.Ids.Distinct<string>(StringComparer.Ordinal).Count() == ids.Count && c.Ids.All(ids.Contains)) ? c.Ids.ToList() : ids);
		string text = c?.Mode;
		string text2 = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYb() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PP()) ? true : false)) ? c.Mode : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZQ());
		bool flag = text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYb();
		if (flag)
		{
			flag = (uint)(list2.Count - 2) > 1u;
		}
		if (flag)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZq());
		}
		return new TlLcdComposition
		{
			Mode = text2,
			Axis = ((c?.Axis == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QB()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qa()),
			Reverse = (c?.Reverse ?? false),
			Ids = list2
		};
	}
}
