// ONYX branded uninstaller front-end.
// Visual identity is shared with the updater through Source\Installer\shared\OnyxUi.cs:
// #08080A background, static ONYX mark, Vazirmatn typography, violet primary action.
// English only, left-to-right. Uninstall operations are unchanged.
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using OnyxShared;

namespace OnyxUninstaller
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try { Application.SetHighDpiMode(HighDpiMode.PerMonitorV2); } catch { }
            string preview = null;
            foreach (string a in args)
            {
                if (a.StartsWith("--preview=", StringComparison.OrdinalIgnoreCase)) preview = a.Substring("--preview=".Length);
            }
            try { Application.Run(new MainForm(preview)); } catch { }
        }
    }

    sealed class CheckRow : CheckBox
    {
        public CheckRow()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Appearance = Appearance.Button;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = OnyxUi.Surface;
            ForeColor = OnyxUi.TextHi;
            TextAlign = ContentAlignment.MiddleLeft;
            Padding = new Padding(34, 0, 12, 0);
            Height = 52;
            Cursor = Cursors.Hand;
            TabStop = true;
            Font = OnyxUi.UiFont(10f, FontStyle.Regular);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Rounded(r, 10))
            {
                using (SolidBrush b = new SolidBrush(BackColor)) g.FillPath(b, path);
                using (Pen p = new Pen(Enabled ? OnyxUi.Hairline : Color.FromArgb(24, 24, 30))) g.DrawPath(p, path);
            }
            Rectangle box = new Rectangle(11, Height / 2 - 9, 18, 18);
            using (GraphicsPath bp = Rounded(box, 4))
            {
                if (Checked)
                {
                    using (SolidBrush b = new SolidBrush(OnyxUi.Violet)) g.FillPath(b, bp);
                    using (Pen p = new Pen(Color.White, 2.2f))
                    {
                        p.StartCap = LineCap.Round;
                        p.EndCap = LineCap.Round;
                        g.DrawLines(p, new[] { new Point(box.X + 4, box.Y + 9), new Point(box.X + 8, box.Y + 13), new Point(box.X + 14, box.Y + 5) });
                    }
                }
                else
                {
                    using (SolidBrush b = new SolidBrush(OnyxUi.Elevated)) g.FillPath(b, bp);
                    using (Pen p = new Pen(OnyxUi.TextLow, 1.4f)) g.DrawPath(p, bp);
                }
            }
            TextRenderer.DrawText(g, Text, Font, new Rectangle(Padding.Left, 0, Width - Padding.Left - 8, Height), ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.WordBreak);
        }

        internal static GraphicsPath Rounded(Rectangle r, int rad)
        {
            GraphicsPath path = new GraphicsPath();
            int d = rad * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    // Indeterminate ONYX-violet activity bar. The uninstaller front-end drives a
    // silent Inno uninstall and has no percentage to report, so this is honest
    // indeterminate feedback, not fabricated progress.
    sealed class Marquee : Control
    {
        readonly Timer _timer;
        int _offset;

        public Marquee()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Height = 8;
            _timer = new Timer { Interval = 30 };
            _timer.Tick += delegate
            {
                _offset = (_offset + 9) % Math.Max(1, Width + 120);
                Invalidate();
            };
        }

        public void Run()
        {
            _timer.Start();
        }

        public void Stop()
        {
            _timer.Stop();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (SolidBrush track = new SolidBrush(OnyxUi.Elevated)) g.FillRectangle(track, ClientRectangle);
            int seg = Math.Max(60, Width / 4);
            int x = _offset - seg;
            Rectangle clip = Rectangle.Intersect(ClientRectangle, new Rectangle(x, 0, seg, Height));
            if (clip.Width > 0)
            {
                using (SolidBrush fill = new SolidBrush(OnyxUi.Violet)) g.FillRectangle(fill, clip);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }

    sealed class MainForm : Form
    {
        enum Stage { Confirm, Working, Done, Failed }

        readonly Label _title, _subtitle, _keepHdr, _status;
        readonly CheckRow _keep;
        readonly Button _primary, _secondary;
        readonly PictureBox _logo;
        readonly Marquee _progress;
        float _s = 1f;
        bool _busy;
        string _preview;

        static string ArtDir() { return Path.GetDirectoryName(Application.ExecutablePath); }

        static string AppDir()
        {
            try
            {
                DirectoryInfo d = new DirectoryInfo(ArtDir());
                return d.Parent != null && d.Parent.Parent != null ? d.Parent.Parent.FullName : d.FullName;
            }
            catch { return ArtDir(); }
        }

        public MainForm(string preview)
        {
            _preview = preview;
            OnyxUi.StyleForm(this);
            Text = "ONYX Uninstaller";
            ClientSize = new Size(OnyxUi.WindowW, OnyxUi.WindowH);

            _logo = OnyxUi.LogoBox(1f);
            _title = OnyxUi.Title("Uninstall ONYX", 1f);
            _subtitle = OnyxUi.Subtitle("This will remove ONYX from your computer.", 1f);
            _keepHdr = OnyxUi.Subtitle("DATA  \u00b7  user settings", 1f);
            _keepHdr.Font = OnyxUi.UiFont(9f, FontStyle.Bold);
            _keepHdr.ForeColor = OnyxUi.TextLow;
            _keepHdr.TextAlign = ContentAlignment.MiddleLeft;
            _keep = new CheckRow { Text = "Keep user settings and personal data", Checked = true };
            _primary = OnyxUi.Primary("Uninstall", 1f);
            _secondary = OnyxUi.Secondary("Cancel", 1f);
            _status = OnyxUi.Status("", 1f);
            _progress = new Marquee();

            _primary.Click += OnPrimary;
            _secondary.Click += delegate { Close(); };

            Controls.AddRange(new Control[] { _logo, _title, _subtitle, _keepHdr, _keep, _status, _progress, _primary, _secondary });
            LayoutWizard();
            DpiChanged += delegate { LayoutWizard(); };

            if (_preview == "progress") Apply(Stage.Working);
            else if (_preview == "done") Apply(Stage.Done);
            else if (_preview == "error") Apply(Stage.Failed);
            else Apply(Stage.Confirm);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            OnyxUi.DarkTitleBar(this);
        }

        int S(int v) { return OnyxUi.S(_s, v); }

        void LayoutWizard()
        {
            _s = DeviceDpi / 96f;
            ClientSize = new Size(S(OnyxUi.WindowW), S(OnyxUi.WindowH));
            int w = ClientSize.Width;
            int h = ClientSize.Height;
            int m = S(OnyxUi.Margin);
            int contentW = w - m * 2;

            _logo.Width = S(OnyxUi.LogoSize);
            _logo.Height = S(OnyxUi.LogoSize);
            _logo.Left = (w - _logo.Width) / 2;
            _logo.Top = S(12);

            _title.Left = 0; _title.Width = w; _title.Top = S(128);
            _subtitle.Left = 0; _subtitle.Width = w; _subtitle.Top = S(160);

            _keepHdr.Left = m; _keepHdr.Width = contentW; _keepHdr.Top = S(198);
            _keep.Left = m; _keep.Width = contentW; _keep.Top = S(220);
            _status.Left = 0; _status.Width = w; _status.Top = S(214);

            _progress.Left = m; _progress.Width = contentW; _progress.Top = S(238);

            int by = h - S(52);
            _secondary.Left = w - m - _secondary.Width;
            _secondary.Top = by;
            _primary.Left = _secondary.Left - _primary.Width - S(8);
            _primary.Top = by;
        }

        void Apply(Stage stage)
        {
            _keepHdr.Visible = stage == Stage.Confirm;
            _keep.Visible = stage == Stage.Confirm;
            _progress.Visible = stage == Stage.Working;
            _primary.Visible = stage == Stage.Confirm;
            _secondary.Visible = true;
            _secondary.Text = stage == Stage.Confirm ? "Cancel" : "Close";
            _secondary.Enabled = stage != Stage.Working;
            switch (stage)
            {
                case Stage.Confirm:
                    _title.Text = "Uninstall ONYX";
                    _subtitle.Text = "This will remove ONYX from your computer.";
                    _status.Text = "";
                    _progress.Stop();
                    break;
                case Stage.Working:
                    _title.Text = "Uninstalling ONYX";
                    _subtitle.Text = "This can take a few minutes.";
                    _status.Text = "Please wait; ONYX is being removed from this computer...";
                    _status.ForeColor = OnyxUi.TextMid;
                    _progress.Run();
                    break;
                case Stage.Done:
                    _title.Text = "ONYX is uninstalled";
                    _subtitle.Text = "ONYX was removed successfully.";
                    _status.Text = "Press Close to finish.";
                    _status.ForeColor = OnyxUi.Success;
                    _progress.Stop();
                    break;
                default:
                    _title.Text = "Uninstall did not finish";
                    _subtitle.Text = "ONYX could not be removed completely.";
                    _status.Text = "Retry from Windows Settings \u2192 Apps, or reinstall and uninstall again.";
                    _status.ForeColor = OnyxUi.Danger;
                    _progress.Stop();
                    break;
            }
        }

        async void OnPrimary(object sender, EventArgs e)
        {
            if (_busy) return;
            if (_preview != null)
            {
                Apply(Stage.Working);
                await Task.Delay(2500);
                Apply(Stage.Done);
                return;
            }
            _busy = true;
            Apply(Stage.Working);

            string app = AppDir();
            string unins = Path.Combine(app, "unins000.exe");
            if (!File.Exists(unins))
            {
                _busy = false;
                _status.Text = "The ONYX uninstaller could not be found.";
                _status.ForeColor = OnyxUi.Danger;
                return;
            }

            // Fail-safe: a stale keep-settings.json from a PREVIOUS uninstall must
            // never decide this one. Delete it first; if the new value cannot be
            // written the Inno fallback asks the user instead.
            string keepFile = null;
            try
            {
                string data = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + Path.DirectorySeparatorChar + "ONYX";
                Directory.CreateDirectory(data);
                keepFile = Path.Combine(data, "keep-settings.json");
                if (File.Exists(keepFile)) File.Delete(keepFile);
            }
            catch { keepFile = null; }
            try
            {
                if (keepFile != null) File.WriteAllText(keepFile, "{\"Keep\": " + (_keep.Checked ? "true" : "false") + "}");
            }
            catch { }

            bool hardwareResetFailed = false;
            try
            {
                string onyxExe = Path.Combine(app, "ONYX.exe");
                if (File.Exists(onyxExe))
                {
                    ProcessStartInfo stop = new ProcessStartInfo(onyxExe, "--uninstall-exit")
                    {
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        WindowStyle = ProcessWindowStyle.Hidden
                    };
                    using (Process p = Process.Start(stop))
                    {
                        bool exited = p != null && p.WaitForExit(50000);
                        int code = exited ? p.ExitCode : -1;
                        if (!exited)
                        {
                            try { p?.Kill(); } catch { }
                        }
                        if (code != 0)
                        {
                            hardwareResetFailed = true;
                            _status.Text = "Hardware reset did not finish; continuing with removal...";
                        }
                    }
                }
            }
            catch
            {
                hardwareResetFailed = true;
                _status.Text = "Hardware reset did not finish; continuing with removal...";
            }

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(unins, "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /LANG=english") { UseShellExecute = false };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                _busy = false;
                _status.Text = "Failed to start uninstall: " + ex.Message;
                _status.ForeColor = OnyxUi.Danger;
                return;
            }

            bool done = false;
            for (int i = 0; i < 360 && !done; i++)
            {
                await Task.Delay(1000);
                try
                {
                    using (RegistryKey k = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64)
                        .OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\{B7E42A19-5C31-4F8D-9E2A-71D0C5A3B48E}_is1"))
                    { if (k == null) done = true; }
                }
                catch { done = true; }
            }
            _busy = false;
            Apply(done ? Stage.Done : Stage.Failed);
            if (done && hardwareResetFailed)
            {
                MessageBox.Show("ONYX was removed, but its Fan Control and GPU Tuning reset did not complete. Restart Windows to return the GPU and fans to normal control.", "ONYX Uninstaller", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
