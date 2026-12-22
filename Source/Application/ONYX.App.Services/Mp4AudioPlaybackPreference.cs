using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class Mp4AudioPlaybackPreference
{
	private readonly record struct Box(string Type, long Payload, long End)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVw());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EG());
			builder.Append((object?)Type);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVX());
			builder.Append(Payload.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVv());
			builder.Append(End.ToString());
			return true;
		}
	}

	private sealed record Rate(long Average, long Maximum, uint Value)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHK());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHk());
			builder.Append(Average.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHL());
			builder.Append(Maximum.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cl());
			builder.Append(Value.ToString());
			return true;
		}
	}

	internal static bool Apply(string path)
	{
		try
		{
			using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
			Box box8 = Children(fileStream, 0L, fileStream.Length).SingleOrDefault((Box box7) => box7.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiD());
			if (box8.End == 0L)
			{
				return false;
			}
			List<(bool, List<Rate>)> list = new List<(bool, List<Rate>)>();
			foreach (Box item2 in Children(fileStream, box8.Payload, box8.End).Where(delegate(Box box7)
			{
				Box box14 = box7;
				return box14.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eid();
			}))
			{
				Box parent = Child(fileStream, item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxr());
				Box box9 = Child(fileStream, parent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxS());
				if (box9.End == 0L || box9.End - box9.Payload < 12 || Type(fileStream, box9.Payload + 8) != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAY())
				{
					continue;
				}
				Box box10 = Child(fileStream, item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxR());
				Require(box10.End - box10.Payload >= 4);
				bool item = (U32(fileStream, box10.Payload) & 1) != 0;
				Box parent2 = Child(fileStream, parent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAy());
				Box parent3 = Child(fileStream, parent2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAZ());
				Box box11 = Child(fileStream, parent3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAz());
				Require(box11.End - box11.Payload >= 8 && U32(fileStream, box11.Payload + 4) == 1);
				Box box12 = Children(fileStream, box11.Payload + 8, box11.End).Single();
				Require(box12.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaA() && box12.End - box12.Payload >= 28);
				Require(U32(fileStream, box12.Payload + 8) == 0);
				List<Rate> list2 = new List<Rate>();
				foreach (Box item3 in Children(fileStream, box12.Payload + 28, box12.End))
				{
					if (item3.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eaa())
					{
						Require(item3.End - item3.Payload >= 12);
						list2.Add(new Rate(item3.Payload + 8, item3.Payload + 4, U32(fileStream, item3.Payload + 8)));
					}
					else if (item3.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaB())
					{
						Require(item3.End - item3.Payload >= 4);
						long at = item3.Payload + 4;
						Box box13 = Descriptor(fileStream, ref at, item3.End, 3);
						Require(box13.End - at >= 3);
						byte num = Byte(fileStream, at + 2);
						at += 3;
						if ((num & 0x80u) != 0)
						{
							at += 2;
						}
						if ((num & 0x40u) != 0)
						{
							Require(at < box13.End);
							at += 1 + Byte(fileStream, at);
						}
						if ((num & 0x20u) != 0)
						{
							at += 2;
						}
						Require(Descriptor(fileStream, ref at, box13.End, 4).End - at >= 13);
						list2.Add(new Rate(at + 9, at + 5, U32(fileStream, at + 9)));
					}
				}
				list.Add((item, list2));
			}
			if (list.Count != 3)
			{
				return true;
			}
			Require(list[0].Item1 && list.Skip(1).All<(bool, List<Rate>)>(((bool Enabled, List<Rate> Rates) t) => !t.Enabled));
			Require(list.All<(bool, List<Rate>)>(((bool Enabled, List<Rate> Rates) t) => t.Rates.Count > 0));
			uint stemRate = list.Skip(1).SelectMany<(bool, List<Rate>), Rate>(((bool Enabled, List<Rate> Rates) t) => t.Rates).Max((Rate r) => r.Value);
			if (list[0].Item2.All((Rate r) => r.Value / 8 > stemRate / 8))
			{
				return true;
			}
			ulong num2 = ((ulong)stemRate / 8uL + 1) * 8;
			Require(num2 <= uint.MaxValue);
			uint num3 = (uint)Math.Max(num2, ((IEnumerable<Rate>)list[0].Item2).Max((Func<Rate, ulong>)((Rate r) => r.Value)));
			List<(long, uint, uint)> list3 = new List<(long, uint, uint)>();
			foreach (Rate item4 in list[0].Item2)
			{
				list3.Add((item4.Average, item4.Value, num3));
				uint num4 = U32(fileStream, item4.Maximum);
				if (num4 < num3)
				{
					list3.Add((item4.Maximum, num4, num3));
				}
			}
			try
			{
				foreach (var item5 in list3)
				{
					Write(fileStream, item5.Item1, item5.Item3);
				}
				fileStream.Flush(flushToDisk: true);
			}
			catch
			{
				foreach (var item6 in list3)
				{
					Write(fileStream, item6.Item1, item6.Item2);
				}
				fileStream.Flush(flushToDisk: true);
				throw;
			}
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eab());
			return true;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaC() + ex.GetType().Name);
			return false;
		}
	}

	private static Box Descriptor(Stream file, ref long at, long end, byte tag)
	{
		Require(at < end && Byte(file, at++) == tag);
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			Require(at < end);
			byte b = Byte(file, at++);
			num = (num << 7) | (b & 0x7F);
			if ((b & 0x80) == 0)
			{
				Require(num <= end - at);
				return new Box(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), at, at + num);
			}
		}
		throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eac());
	}

	private static Box Child(Stream file, Box parent, string type)
	{
		if (parent.End != 0L)
		{
			return Children(file, parent.Payload, parent.End).SingleOrDefault((Box b) => b.Type == type);
		}
		return default(Box);
	}

	private static List<Box> Children(Stream file, long at, long end)
	{
		List<Box> list = new List<Box>();
		while (at < end)
		{
			Require(end - at >= 8);
			ulong num = U32(file, at);
			string type = Type(file, at + 4);
			int num2 = 8;
			if (num == 1)
			{
				Require(end - at >= 16);
				num = ((ulong)U32(file, at + 8) << 32) | U32(file, at + 12);
				num2 = 16;
			}
			if (num == 0L)
			{
				num = (ulong)(end - at);
			}
			Require(num >= (ulong)num2 && num <= (ulong)(end - at));
			list.Add(new Box(type, at + num2, at + (long)num));
			at += (long)num;
		}
		return list;
	}

	private static void Require(bool condition)
	{
		if (!condition)
		{
			throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaD());
		}
	}

	private static byte Byte(Stream file, long at)
	{
		file.Position = at;
		int num = file.ReadByte();
		Require(num >= 0);
		return (byte)num;
	}

	private static uint U32(Stream file, long at)
	{
		Span<byte> span = stackalloc byte[4];
		file.Position = at;
		file.ReadExactly(span);
		return BinaryPrimitives.ReadUInt32BigEndian(span);
	}

	private static string Type(Stream file, long at)
	{
		Span<byte> span = stackalloc byte[4];
		file.Position = at;
		file.ReadExactly(span);
		return Encoding.ASCII.GetString(span);
	}

	private static void Write(Stream file, long at, uint value)
	{
		Span<byte> span = stackalloc byte[4];
		BinaryPrimitives.WriteUInt32BigEndian(span, value);
		file.Position = at;
		file.Write(span);
	}
}
