using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Cryptography;

namespace ONYX.HydroShift2LcdLab;

internal static class SampleImage
{
	public static byte[] Create(string sessionCode = "OFFLINE")
	{
		if (string.IsNullOrEmpty(sessionCode) || sessionCode.Length > 8 || Array.Exists(sessionCode.ToCharArray(), (char c) => (c < 'A' || c > 'Z') && (c < '0' || c > '9')))
		{
			throw new ArgumentException("Sample code must be 1..8 uppercase ASCII letters/digits.", "sessionCode");
		}
		using Bitmap bitmap = new Bitmap(480, 480, PixelFormat.Format24bppRgb);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.Clear(Color.Black);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			graphicsPath.AddEllipse(6, 6, 468, 468);
			graphics.SetClip(graphicsPath);
			using (SolidBrush brush = new SolidBrush(Color.FromArgb(200, 35, 48)))
			{
				graphics.FillRectangle(brush, 0, 0, 240, 240);
			}
			using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(35, 148, 80)))
			{
				graphics.FillRectangle(brush2, 240, 0, 240, 240);
			}
			using (SolidBrush brush3 = new SolidBrush(Color.FromArgb(30, 88, 190)))
			{
				graphics.FillRectangle(brush3, 0, 240, 240, 240);
			}
			using (SolidBrush brush4 = new SolidBrush(Color.FromArgb(235, 183, 40)))
			{
				graphics.FillRectangle(brush4, 240, 240, 240, 240);
			}
			using (Font font = new Font("Segoe UI", 58f, FontStyle.Bold, GraphicsUnit.Pixel))
			{
				using StringFormat format = new StringFormat
				{
					Alignment = StringAlignment.Center,
					LineAlignment = StringAlignment.Center
				};
				graphics.DrawString("1", font, Brushes.White, new RectangleF(68f, 72f, 100f, 100f), format);
				graphics.DrawString("2", font, Brushes.White, new RectangleF(312f, 72f, 100f, 100f), format);
				graphics.DrawString("3", font, Brushes.White, new RectangleF(68f, 308f, 100f, 100f), format);
				graphics.DrawString("4", font, Brushes.Black, new RectangleF(312f, 308f, 100f, 100f), format);
			}
			using (Pen pen = new Pen(Color.White, 3f))
			{
				graphics.DrawLine(pen, 240, 12, 240, 468);
				graphics.DrawLine(pen, 12, 240, 468, 240);
				graphics.DrawEllipse(pen, 12, 12, 456, 456);
			}
			graphics.FillRectangle(Brushes.Black, 118, 196, 244, 88);
			using (Font font2 = new Font("Segoe UI", 21f, FontStyle.Bold, GraphicsUnit.Pixel))
			{
				using StringFormat format2 = new StringFormat
				{
					Alignment = StringAlignment.Center,
					LineAlignment = StringAlignment.Center
				};
				graphics.DrawString("ONYX 360CL", font2, Brushes.White, new RectangleF(118f, 202f, 244f, 35f), format2);
				graphics.DrawString(sessionCode, font2, Brushes.White, new RectangleF(118f, 242f, 244f, 35f), format2);
			}
			graphics.ResetClip();
		}
		ImageCodecInfo imageCodecInfo = Array.Find(ImageCodecInfo.GetImageEncoders(), (ImageCodecInfo x) => x.MimeType == "image/jpeg");
		if (imageCodecInfo == null)
		{
			throw new InvalidOperationException("JPEG encoder unavailable.");
		}
		using MemoryStream memoryStream = new MemoryStream();
		using EncoderParameters encoderParameters = new EncoderParameters(1);
		encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, 80L);
		bitmap.Save(memoryStream, imageCodecInfo, encoderParameters);
		return memoryStream.ToArray();
	}

	public static string Hash(byte[] bytes)
	{
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
	}
}
