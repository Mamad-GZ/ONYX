using System.Collections.Generic;

namespace ONYX.Rgb;

public interface IRgbDevice
{
	string Id { get; }

	RgbFamily Family { get; }

	RgbBusKind Bus { get; }

	string Brand { get; }

	string Name { get; }

	RgbDeviceCaps Caps { get; }

	IReadOnlyList<RgbZone> Zones { get; }

	IRgbPortControl Port { get; }

	string FieldLine { get; }

	void Apply(RgbOutput output);

	void Reinit(RgbReinitReason reason);

	void Close();
}
