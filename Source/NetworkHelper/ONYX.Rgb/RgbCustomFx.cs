using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace ONYX.Rgb;

public sealed class RgbCustomFx
{
	public PremiumDef Def { get; }

	public string Id => Def.Id;

	public IReadOnlyList<string> Hex { get; }

	public IReadOnlyDictionary<RgbGroup, bool> Devs { get; }

	public IReadOnlyDictionary<RgbGroup, RgbBand> Bands { get; }

	internal RgbCustomFx(PremiumDef def, string[] hex, IReadOnlyDictionary<RgbGroup, bool> devs, IReadOnlyDictionary<RgbGroup, RgbBand>? bands = null)
	{
		Def = def;
		Hex = hex;
		Devs = devs;
		Bands = bands ?? new ReadOnlyDictionary<RgbGroup, RgbBand>(new Dictionary<RgbGroup, RgbBand>());
	}

	public bool On(RgbGroup g)
	{
		bool value;
		return !Devs.TryGetValue(g, out value) | value;
	}

	public RgbBand BandFor(RgbGroup g)
	{
		if (!Bands.TryGetValue(g, out var value))
		{
			return RgbBand.All;
		}
		return value;
	}

	public bool SameAs(RgbCustomFx? o)
	{
		if (o == null || o.Id != Id || o.Def.Name != Def.Name || o.Def.Motion != Def.Motion || !o.Hex.SequenceEqual(Hex))
		{
			return false;
		}
		RgbGroup[] array = new RgbGroup[4]
		{
			RgbGroup.Mb,
			RgbGroup.Argb,
			RgbGroup.Ram,
			RgbGroup.Gpu
		};
		foreach (RgbGroup g in array)
		{
			if (On(g) != o.On(g) || BandFor(g) != o.BandFor(g))
			{
				return false;
			}
		}
		return true;
	}

	public RgbMineDto ToDto()
	{
		Dictionary<string, bool> dictionary = null;
		foreach (KeyValuePair<RgbGroup, bool> dev in Devs)
		{
			if (!dev.Value)
			{
				(dictionary ?? (dictionary = new Dictionary<string, bool>(StringComparer.Ordinal)))[RgbWireNames.Group(dev.Key)] = false;
			}
		}
		Dictionary<string, string> dictionary2 = null;
		foreach (KeyValuePair<RgbGroup, RgbBand> band in Bands)
		{
			if (band.Value != RgbBand.All)
			{
				(dictionary2 ?? (dictionary2 = new Dictionary<string, string>(StringComparer.Ordinal)))[RgbWireNames.Group(band.Key)] = RgbWireNames.Band(band.Value);
			}
		}
		return new RgbMineDto
		{
			Id = Id,
			Name = Def.Name,
			Motion = Def.Motion,
			Pal = Hex.ToList(),
			Devs = dictionary,
			Bands = dictionary2
		};
	}
}
