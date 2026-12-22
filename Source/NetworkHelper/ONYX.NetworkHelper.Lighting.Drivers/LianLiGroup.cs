using System;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class LianLiGroup
{
	public byte[] Mac = new byte[6];

	public byte[] Master = new byte[6];

	public byte Channel;

	public byte RxType;

	public byte Type;

	public byte FanCountRaw;

	public byte[] EffectIndex = new byte[4];

	public byte[] FanTypes = new byte[4];

	public bool RightAttach => FanCountRaw >= 10;

	public int FanCount
	{
		get
		{
			if (!RightAttach)
			{
				return FanCountRaw;
			}
			return FanCountRaw - 10;
		}
	}

	public string MacHex => Convert.ToHexString(Mac);

	public int Fans
	{
		get
		{
			if (Type != 0)
			{
				return 1;
			}
			return FanCount;
		}
	}
}
