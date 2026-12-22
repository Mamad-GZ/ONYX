using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class RtssHudBridge : IDisposable
{
	public sealed record Input(bool Enabled, bool Show, IReadOnlyCollection<string> GameExes, int Corner, bool Custom, Point CustomAt)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlW());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glw());
			builder.Append(Enabled.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlX());
			builder.Append(Show.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glx());
			builder.Append(GameExes);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlY());
			builder.Append(Corner.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gly());
			builder.Append(Custom.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlZ());
			builder.Append(CustomAt.ToString());
			return true;
		}
	}

	private sealed record LastFrame(RtssCapture Cap, Size Panel, uint Pid, Size Res, Point Osd, int Zoom, int Fg, float Scale)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glz());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMA());
			builder.Append(Cap);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMa());
			builder.Append(Panel.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FH());
			builder.Append(Pid.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMB());
			builder.Append(Res.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMb());
			builder.Append(Osd.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMC());
			builder.Append(Zoom.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMc());
			builder.Append(Fg.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faE());
			builder.Append(Scale.ToString());
			return true;
		}
	}

	private readonly RtssOsdClient _osd;

	private readonly string _owner;

	private readonly string _mapName;

	private readonly string _atlasDir;

	private readonly string _prefix;

	private readonly Func<bool?> _osdMasterOn;

	private readonly Func<uint, Rectangle> _clientRect;

	private readonly Func<bool> _turnOsdOn;

	private readonly Action<string> _statsOff;

	private long _setupPid = -1L;

	private uint _clientPid;

	private Rectangle _client;

	private RtssAtlas? _atlas;

	private string? _atlasPath;

	private string? _lastText;

	private bool _holding;

	private int _zoom = -1;

	private int _sub;

	private LastFrame? _last;

	private RtssHudState _loggedState = (RtssHudState)(-1);

	public static string Owner => StoreEdition.DataFolder;

	internal static string DefaultAtlasDir => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejv() + StoreEdition.DataFolder + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjW();

	public RtssHudState State { get; private set; }

	public string HookedExe { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string? AtlasPath => _atlasPath;

	public string? LastText => _lastText;

	internal RtssAtlas? Atlas => _atlas;

	internal int Zoom => Math.Max(1, _zoom);

	public int AtlasBuilds { get; private set; }

	public RtssHudBridge(string? owner = null, string filePrefix = "atlas_", string mapName = "RTSSSharedMemoryV2", string? atlasDir = null, Func<bool?>? osdMasterOn = null, Func<uint, Rectangle>? clientRect = null, Func<bool>? turnOsdOn = null, Action<string>? statsOff = null)
	{
		if (owner == null)
		{
			owner = Owner;
		}
		if (atlasDir == null)
		{
			atlasDir = DefaultAtlasDir;
		}
		_turnOsdOn = turnOsdOn ?? new Func<bool>(RtssHooks.TurnOsdOn);
		_statsOff = statsOff ?? new Action<string>(StatsOffInBackground);
		_clientRect = clientRect ?? new Func<uint, Rectangle>(RtssGameWindow.ClientRectOf);
		_osd = new RtssOsdClient(owner, mapName);
		_owner = owner;
		_mapName = mapName;
		_atlasDir = atlasDir;
		_prefix = filePrefix;
		_osdMasterOn = osdMasterOn ?? new Func<bool?>(RtssInstall.OsdMasterOn);
	}

	public bool Tick(Input inp, OverlayWindow? hud)
	{
		if (!inp.Enabled || !inp.Show || hud == null)
		{
			Stop();
			HookedExe = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			SetState(inp.Enabled ? RtssHudState.Idle : RtssHudState.Off, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			return false;
		}
		RtssInfo rtssInfo = RtssOsdClient.Probe(_mapName);
		if ((object)rtssInfo == null)
		{
			_holding = false;
			_lastText = null;
			HookedExe = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			SetState((RtssInstall.InstallDir() == null) ? RtssHudState.NotInstalled : RtssHudState.NotRunning, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			return false;
		}
		RtssApp rtssApp = rtssInfo.Apps.Where(delegate(RtssApp a)
		{
			double? fps = a.Fps;
			return fps.HasValue && fps.GetValueOrDefault() > 0.0 && inp.GameExes.Contains<string>(Path.GetFileName(a.Name), StringComparer.OrdinalIgnoreCase);
		}).OrderByDescending(delegate(RtssApp a)
		{
			RtssApp rtssApp2 = a;
			return rtssApp2.Fps;
		}).FirstOrDefault();
		if (rtssApp.Pid == 0)
		{
			Stop();
			HookedExe = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			SetState(RtssHudState.Waiting, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejw() + rtssInfo.VersionText);
			return false;
		}
		string text = RtssOsdClient.OthersLoadImage(_owner, _mapName);
		if (text != null)
		{
			Stop();
			HookedExe = Path.GetFileName(rtssApp.Name);
			SetState(RtssHudState.Conflict, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjX() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejx());
			return false;
		}
		bool flag2;
		if (_setupPid != rtssApp.Pid)
		{
			_setupPid = rtssApp.Pid;
			string fileName = Path.GetFileName(rtssApp.Name);
			bool? flag = _osdMasterOn();
			flag2 = false;
			if (flag == flag2)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjY() + fileName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejy() + (_turnOsdOn() ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejz() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjZ()));
			}
			_statsOff(fileName);
		}
		int num = (int)Math.Clamp(rtssApp.OsdZoom, 1u, 8u);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		try
		{
			RtssCapture rtssCapture = new RtssCapture(num, hud.RtssShadowOn, _sub);
			Bitmap bitmap = hud.RenderRtss(rtssCapture);
			bool flag3 = false;
			try
			{
				string text2 = RtssAtlas.HashOf(bitmap);
				RtssNeeds rtssNeeds = RtssAtlas.Needed(rtssCapture, num);
				int num2;
				if (_atlas != null && _atlasPath != null && num == _zoom)
				{
					num2 = ((_atlas.StaticHash != text2) ? 1 : 0);
					if (num2 == 0)
					{
						goto IL_0272;
					}
				}
				else
				{
					num2 = 1;
				}
				_sub = 0;
				goto IL_0272;
				IL_0272:
				if (num2 != 0 || !rtssNeeds.CoveredBy(_atlas) || !File.Exists(_atlasPath))
				{
					BuildAtlas(bitmap, text2, rtssNeeds, rtssCapture.FontFor, rtssCapture.DecoFor, num);
					while (_atlas.Tight && rtssCapture.Sub > 1)
					{
						_sub = rtssCapture.Sub - 1;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(100, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKA());
						defaultInterpolatedStringHandler.AppendFormatted(2048);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKa());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKB());
						defaultInterpolatedStringHandler.AppendFormatted(_sub);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKb());
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
						rtssCapture.Dispose();
						bitmap.Dispose();
						rtssCapture = new RtssCapture(num, hud.RtssShadowOn, _sub);
						bitmap = hud.RenderRtss(rtssCapture);
						text2 = RtssAtlas.HashOf(bitmap);
						rtssNeeds = RtssAtlas.Needed(rtssCapture, num);
						BuildAtlas(bitmap, text2, rtssNeeds, rtssCapture.FontFor, rtssCapture.DecoFor, num);
					}
				}
				Point osd = new Point(Math.Max(0, rtssApp.OsdX), Math.Max(0, rtssApp.OsdY));
				Point origin = RtssHudComposer.Place(inp.Corner, inp.Custom, inp.CustomAt, GameClient((uint)rtssApp.Pid), new Size(rtssApp.ResX, rtssApp.ResY), new Size(bitmap.Width, bitmap.Height), num, osd);
				string text3 = RtssHudComposer.Compose(_atlasPath, _atlas, rtssCapture, origin, osd, num, hud.RtssFgAlpha);
				if (text3 != _lastText)
				{
					RtssWrite rtssWrite = _osd.Update(text3);
					if (rtssWrite != 0)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKC());
						defaultInterpolatedStringHandler.AppendFormatted(rtssWrite);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dv());
						defaultInterpolatedStringHandler.AppendFormatted(text3.Length);
						SetState(RtssHudState.Error, defaultInterpolatedStringHandler.ToStringAndClear());
						flag2 = false;
						goto IL_06b0;
					}
					_lastText = text3;
					_holding = true;
				}
				_last?.Cap.Dispose();
				_last = new LastFrame(rtssCapture, new Size(bitmap.Width, bitmap.Height), (uint)rtssApp.Pid, new Size(rtssApp.ResX, rtssApp.ResY), osd, num, hud.RtssFgAlpha, hud.RtssScale);
				flag3 = true;
			}
			finally
			{
				if (!flag3)
				{
					rtssCapture.Dispose();
				}
				bitmap.Dispose();
			}
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKc(), ex);
			SetState(RtssHudState.Error, ex.GetType().Name);
			flag2 = false;
			goto IL_06b0;
		}
		HookedExe = Path.GetFileName(rtssApp.Name);
		RtssHudState rtssHudState = ((_osdMasterOn() == false) ? RtssHudState.OsdOff : RtssHudState.Drawing);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 8);
		defaultInterpolatedStringHandler.AppendFormatted(HookedExe);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
		defaultInterpolatedStringHandler.AppendFormatted(rtssApp.ApiName);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKD());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKd());
		defaultInterpolatedStringHandler.AppendFormatted(rtssApp.ResX);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		defaultInterpolatedStringHandler.AppendFormatted(rtssApp.ResY);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nx());
		defaultInterpolatedStringHandler.AppendFormatted(_osd.LastSlot);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ceo());
		defaultInterpolatedStringHandler.AppendFormatted(_lastText?.Length ?? 0);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKE());
		defaultInterpolatedStringHandler.AppendFormatted(rtssInfo.VersionText);
		SetState(rtssHudState, defaultInterpolatedStringHandler.ToStringAndClear());
		return rtssHudState == RtssHudState.Drawing;
		IL_06b0:
		return flag2;
	}

	private Rectangle GameClient(uint pid)
	{
		Rectangle rectangle = _clientRect(pid);
		if (rectangle.Width > 0 && rectangle.Height > 0)
		{
			_clientPid = pid;
			_client = rectangle;
			return rectangle;
		}
		if (pid != _clientPid)
		{
			return Rectangle.Empty;
		}
		return _client;
	}

	private static void StatsOffInBackground(string exe)
	{
		Task.Run(async delegate
		{
			try
			{
				string text = await RtssSetup.StatsOffAsync(exe).ConfigureAwait(continueOnCapturedContext: false);
				if (text != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlT())
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKh() + exe + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJO() + text);
				}
			}
			catch (Exception ex)
			{
				LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJo(), ex);
			}
		});
	}

	public bool Reposition(Input inp, float scaleNow = 0f)
	{
		if (_holding)
		{
			LastFrame last = _last;
			if ((object)last != null && _atlas != null && _atlasPath != null && inp.Enabled && inp.Show)
			{
				float num = ((scaleNow > 0f && last.Scale > 0f) ? (scaleNow / last.Scale) : 1f);
				Size panel = ((num == 1f) ? last.Panel : new Size((int)Math.Round((float)last.Panel.Width * num), (int)Math.Round((float)last.Panel.Height * num)));
				Rectangle client = ((last.Pid == _clientPid) ? _client : Rectangle.Empty);
				Point origin = RtssHudComposer.Place(inp.Corner, inp.Custom, inp.CustomAt, client, last.Res, panel, last.Zoom, last.Osd);
				string text = RtssHudComposer.Compose(_atlasPath, _atlas, last.Cap, origin, last.Osd, last.Zoom, last.Fg, num);
				if (text == _lastText || _osd.Update(text) != 0)
				{
					return false;
				}
				_lastText = text;
				return true;
			}
		}
		return false;
	}

	public void Stop()
	{
		_last?.Cap.Dispose();
		_last = null;
		if (_holding)
		{
			try
			{
				_osd.Release();
			}
			catch
			{
			}
			_holding = false;
			_lastText = null;
		}
	}

	public void Dispose()
	{
		Stop();
		_atlas?.Dispose();
	}

	private void BuildAtlas(Bitmap stat, string staticHash, RtssNeeds need, Func<string, int, Font?> fonts, Func<string, Bitmap?> decos, int zoom)
	{
		RtssAtlas rtssAtlas = RtssAtlas.Build(stat, staticHash, need, fonts, zoom, decos);
		Directory.CreateDirectory(_atlasDir);
		string text = Path.Combine(_atlasDir, _prefix + rtssAtlas.Key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy());
		if (!File.Exists(text))
		{
			string text2 = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU();
			rtssAtlas.Image.Save(text2, ImageFormat.Png);
			File.Move(text2, text, overwrite: true);
		}
		if (_atlasPath != null && !string.Equals(_atlasPath, text, StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				File.Delete(_atlasPath);
			}
			catch
			{
			}
		}
		string[] files = Directory.GetFiles(_atlasDir, _prefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRe());
		foreach (string text3 in files)
		{
			if (string.Equals(text3, text, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			try
			{
				if (DateTime.UtcNow - File.GetLastWriteTimeUtc(text3) > TimeSpan.FromDays(1.0))
				{
					File.Delete(text3);
				}
			}
			catch
			{
			}
		}
		_atlas?.Dispose();
		_atlas = rtssAtlas;
		_atlasPath = text;
		_zoom = zoom;
		_lastText = null;
		AtlasBuilds++;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 10);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKe());
		defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(text));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas.Image.Width);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas.Image.Height);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKF());
		defaultInterpolatedStringHandler.AppendFormatted(stat.Width);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		defaultInterpolatedStringHandler.AppendFormatted(stat.Height);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas.Glyphs.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKf());
		defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas.Pieces.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKG());
		defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas.Strips.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKg());
		defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas.Dots.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKH());
		defaultInterpolatedStringHandler.AppendFormatted(zoom);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private void SetState(RtssHudState s, string detail)
	{
		State = s;
		if (s != _loggedState)
		{
			_loggedState = s;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKh());
			defaultInterpolatedStringHandler.AppendFormatted(s);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + ((detail.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa() + detail) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		}
	}
}
