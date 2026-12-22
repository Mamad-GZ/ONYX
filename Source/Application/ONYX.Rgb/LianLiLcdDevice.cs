using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

internal sealed class LianLiLcdDevice
{
	private readonly ILianLiLink _io;

	public int Writes { get; private set; }

	public LianLiLcdDevice(ILianLiLink io)
	{
		_io = io;
	}

	private bool Send(byte[] r)
	{
		if (!LianLiLcdProtocol.Allowed(r))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oa() + BitConverter.ToString(r, 0, Math.Min(12, r.Length)));
		}
		Writes++;
		return _io.Write(r);
	}

	private byte[]? Await(bool big, int ms, Func<byte[], bool> match, Func<long> now)
	{
		long num = now() + ms;
		for (int i = 0; i < 64; i++)
		{
			long num2 = num - now();
			if (num2 <= 0)
			{
				return null;
			}
			byte[] array = _io.Read(big, (int)num2);
			if (array == null)
			{
				return null;
			}
			if (match(array))
			{
				return array;
			}
		}
		return null;
	}

	public string? ReadFirmware(int ms, Func<long> now)
	{
		if (!Send(LianLiLcdProtocol.Firmware()))
		{
			return null;
		}
		byte[] array = Await(big: false, ms, (byte[] x) => LianLiLcdProtocol.Text(x, 134) != null, now);
		if (array != null)
		{
			return LianLiLcdProtocol.Text(array, 134);
		}
		return null;
	}

	public (bool Wrote, LianLiHandshake? Hs) Handshake(int ms, Func<long> now)
	{
		if (!Send(LianLiLcdProtocol.Handshake()))
		{
			return (Wrote: false, Hs: null);
		}
		byte[] r = Await(big: false, ms, (byte[] x) => LianLiLcdProtocol.ParseHandshake(x).HasValue, now);
		return (Wrote: true, Hs: LianLiLcdProtocol.ParseHandshake(r));
	}

	public bool Control(int bright)
	{
		if (!Send(LianLiLcdProtocol.Control(bright)))
		{
			return false;
		}
		_io.Read(big: true, 50);
		return true;
	}

	public bool Frame(byte[] jpeg)
	{
		foreach (byte[] item in LianLiLcdProtocol.Frame(jpeg))
		{
			if (!Send(item))
			{
				return false;
			}
		}
		_io.Read(big: true, 20);
		return true;
	}

	public (bool Wrote, bool? Ready) Available(int ms, Func<long> now)
	{
		if (!Send(LianLiLcdProtocol.Available()))
		{
			return (Wrote: false, Ready: null);
		}
		byte[] r = Await(big: true, ms, (byte[] x) => LianLiLcdProtocol.ParseAvailable(x).HasValue, now);
		return (Wrote: true, Ready: LianLiLcdProtocol.ParseAvailable(r));
	}
}
