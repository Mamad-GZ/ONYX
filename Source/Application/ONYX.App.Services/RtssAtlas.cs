using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using ONYX.App.Forms.Theme;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class RtssAtlas : IDisposable
{
	internal const string Seed = "0123456789.:—%";

	internal const int BlockSize = 16;

	internal const int BlockInset = 4;

	internal const int WedgeSize = 64;

	internal const int MaxSide = 2048;

	internal const int TileMax = 512;

	public required Bitmap Image { get; init; }

	public required (RtssSprite S, int X, int Y)[] Panel { get; init; }

	public required bool Tight { get; init; }

	public required RtssSprite Block { get; init; }

	public required RtssSprite WedgeLL { get; init; }

	public required RtssSprite WedgeLR { get; init; }

	public required Dictionary<RtssGlyph, RtssSprite> Glyphs { get; init; }

	public required Dictionary<RtssPiece, RtssSprite> Pieces { get; init; }

	public required Dictionary<RtssStrip, RtssSprite> Strips { get; init; }

	public required Dictionary<RtssDot, RtssSprite> Dots { get; init; }

	public required Dictionary<string, RtssSprite> Decos { get; init; }

	public required string StaticHash { get; init; }

	public required string Key { get; init; }

	public void Dispose()
	{
		Image.Dispose();
	}

	public static string HashOf(Bitmap bmp)
	{
		BitmapData bitmapData = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
		try
		{
			byte[] array = new byte[bitmapData.Stride * bitmapData.Height];
			Marshal.Copy(bitmapData.Scan0, array, 0, array.Length);
			using SHA256 sHA = SHA256.Create();
			byte[] bytes = BitConverter.GetBytes(((long)bmp.Width << 32) | (uint)bmp.Height);
			sHA.TransformBlock(bytes, 0, bytes.Length, null, 0);
			sHA.TransformFinalBlock(array, 0, array.Length);
			return Convert.ToHexString(sHA.Hash).Substring(0, 16).ToLowerInvariant();
		}
		finally
		{
			bmp.UnlockBits(bitmapData);
		}
	}

	public static RtssNeeds Needed(RtssCapture cap, int zoom)
	{
		int num = Math.Max(1, zoom);
		int sub = cap.Sub;
		int num2 = num * sub;
		RtssNeeds rtssNeeds = new RtssNeeds();
		HashSet<RtssGlyph> hashSet = new HashSet<RtssGlyph>();
		foreach (var glyph in cap.Glyphs)
		{
			RtssGlyph item = glyph.G;
			rtssNeeds.UsedGlyphs.Add(item);
			for (int i = item.Px % Step(item); i < num2; i += Step(item))
			{
				rtssNeeds.Glyphs.Add(item with
				{
					Px = i
				});
			}
			if (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejm().Contains(item.Ch))
			{
				hashSet.Add(item with
				{
					Ch = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejm()[0],
					Px = item.Px % Step(item)
				});
			}
		}
		foreach (RtssGlyph item2 in hashSet)
		{
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejm();
			foreach (char ch in text)
			{
				for (int k = item2.Px; k < num2; k += Step(item2))
				{
					rtssNeeds.Glyphs.Add(item2 with
					{
						Ch = ch,
						Px = k
					});
				}
			}
		}
		foreach (var piece in cap.Pieces)
		{
			rtssNeeds.UsedPieces.Add(piece.K);
			RtssPiece rtssPiece = piece.K with
			{
				Kind = 0,
				EndQ = 0
			};
			rtssNeeds.Pieces.Add(rtssPiece with
			{
				Kind = 1
			});
			foreach (int item3 in RtssShapes.CapPhasesQ(num))
			{
				rtssNeeds.Pieces.Add(rtssPiece with
				{
					Kind = 0,
					EndQ = item3
				});
				rtssNeeds.Pieces.Add(rtssPiece with
				{
					Kind = 2,
					EndQ = item3
				});
			}
		}
		foreach (var strip in cap.Strips)
		{
			rtssNeeds.UsedStrips.Add(strip.K);
		}
		foreach (var dot in cap.Dots)
		{
			rtssNeeds.UsedDots.Add(dot.K);
		}
		foreach (int item4 in cap.Strips.Select(((RtssStrip K, Color C, int X, int Y, int WU, int HU, int Ang) x) => x.K.ThickQ).Distinct())
		{
			for (int l = -num * 4 / 2; l <= num * 4 / 2; l++)
			{
				bool[] array = new bool[2] { false, true };
				foreach (bool tall in array)
				{
					rtssNeeds.Strips.Add(new RtssStrip(item4, RtssShapes.Q64((float)l / 4f), tall));
				}
			}
		}
		foreach (int item5 in cap.Dots.Select(((RtssDot K, Color C, int X, int Y) x) => x.K.DiamQ).Distinct())
		{
			foreach (int item6 in RtssShapes.DotPhases(num))
			{
				foreach (int item7 in RtssShapes.DotPhases(num))
				{
					rtssNeeds.Dots.Add(new RtssDot(item5, item6, item7));
				}
			}
		}
		foreach (var item8 in cap.Top)
		{
			if (item8.K != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjN())
			{
				rtssNeeds.Decos.Add(item8.K);
				rtssNeeds.UsedDecos.Add(item8.K);
			}
		}
		foreach (var meter in cap.Meters)
		{
			rtssNeeds.Decos.Add(meter.K);
			rtssNeeds.UsedDecos.Add(meter.K);
		}
		return rtssNeeds;
		int Step(RtssGlyph g)
		{
			if (!g.Gdi)
			{
				return 1;
			}
			return sub;
		}
	}

	public static RtssAtlas Build(Bitmap staticLayer, string staticHash, RtssNeeds need, Func<string, int, Font?> fonts, int zoom, Func<string, Bitmap?>? decos = null)
	{
		Func<string, Bitmap?> decos2 = decos;
		List<RtssGlyph> source = need.Glyphs.Where((RtssGlyph g) => fonts(g.Family, g.Style) != null).ToList();
		int z = Math.Max(1, zoom);
		float num = RtssCapture.SubOf(z);
		int gap = Math.Max(2, 2 * z);
		using (Bitmap bitmap = new Bitmap(4, 4, PixelFormat.Format32bppPArgb))
		{
			bitmap.SetResolution(96f, 96f);
			using Graphics graphics = Graphics.FromImage(bitmap);
			StringFormat genericTypographic = StringFormat.GenericTypographic;
			List<(object key, int w, int h, int prio)> list = new List<(object key, int w, int h, int prio)>();
			List<(string, int, int, int, int)> list2 = new List<(string, int, int, int, int)>();
			for (int i = 0; i < staticLayer.Height; i += 512)
			{
				for (int j = 0; j < staticLayer.Width; j += 512)
				{
					int num2 = Up(Math.Min(512, staticLayer.Width - j));
					int num3 = Up(Math.Min(512, staticLayer.Height - i));
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejn());
					defaultInterpolatedStringHandler.AppendFormatted(j);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb());
					defaultInterpolatedStringHandler.AppendFormatted(i);
					list2.Add((defaultInterpolatedStringHandler.ToStringAndClear(), j, i, num2, num3));
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejn());
					defaultInterpolatedStringHandler.AppendFormatted(j);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb());
					defaultInterpolatedStringHandler.AppendFormatted(i);
					list.Add((defaultInterpolatedStringHandler.ToStringAndClear(), num2, num3, 0));
				}
			}
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEA(), Up(16f), Up(16f), 0));
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjO(), Up(64f), Up(64f), 0));
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejo(), Up(64f), Up(64f), 0));
			source = source.OrderBy<RtssGlyph, string>((RtssGlyph g) => g.Family, StringComparer.Ordinal).ThenBy((RtssGlyph g) => g.Style).ThenBy((RtssGlyph g) => g.EmQ)
				.ThenBy((RtssGlyph g) => g.Gdi)
				.ThenBy((RtssGlyph g) => g.ShadowQ)
				.ThenBy((RtssGlyph g) => g.Ch)
				.ThenBy((RtssGlyph g) => g.Px)
				.ThenBy((RtssGlyph g) => g.Py)
				.ToList();
			foreach (RtssGlyph item10 in source)
			{
				using Font font = new Font(fonts(item10.Family, item10.Style).FontFamily, item10.Em, (FontStyle)item10.Style, GraphicsUnit.Pixel);
				graphics.TextRenderingHint = (item10.Gdi ? TextRenderingHint.AntiAliasGridFit : TextRenderingHint.AntiAlias);
				float width = graphics.MeasureString(item10.Ch.ToString(), font, PointF.Empty, genericTypographic).Width;
				FontFamily fontFamily = font.FontFamily;
				FontStyle style = font.Style;
				float num4 = item10.Em * (float)(fontFamily.GetCellAscent(style) + fontFamily.GetCellDescent(style)) / (float)fontFamily.GetEmHeight(style);
				list.Add((item10, Up(4f + (float)item10.Px / num + width + item10.Shadow + 2f), Up(4f + (float)item10.Py / 64f + num4 + item10.Shadow + 2f), need.UsedGlyphs.Contains(item10) ? 1 : 2));
			}
			List<RtssPiece> list3 = need.Pieces.OrderBy(delegate(RtssPiece k)
			{
				RtssPiece rtssPiece7 = k;
				return rtssPiece7.Vert;
			}).ThenBy(delegate(RtssPiece k)
			{
				RtssPiece rtssPiece6 = k;
				return rtssPiece6.ThickQ;
			}).ThenBy(delegate(RtssPiece k)
			{
				RtssPiece rtssPiece5 = k;
				return rtssPiece5.CrossQ;
			})
				.ThenBy(delegate(RtssPiece k)
				{
					RtssPiece rtssPiece4 = k;
					return rtssPiece4.RadQ;
				})
				.ThenBy(delegate(RtssPiece k)
				{
					RtssPiece rtssPiece3 = k;
					return rtssPiece3.SquareFixed;
				})
				.ThenBy(delegate(RtssPiece k)
				{
					RtssPiece rtssPiece2 = k;
					return rtssPiece2.Kind;
				})
				.ThenBy(delegate(RtssPiece k)
				{
					RtssPiece rtssPiece = k;
					return rtssPiece.EndQ;
				})
				.ToList();
			foreach (RtssPiece item11 in list3)
			{
				int num5 = RtssShapes.CrossLen(item11, z);
				int num6 = RtssShapes.LenOf(item11, z);
				list.Add((item11, item11.Vert ? num5 : num6, item11.Vert ? num6 : num5, need.UsedPieces.Contains(item11) ? 1 : 2));
			}
			List<RtssStrip> list4 = need.Strips.OrderBy(delegate(RtssStrip k)
			{
				RtssStrip rtssStrip3 = k;
				return rtssStrip3.ThickQ;
			}).ThenBy(delegate(RtssStrip k)
			{
				RtssStrip rtssStrip2 = k;
				return rtssStrip2.Tall;
			}).ThenBy(delegate(RtssStrip k)
			{
				RtssStrip rtssStrip = k;
				return rtssStrip.OffQ;
			})
				.ToList();
			foreach (RtssStrip item12 in list4)
			{
				list.Add((item12, Up(8f), RtssShapes.StripH((float)item12.ThickQ / 64f, z, item12.Tall), need.UsedStrips.Contains(item12) ? 1 : 2));
			}
			List<RtssDot> list5 = need.Dots.OrderBy(delegate(RtssDot k)
			{
				RtssDot rtssDot3 = k;
				return rtssDot3.DiamQ;
			}).ThenBy(delegate(RtssDot k)
			{
				RtssDot rtssDot2 = k;
				return rtssDot2.Py;
			}).ThenBy(delegate(RtssDot k)
			{
				RtssDot rtssDot = k;
				return rtssDot.Px;
			})
				.ToList();
			foreach (RtssDot item13 in list5)
			{
				int num7 = RtssShapes.DotLen((float)item13.DiamQ / 64f, z);
				list.Add((item13, num7, num7, need.UsedDots.Contains(item13) ? 1 : 2));
			}
			List<(string, Bitmap)> list6 = (from k in need.Decos.Order<string>(StringComparer.Ordinal)
				select (k: k, b: decos2?.Invoke(k)) into d
				where d.b != null
				select d).ToList();
			foreach (var (text, bitmap2) in list6)
			{
				list.Add((text, bitmap2.Width, bitmap2.Height, need.UsedDecos.Contains(text) ? 1 : 2));
			}
			int val = Math.Clamp((int)Math.Ceiling(Math.Sqrt((double)list.Sum<(object key, int w, int h, int prio)>(((object key, int w, int h, int prio) c) => (long)(c.w + gap) * (long)(c.h + gap)) * 1.15) / 256.0) * 256, 1024, 2048);
			val = Math.Max(val, list.Max<(object key, int w, int h, int prio)>(((object key, int w, int h, int prio) c) => c.w) + 2 * gap);
			Dictionary<object, RtssSprite> pos = new Dictionary<object, RtssSprite>();
			int num8 = 0;
			int num9 = gap;
			int num10 = gap;
			int num11 = 0;
			foreach (var item14 in from c in list
				orderby c.prio, c.h descending, c.w descending
				select c)
			{
				object item = item14.Item1;
				int item2 = item14.Item2;
				int item3 = item14.Item3;
				int item4 = item14.Item4;
				int num12 = num9;
				int num13 = num10;
				int num14 = num11;
				if (num12 + item2 + gap > val)
				{
					num12 = gap;
					num13 += num14 + gap;
					num14 = 0;
				}
				if (num13 + item3 + gap > 2048)
				{
					if (item4 < 2)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(45, 1);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjP());
						defaultInterpolatedStringHandler2.AppendFormatted(2048);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejp());
						throw new InvalidOperationException(defaultInterpolatedStringHandler2.ToStringAndClear());
					}
					num8++;
				}
				else
				{
					num9 = num12;
					num10 = num13;
					num11 = num14;
					pos[item] = new RtssSprite(num9, num10, item2, item3);
					num9 += item2 + gap;
					num11 = Math.Max(num11, item3);
				}
			}
			int height = num10 + num11 + gap;
			source = source.Where((RtssGlyph k) => pos.ContainsKey(k)).ToList();
			list3 = list3.Where((RtssPiece k) => pos.ContainsKey(k)).ToList();
			list4 = list4.Where((RtssStrip k) => pos.ContainsKey(k)).ToList();
			list5 = list5.Where((RtssDot k) => pos.ContainsKey(k)).ToList();
			list6 = list6.Where<(string, Bitmap)>(((string k, Bitmap b) d) => pos.ContainsKey(d.k)).ToList();
			if (num8 > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(69, 2);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjQ());
				defaultInterpolatedStringHandler3.AppendFormatted(2048);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejq());
				defaultInterpolatedStringHandler3.AppendFormatted(num8);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjR());
				LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejr());
			}
			Bitmap bitmap3 = new Bitmap(val, height, PixelFormat.Format32bppArgb);
			bitmap3.SetResolution(96f, 96f);
			Dictionary<RtssGlyph, RtssSprite> dictionary = new Dictionary<RtssGlyph, RtssSprite>();
			Dictionary<RtssPiece, RtssSprite> dictionary2 = new Dictionary<RtssPiece, RtssSprite>();
			Dictionary<RtssStrip, RtssSprite> dictionary3 = new Dictionary<RtssStrip, RtssSprite>();
			Dictionary<RtssDot, RtssSprite> dictionary4 = new Dictionary<RtssDot, RtssSprite>();
			Dictionary<string, RtssSprite> dictionary5 = new Dictionary<string, RtssSprite>();
			using (Graphics graphics2 = Graphics.FromImage(bitmap3))
			{
				graphics2.Clear(Color.Transparent);
				graphics2.CompositingMode = CompositingMode.SourceOver;
				foreach (var item15 in list2)
				{
					string item5 = item15.Item1;
					int item6 = item15.Item2;
					int item7 = item15.Item3;
					int item8 = item15.Item4;
					int item9 = item15.Item5;
					RtssSprite rtssSprite = pos[item5];
					graphics2.DrawImage(staticLayer, new Rectangle(rtssSprite.X, rtssSprite.Y, item8, item9), new Rectangle(item6, item7, item8, item9), GraphicsUnit.Pixel);
				}
				foreach (var (key, bitmap4) in list6)
				{
					RtssSprite rtssSprite3 = (dictionary5[key] = pos[key]);
					RtssSprite rtssSprite4 = rtssSprite3;
					graphics2.DrawImage(bitmap4, new Rectangle(rtssSprite4.X, rtssSprite4.Y, bitmap4.Width, bitmap4.Height), new Rectangle(0, 0, bitmap4.Width, bitmap4.Height), GraphicsUnit.Pixel);
				}
				RtssSprite rtssSprite5 = pos[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEA()];
				using (SolidBrush brush = new SolidBrush(Color.White))
				{
					graphics2.FillRectangle(brush, rtssSprite5.X + 2, rtssSprite5.Y + 2, rtssSprite5.W - 4, rtssSprite5.H - 4);
				}
				graphics2.SmoothingMode = SmoothingMode.AntiAlias;
				RtssSprite rtssSprite6 = pos[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjO()];
				RtssSprite rtssSprite7 = pos[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejo()];
				using (SolidBrush brush2 = new SolidBrush(Color.White))
				{
					graphics2.FillPolygon(brush2, new PointF[3]
					{
						new PointF(rtssSprite6.X, rtssSprite6.Y),
						new PointF(rtssSprite6.X, rtssSprite6.Y + rtssSprite6.H),
						new PointF(rtssSprite6.X + rtssSprite6.W, rtssSprite6.Y + rtssSprite6.H)
					});
					graphics2.FillPolygon(brush2, new PointF[3]
					{
						new PointF(rtssSprite7.X + rtssSprite7.W, rtssSprite7.Y),
						new PointF(rtssSprite7.X, rtssSprite7.Y + rtssSprite7.H),
						new PointF(rtssSprite7.X + rtssSprite7.W, rtssSprite7.Y + rtssSprite7.H)
					});
				}
				using SolidBrush brush3 = new SolidBrush(OverlayWindow.ShadowInk);
				using SolidBrush brush4 = new SolidBrush(Color.White);
				foreach (RtssGlyph item16 in source)
				{
					RtssSprite rtssSprite3 = (dictionary[item16] = pos[item16]);
					RtssSprite rtssSprite9 = rtssSprite3;
					float num15 = (float)(rtssSprite9.X + 2) + (float)item16.Px / num;
					float num16 = (float)(rtssSprite9.Y + 2) + (float)item16.Py / 64f;
					Font font2 = fonts(item16.Family, item16.Style);
					string s = item16.Ch.ToString();
					if (item16.Gdi)
					{
						using (Font font3 = new Font(font2.FontFamily, item16.Em, (FontStyle)item16.Style, GraphicsUnit.Pixel))
						{
							graphics2.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
							if (item16.ShadowQ > 0)
							{
								graphics2.DrawString(s, font3, brush3, new PointF(num15 + item16.Shadow, num16 + item16.Shadow), genericTypographic);
							}
							graphics2.DrawString(s, font3, brush4, new PointF(num15, num16), genericTypographic);
						}
						continue;
					}
					using GraphicsPath graphicsPath = new GraphicsPath();
					graphicsPath.AddString(s, font2.FontFamily, item16.Style, item16.Em, new PointF(num15, num16), genericTypographic);
					if (item16.ShadowQ > 0)
					{
						using GraphicsPath graphicsPath2 = (GraphicsPath)graphicsPath.Clone();
						using Matrix matrix = new Matrix();
						matrix.Translate(item16.Shadow, item16.Shadow);
						graphicsPath2.Transform(matrix);
						graphics2.FillPath(brush3, graphicsPath2);
					}
					graphics2.FillPath(brush4, graphicsPath);
				}
				foreach (RtssPiece item17 in list3)
				{
					RtssSprite rtssSprite3 = (dictionary2[item17] = pos[item17]);
					RtssSprite rtssSprite11 = rtssSprite3;
					float num17 = (float)item17.CrossQ / 64f;
					float num18 = (float)item17.ThickQ / 64f;
					float num19 = (float)item17.RadQ / 64f;
					float num20 = (float)item17.EndQ / 64f;
					int num21 = RtssShapes.LenOf(item17, z);
					float num22 = num19 + 2f + (float)z;
					float num23 = ((item17.Kind == 0) ? num20 : (0f - num22));
					float num24 = ((item17.Kind == 2) ? ((float)num21 - num20) : ((float)num21 + num22));
					RectangleF r = (item17.Vert ? new RectangleF((float)rtssSprite11.X + num17, (float)rtssSprite11.Y + num23, num18, num24 - num23) : new RectangleF((float)rtssSprite11.X + num23, (float)rtssSprite11.Y + num17, num24 - num23, num18));
					graphics2.SetClip(new Rectangle(rtssSprite11.X, rtssSprite11.Y, rtssSprite11.W, rtssSprite11.H));
					using (GraphicsPath path = GcDraw.RoundedRectF(r, num19))
					{
						graphics2.FillPath(brush4, path);
					}
					if (item17.SquareFixed && item17.Kind == 2)
					{
						graphics2.FillRectangle(brush4, r.X, r.Bottom - 2f, r.Width, 2f);
					}
					graphics2.ResetClip();
				}
				PixelOffsetMode pixelOffsetMode = graphics2.PixelOffsetMode;
				graphics2.PixelOffsetMode = PixelOffsetMode.Half;
				foreach (RtssStrip item18 in list4)
				{
					RtssSprite rtssSprite3 = (dictionary3[item18] = pos[item18]);
					RtssSprite rtssSprite13 = rtssSprite3;
					float num25 = (float)item18.ThickQ / 64f;
					float num26 = (float)item18.OffQ / 64f;
					graphics2.SetClip(new Rectangle(rtssSprite13.X, rtssSprite13.Y, rtssSprite13.W, rtssSprite13.H));
					graphics2.FillRectangle(brush4, (float)rtssSprite13.X - 1f, (float)rtssSprite13.Y + (float)rtssSprite13.H / 2f + num26 - num25 / 2f, (float)rtssSprite13.W + 2f, num25);
					graphics2.ResetClip();
				}
				graphics2.PixelOffsetMode = pixelOffsetMode;
				foreach (RtssDot item19 in list5)
				{
					RtssSprite rtssSprite3 = (dictionary4[item19] = pos[item19]);
					RtssSprite rtssSprite15 = rtssSprite3;
					float num27 = (float)item19.DiamQ / 64f;
					graphics2.FillEllipse(brush4, (float)rtssSprite15.X + (float)item19.Px / 4f, (float)rtssSprite15.Y + (float)item19.Py / 4f, num27, num27);
				}
			}
			string key2 = HashOf(bitmap3);
			return new RtssAtlas
			{
				Image = bitmap3,
				Panel = list2.Select<(string, int, int, int, int), (RtssSprite, int, int)>(((string key, int x, int y, int w, int h) t) => (pos[t.key], x: t.x, y: t.y)).ToArray(),
				Tight = (num8 > 0),
				Block = pos[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEA()],
				WedgeLL = pos[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjO()],
				WedgeLR = pos[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejo()],
				Glyphs = dictionary,
				Pieces = dictionary2,
				Strips = dictionary3,
				Dots = dictionary4,
				Decos = dictionary5,
				StaticHash = staticHash,
				Key = key2
			};
		}
		int Up(float v)
		{
			return Math.Max(z, (int)Math.Ceiling(v / (float)z) * z);
		}
	}
}
