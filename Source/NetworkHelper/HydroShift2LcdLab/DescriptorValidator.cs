using System.Collections.Generic;
using System.Linq;

namespace ONYX.HydroShift2LcdLab;

public static class DescriptorValidator
{
	public static void Validate(byte[] deviceDescriptor, byte interfaceNumber, byte alternateSetting, IList<UsbPipeDescriptor> pipes)
	{
		if (deviceDescriptor == null || deviceDescriptor.Length != 18 || deviceDescriptor[0] != 18 || deviceDescriptor[1] != 1)
		{
			throw new LabTransportException("descriptor_invalid", "Expected one complete 18-byte USB device descriptor.");
		}
		ushort vendor = (ushort)(deviceDescriptor[8] | (deviceDescriptor[9] << 8));
		ushort product = (ushort)(deviceDescriptor[10] | (deviceDescriptor[11] << 8));
		if (!DeviceIdentity.IsSupportedLcd(vendor, product))
		{
			throw new LabTransportException("descriptor_identity_mismatch", "Opened device descriptor is not 1CBE:A021. No protocol data sent.");
		}
		if (interfaceNumber != 0 || alternateSetting != 0)
		{
			throw new LabTransportException("descriptor_interface_mismatch", "Expected currently selected interface 0, alternate setting 0. No setting changes performed.");
		}
		if (pipes == null || pipes.Count != 2 || pipes.Any((UsbPipeDescriptor x) => x.Type != 2 || x.MaximumPacketSize == 0) || Enumerable.Count(pipes, (UsbPipeDescriptor x) => x.Address == 1) != 1 || Enumerable.Count(pipes, (UsbPipeDescriptor x) => x.Address == 129) != 1)
		{
			throw new LabTransportException("descriptor_pipes_mismatch", "Expected only bulk OUT 0x01 and bulk IN 0x81 with nonzero packet sizes. No protocol data sent.");
		}
	}
}
