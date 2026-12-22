using System;
using System.Text;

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
		_link = link ?? throw new ArgumentNullException("link");
		_serial = serial ?? "";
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
					error = "write_failed";
					return null;
				}
				ReadFirmware(_link.Read(500));
				return new TlLcdIdentity(_serial, null, null);
			}
			catch (TlLcdWirelessClockException)
			{
				error = "clock_exhausted";
				return null;
			}
		}
	}

	public string? Configure(int brightness, int rotation, Func<bool>? cancelled = null)
	{
		bool flag = ((brightness < 0 || brightness > 100) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			bool flag3;
			switch (rotation)
			{
			case 0:
			case 90:
			case 180:
			case 270:
				flag3 = true;
				break;
			default:
				flag3 = false;
				break;
			}
			flag2 = !flag3;
		}
		if (flag2)
		{
			return "bad_value";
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
					return "cancelled";
				}
				if (!Write(_builder.Brightness(brightness)))
				{
					return "write_failed";
				}
				_link.Read(250);
				if (Cancelled(cancelled))
				{
					return "cancelled";
				}
				if (!Write(_builder.Rotation(rotation)))
				{
					return "write_failed";
				}
				_link.Read(250);
				return Cancelled(cancelled) ? "cancelled" : null;
			}
			catch (TlLcdWirelessClockException)
			{
				return "clock_exhausted";
			}
		}
	}

	public string? SendFrame(byte[] jpeg, bool streaming = true, Func<bool>? cancelled = null)
	{
		bool flag = jpeg == null;
		if (!flag)
		{
			int num = jpeg.Length;
			bool flag2 = ((num < 32 || num > 101888) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return "bad_size";
		}
		byte[] array = (byte[])jpeg.Clone();
		if (!TlLcdWirelessProtocol.ValidateJpeg(array, out string reason))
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
					return "cancelled";
				}
				if (!Write(_builder.Frame(array)))
				{
					return "write_failed";
				}
				_link.Read(10);
				return Cancelled(cancelled) ? "cancelled" : null;
			}
			catch (TlLcdWirelessClockException)
			{
				return "clock_exhausted";
			}
		}
	}

	private string? Initialize(Func<bool>? cancelled)
	{
		if (Cancelled(cancelled))
		{
			return "cancelled";
		}
		if (_initialized)
		{
			return null;
		}
		if (!Write(_builder.RevisionQuery()))
		{
			return "write_failed";
		}
		_link.Read(10);
		if (Cancelled(cancelled))
		{
			return "cancelled";
		}
		if (!Write(_builder.FrameRate()))
		{
			return "write_failed";
		}
		_link.Read(250);
		if (Cancelled(cancelled))
		{
			return "cancelled";
		}
		if (!Write(_builder.FirmwareQuery()))
		{
			return "write_failed";
		}
		ReadFirmware(_link.Read(500));
		if (Cancelled(cancelled))
		{
			return "cancelled";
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
			if ((b < 32 || b > 126) ? true : false)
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
