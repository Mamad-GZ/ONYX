// Shared ONYX visual identity for the .NET installation surfaces
// (uninstaller front-end and updater dialogs). Kept to APIs available on both
// net48 and net8.0-windows so the two executables render identically.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace OnyxShared
{
    internal static class OnyxUi
    {
        public static readonly Color Base = Color.FromArgb(8, 8, 10);
        public static readonly Color Surface = Color.FromArgb(18, 18, 22);
        public static readonly Color Elevated = Color.FromArgb(27, 27, 33);
        public static readonly Color Hairline = Color.FromArgb(40, 40, 48);
        public static readonly Color Violet = Color.FromArgb(103, 52, 255);
        public static readonly Color Violet2 = Color.FromArgb(139, 92, 246);
        public static readonly Color TextHi = Color.FromArgb(255, 255, 255);
        public static readonly Color TextMid = Color.FromArgb(196, 196, 208);
        public static readonly Color TextLow = Color.FromArgb(140, 140, 154);
        public static readonly Color Danger = Color.FromArgb(232, 53, 44);
        public static readonly Color Success = Color.FromArgb(31, 191, 156);

        public const int WindowW = 560;
        public const int WindowH = 400;
        public const int LogoSize = 100;
        public const int Margin = 56;
        public const int ButtonW = 110;
        public const int ButtonH = 32;

        private static FontFamily _family;
        private static PrivateFontCollection _fonts;
        private static readonly List<GCHandle> _pins = new List<GCHandle>();

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int val, int size);

        public static int S(float scale, int value)
        {
            return (int)Math.Round(value * scale);
        }

        public static Font UiFont(float size, FontStyle style)
        {
            if (_family == null)
            {
                LoadFonts();
            }
            if (_family == null)
            {
                return new Font("Segoe UI", size, style);
            }
            return new Font(_family, size, style);
        }

        private static void LoadFonts()
        {
            try
            {
                Assembly asm = typeof(OnyxUi).Assembly;
                _fonts = new PrivateFontCollection();
                AddFont(asm, "OnyxUi.Vazirmatn-Regular.ttf");
                AddFont(asm, "OnyxUi.Vazirmatn-Bold.ttf");
                if (_fonts.Families.Length > 0)
                {
                    _family = _fonts.Families[0];
                }
            }
            catch
            {
                _family = null;
            }
        }

        private static void AddFont(Assembly asm, string name)
        {
            using (Stream s = asm.GetManifestResourceStream(name))
            {
                if (s == null)
                {
                    return;
                }
                using (MemoryStream ms = new MemoryStream())
                {
                    s.CopyTo(ms);
                    byte[] data = ms.ToArray();
                    GCHandle pin = GCHandle.Alloc(data, GCHandleType.Pinned);
                    _pins.Add(pin);
                    _fonts.AddMemoryFont(pin.AddrOfPinnedObject(), data.Length);
                }
            }
        }

        public static Image Logo()
        {
            try
            {
                Assembly asm = typeof(OnyxUi).Assembly;
                using (Stream s = asm.GetManifestResourceStream("OnyxUi.Logo.png"))
                {
                    if (s == null)
                    {
                        return null;
                    }
                    using (Image img = Image.FromStream(s))
                    {
                        return new Bitmap(img);
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        public static PictureBox LogoBox(float scale)
        {
            PictureBox box = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Image = Logo(),
                Width = S(scale, LogoSize),
                Height = S(scale, LogoSize)
            };
            return box;
        }

        public static Label Title(string text, float scale)
        {
            return MakeLabel(text, scale, 17f, FontStyle.Bold, TextHi);
        }

        public static Label Subtitle(string text, float scale)
        {
            return MakeLabel(text, scale, 10f, FontStyle.Regular, TextMid);
        }

        public static Label Status(string text, float scale)
        {
            return MakeLabel(text, scale, 9.5f, FontStyle.Regular, TextMid);
        }

        private static Label MakeLabel(string text, float scale, float size, FontStyle style, Color color)
        {
            return new Label
            {
                Text = text,
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Font = UiFont(size, style),
                ForeColor = color,
                BackColor = Color.Transparent,
                Height = S(scale, (size >= 14f) ? 30 : 20)
            };
        }

        public static Button Primary(string text, float scale)
        {
            Button b = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = Violet,
                ForeColor = Color.White,
                Font = UiFont(10f, FontStyle.Bold),
                Width = S(scale, ButtonW),
                Height = S(scale, ButtonH),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        public static Button Secondary(string text, float scale)
        {
            Button b = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = Elevated,
                ForeColor = TextMid,
                Font = UiFont(9.75f, FontStyle.Regular),
                Width = S(scale, ButtonW),
                Height = S(scale, ButtonH),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Hairline;
            return b;
        }

        public static ProgressBar Progress(float scale, bool marquee)
        {
            return new ProgressBar
            {
                Style = marquee ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous,
                MarqueeAnimationSpeed = 28,
                Width = S(scale, WindowW - Margin * 2),
                Height = S(scale, 8)
            };
        }

        public static void StyleForm(Form f)
        {
            f.BackColor = Base;
            f.ForeColor = TextHi;
            f.Font = UiFont(9.75f, FontStyle.Regular);
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Text = "ONYX";
        }

        public static void DarkTitleBar(Form f)
        {
            try
            {
                int dark = 1;
                DwmSetWindowAttribute(f.Handle, 20, ref dark, 4);
                DwmSetWindowAttribute(f.Handle, 19, ref dark, 4);
            }
            catch
            {
            }
        }

        // Branded replacement for the plain message boxes used by the updater.
        public static void ShowDialog(string title, string message, bool error)
        {
            using (Form f = new Form())
            {
                StyleForm(f);
                f.ClientSize = new Size(460, 300);
                f.Text = "ONYX";
                float scale = f.DeviceDpi / 96f;
                PictureBox logo = LogoBox(scale);
                Label t = Title(title, scale);
                Label m = Status(message, scale);
                m.TextAlign = ContentAlignment.TopLeft;
                Button ok = Primary("OK", scale);
                ok.DialogResult = DialogResult.OK;
                f.AcceptButton = ok;
                t.ForeColor = error ? Danger : TextHi;
                f.Controls.Add(logo);
                f.Controls.Add(t);
                f.Controls.Add(m);
                f.Controls.Add(ok);
                int w = f.ClientSize.Width;
                logo.Left = (w - logo.Width) / 2;
                logo.Top = S(scale, 18);
                t.Left = S(scale, 32);
                t.Width = w - S(scale, 64);
                t.Top = S(scale, 130);
                m.Left = S(scale, 32);
                m.Width = w - S(scale, 64);
                m.Height = S(scale, 90);
                m.Top = S(scale, 158);
                ok.Left = w - ok.Width - S(scale, 32);
                ok.Top = f.ClientSize.Height - ok.Height - S(scale, 24);
                f.Shown += delegate { DarkTitleBar(f); };
                f.ShowDialog();
            }
        }
    }
}
