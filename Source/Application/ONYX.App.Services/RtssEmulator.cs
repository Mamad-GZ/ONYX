using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class RtssEmulator
{
	private static readonly Regex Tag = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjV(), RegexOptions.Compiled);

	public static Bitmap Render(Bitmap atlas, string text, int zoom, Point osd, Size frame)
	{
		int num = Math.Max(1, zoom);
		Bitmap bitmap = new Bitmap(frame.Width, frame.Height, PixelFormat.Format32bppPArgb);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.Clear(Color.Transparent);
		graphics.InterpolationMode = InterpolationMode.Bilinear;
		graphics.PixelOffsetMode = PixelOffsetMode.Half;
		graphics.CompositingMode = CompositingMode.SourceOver;
		Color color = Color.White;
		int num2 = osd.X;
		int num3 = osd.Y;
		foreach (Match item in Tag.Matches(text))
		{
			string value = item.Groups[1].Value;
			string text2 = (item.Groups[2].Success ? item.Groups[2].Value : null);
			string text3 = value;
			if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg()))
			{
				if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjU()))
				{
					if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eju()) || text2 == null)
					{
						continue;
					}
					int[] array = (from s in text2.Split(',')
						select int.Parse(s, CultureInfo.InvariantCulture)).ToArray();
					int num4 = array[0] * num;
					int num5 = array[1] * num;
					int num6 = ((array.Length > 6) ? array[6] : 0);
					using ImageAttributes imageAttributes = new ImageAttributes();
					imageAttributes.SetColorMatrix(new ColorMatrix(new float[5][]
					{
						new float[5]
						{
							(float)(int)color.R / 255f,
							0f,
							0f,
							0f,
							0f
						},
						new float[5]
						{
							0f,
							(float)(int)color.G / 255f,
							0f,
							0f,
							0f
						},
						new float[5]
						{
							0f,
							0f,
							(float)(int)color.B / 255f,
							0f,
							0f
						},
						new float[5]
						{
							0f,
							0f,
							0f,
							(float)(int)color.A / 255f,
							0f
						},
						new float[5] { 0f, 0f, 0f, 0f, 1f }
					}));
					GraphicsState gstate = graphics.Save();
					graphics.TranslateTransform((float)num2 + (float)num4 / 2f, (float)num3 + (float)num5 / 2f);
					if (num6 != 0)
					{
						graphics.RotateTransform(num6);
					}
					float num7 = (float)num4 / 2f;
					float num8 = (float)num5 / 2f;
					graphics.DrawImage(atlas, new PointF[3]
					{
						new PointF(0f - num7, 0f - num8),
						new PointF(num7, 0f - num8),
						new PointF(0f - num7, num8)
					}, new RectangleF(array[2], array[3], array[4], array[5]), GraphicsUnit.Pixel, imageAttributes);
					graphics.Restore(gstate);
					num2 += num4;
				}
				else if (text2 != null)
				{
					string[] array2 = text2.Split(',');
					num2 = osd.X + int.Parse(array2[0], CultureInfo.InvariantCulture) * num;
					num3 = osd.Y + int.Parse(array2[1], CultureInfo.InvariantCulture) * num;
				}
			}
			else
			{
				color = ((text2 == null) ? Color.White : Color.FromArgb((int)uint.Parse(text2, NumberStyles.HexNumber, CultureInfo.InvariantCulture)));
			}
		}
		return bitmap;
	}
}
