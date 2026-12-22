using System;

namespace ONYX.Rgb;

[Flags]
public enum RgbHwModes
{
	None = 0,
	Static = 1,
	Breath = 2,
	Cycle = 4,
	Rainbow = 8,
	Meteor = 0x10,
	UserWave = 0x20
}
