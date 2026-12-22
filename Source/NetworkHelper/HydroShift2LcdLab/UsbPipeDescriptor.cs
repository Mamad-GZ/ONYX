namespace ONYX.HydroShift2LcdLab;

public sealed class UsbPipeDescriptor
{
	public int Type { get; set; }

	public byte Address { get; set; }

	public ushort MaximumPacketSize { get; set; }
}
