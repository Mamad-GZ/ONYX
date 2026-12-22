using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

internal sealed class OcpcRemapSim
{
	internal sealed class Module
	{
		internal readonly byte SlotId;

		internal byte Address = 119;

		internal readonly byte[] Memory = new byte[65536];

		internal int Pointer;

		internal bool Selected;

		internal ushort ColourBase => EneDram.Generation(Encoding.ASCII.GetString(Memory, 4096, 16).TrimEnd('\0'))?.Base ?? 32768;

		internal Module(byte slot, string firmware)
		{
			SlotId = slot;
			Encoding.ASCII.GetBytes(firmware).CopyTo(Memory, 4096);
			Memory[7170] = 5;
			Memory[7171] = 5;
			Memory[7187] = 5;
		}
	}

	private SimSmbusBackend _backend;

	private readonly HashSet<byte> _ownedAddresses = new HashSet<byte>();

	internal readonly Module[] Modules;

	internal int SelectorWrites;

	internal int RemapWrites;

	internal int ColourWrites;

	internal int SaveWrites;

	internal int InvalidWrites;

	internal bool NoMove;

	internal Action<Module>? AfterMove;

	internal readonly List<(byte Slot, byte Target)> Moves = new List<(byte, byte)>();

	internal OcpcRemapSim(SimSmbusBackend backend, bool unknownFirmware = false, byte[]? slotIds = null)
	{
		_backend = backend;
		string firmware = (unknownFirmware ? "UNKNOWN-OCPC-FW" : "DIMM_LED-0102");
		Modules = (slotIds ?? new byte[2] { 1, 3 }).Select((byte slot) => new Module(slot, firmware)).ToArray();
		RefreshAddresses();
	}

	internal void Attach(SimSmbusBackend backend)
	{
		_backend = backend;
		_ownedAddresses.Clear();
		RefreshAddresses();
	}

	private void RefreshAddresses()
	{
		foreach (byte ownedAddress in _ownedAddresses)
		{
			_backend.Devices.Remove(ownedAddress);
		}
		_ownedAddresses.Clear();
		foreach (byte address in Modules.Select((Module m) => m.Address).Distinct())
		{
			SimSmbusDevice simSmbusDevice = _backend.AddDevice(address);
			simSmbusDevice.OnRead = (SmbusOp op) => Read(address, op);
			simSmbusDevice.OnWrite = (SmbusOp op) => Write(address, op);
			_ownedAddresses.Add(address);
		}
	}

	private byte[]? Read(byte address, SmbusOp op)
	{
		Module[] array = Modules.Where((Module m) => m.Address == address).ToArray();
		if (array.Length == 0)
		{
			return null;
		}
		if (!op.Write && op.Protocol == SmbusProtocol.ByteData)
		{
			byte command = op.Command;
			if (command >= 160 && command <= 175)
			{
				return new byte[1] { (byte)(op.Command - 160) };
			}
		}
		if (!EneDram.IsDataRead(in op))
		{
			return null;
		}
		byte b = byte.MaxValue;
		Module[] array2 = array;
		foreach (Module module in array2)
		{
			b &= module.Memory[module.Pointer];
		}
		return new byte[1] { b };
	}

	private bool Write(byte address, SmbusOp op)
	{
		Module[] array = Modules.Where((Module m) => m.Address == address).ToArray();
		if (array.Length == 0)
		{
			return false;
		}
		int num = EneDram.PointerOf(in op);
		Module[] array2;
		if (num >= 0)
		{
			array2 = array;
			for (int num2 = 0; num2 < array2.Length; num2++)
			{
				array2[num2].Pointer = num;
			}
			return true;
		}
		byte[] data = op.Data;
		bool flag = data == null || data.Length <= 0;
		if (!flag)
		{
			byte command = op.Command;
			bool flag2 = ((command == 1 || command == 3) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return false;
		}
		array2 = array;
		foreach (Module module in array2)
		{
			if (module.Pointer == 33016 && data.Length == 1 && op.Command == 1)
			{
				module.Selected = data[0] == module.SlotId;
			}
			else if (module.Pointer == 33017 && data.Length == 1 && op.Command == 1)
			{
				if (module.Selected)
				{
					if (address != 119 || data[0] != 112 + module.SlotId << 1)
					{
						InvalidWrites++;
						return false;
					}
					if (!NoMove)
					{
						module.Address = (byte)(data[0] >> 1);
						module.Selected = false;
						Moves.Add((module.SlotId, module.Address));
						AfterMove?.Invoke(module);
					}
				}
			}
			else
			{
				if (module.Pointer == 32928 && ((IEnumerable<byte>)data).Contains((byte)170))
				{
					SaveWrites++;
				}
				if (module.Pointer >= module.ColourBase && module.Pointer < module.ColourBase + 24)
				{
					ColourWrites++;
				}
				data.CopyTo(module.Memory, module.Pointer);
			}
		}
		if (array[0].Pointer == 33016)
		{
			SelectorWrites++;
		}
		if (array[0].Pointer == 33017)
		{
			RemapWrites++;
			RefreshAddresses();
		}
		return true;
	}

	internal bool UniformColour(byte slot, Rgb8 colour)
	{
		Module module = Modules.Single((Module m) => m.SlotId == slot);
		byte[] memory = module.Memory;
		byte b = memory[7170];
		if ((b > 32 || b == 0) ? true : false)
		{
			return false;
		}
		for (int num = 0; num < b * 3; num++)
		{
			if (memory[module.ColourBase + num] != ((num % 3 == 0) ? colour.R : ((num % 3 == 1) ? colour.B : colour.G)))
			{
				return false;
			}
		}
		return true;
	}

	internal void UseFeedbackIdentity()
	{
		byte[] array = Convert.FromHexString("0101080800000000000000050000000000000005000000000000000000000000000000000102030405060708090A0B0C0D0E0F1011121314151617FF0000FF00");
		Module[] modules = Modules;
		foreach (Module module in modules)
		{
			Firmware(module.SlotId, "AUDA0-E6K5-0101");
			Convert.FromHexString("E709F608DFFA").CopyTo(module.Memory, 4133);
			Convert.FromHexString("08DFFA803E88").CopyTo(module.Memory, 4144);
			array.CopyTo(module.Memory, 7168);
		}
	}

	internal void PlaceAt(byte slot, byte address)
	{
		Modules.Single((Module module) => module.SlotId == slot).Address = address;
		RefreshAddresses();
	}

	internal void Firmware(byte slot, string firmware)
	{
		byte[] memory = Modules.Single((Module m) => m.SlotId == slot).Memory;
		Array.Clear(memory, 4096, 16);
		Encoding.ASCII.GetBytes(firmware).CopyTo(memory, 4096);
	}
}
