using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class FragmentTimeline
{
	internal readonly record struct Track(uint Id, uint Scale, uint Duration, uint Flags)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVu());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQ());
			builder.Append(Id.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faE());
			builder.Append(Scale.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsT());
			builder.Append(Duration.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKn());
			builder.Append(Flags.ToString());
			return true;
		}
	}

	internal readonly record struct Span(double Start, double End, bool Keyframe)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVV());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dss());
			builder.Append(Start.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVv());
			builder.Append(End.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVW());
			builder.Append(Keyframe.ToString());
			return true;
		}
	}

	private readonly record struct Box(string Type, int Payload, int End)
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

	internal static Track? ReadTrack(byte[] init)
	{
		try
		{
			Box parent = Children(init, 0, init.Length).FirstOrDefault((Box x) => x.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiD());
			if (parent.End == 0)
			{
				return null;
			}
			uint num = 0u;
			uint num2 = 0u;
			uint duration = 0u;
			uint flags = 0u;
			foreach (Box item in Children(init, parent.Payload, parent.End).Where(delegate(Box x)
			{
				Box box6 = x;
				return box6.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eid();
			}))
			{
				Box box = Child(init, item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxR());
				Box parent2 = Child(init, item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxr());
				Box box2 = Child(init, parent2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxS());
				if (box2.End != 0 && box2.Payload + 12 <= box2.End && !(Type(init, box2.Payload + 8) != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxs()))
				{
					Box box3 = Child(init, parent2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxT());
					if (box.End == 0 || box3.End == 0)
					{
						return null;
					}
					int num3 = box.Payload + ((init[box.Payload] == 1) ? 20 : 12);
					int num4 = box3.Payload + ((init[box3.Payload] == 1) ? 20 : 12);
					if (num3 + 4 > box.End || num4 + 4 > box3.End)
					{
						return null;
					}
					num = U32(init, num3);
					num2 = U32(init, num4);
					break;
				}
			}
			if (num == 0 || num2 == 0)
			{
				return null;
			}
			Box box4 = Child(init, parent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxt());
			if (box4.End != 0)
			{
				foreach (Box item2 in Children(init, box4.Payload, box4.End).Where(delegate(Box x)
				{
					Box box5 = x;
					return box5.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVx();
				}))
				{
					if (item2.Payload + 24 <= item2.End && U32(init, item2.Payload + 4) == num)
					{
						duration = U32(init, item2.Payload + 12);
						flags = U32(init, item2.Payload + 20);
						break;
					}
				}
			}
			return new Track(num, num2, duration, flags);
		}
		catch
		{
			return null;
		}
	}

	internal static Span? Read(byte[] moofBytes, Track track)
	{
		try
		{
			Box box = Children(moofBytes, 0, moofBytes.Length).FirstOrDefault((Box x) => x.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWM());
			if (box.End == 0)
			{
				return null;
			}
			foreach (Box item in Children(moofBytes, box.Payload, box.End).Where(delegate(Box x)
			{
				Box box5 = x;
				return box5.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVY();
			}))
			{
				Box box2 = Child(moofBytes, item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxU());
				if (box2.End == 0 || box2.Payload + 8 > box2.End || U32(moofBytes, box2.Payload + 4) != track.Id)
				{
					continue;
				}
				int num = I24(moofBytes, box2.Payload + 1);
				int num2 = box2.Payload + 8;
				if (((uint)num & (true ? 1u : 0u)) != 0)
				{
					num2 += 8;
				}
				if (((uint)num & 2u) != 0)
				{
					num2 += 4;
				}
				uint num3 = track.Duration;
				uint num4 = track.Flags;
				if (((uint)num & 8u) != 0)
				{
					num3 = U32(moofBytes, num2);
					num2 += 4;
				}
				if (((uint)num & 0x10u) != 0)
				{
					num2 += 4;
				}
				if (((uint)num & 0x20u) != 0)
				{
					num4 = U32(moofBytes, num2);
					num2 += 4;
				}
				if (num2 > box2.End)
				{
					return null;
				}
				Box box3 = Child(moofBytes, item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxu());
				if (box3.End == 0 || box3.Payload + 8 > box3.End)
				{
					return null;
				}
				if (moofBytes[box3.Payload] == 1 && box3.Payload + 12 > box3.End)
				{
					return null;
				}
				double num5 = ((moofBytes[box3.Payload] == 1) ? U64(moofBytes, box3.Payload + 4) : U32(moofBytes, box3.Payload + 4));
				double num6 = double.PositiveInfinity;
				double num7 = double.NegativeInfinity;
				bool keyframe = false;
				bool flag = false;
				foreach (Box item2 in Children(moofBytes, item.Payload, item.End).Where(delegate(Box x)
				{
					Box box4 = x;
					return box4.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVy();
				}))
				{
					int num8 = I24(moofBytes, item2.Payload + 1);
					uint num9 = U32(moofBytes, item2.Payload + 4);
					if (num9 == 0 || num9 > 1000000)
					{
						return null;
					}
					num2 = item2.Payload + 8;
					if (((uint)num8 & (true ? 1u : 0u)) != 0)
					{
						num2 += 4;
					}
					uint num10 = num4;
					if (((uint)num8 & 4u) != 0)
					{
						num10 = U32(moofBytes, num2);
						num2 += 4;
					}
					for (uint num11 = 0u; num11 < num9; num11++)
					{
						uint num12 = num3;
						uint num13 = ((num11 == 0) ? num10 : num4);
						long num14 = 0L;
						if (((uint)num8 & 0x100u) != 0)
						{
							num12 = U32(moofBytes, num2);
							num2 += 4;
						}
						if (((uint)num8 & 0x200u) != 0)
						{
							num2 += 4;
						}
						if (((uint)num8 & 0x400u) != 0)
						{
							num13 = U32(moofBytes, num2);
							num2 += 4;
						}
						if (((uint)num8 & 0x800u) != 0)
						{
							num14 = ((moofBytes[item2.Payload] == 1) ? ((long)(int)U32(moofBytes, num2)) : ((long)U32(moofBytes, num2)));
							num2 += 4;
						}
						if (num2 > item2.End || num12 == 0)
						{
							return null;
						}
						if (!flag)
						{
							keyframe = (num13 & 0x10000) == 0;
							flag = true;
						}
						double num15 = num5 + (double)num14;
						num6 = Math.Min(num6, num15);
						num7 = Math.Max(num7, num15 + (double)num12);
						num5 += (double)num12;
					}
				}
				return (flag && double.IsFinite(num6) && num7 > num6) ? new Span?(new Span(num6 / (double)track.Scale, num7 / (double)track.Scale, keyframe)) : null;
			}
		}
		catch
		{
		}
		return null;
	}

	private static Box Child(byte[] b, Box parent, string type)
	{
		if (parent.End != 0)
		{
			return Children(b, parent.Payload, parent.End).FirstOrDefault((Box x) => x.Type == type);
		}
		return default(Box);
	}

	private static IEnumerable<Box> Children(byte[] b, int at, int end)
	{
		while (at >= 0 && at + 8 <= end)
		{
			ulong size = U32(b, at);
			int num = 8;
			if (size == 1)
			{
				if (at + 16 > end)
				{
					break;
				}
				size = U64(b, at + 8);
				num = 16;
			}
			if (size == 0L)
			{
				size = (ulong)(end - at);
			}
			if (size >= (ulong)num && size <= (ulong)(end - at))
			{
				yield return new Box(Type(b, at + 4), at + num, at + (int)size);
				at += (int)size;
				continue;
			}
			break;
		}
	}

	private static string Type(byte[] b, int p)
	{
		return Encoding.ASCII.GetString(b, p, 4);
	}

	private static int I24(byte[] b, int p)
	{
		return (b[p] << 16) | (b[p + 1] << 8) | b[p + 2];
	}

	private static uint U32(byte[] b, int p)
	{
		return (uint)((b[p] << 24) | (b[p + 1] << 16) | (b[p + 2] << 8) | b[p + 3]);
	}

	private static ulong U64(byte[] b, int p)
	{
		return ((ulong)U32(b, p) << 32) | U32(b, p + 4);
	}
}
