using System;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class TlLcdWirelessDevice : ITlLcdDevice
{
	private const int ProbeReplyMs = 500;

	private const int ControlReplyMs = 250;

	private const int FrameReplyMs = 10;

	private readonly ITlLcdLink _link;

	private readonly string _serial;

	private readonly object _gate = new object();

	private readonly TlLcdWirelessProtocol.PacketBuilder _builder;

	private bool _initialized;

	public string? Firmware { get; private set; }

	public TlLcdWirelessDevice(ITlLcdLink link, string? serial, Func<long>? milliseconds = null)
	{
		_link = link ?? throw new ArgumentNullException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUN());
		_serial = serial ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		_builder = new TlLcdWirelessProtocol.PacketBuilder(milliseconds);
	}

	public TlLcdIdentity? ReadIdentity(out string? error)
	{
		lock (_gate)
		{
			error = null;
			try
			{
				if (!Write(_builder.FirmwareQuery()))
				{
					error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pg();
					return null;
				}
				ReadFirmware(_link.Read(500));
				return new TlLcdIdentity(_serial, null, null);
			}
			catch (TlLcdWirelessClockException)
			{
				error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qo();
				return null;
			}
		}
	}

	public string? Configure(int brightness, int rotation, Func<bool>? cancelled = null)
	{
		bool flag = ((brightness < 0 || brightness > 100) ? true : false);
		if (!flag)
		{
			bool flag2;
			switch (rotation)
			{
			case 0:
			case 90:
			case 180:
			case 270:
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = !flag2;
		}
		if (flag)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR();
		}
		lock (_gate)
		{
			try
			{
				string text = Initialize(cancelled);
				if (text != null)
				{
					return text;
				}
				if (Cancelled(cancelled))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
				}
				if (!Write(_builder.Brightness(brightness)))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pg();
				}
				_link.Read(250);
				if (Cancelled(cancelled))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
				}
				if (!Write(_builder.Rotation(rotation)))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pg();
				}
				_link.Read(250);
				return Cancelled(cancelled) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG() : null;
			}
			catch (TlLcdWirelessClockException)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qo();
			}
		}
	}

	public string? SendFrame(byte[] jpeg, bool streaming = true, Func<bool>? cancelled = null)
	{
		bool flag = jpeg == null;
		if (!flag)
		{
			int num = jpeg.Length;
			flag = ((num < 32 || num > 101888) ? true : false);
		}
		if (flag)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
		}
		byte[] array = (byte[])jpeg.Clone();
		if (!TlLcdWirelessProtocol.ValidateJpeg(array, out var reason))
		{
			return reason;
		}
		lock (_gate)
		{
			try
			{
				string text = Initialize(cancelled);
				if (text != null)
				{
					return text;
				}
				if (Cancelled(cancelled))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
				}
				if (!Write(_builder.Frame(array)))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pg();
				}
				_link.Read(10);
				return Cancelled(cancelled) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG() : null;
			}
			catch (TlLcdWirelessClockException)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qo();
			}
		}
	}

	private string? Initialize(Func<bool>? cancelled)
	{
		if (Cancelled(cancelled))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
		}
		if (_initialized)
		{
			return null;
		}
		if (!Write(_builder.RevisionQuery()))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pg();
		}
		_link.Read(10);
		if (Cancelled(cancelled))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
		}
		if (!Write(_builder.FrameRate()))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pg();
		}
		_link.Read(250);
		if (Cancelled(cancelled))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
		}
		if (!Write(_builder.FirmwareQuery()))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pg();
		}
		ReadFirmware(_link.Read(500));
		if (Cancelled(cancelled))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
		}
		_initialized = true;
		return null;
	}

	private void ReadFirmware(byte[]? reply)
	{
		if (reply == null || reply.Length <= 8 || reply[0] != 10)
		{
			return;
		}
		Span<byte> span = reply.AsSpan(8, Math.Min(reply.Length - 8, 32));
		int num = span.IndexOf<byte>(0);
		if (num >= 0)
		{
			span = span.Slice(0, num);
		}
		Span<byte> span2 = span;
		for (int i = 0; i < span2.Length; i++)
		{
			byte b = span2[i];
			if (b < 32 || b > 126)
			{
				return;
			}
		}
		string text = Encoding.ASCII.GetString(span).Trim();
		if (text.Length > 0)
		{
			Firmware = text;
		}
	}

	private static bool Cancelled(Func<bool>? cancelled)
	{
		return cancelled?.Invoke() ?? false;
	}

	private bool Write(byte[] packet)
	{
		if (TlLcdWirelessProtocol.Allowed(packet))
		{
			return _link.Write(packet);
		}
		return false;
	}
}
