using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class SmbiosParser
{
	public static SmbiosInfo Parse(ReadOnlySpan<byte> rawSmbiosData)
	{
		ReadOnlySpan<byte> readOnlySpan = rawSmbiosData;
		if (readOnlySpan.Length >= 8 && BitConverter.ToUInt32(readOnlySpan.Slice(4, 4)) == (uint)(readOnlySpan.Length - 8))
		{
			readOnlySpan = readOnlySpan.Slice(8);
		}
		string boardManufacturer = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string boardProduct = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string boardRevision = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string biosVendor = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string biosVersion = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string biosReleaseDate = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		bool flag = false;
		bool flag2 = false;
		List<SmbiosMemory> list = new List<SmbiosMemory>();
		int num = 0;
		while (num + 4 <= readOnlySpan.Length)
		{
			int num2 = readOnlySpan[num];
			int num3 = readOnlySpan[num + 1];
			if (num3 < 4 || num + num3 > readOnlySpan.Length)
			{
				break;
			}
			ReadOnlySpan<byte> readOnlySpan2 = readOnlySpan.Slice(num, num3);
			int num4 = num + num3;
			int i;
			for (i = num4; i + 1 < readOnlySpan.Length && (readOnlySpan[i] != 0 || readOnlySpan[i + 1] != 0); i++)
			{
			}
			if (i + 1 >= readOnlySpan.Length)
			{
				break;
			}
			ReadOnlySpan<byte> area = readOnlySpan.Slice(num4, i - num4);
			int num5 = i + 2;
			if (num2 == 0 && !flag2 && num3 >= 6)
			{
				flag2 = true;
				biosVendor = MetadataStr(area, readOnlySpan2[4]);
				biosVersion = MetadataStr(area, readOnlySpan2[5]);
				biosReleaseDate = ((num3 > 8) ? MetadataStr(area, readOnlySpan2[8]) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			else if (num2 == 2 && !flag && num3 >= 6)
			{
				flag = true;
				boardManufacturer = Str(area, readOnlySpan2[4]);
				boardProduct = Str(area, readOnlySpan2[5]);
				boardRevision = ((num3 > 6) ? MetadataStr(area, readOnlySpan2[6]) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			else if (num2 == 17 && num3 >= 19)
			{
				if (BitConverter.ToUInt16(readOnlySpan2.Slice(12, 2)) != 0)
				{
					string locator = Str(area, readOnlySpan2[16]);
					int memoryType = readOnlySpan2[18];
					string manufacturer = ((num3 > 23) ? Str(area, readOnlySpan2[23]) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					string partNumber = ((num3 > 26) ? Str(area, readOnlySpan2[26]) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					list.Add(new SmbiosMemory(locator, manufacturer, partNumber, memoryType, readOnlySpan2[14]));
				}
			}
			else if (num2 == 127)
			{
				break;
			}
			num = num5;
		}
		return new SmbiosInfo(boardManufacturer, boardProduct, list.AsReadOnly())
		{
			BiosVendor = biosVendor,
			BiosVersion = biosVersion,
			BiosReleaseDate = biosReleaseDate,
			BoardRevision = boardRevision
		};
	}

	private static string MetadataStr(ReadOnlySpan<byte> area, byte index)
	{
		return new string((from c in Str(area, index).Take(96)
			select (c >= ' ' && c <= '~') ? c : '_').ToArray());
	}

	private static string Str(ReadOnlySpan<byte> area, byte index)
	{
		if (index == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		int num = 1;
		int num2 = 0;
		for (int i = 0; i <= area.Length; i++)
		{
			if (i == area.Length || area[i] == 0)
			{
				if (num == index)
				{
					return Encoding.UTF8.GetString(area.Slice(num2, i - num2)).Trim().Trim('\0');
				}
				num++;
				num2 = i + 1;
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}
}
