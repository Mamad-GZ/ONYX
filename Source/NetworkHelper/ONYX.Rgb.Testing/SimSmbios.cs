using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ONYX.Rgb.Testing;

public static class SimSmbios
{
	public static SmbiosInfo Build(string boardMfr, string boardProduct, params SmbiosMemory[] mem)
	{
		return new SmbiosInfo(boardMfr, boardProduct, mem.ToList().AsReadOnly());
	}

	public static byte[] BuildRaw(string boardMfr, string boardProduct, params (SmbiosMemory Mem, bool Empty)[] mem)
	{
		List<byte> list = new List<byte>();
		ushort num = 1;
		list.AddRange(new byte[8]
		{
			2,
			8,
			(byte)num,
			0,
			1,
			2,
			0,
			0
		});
		AddStrings(list, "  " + boardMfr + "  ", boardProduct);
		num++;
		for (int i = 0; i < mem.Length; i++)
		{
			(SmbiosMemory Mem, bool Empty) tuple = mem[i];
			SmbiosMemory item = tuple.Mem;
			bool item2 = tuple.Empty;
			byte[] array = new byte[28];
			array[0] = 17;
			array[1] = 28;
			array[2] = (byte)num;
			ushort num2 = (ushort)((!item2) ? 8192 : 0);
			array[12] = (byte)(num2 & 0xFF);
			array[13] = (byte)(num2 >> 8);
			array[16] = 1;
			array[17] = 0;
			array[18] = (byte)item.MemoryType;
			array[14] = (byte)item.FormFactor;
			array[23] = 2;
			array[26] = 3;
			list.AddRange(array);
			AddStrings(list, item.Locator, item.Manufacturer, item.PartNumber + "      ");
			num++;
		}
		list.AddRange(new byte[6]
		{
			127,
			4,
			(byte)num,
			0,
			0,
			0
		});
		List<byte> list2 = new List<byte>();
		list2.Add(0);
		list2.Add(3);
		list2.Add(4);
		list2.Add(0);
		list2.AddRange(BitConverter.GetBytes((uint)list.Count));
		list2.AddRange(list);
		return list2.ToArray();
	}

	private static void AddStrings(List<byte> table, params string[] strings)
	{
		foreach (string s in strings)
		{
			table.AddRange(Encoding.ASCII.GetBytes(s));
			table.Add(0);
		}
		table.Add(0);
	}
}
