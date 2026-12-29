using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Text.Unicode;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ONYX.App.Forms.Controls;
using ONYX.App.Forms.Theme;
using ONYX.App.Models;
using ONYX.App.Services;
using ONYX.App.Services.Lighting;
using ONYX.Rgb;
using QRCoder;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms;

public sealed class MainWindow : Form
{
	private struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private sealed record ProfileVec(string Key, bool Valid, double GainPct, bool GainKnown, float W, float Hot, float Fan)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtE());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.El());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gte());
			builder.Append(Valid.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtF());
			builder.Append(GainPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtf());
			builder.Append(GainKnown.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjA());
			builder.Append(W.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtG());
			builder.Append(Hot.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtg());
			builder.Append(Fan.ToString());
			return true;
		}
	}

	internal sealed record MenuOpt([property: JsonPropertyName("v")] object V, [property: JsonPropertyName("label")] string Label, [property: JsonPropertyName("dims"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Dims = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtH());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gth());
			builder.Append(V);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwm());
			builder.Append((object?)Label);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtI());
			builder.Append((object?)Dims);
			return true;
		}
	}

	internal sealed record RecClip([property: JsonPropertyName("rel")] string Rel, [property: JsonPropertyName("name")] string Name, [property: JsonPropertyName("dur"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Dur, [property: JsonPropertyName("sizeMb")] double SizeMb, [property: JsonPropertyName("dateFa")] string DateFa, [property: JsonPropertyName("daysAgo")] int DaysAgo, [property: JsonPropertyName("raw")] bool Raw, [property: JsonPropertyName("pending")] bool Pending, [property: JsonPropertyName("compressed")] bool Compressed, [property: JsonPropertyName("replay")] bool Replay, [property: JsonPropertyName("thumb"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Thumb, [property: JsonPropertyName("cam"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool Cam = false, [property: JsonPropertyName("camFile"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool CamFile = false)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gti());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtJ());
			builder.Append((object?)Rel);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lm());
			builder.Append((object?)Dur);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtj());
			builder.Append(SizeMb.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtK());
			builder.Append((object?)DateFa);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtk());
			builder.Append(DaysAgo.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtL());
			builder.Append(Raw.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbZ());
			builder.Append(Pending.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtl());
			builder.Append(Compressed.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtM());
			builder.Append(Replay.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyu());
			builder.Append((object?)Thumb);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtm());
			builder.Append(Cam.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtN());
			builder.Append(CamFile.ToString());
			return true;
		}
	}

	internal sealed record TrimInfo([property: JsonPropertyName("name")] string Name, [property: JsonPropertyName("rel")] string Rel, [property: JsonPropertyName("dur")] double Dur, [property: JsonPropertyName("sizeMb")] double SizeMb)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtn());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBa());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtO());
			builder.Append((object?)Rel);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lm());
			builder.Append(Dur.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtj());
			builder.Append(SizeMb.ToString());
			return true;
		}
	}

	private sealed class RecPrefs
	{
		public string Src { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq();


		public int MonIdx { get; set; }

		public string Fps { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVs();


		public string Enc { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve();


		public bool SysAudio { get; set; } = true;


		public bool Mic { get; set; }

		public bool SepTrack { get; set; }

		public List<string> RawAutoTried { get; set; } = new List<string>();


		public int SysVol { get; set; } = 100;


		public int MicVol { get; set; } = 100;


		public bool MicGate { get; set; } = true;


		public bool MicAutoLevel { get; set; } = true;


		public string Codec { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO();


		public int Abr { get; set; } = 192;


		public string Preset { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU();


		public bool Manual { get; set; }

		public int Rf { get; set; } = 22;


		public string QMode { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public double TargetMbMin { get; set; } = 20.0;


		public string ProcMode { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz();


		public uint HkMod { get; set; } = 1u;


		public uint HkVk { get; set; } = 71u;


		public string HkText { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gto();


		public int RgX { get; set; }

		public int RgY { get; set; }

		public int RgW { get; set; }

		public int RgH { get; set; }

		public string Res { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg();


		public long WinH { get; set; }

		public string MicDevId { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public string MicDevName { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public bool GpuAccel { get; set; } = true;


		public string Speed { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtP();


		public string OutDir { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public bool Hint30Off { get; set; }

		public bool HidePill { get; set; }

		public bool ShowCursor { get; set; } = true;


		public bool Cam { get; set; }

		public string CamDevPath { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public string CamDevName { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public string CamQ { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh();


		public string CamCorner { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwC();


		public double CamX { get; set; }

		public double CamY { get; set; }

		public double CamSize { get; set; } = 27.0;


		public string CamShape { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHX();


		public bool CamMirror { get; set; }

		public int CamRotate { get; set; }

		public string CapBackend { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public string RepRange { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE();


		public int BufPreRoll { get; set; } = 60;


		public int BufPostRoll { get; set; }

		public bool BufCam { get; set; }

		public string BufCamDevPath { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public string BufCamDevName { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public string BufCamQ { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh();


		public string BufCamCorner { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwC();


		public double BufCamX { get; set; }

		public double BufCamY { get; set; }

		public double BufCamSize { get; set; } = 27.0;


		public string BufCamShape { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHX();


		public bool BufCamMirror { get; set; }

		public int BufCamRotate { get; set; }

		public int BufMbPerMin { get; set; } = 150;


		public int BufFps { get; set; } = 30;


		public int BufResH { get; set; }

		public bool BufLowRam { get; set; }

		public bool BufMic { get; set; }

		public string BufMicDevId { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public string BufMicDevName { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public string BufSrc { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq();


		public long BufWinH { get; set; }

		public int BufRgX { get; set; }

		public int BufRgY { get; set; }

		public int BufRgW { get; set; }

		public int BufRgH { get; set; }

		public uint BufHkMod { get; set; } = 1u;


		public uint BufHkVk { get; set; } = 83u;


		public string BufHkText { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtp();


		public bool BufAuto { get; set; } = true;


		public bool BufArmed { get; set; }
	}

	private delegate bool EnumProc(nint h, nint l);

	private readonly record struct RecStartArgs(Rectangle? Region, int AdapterIdx = 0, int OutputIdx = 0, int RefreshHz = 0, nint WindowHandle = 0)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtQ());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtq());
			builder.Append(Region.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkS());
			builder.Append(AdapterIdx.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gks());
			builder.Append(OutputIdx.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHJ());
			builder.Append(RefreshHz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkv());
			builder.Append(((object)WindowHandle).ToString());
			return true;
		}
	}

	private sealed record ImpPlan(string Enc, string VfArg, string Aud, bool Cpu, bool Swapped, string ProbeKey, int CqNow, int[] CqPoints, HwEncoder.Effort Effort, CompressionExportRange Range)
	{
		public string Venc(int cq)
		{
			return HwEncoder.VideoCq(Enc, cq, Effort);
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtR());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtr());
			builder.Append((object?)Enc);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtS());
			builder.Append((object?)VfArg);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gts());
			builder.Append((object?)Aud);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwp());
			builder.Append(Cpu.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtT());
			builder.Append(Swapped.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtt());
			builder.Append((object?)ProbeKey);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtU());
			builder.Append(CqNow.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtu());
			builder.Append(CqPoints);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtV());
			builder.Append(Effort.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GTv());
			builder.Append(Range);
			return true;
		}
	}

	internal enum TrayRecResult
	{
		Stopped,
		Started,
		Pending,
		Busy,
		Refused
	}

	private sealed class RecHotkeyHook : IDisposable
	{
		public readonly record struct Binding(Func<(uint mod, uint vk)> Get, Action<uint> Fire)
		{
			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGS());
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
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJz());
				builder.Append(Get);
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGr());
				builder.Append(Fire);
				return true;
			}
		}

		private readonly Control _ui;

		private readonly Binding[] _bindings;

		private readonly bool[] _held;

		private readonly uint[] _downAt;

		private volatile uint[] _watch = Array.Empty<uint>();

		private readonly IDisposable _keys;

		public RecHotkeyHook(Control ui, Binding[] bindings)
		{
			_ui = ui;
			_bindings = bindings;
			_held = new bool[bindings.Length];
			_downAt = new uint[bindings.Length];
			RefreshWatch();
			_keys = KeyListener.Subscribe(OnListenerKey);
		}

		private void RefreshWatch()
		{
			uint[] array = new uint[_bindings.Length];
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					array[i] = _bindings[i].Get().Item2;
				}
				catch
				{
				}
			}
			_watch = array;
		}

		public bool Rearm()
		{
			RefreshWatch();
			return KeyListener.Live;
		}

		private void OnListenerKey(KeyListener.Key k)
		{
			if (Array.IndexOf(_watch, k.Vk) < 0)
			{
				return;
			}
			try
			{
				_ui.BeginInvoke(delegate
				{
					OnKey(k);
				});
			}
			catch
			{
			}
		}

		private void OnKey(KeyListener.Key k)
		{
			try
			{
				for (int i = 0; i < _bindings.Length; i++)
				{
					var (num, num2) = _bindings[i].Get();
					if (num2 == 0 || k.Vk != num2)
					{
						continue;
					}
					if (k.Up)
					{
						_held[i] = false;
					}
					else if ((k.Mods & 7) == (num & 7))
					{
						if (HotkeyRules.FreshPress(ref _held[i], ref _downAt[i], k.TimeMs))
						{
							_bindings[i].Fire(k.TimeMs);
						}
						break;
					}
				}
			}
			catch
			{
			}
		}

		public void Dispose()
		{
			_keys.Dispose();
		}
	}

	internal sealed record TrafficApp([property: JsonPropertyName("key")] string Key, [property: JsonPropertyName("cat")] string? Cat, [property: JsonPropertyName("name")] string Name, [property: JsonPropertyName("exe")] string Exe, [property: JsonPropertyName("pub")] string Pub, [property: JsonPropertyName("up")] long Up, [property: JsonPropertyName("down")] long Down, [property: JsonPropertyName("via")] string Via, [property: JsonPropertyName("icon"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Icon, [property: JsonPropertyName("blocked"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? Blocked)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtv());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.El());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtW());
			builder.Append((object?)Cat);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUA());
			builder.Append((object?)Exe);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtw());
			builder.Append((object?)Pub);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgP());
			builder.Append(Up.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtX());
			builder.Append(Down.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgD());
			builder.Append((object?)Via);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eow());
			builder.Append((object?)Icon);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyR());
			builder.Append(Blocked.ToString());
			return true;
		}
	}

	internal sealed record TrafficLive([property: JsonPropertyName("key")] string Key, [property: JsonPropertyName("name")] string Name, [property: JsonPropertyName("exe")] string Exe, [property: JsonPropertyName("via")] string Via, [property: JsonPropertyName("cat")] string? Cat, [property: JsonPropertyName("d10")] long D10, [property: JsonPropertyName("u10")] long U10, [property: JsonPropertyName("d60")] long D60, [property: JsonPropertyName("u60")] long U60, [property: JsonPropertyName("spark")] IReadOnlyList<long> Spark, [property: JsonPropertyName("fresh")] bool Fresh)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtx());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.El());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUA());
			builder.Append((object?)Exe);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgD());
			builder.Append((object?)Via);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtW());
			builder.Append((object?)Cat);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtY());
			builder.Append(D10.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gty());
			builder.Append(U10.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtZ());
			builder.Append(D60.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gtz());
			builder.Append(U60.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUA());
			builder.Append(Spark);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fs());
			builder.Append(Fresh.ToString());
			return true;
		}
	}

	internal sealed record TrafficPoint([property: JsonPropertyName("b")] long B, [property: JsonPropertyName("up")] long Up, [property: JsonPropertyName("down")] long Down)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUa());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUB());
			builder.Append(B.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgP());
			builder.Append(Up.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GtX());
			builder.Append(Down.ToString());
			return true;
		}
	}

	private sealed record CamJob(string ClipPath, string OutPath, string Prefix)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUb());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUC());
			builder.Append((object?)ClipPath);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUc());
			builder.Append((object?)OutPath);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUD());
			builder.Append((object?)Prefix);
			return true;
		}
	}

	private sealed class CamMeta
	{
		public int V { get; set; } = 1;


		public string Corner { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwC();


		public double X { get; set; }

		public double Y { get; set; }

		public double Size { get; set; } = 27.0;


		public string Shape { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHX();


		public bool Mirror { get; set; }

		public int Rotate { get; set; }

		public DateTime CamT0 { get; set; }

		public List<CamSeg> Segments { get; set; } = new List<CamSeg>();


		public WebcamDevices.Layout Layout()
		{
			return new WebcamDevices.Layout(Corner, X, Y, Size, (Shape == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHX(), Mirror, WebcamDevices.NormalizeRotate(Rotate));
		}

		public void SetLayout(WebcamDevices.Layout l)
		{
			Corner = l.Corner;
			X = l.X;
			Y = l.Y;
			Size = l.Size;
			Shape = l.Shape;
			Mirror = l.Mirror;
			Rotate = l.Rotate;
		}
	}

	private sealed class CamSeg
	{
		public DateTime T0 { get; set; }

		public double Sec { get; set; }
	}

	private enum WebConfirmAnswer
	{
		No,
		Yes,
		Preempted,
		Alt
	}

	private object? _accountHubState;

	private object? _accountHubResult;

	private bool _accountHubBusy;

	private string _accountHubError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private readonly AccountRecoveryProof _accountRecovery = new AccountRecoveryProof();

	private DeviceTokenStore.Saved? _accountHubOwner;






	private AppWebHost? _appWeb;

	private bool _appWebServicesReady;

	private string? _overlayColorPreviewId;

	private Dictionary<string, string>? _overlayColorDraft;

	private string _overlayColorScenario = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX();

	private int? _overlayColorPreviewLayout;

	private string? _overlayColorPreviewStamp;

	private object? _overlayColorPreviewImage;

	private const int WM_NCLBUTTONDOWN = 161;

	private const int HTCAPTION = 2;

	private const int WM_SYSCOMMAND = 274;

	private const int SC_MINIMIZE = 61472;

	private const int SC_MAXIMIZE = 61488;

	private const int SC_RESTORE = 61728;

	private const int HTLEFT = 10;

	private const int HTRIGHT = 11;

	private const int HTTOP = 12;

	private const int HTTOPLEFT = 13;

	private const int HTTOPRIGHT = 14;

	private const int HTBOTTOM = 15;

	private const int HTBOTTOMLEFT = 16;

	private const int HTBOTTOMRIGHT = 17;

	private const int WM_NCCALCSIZE = 131;

	private const int WM_SIZE = 5;

	private const int SM_CXSIZEFRAME = 32;

	private const int SM_CYSIZEFRAME = 33;

	private const int SM_CXPADDEDBORDER = 92;

	private const uint SWP_NOSIZE = 1u;

	private const uint SWP_NOMOVE = 2u;

	private const uint SWP_NOZORDER = 4u;

	private const uint SWP_NOACTIVATE = 16u;

	private const uint SWP_FRAMECHANGED = 32u;

	private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;

	private const int DWMWCP_ROUND = 2;

	private bool _wasMaximized;

	private bool _inFrameFix;

	private object[]? _appSpecs;

	private bool _appSpecsLoading;

	private object[]? _appSessions;

	private object[]? _appGames;

	private object[]? _appTpDevices;

	private object[]? _appRepDevices;

	private bool _appRepLocalOnly = true;

	private bool _appTpLocalOnly = true;

	private static readonly string[] FaMonths = new string[12]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErD(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erd(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErE(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ere(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErF(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erf(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErG(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErH(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erh(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eri()
	};

	private object? _webModal;

	private const string HkSlotOverlay = "overlay";

	private const string HkSlotOverlayEdit = "overlayEdit";

	private const string HkSlotRecorder = "recorder";

	private const string HkSlotReplay = "replay";

	private const int HotkeyDefaultsRevCurrent = 2;

	private volatile bool _hkCaptureActive;

	private const int HkCaptureMaxSec = 15;

	private System.Windows.Forms.Timer? _hkCaptureTimer;

	private string? _curWebTab;

	private bool _appPageReady;

	private string? _pendingNavTab;

	private Dictionary<string, string>? _gameIconMap;

	private int _gameIconMapIconCount = -1;

	private int _gameIconMapGameCount = -1;

	private System.Windows.Forms.Timer? _liveTimer;

	private System.Windows.Forms.Timer? _psTimer;

	private object? _psWeb;

	private string? _psLastJson;

	private bool _psBusy;

	private string? _appCpuName;

	private string? _appGpuName;

	private int _liveGamingTick;

	private bool _webStill;

	private bool _alertTestBusy;

	private const long ConnectionStaleSec = 720L;

	private static readonly string[] BannerSlotKeys = new string[5]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enS(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ens(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enT(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ent(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enU()
	};

	private bool _bannerPoolFailLogged;

	private string? _bugImagePath;

	private object? _bugImageInfo;

	private bool _bugSending;

	private int _bugResultId;

	private bool _bugResultOk;

	private string _bugResultMsg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private bool _gmBusy;

	private readonly AgentSettingsService _settings;

	private readonly HardwareInfoService _hardware;

	private readonly StartupService _startup;

	private readonly HealthMonitorService _health;

	private FanControlHub? _fanHub;

	// true while this window owns the process-wide FanControlHub (set after the
	// constructor's fan-init block completes); the minimized-startup init checks
	// this to avoid running two hubs in one process
	private int _fanPushInFlight;

	public bool OwnsFanHub { get; private set; }

	public bool ReleaseFanControlForExit()
	{
		FanControlHub? fanHub = _fanHub;
		_fanHub = null;
		if (fanHub == null)
		{
			return true;
		}
		try
		{
			return fanHub.ReleaseForExit();
		}
		catch (Exception ex)
		{
			LogService.Warn("fanhub: main window exit release failed: " + ex.GetType().Name + " " + ex.Message);
			return false;
		}
	}

	private FrameLockHub? _flHub;

	private readonly AgentApiClient _api;

	private readonly AccountApiClient _accountApi;

	private readonly GameTrackerService _gameTracker;

	private readonly PerfHistoryService _perfHistory;

	private readonly SessionUploadService _sessionUpload;

	private readonly GamingDiscoveryService _gamingDiscovery;

	private readonly OverlayService? _overlay;

	private readonly HardwareOptimizationService? _hwOpt;

	private readonly MainWindowCallbacks _cb;

	private bool _allowClose;

	private readonly System.Windows.Forms.Timer _refreshTimer = new System.Windows.Forms.Timer
	{
		Interval = 2000
	};

	private const int WinW = 1280;

	private const int ContentH = 900;

	private const int Pad = 26;

	private const int PadTop = 22;

	private const int CardPad = 20;

	private const int Gap = 12;

	private const int TabControl = 0;

	private const int TabGaming = 1;

	private const int TabPower = 2;

	private const int TabReport = 3;

	private const int TabOverlay = 4;

	private const int TabTimeplay = 5;

	private const int TabSettings = 6;

	private int _gamingSub;

	private static readonly string[] ShamsiMonths = new string[12]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErD(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erd(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErE(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ere(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErF(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erf(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErG(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErH(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erh(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eri()
	};

	private bool _savingLogs;

	private WindowsDebloatService? _debloat;

	private volatile bool _debloatBusy;

	private volatile string _debloatPopup = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private IReadOnlyList<WindowsDebloatService.StartupItem>? _debloatStartup;

	private DateTime _debloatCacheUtc;

	private volatile bool _debloatSampling;

	private object? _debloatBg;

	private static readonly Version DebloatMinHelper = new Version(1, 71);

	private bool _gsOpen;

	private string _gsMsg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private bool _gsMsgIsError;

	private const int MaxProfiles = 10;

	private List<GamingProfileDto> _profiles = new List<GamingProfileDto>();

	private int _profMax;

	private bool _profOpen;

	private bool _profBusy;

	private string _profMsg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private bool _profMsgIsError;

	private bool _profAuto;

	private List<string> _profCatalog = new List<string>();

	private List<GamingProfileSuggestionDto> _profSuggest = new List<GamingProfileSuggestionDto>();

	internal const string CrashFloorHeldText = "پروفایل عوض شد، ولی چون کارتت قبلا کم آورده بود بهینه\u200cسازیش امن\u200cتر موند. اگه خواستی از بخش کارت گرافیک دوباره انتخابش کن.";

	private long _lastProfileId = -1L;

	private bool _hagsCanSet;

	private bool _msiCanSet;

	private string _uvExpiredNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private bool _crashNoticeOpen;

	private bool _tuneBusy;

	private string _uvLevelNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private CancellationTokenSource? _tuneCts;

	private const int MemDeepMinutes = 20;

	private FeatureReportService? _featureReport;

	private TuneRecipeService? _recipeService;

	private bool _shadowVerdictPending;

	private CleanupService? _cleanup;

	private AdvancedTweaksService? _adv;

	private GpuTuneService? _tune;

	private GpuFanCurveService? _fanCurve;

	private GamingBenchmarkService? _bench;

	private bool _advBusy;

	private bool _advLoaded;

	private bool _ramRelClicked;

	private Action? _ramRelHandler;

	private bool _hagsOn;

	private bool _msiOn;

	private string _uvWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();

	private string _uvWebStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private int _uvWebProgress;

	private string _uvWebCore = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private string _uvWebScore = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();

	private string _uvWebTemp = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();

	private string _uvWebWatts = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();

	private string _memWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();

	private string _memWebStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private string _memWebResult = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();

	private int _uvWebStage = 1;

	private bool _uvWebDismissed;

	private bool _memWebDismissed;

	private string _fanWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();

	private bool _fanDismissed;

	private int _fanWebProgress;

	private CancellationTokenSource? _fanCts;
















	private System.Windows.Forms.Timer? _postBuyTimer;

	private int _postBuyLeft;

	private int _memWebProgress;

	private string _clPhase = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();

	private List<CleanupService.CleanupItem> _clItems = new List<CleanupService.CleanupItem>();

	private List<string> _clLocked = new List<string>();

	private List<string> _clLaunchers = new List<string>();

	private string _clBlockedBy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private int _clMissing;

	private int _clTotal;

	private long _clPlanned;

	private long _clFreed;

	private int _clFiles;

	private int _clSkipped;

	private string _clCur = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private int _clPct;

	private bool _clBusy;


	private const int ReportViewVersion = 1;

	private static readonly JsonSerializerOptions ReportViewJsonOpts = new JsonSerializerOptions
	{
		Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Arabic, UnicodeRanges.ArabicSupplement, UnicodeRanges.ArabicExtendedA)
	};

	private bool _netScanning;

	private int _netScanFound = -1;






	private readonly SemaphoreSlim _camAccess = new SemaphoreSlim(1, 1);

	private Task _camPreviewStop = Task.CompletedTask;

	private HighlightWebcamBuffer? _bufCam;

	private Task _bufCamStop = Task.CompletedTask;

	private bool _bufCamStarting;

	private bool _bufCamForRecording;

	private int _bufCamGeneration;

	private DateTime _bufCamRetryUtc;

	private string? _bufCamError;

	private string? _bufCamSaveNotice;

	private HighlightWebcamBuffer? _bufCamClockReset;

	private bool _bufCamNeedsClockReset;

	private bool _bufCamClockResetting;

	private bool _bufCamNeedsSettingsRestart;

	private bool _replayNeedsSettingsRestart;

	private bool _bufCamNeedsSourceRestart;

	private HighlightWebcamPolicy.CaptureIdentity? _bufCamCaptureIdentity;

	private volatile bool _replayWebcamSaving;

	private WebcamDevices.Layout _bufCamLayout = WebcamDevices.Layout.Default;

	private string? _camInspectScope;

	private string? _camInspectDev;

	private string _camInspectQ = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh();

	private int _camInspectGeneration;

	private bool _camInspectLoading;

	private readonly object _bufCamSaveLock = new object();

	private Task<HighlightWebcamBuffer.SavedClip?>? _bufCamSave;

	private string? _bufCamSavePath;

	private WebcamDevices.Layout _bufCamSaveLayout = WebcamDevices.Layout.Default;

	private HighlightWebcamBuffer? _bufCamSaveOwner;

	private string? _bufCamSaveMissingReason;

	private List<GamingAppDto> _netApps = new List<GamingAppDto>();

	private string _netProfileName = string.Empty;

	private bool _netLoaded;

	private bool _netLoading;

	private readonly WindowsBlockService _winBlock;

	private bool _ovCapturingHotkey;

	private readonly PowerQueueStore _pwStore = new PowerQueueStore();

	private readonly System.Windows.Forms.Timer _pwTimer = new System.Windows.Forms.Timer
	{
		Interval = 1000
	};

	private int _pwDropped;

	private bool _pwExecBusy;

	private static readonly string[] PwNames = new string[4]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enu(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enV(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.env(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enW()
	};

	private static readonly string[] PwNamesEn = new string[3]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enw(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enX(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enx()
	};

	private static readonly string[] PwGlyphs = new string[3]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enY(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eny(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enZ()
	};

	private const int AdvRestartWarnSec = 30;

	private readonly FfmpegProvisioner _ffmpegProv = new FfmpegProvisioner();

	private readonly FfmpegDependencyManager _ffDep = FfmpegDependencyManager.Current;

	private FfmpegProvisioner.FfmpegStatus? _ffmpegStatus;

	private bool _ffmpegProbing;

	private bool _ffmpegSuspectRetried;

	private RecorderService? _recorder;

	private RecPrefs? _recPrefs;

	private RecHotkeyHook? _recHook;

	private HotkeyRegistrar? _recHotkeys;

	private ReplayBufferService? _replay;

	private TelegramSendService? _tgSend;

	private string? _tgPath;

	private double _tgDur;

	private bool _tgOpen;

	internal const long BridgePixelBudget = 450000000L;

	internal const long ZeroCopyPixelBudget = 900000000L;

	internal static readonly int[] FpsRungs = new int[5] { 240, 144, 120, 60, 30 };

	private static object[]? _resOptsCache;

	private static object[]? _bufResOptsCache;

	private bool _recPrefsFresh;

	private static string? _lastMixLog;

	private string? _lastSavingSig;

	private long _recCapPx;

	private int _recTargetFps;

	private bool _budgetLearned;

	private bool _recWasRecording;

	private double _recPeakSec;

	private bool _recCapFull;

	private const double BudgetProofSec = 5.0;

	private const int BudgetGen = 4;

	private bool _recWasInGame;

	private (long frames, double sumMs)? _recFpsCountersAtStart;

	private readonly HashSet<string> _recPathReported = new HashSet<string>(StringComparer.Ordinal);

	private string _recEncUsed = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private int _recAdapterUsed;

	private DateTime _recStartedUtc;

	private bool _lastGameActiveForReplay;

	private DateTime _replayReviveUtc;

	private string? _startFailWhy;

	private DateTime _startFailUtc;


	private SaveToastWindow? _saveToast;

	private bool _saveToastHooked;

	private string? _bufDenyKind;

	private DateTime _bufDenyUtc;

	private Rectangle _toastMon;

	private string? _lastEncDecision;

	internal const int RecMbMin = 10;

	internal const int RecMbLow = 30;

	internal const int RecMbBal = 75;

	internal const int RecMbHigh = 150;

	internal const int RecMbMax = 200;

	private DateTime? _recStartAfterProbeUtc;

	private static bool _clipsFoldered;

	private static bool _thumbsMigrated;

	private static readonly HashSet<string> _thumbBusy = new HashSet<string>();

	private static readonly Dictionary<string, string> _durCache = new Dictionary<string, string>();

	private static readonly HashSet<string> _durBusy = new HashSet<string>();

	private object[]? _recClipsCache;

	private DateTime _recClipsStamp;

	private object[]? _recShotsCache;

	private DateTime _recShotsStamp;

	private sealed class BatchTgState
	{
		public int Total;
		public int Done;
		public int Fail;
		public volatile bool Active;
		public string? Current;
		public string? Err;
	}

	private BatchTgState? _batchTg;

	private CancellationTokenSource? _batchTgCts;

	private RecorderService.RecState _recStateSeen;

	private nint _recWinHandle;

	private Rectangle _recWinRect;

	private string? _recWinDrift;

	private bool _recWinDriftLogged;

	private const int RecWinDriftPx = 4;

	private int _recFpsAsked;

	private int _recFpsUsed;

	private string? _recFpsCapWhy;

	private bool _regionOpen;

	private string? _recStartErr;

	private string? _bufStartErr;

	private RecIndicatorForm? _recPill;

	private EncodeQueueService? _encQueue;

	private object? _impInfo;

	private string? _impPath;

	private double _impDur;

	private CompressionExportRange _impRange = CompressionExportRange.Full(0.0);

	private ImportAudioPlan _impAudio = ImportAudioPlan.Unreadable;

	private object? _trimInfo;

	private const int EstSlices = 4;

	private const int EstSliceSec = 3;

	private const double EstBiasCorr = 1.035;

	private string? _impEstKey;

	private object[]? _impEstPoints;

	private bool _impEstBusy;

	private string? _impEstRough;

	private string _impEstSwapTo = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private object? _impCqOf;

	private CancellationTokenSource? _impEstCts;

	private string? _impEstBusyKey;

	private string? _impPrevKey;

	private int _impPrevSeq;

	private object[]? _impPrevScenes;

	private readonly Dictionary<int, string[]> _impPrevAfter = new Dictionary<int, string[]>();

	private readonly HashSet<int> _impPrevFailed = new HashSet<int>();

	private bool _impPrevProbing;

	private int _impPrevBusyCq = -1;

	private ImpPlan? _impPrevPendingPlan;

	private bool _rawAutoDone;

	private const int RecHookRearmMs = 30000;

	private long _recHookRearmAt = Environment.TickCount64;

	private bool _recRearmFailLogged;

	private readonly Dictionary<string, uint> _recHkLastKey = new Dictionary<string, uint>();

	private uint? _recHkStartKey;


	private string _repRange = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBi();

	private bool _repLoading;

	private bool _repLoaded;

	private string _repScope = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE();

	private bool _repLocalOnly = true;

	private object[] _repDevicesKnown = Array.Empty<object>();

	private const string RgbRamTitle = "روشن کردن نور رم";

	private const string RgbRamMessage = "نور رم از مسیر حساس\u200cتری کنترل می\u200cشه، برای همین فقط با تایید خودت روشن می\u200cشه.";

	private const string RgbRamOk = "روشن کن";

	private const string RgbRamCancel = "فعلا نه";

	private RgbLcdBridge? _lcdBridge;

	private readonly NetworkHelperClient _lcdClient = new NetworkHelperClient();

	private string? _lcdFrame;

	private long _lcdFrameAt;

	private string? _lcdFrameKey;

	private const int DesignW = 1280;

	private const int DesignH = 994;

	private const int MinCssW = 1240;

	private const int MinCssH = 840;

	private static readonly int[] ZoomLadder = new int[6] { 80, 90, 100, 110, 125, 150 };

	private int _shotBusy;

	private long _shotLastTick;

	private const uint ShotMonitorDefaultToPrimary = 1u;

	private GcStepper? _stGpu;

	private GcStepper? _stCpu;

	private GcStepper? _stRam;

	private GcStepper? _stDisk;

	private readonly System.Windows.Forms.Timer _thrTimer = new System.Windows.Forms.Timer
	{
		Interval = 900
	};

	private bool _thrDirty;

	private bool _thrSyncing;

	private bool _fpsBusy;










	private const int RuleGraceSec = 30;

	private readonly NetThroughputSampler _netSampler;

	private readonly PowerConditionEngine _cond;

	private readonly EnergyMeterService _energy;

	private System.Windows.Forms.Timer? _condTimer;

	private string _sysSec = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM();

	private readonly WakeDiagnosticsService _wakeDiag = new WakeDiagnosticsService();

	private List<NetworkHelperClient.PowerInfo> _sleepBlockers = new List<NetworkHelperClient.PowerInfo>();

	private List<NetworkHelperClient.PowerInfo> _wakeDevices = new List<NetworkHelperClient.PowerInfo>();

	private List<NetworkHelperClient.PowerInfo> _wakeTimers = new List<NetworkHelperClient.PowerInfo>();

	private List<NetworkHelperClient.PowerInfo> _bootEntries = new List<NetworkHelperClient.PowerInfo>();

	private bool _diagLoading;

	private bool _helperOkForSys;

	private bool _helperProbed;

	private DateTime _diagLoadedUtc = DateTime.MinValue;

	private List<string>? _wakeTaskIds;

	private DateTime _wakeTasksLoadedUtc = DateTime.MinValue;

	private bool _wakeTasksLoading;

	private int _wakeWritesInFlight;

	private const int TargetedRebootGraceSec = 0;

	private string _tpRange = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBI();

	private bool _tpLoading;

	private bool _tpLoaded;

	private TimeplayDailySummary.Snapshot? _tpDaily;

	private DateTimeOffset _tpDailyAt;

	private string _tpScope = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE();

	private SessionSummaryResponse? _tpSummary;

	private bool _tpLocalOnly;

	private object[] _tpDevicesKnown = Array.Empty<object>();

	private bool _tlCaptureBusy;

	private readonly NetworkHelperClient _netHelper = new NetworkHelperClient();

	private string _trRange = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akn();

	private DateTime _trFrom = DateTime.MinValue;

	private DateTime _trTo = DateTime.MinValue;

	private long _trFirstUnix;

	private object[]? _trApps;

	private object[]? _trSeries;

	private bool _trTracking;

	private bool _trLoading;

	private string _trError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private DateTime _trLoadedUtc = DateTime.MinValue;

	private bool _trBusy;

	private System.Windows.Forms.Timer? _trLiveTimer;

	private System.Windows.Forms.Timer? _trRangeTimer;

	private object[]? _trLive;

	private int _trLiveSlotSec = 1;

	private int _trLiveRateSec = 1;

	private bool _trLiveBusy;

	private DateTime _trLiveAtUtc = DateTime.MinValue;

	private const int TrLiveStaleMs = 6000;

	private bool _trLiveUnsupported;

	private bool _trLiveWanted;

	private bool _updHooked;

	private IReadOnlyList<WebcamDevices.Device> _camDevs = Array.Empty<WebcamDevices.Device>();

	private readonly Dictionary<string, IReadOnlyList<WebcamDevices.Choice>> _camModes = new Dictionary<string, IReadOnlyList<WebcamDevices.Choice>>(StringComparer.OrdinalIgnoreCase);

	private bool _camRefreshing;

	private bool _camRefreshAgain;

	private DateTime _camRefreshedUtc;

	private bool _camPrivacy;

	private WebcamDevices.OpenFailure _camOpenFail;

	private WebcamCapture? _camPrev;

	private bool _camPrevCard;

	private bool _camPrevModal;

	private WebcamCapture? _camRec;

	private string? _camRecPrefix;

	private WebcamDevices.Layout _camRecLayout = WebcamDevices.Layout.Default;

	private Task? _camRecStop;

	private readonly Dictionary<int, CamJob> _camJobs = new Dictionary<int, CamJob>();

	private readonly List<CamJob> _camSwapRetry = new List<CamJob>();

	private object? _camEdit;

	private string? _camEditPath;

	private int _camEditSeq;

	private bool _camStarting;

	private bool _camPreviewOpening;

	private DateTime _camSwapRetryAt;

	private TaskCompletionSource<WebConfirmAnswer>? _webConfirm;

	private object? _webConfirmModal;

	private bool _tgUiWired;

	private string _tgQrLink = string.Empty;

	private string _tgQrData = string.Empty;

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			createParams.Style |= 13565952;
			return createParams;
		}
	}

	internal string DebloatPopupPending => _debloatPopup;

	private List<UserGameFolder> UserGames
	{
		get
		{
			AgentSettings settings = _settings.Settings;
			return settings.UserGames ?? (settings.UserGames = new List<UserGameFolder>());
		}
	}

	private FeatureReportService FeatureReport => _featureReport ?? (_featureReport = new FeatureReportService(_settings, _accountApi));

	private TuneRecipeService RecipeService => _recipeService ?? (_recipeService = new TuneRecipeService(_settings, _accountApi));



	internal bool HardwareScanBusy
	{
		get
		{
			bool flag = _tuneBusy || _uvWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE();
			if (!flag)
			{
				string memWebState = _memWebState;
				flag = ((memWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE() || memWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efJ()) ? true : false);
			}
			if (!flag)
			{
				return _fanWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE();
			}
			return true;
		}
	}

	private bool CamOwnerBusy
	{
		get
		{
			if (_camRec == null && !_camStarting && _camPrev == null && !_bufCamStarting)
			{
				HighlightWebcamBuffer bufCam = _bufCam;
				if ((bufCam == null || !bufCam.Running) && _camPreviewStop.IsCompleted && _bufCamStop.IsCompleted)
				{
					Task camRecStop = _camRecStop;
					if (camRecStop != null)
					{
						return !camRecStop.IsCompleted;
					}
					return false;
				}
			}
			return true;
		}
	}

	private bool BufCamWanted
	{
		get
		{
			bool bufCam;
			bool bufArmed;
			bool running;
			bool recovering;
			bool gaveUp;
			bool gameExpected;
			int num;
			if (!base.IsDisposed)
			{
				bufCam = RecP.BufCam;
				bufArmed = RecP.BufArmed;
				running = _replay?.Running ?? false;
				recovering = _replay?.Recovering ?? false;
				gaveUp = _replay?.GaveUp ?? false;
				gameExpected = !RecP.BufAuto || _gameTracker.IsGameActive;
				if (!_bufCamForRecording && !_bufCamClockResetting && !_bufCamNeedsClockReset)
				{
					if (_replayNeedsSettingsRestart)
					{
						HighlightWebcamBuffer bufCam2 = _bufCam;
						if (bufCam2 == null || !bufCam2.Running)
						{
							goto IL_00e3;
						}
					}
					RecorderService recorder = _recorder;
					if ((recorder == null || recorder.State == RecorderService.RecState.Idle) && _camRec == null)
					{
						num = (_camStarting ? 1 : 0);
						goto IL_00e6;
					}
				}
				goto IL_00e3;
			}
			return false;
			IL_00e6:
			return HighlightWebcamPolicy.ShouldRun(bufCam, bufArmed, running, recovering, gaveUp, gameExpected, (byte)num != 0);
			IL_00e3:
			num = 1;
			goto IL_00e6;
		}
	}

	private WindowsBlockService WinBlock => _winBlock;

	private List<LocalPowerItem> _pwQueue => _pwStore.Items;

	private int AdvRestartCountdownSec
	{
		get
		{
			LocalPowerItem localPowerItem = _pwQueue.FirstOrDefault((LocalPowerItem i) => i.Immediate && i.Op == 2);
			if (localPowerItem == null)
			{
				return 0;
			}
			return Math.Clamp((int)Math.Ceiling((localPowerItem.DueUtc - DateTime.UtcNow).TotalSeconds), 1, 30);
		}
	}

	private bool AdvRestartPending => _pwQueue.Any((LocalPowerItem i) => i.Immediate && i.Op == 2);

	private Rectangle? SavedRegion
	{
		get
		{
			RecPrefs recP = RecP;
			if (recP == null || recP.RgW < 2 || recP.RgH < 2)
			{
				return null;
			}
			return new Rectangle(recP.RgX, recP.RgY, recP.RgW, recP.RgH);
		}
	}

	private bool WeakRecordRig
	{
		get
		{
			IReadOnlyList<string> source = _ffmpegStatus?.Encoders ?? Array.Empty<string>();
			if (Environment.ProcessorCount <= 4)
			{
				return !source.Any((string e) => e.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXS()));
			}
			return false;
		}
	}

	private RecPrefs RecP
	{
		get
		{
			if (_recPrefs == null)
			{
				_recPrefsFresh = string.IsNullOrWhiteSpace(_settings.Settings.RecorderPrefsJson);
				try
				{
					_recPrefs = JsonSerializer.Deserialize<RecPrefs>(_settings.Settings.RecorderPrefsJson);
				}
				catch
				{
				}
				if (_recPrefs == null)
				{
					_recPrefs = new RecPrefs();
				}
				if (string.IsNullOrEmpty(_recPrefs.QMode))
				{
					_recPrefs.QMode = (_recPrefs.Manual ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL());
				}
				string qMode;
				if (_recPrefs.QMode != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJA())
				{
					RecPrefs? recPrefs = _recPrefs;
					qMode = _recPrefs.QMode;
					double targetMbMin;
					if (!(qMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJa()))
					{
						if (qMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL())
						{
							string preset = _recPrefs.Preset;
							int num = ((!(preset == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwp())) ? ((!(preset == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwU())) ? 35 : 15) : 70);
							targetMbMin = num;
						}
						else
						{
							targetMbMin = 35.0;
						}
					}
					else
					{
						targetMbMin = Math.Clamp(_recPrefs.TargetMbMin, 10.0, 100.0);
					}
					recPrefs.TargetMbMin = targetMbMin;
					_recPrefs.QMode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJA();
				}
				if (_recPrefs.QMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJA())
				{
					_recPrefs.TargetMbMin = MigrateRecMb(_recPrefs.TargetMbMin);
					_recPrefs.QMode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJB();
				}
				_recPrefs.BufMbPerMin = Math.Clamp(_recPrefs.BufMbPerMin, 10, 100);
				_recPrefs.ProcMode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz();
				if (_recPrefs.OutDir.Length > 0 && !Directory.Exists(_recPrefs.OutDir))
				{
					_recPrefs.OutDir = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				RecPrefs? recPrefs2 = _recPrefs;
				string enc = _recPrefs.Enc;
				qMode = ((enc == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXV()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvF() : ((enc == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXu()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve() : ((!(enc == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXv())) ? (((enc == null || enc.Length != 0) && enc != null) ? enc : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvf())));
				recPrefs2.Enc = qMode;
				RecorderService.SetOutputDir(_recPrefs.OutDir);
				RecorderService.OutputDirChanged += OnRecOutputDirChanged;
				RecorderService.EnsureOutputDirUsable();
				ApplyAudioMix(_recPrefs);
			}
			return _recPrefs;
		}
	}

	private RecorderService Recorder
	{
		get
		{
			if (_recorder == null)
			{
				_recorder = new RecorderService();
				_recorder.Changed += delegate
				{
					try
					{
						if (!base.IsDisposed)
						{
							BeginInvoke(delegate
							{
								RecStateSync();
								RecWindowWatch();
								LearnPixelBudget();
								SyncRecIndicator();
								MaybeResumeReplay();
								WebcamSyncWithRecorder();
								PushAppState();
							});
						}
					}
					catch
					{
					}
				};
				_recorder.ResumeRequested += delegate
				{
					try
					{
						if (!base.IsDisposed)
						{
							BeginInvoke(delegate
							{
								_recorder?.ResumeSegment();
							});
						}
					}
					catch
					{
					}
				};
				_recorder.Completed += delegate(string path, bool intermediate)
				{
					bool flag = _recorder.LastOutcome == RecorderService.RecordingOutcome.Complete;
					try
					{
						if (!base.IsDisposed)
						{
							BeginInvoke(delegate
							{
								WebcamOnRecordingCompleted(path);
							});
						}
					}
					catch
					{
					}
					if (!intermediate || !flag)
					{
						return;
					}
					try
					{
						if (!base.IsDisposed)
						{
							BeginInvoke(delegate
							{
								if (RecP.ProcMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RX())
								{
									EnqueueRecordCompress(path);
								}
								else
								{
									_recClipsCache = null;
									PushAppState();
								}
							});
						}
					}
					catch
					{
					}
				};
			}
			return _recorder;
		}
	}

	private ReplayBufferService Replay
	{
		get
		{
			if (_replay == null)
			{
				_replay = new ReplayBufferService();
				_replay.OptionsProvider = BuildBufOptions;
				_replay.ClipCaptured += OnReplayClipCaptured;
				_replay.Changed += delegate
				{
					try
					{
						if (!base.IsDisposed)
						{
							BeginInvoke(delegate
							{
								WebcamSyncReplay();
								PushAppState();
							});
						}
					}
					catch
					{
					}
				};
				_replay.RestartRequested += delegate
				{
					try
					{
						if (!base.IsDisposed)
						{
							BeginInvoke(delegate
							{
								if (_recorder == null || _recorder.State == RecorderService.RecState.Idle)
								{
									_replay?.Restart();
								}
							});
						}
					}
					catch
					{
					}
				};
			}
			return _replay;
		}
	}

	private TelegramSendService TgSend
	{
		get
		{
			if (_tgSend == null)
			{
				_tgSend = new TelegramSendService(_api, _settings);
				_tgSend.Changed += delegate
				{
					try
					{
						if (!base.IsDisposed)
						{
							BeginInvoke(PushAppState);
						}
					}
					catch
					{
					}
				};
			}
			return _tgSend;
		}
	}

	private bool RecWindowCaptureReal
	{
		get
		{
			if (RecP.CapBackend == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VR())
			{
				return false;
			}
			return WgcCaptureService.Supported;
		}
	}

	private EncodeQueueService EncQueue
	{
		get
		{
			if (_encQueue == null)
			{
				_encQueue = new EncodeQueueService(() => _gameTracker.IsGameActive);
				_encQueue.Changed += delegate
				{
					try
					{
						if (!base.IsDisposed)
						{
							BeginInvoke(delegate
							{
								_recClipsCache = null;
								WebcamOnQueueChanged();
								PushAppState();
							});
						}
					}
					catch
					{
					}
				};
			}
			_ = RecP;
			FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
			if ((object)ffmpegStatus != null && ffmpegStatus.Found)
			{
				string path = ffmpegStatus.Path;
				if (path != null)
				{
					_encQueue.Configure(path);
				}
			}
			return _encQueue;
		}
	}

	private static string ImpPrevDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elH());

	internal RecorderService.RecState? RecorderStateNow => _recorder?.State;

	internal double RecorderElapsedSec => _recorder?.ElapsedSec ?? 0.0;

	private static RgbCoordinator? RgbHub => RgbCoordinator.Shared;

	private RgbLcdBridge Lcd => RgbLcdSysFeeder.Shared?.Bridge ?? _lcdBridge ?? (_lcdBridge = new RgbLcdBridge((RgbLcdRequestDto req) => _lcdClient.RgbLcdAsync(req), Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.te()), delegate
	{
		try
		{
			if (!base.IsDisposed && base.IsHandleCreated)
			{
				BeginInvoke(PushAppState);
			}
		}
		catch (InvalidOperationException)
		{
		}
	}, LcdStreamStore.Default));

	internal bool RgbGpuBusy
	{
		get
		{
			GpuTuneService tune = _tune;
			if (tune == null || !tune.IsRunning)
			{
				return HardwareScanBusy;
			}
			return true;
		}
	}

	private double DpiScale => (double)base.DeviceDpi / 96.0;

	private double UiZoom => (double)Math.Clamp(_settings.Settings.UiZoomPct, 50, 200) / 100.0;




	private bool WakeWriteBusy => Volatile.Read(ref _wakeWritesInFlight) > 0;

	internal bool IsRecordingNow
	{
		get
		{
			if (_recorder != null)
			{
				return _recorder.State != RecorderService.RecState.Idle;
			}
			return false;
		}
	}


	private static string CamDir => Path.Combine(RecorderService.RecordDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVF());

	private static string CamPreviewDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNy());

	public event Action? AccountSessionLogoutRequested;

	public event EventHandler? HiddenToTray;

	public event Action? AccountRefreshRequested;

	private static string AccountText(string fa, string en)
	{
		if (!UiLang.IsEn)
		{
			return fa;
		}
		return en;
	}

	private void AccountHubTick()
	{
		DeviceTokenStore.Saved saved = DeviceTokenStore.Load();
		if (!(_accountHubOwner == saved))
		{
			_accountHubOwner = saved;
			_accountHubState = null;
			_accountHubResult = null;
			_accountRecovery.Clear();
			_accountHubError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}

	private async Task HandleAccountHubAsync(GamingWebAction m)
	{
		string requestId = AccountHubWire.Text(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVB());
		if (requestId.Length > 128)
		{
			return;
		}
		if (_accountHubBusy)
		{
			_accountHubResult = new
			{
				requestId = requestId,
				ok = false,
				error = AccountText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVC())
			};
			PushAppState();
			return;
		}
		AccountHubTick();
		DeviceTokenStore.Saved owner = DeviceTokenStore.Load();
		if ((object)owner == null || !owner.Complete)
		{
			_accountHubError = AccountText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVD());
			_accountHubResult = new
			{
				requestId = requestId,
				ok = false,
				error = _accountHubError
			};
			PushAppState();
			return;
		}
		_accountHubOwner = owner;
		_accountHubBusy = true;
		_accountHubError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		_accountHubResult = null;
		PushAppState();
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string action = m.Action;
			if (action != null)
			{
				string text;
				string requestId2;
				string step;
				AccountHubResponse d;
				string target;
				bool flag;
				int num;
				MainWindow mainWindow;
				bool ok;
				string step2;
				string action2;
				ApiResult<AccountHubResponse> apiResult3;
				switch (action.Length)
				{
				case 15:
				{
					char c2 = action[8];
					if (c2 != 'a')
					{
						if (c2 != 'r')
						{
							if (c2 != 'u' || !(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebQ()))
							{
								break;
							}
							text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVI();
						}
						else
						{
							if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebp()))
							{
								break;
							}
							text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVh();
						}
					}
					else
					{
						if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebm()))
						{
							break;
						}
						text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVe();
					}
					goto IL_0697;
				}
				case 19:
				{
					char c = action[13];
					if (c != 'L')
					{
						if (c != 'R')
						{
							if (c != 'r' || !(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebN()))
							{
								break;
							}
							text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVF();
						}
						else
						{
							if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebo()))
							{
								break;
							}
							text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVg();
						}
					}
					else
					{
						if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebP()))
						{
							break;
						}
						text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVH();
					}
					goto IL_0697;
				}
				case 14:
					if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebl()))
					{
						break;
					}
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVd();
					goto IL_0697;
				case 11:
					if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebM()))
					{
						break;
					}
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVE();
					goto IL_0697;
				case 21:
					if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebn()))
					{
						break;
					}
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVf();
					goto IL_0697;
				case 20:
					{
						if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebO()))
						{
							break;
						}
						text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVG();
						goto IL_0697;
					}
					IL_030f:
					requestId2 = requestId;
					step = ((!(m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebN())) ? ((m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebn()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd());
					_accountHubResult = new
					{
						requestId = requestId2,
						ok = true,
						step = step,
						expiresIn = d.ExpiresIn,
						resendAfter = d.ResendIn,
						codeLength = d.CodeLength,
						channel = d.Channel,
						reauthRequired = (d.ReauthRequired != 0)
					};
					if (d.ReauthRequired != 0 || (m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebP() && target == owner.DeviceUuid))
					{
						this.AccountSessionLogoutRequested?.Invoke();
					}
					return;
					IL_0407:
					flag = (byte)num != 0;
					mainWindow = this;
					ok = flag;
					step2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN();
					mainWindow._accountHubResult = new
					{
						requestId = requestId,
						ok = ok,
						step = step2,
						requiresSignIn = false,
						error = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : AccountText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gjq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVN()))
					};
					return;
					IL_0489:
					if (m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebl())
					{
						_accountHubState = AccountHubWire.State(d, owner.DeviceUuid);
					}
					else
					{
						action = m.Action;
						if ((action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebM() || action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebo() || action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebp() || action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebP() || action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebm()) ? true : false)
						{
							if (!(m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebP()) || !(target == owner.DeviceUuid))
							{
								ApiResult<AccountHubResponse> apiResult2 = await _accountApi.AccountHubAsync(new AccountHubRequest
								{
									Action = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVd(),
									DeviceUuid = owner.DeviceUuid,
									DeviceToken = owner.Token
								});
								if (!AccountHubCurrent(owner))
								{
									return;
								}
								if (apiResult2.TransportOk)
								{
									AccountHubResponse data2 = apiResult2.Data;
									if (data2 != null && data2.Ok)
									{
										_accountHubState = AccountHubWire.State(apiResult2.Data, owner.DeviceUuid);
										goto IL_0647;
									}
								}
								_accountHubState = null;
							}
							goto IL_0647;
						}
					}
					goto IL_030f;
					IL_0647:
					if (!(m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebP()) || !(target == owner.DeviceUuid))
					{
						this.AccountRefreshRequested?.Invoke();
					}
					goto IL_030f;
					IL_0697:
					action2 = text;
					action = m.Action;
					if ((action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebM() || action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebo()) ? true : false)
					{
						dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw()] = Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw(), (m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebo()) ? 30 : 60).Trim();
					}
					if (m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebm())
					{
						dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVi()] = Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVJ());
					}
					action = m.Action;
					if ((action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebm() || action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebO()) ? true : false)
					{
						dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wm()] = Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVj());
						dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVK()] = Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVj());
					}
					if (m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebN())
					{
						_accountRecovery.Clear();
					}
					if (m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebn())
					{
						dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd()] = Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd(), 12);
					}
					if (m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebO())
					{
						dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVk()] = _accountRecovery.Read(DateTime.UtcNow) ?? throw new ArgumentException();
					}
					target = Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVL(), 128);
					action = m.Action;
					if ((action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebo() || action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebP() || action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebp() || action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebQ()) ? true : false)
					{
						if (string.IsNullOrWhiteSpace(target))
						{
							throw new ArgumentException();
						}
						dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENM()] = target;
					}
					if (m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebp())
					{
						dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVl()] = Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVM(), 128);
					}
					apiResult3 = await _accountApi.AccountHubAsync(new AccountHubRequest
					{
						Action = action2,
						DeviceUuid = owner.DeviceUuid,
						DeviceToken = owner.Token,
						Fields = dictionary
					});
					if (!AccountHubCurrent(owner))
					{
						return;
					}
					d = apiResult3.Data;
					if (m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebO())
					{
						_accountRecovery.Apply(d);
					}
					if (!apiResult3.TransportOk || d == null || !d.Ok)
					{
						_accountHubError = ((apiResult3.TransportOk && !string.IsNullOrWhiteSpace(d?.Message)) ? d.Message : AccountText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVO()));
						_accountHubResult = new
						{
							requestId = requestId,
							ok = false,
							error = _accountHubError,
							code = d?.Error
						};
						if (AccountHubWire.IsRevoked(d, d?.Reason))
						{
							this.AccountSessionLogoutRequested?.Invoke();
						}
						else if (d?.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP())
						{
							this.AccountRefreshRequested?.Invoke();
						}
						return;
					}
					if (m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebn())
					{
						if (string.IsNullOrWhiteSpace(d.ResetProof) || d.ExpiresIn <= 0)
						{
							throw new ArgumentException();
						}
						_accountRecovery.Set(d.ResetProof, DateTime.UtcNow.AddSeconds(d.ExpiresIn));
					}
					goto IL_0489;
				}
			}
			throw new ArgumentException();
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVo() + ex.GetType().Name);
			if (AccountHubCurrent(owner))
			{
				_accountHubError = AccountText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVp());
				_accountHubResult = new
				{
					requestId = requestId,
					ok = false,
					error = _accountHubError
				};
			}
		}
		finally
		{
			_accountHubBusy = false;
			if (!base.IsDisposed)
			{
				PushAppState();
			}
		}
		string Read(string key, int max = 256)
		{
			string text2 = AccountHubWire.Text(m.Value, key);
			if (text2.Length > max)
			{
				throw new ArgumentException();
			}
			return text2;
		}
	}

	private bool AccountHubCurrent(DeviceTokenStore.Saved owner)
	{
		if (!base.IsDisposed)
		{
			return DeviceTokenStore.Load() == owner;
		}
		return false;
	}

	internal async Task StopForAccountLogoutAsync()
	{
		Hide();
		_accountRecovery.Clear();
		_accountHubState = null;
		_accountHubResult = null;
		_postBuyTimer?.Stop();
		_tuneCts?.Cancel();
		_fanCts?.Cancel();
		_overlay?.ShowPreview(on: false);
		WebcamPreviewOff();
		if (_recorder != null)
		{
			await _recorder.StopAsync();
		}
	}

	private bool CanEditOverlayColors(string? id)
	{
		if (id != null && HudPalette.ColorPresetIds.Contains<string>(id, StringComparer.Ordinal) && _curWebTab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl() && _settings.Settings.OverlayPreset == id)
		{
			return HudPalette.ForEdition(id, _settings.Settings.UiTheme).Id == id;
		}
		return false;
	}

	private object? BuildOverlayColorPreview()
	{
		if (!CanEditOverlayColors(_overlayColorPreviewId))
		{
			_overlayColorPreviewId = null;
			_overlayColorDraft = null;
			_overlayColorPreviewStamp = null;
			_overlayColorPreviewImage = null;
			return null;
		}
		try
		{
			string text = HudColorPreview.Signature(_settings.Settings, _overlayColorPreviewId, _overlayColorScenario, _overlayColorDraft, _overlayColorPreviewLayout);
			if (_overlayColorPreviewStamp == text && _overlayColorPreviewImage != null)
			{
				return _overlayColorPreviewImage;
			}
			object obj = OverlayWindow.RenderStaticColorPreview(_settings.Settings, _overlayColorPreviewId, _overlayColorDraft, _overlayColorScenario, _overlayColorPreviewLayout);
			_overlayColorPreviewStamp = text;
			_overlayColorPreviewImage = obj;
			return obj;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebC() + ex.Message);
			return null;
		}
	}

	[DllImport("user32.dll")]
	private static extern bool ReleaseCapture();

	[DllImport("user32.dll")]
	private static extern nint SendMessage(nint hWnd, int msg, int wParam, int lParam);

	private static int? HitFor(string? edge)
	{
		if (edge != null)
		{
			switch (edge.Length)
			{
			case 1:
				switch (edge[0])
				{
				case 'l':
					return 10;
				case 'r':
					return 11;
				case 't':
					return 12;
				case 'b':
					return 15;
				}
				break;
			case 2:
				switch (edge[0])
				{
				case 't':
					if (!(edge == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwa()))
					{
						if (edge == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtX())
						{
							return 14;
						}
						break;
					}
					return 13;
				case 'b':
					if (!(edge == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etx()))
					{
						if (edge == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwC())
						{
							return 17;
						}
						break;
					}
					return 16;
				}
				break;
			}
		}
		return null;
	}

	[DllImport("user32.dll")]
	private static extern int GetSystemMetrics(int nIndex);

	[DllImport("user32.dll")]
	private static extern int GetSystemMetricsForDpi(int nIndex, uint dpi);

	[DllImport("user32.dll")]
	private static extern uint GetDpiForWindow(nint hWnd);

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(nint h, nint after, int x, int y, int cx, int cy, uint flags);

	private int FrameMetric(int index)
	{
		try
		{
			uint dpiForWindow = GetDpiForWindow(base.Handle);
			if (dpiForWindow >= 48)
			{
				return GetSystemMetricsForDpi(index, dpiForWindow);
			}
		}
		catch
		{
		}
		return GetSystemMetrics(index);
	}

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(nint h, int attr, ref int val, int size);

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		try
		{
			int val = 2;
			DwmSetWindowAttribute(base.Handle, 33, ref val, 4);
		}
		catch
		{
		}
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 131 && m.WParam != IntPtr.Zero)
		{
			if (base.WindowState == FormWindowState.Maximized)
			{
				RECT structure = Marshal.PtrToStructure<RECT>(m.LParam);
				int num = FrameMetric(32) + FrameMetric(92);
				int num2 = FrameMetric(33) + FrameMetric(92);
				structure.Left += num;
				structure.Top += num2;
				structure.Right -= num;
				structure.Bottom -= num2;
				Marshal.StructureToPtr(structure, m.LParam, fDeleteOld: false);
			}
			m.Result = IntPtr.Zero;
			return;
		}
		base.WndProc(ref m);
		if (m.Msg != 5 || _inFrameFix)
		{
			return;
		}
		bool flag = base.WindowState == FormWindowState.Maximized;
		if (flag == _wasMaximized)
		{
			return;
		}
		_wasMaximized = flag;
		_inFrameFix = true;
		try
		{
			SetWindowPos(base.Handle, IntPtr.Zero, 0, 0, 0, 0, 55u);
		}
		finally
		{
			_inFrameFix = false;
		}
	}

	private void BuildAppWeb()
	{
		_ = RecP;
		MigrateBudgetGen();
		_appWeb = new AppWebHost
		{
			Dock = DockStyle.Fill,
			StartBackColor = ThemeBackColor(),
			WebcamPreviewProvider = ReadReplayCameraPreview
		};
		_appWeb.Loading += delegate
		{
			_appPageReady = false;
			if (_pendingNavTab == null)
			{
				_pendingNavTab = _curWebTab;
			}
		};
		_appWeb.Ready += delegate
		{
			ApplyUiZoom();
			ApplyWebTheme();
			NormalizeHotkeys();
			PushGamingState();
			PushAppState();
			_appWeb.PushState(new
			{
				still = _webStill
			});
			EnsureAppSpecs();
			if (!_appWebServicesReady)
			{
				StartLiveTimer();
				EnsureRecHook();
				EnsureFfmpegProbe();
				PrimeReplayIfArmed();
				_appWebServicesReady = true;
			}
			_appPageReady = true;
			FlushPendingNav();
		};
		base.Deactivate += delegate
		{
			ReleaseHkCapture(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enz());
		};
		base.VisibleChanged += delegate
		{
			if (!base.Visible)
			{
				ReleaseHkCapture(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emu());
			}
		};
		base.Activated += delegate
		{
			SetWebStill(still: false);
		};
		base.Deactivate += delegate
		{
			SetWebStill(ForegroundIsAnotherProcess());
		};
		base.Resize += delegate
		{
			if (base.WindowState == FormWindowState.Minimized)
			{
				SetWebStill(still: true);
			}
		};
		base.Disposed += delegate
		{
			_hkCaptureTimer?.Stop();
			_hkCaptureTimer?.Dispose();
			_hkCaptureTimer = null;
		};
		_appWeb.ActionReceived += OnAppWebAction;
		_appWeb.InitError += delegate(string msg)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUe() + msg);
		};
		base.Controls.Add(_appWeb);
	}

	private Color ThemeBackColor()
	{
		if (!(_settings.Settings.UiTheme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI()))
		{
			return Color.FromArgb(8, 8, 10);
		}
		return Color.FromArgb(236, 238, 243);
	}

	private void ApplyWebTheme()
	{
		Color color = ThemeBackColor();
		try
		{
			BackColor = color;
		}
		catch
		{
		}
		try
		{
			_appWeb?.SetThemeBackColor(color);
		}
		catch
		{
		}
	}

	private void EnsureAppSpecs()
	{
		if (_appSpecs != null || _appSpecsLoading)
		{
			return;
		}
		_appSpecsLoading = true;
		Task.Run(delegate
		{
			HardwareInfo hardwareInfo = null;
			try
			{
				hardwareInfo = _hardware.Collect();
			}
			catch
			{
			}
			if (hardwareInfo == null)
			{
				_appSpecsLoading = false;
				return;
			}
			object[] specs = new object[4]
			{
				new
				{
					label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJQ(),
					value = hardwareInfo.CpuModel
				},
				new
				{
					label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOA(),
					value = hardwareInfo.GpuModel
				},
				new
				{
					label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpF(),
					value = hardwareInfo.RamSummary
				},
				new
				{
					label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwf(),
					value = hardwareInfo.WindowsVersion
				}
			};
			string cpuName = CleanModel(hardwareInfo.CpuModel);
			string gpuName = CleanModel(GpuInfo.DashboardName(hardwareInfo.GpuModel));
			try
			{
				if (!base.IsDisposed)
				{
					BeginInvoke(delegate
					{
						_appSpecs = specs;
						_appCpuName = cpuName;
						_appGpuName = gpuName;
						PushAppState();
					});
				}
			}
			catch
			{
			}
		});
	}

	private static string FaDur(int seconds)
	{
		int num = seconds / 60;
		int num2 = num / 60;
		num %= 60;
		if (UiLang.IsEn)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			if (num2 <= 0 || num <= 0)
			{
				if (num2 <= 0)
				{
					return num.ToString(invariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebc();
				}
				return num2.ToString(invariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebD();
			}
			return num2.ToString(invariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebd() + num.ToString(invariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebc();
		}
		if (num2 > 0 && num > 0)
		{
			return Fa(num2.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebE() + Fa(num.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlz();
		}
		if (num2 > 0)
		{
			return Fa(num2.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETY();
		}
		return Fa(num.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlz();
	}

	private static string FaDate(string startedAt)
	{
		if (!DateTime.TryParse(startedAt, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		try
		{
			DateTime time = result.ToLocalTime();
			if (UiLang.IsEn)
			{
				return time.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERL(), CultureInfo.InvariantCulture);
			}
			PersianCalendar persianCalendar = new PersianCalendar();
			return Fa(persianCalendar.GetDayOfMonth(time).ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + FaMonths[persianCalendar.GetMonth(time) - 1];
		}
		catch
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}

	private void SetAppSessions(object[] sessions, object[] devices, bool localOnly)
	{
		_appSessions = sessions;
		_appRepDevices = devices;
		_appRepLocalOnly = localOnly;
		PushAppState();
	}

	private void SetAppTimeplay(object[] games, object[] devices, bool localOnly)
	{
		_appGames = games;
		_appTpDevices = devices;
		_appTpLocalOnly = localOnly;
		PushAppState();
	}

	private async void OnWebPowerConfirm(JsonElement v)
	{
		if (v.ValueKind != JsonValueKind.Object)
		{
			return;
		}
		JsonElement value;
		string text = (v.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXG(), out value) ? (value.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ());
		JsonElement value2;
		string text2 = (v.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXg(), out value2) ? (value2.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bst()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bst());
		string target = (v.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZX(), out var value3) ? (value3.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF());
		int opInt = ((!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efc())) ? ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu()) ? 2 : ((!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfD())) ? 1 : 3)) : 0);
		target = NormalizeRebootTarget((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu()) ? target : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF());
		bool flag = target != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF();
		if (text2 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXH())
		{
			if (flag)
			{
				OnTargetedReboot(target);
			}
			else
			{
				_ = ExecutePowerOpAsync(opInt);
			}
			return;
		}
		int minutes = 60;
		if (v.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kC(), out var value4))
		{
			if (value4.ValueKind == JsonValueKind.String && value4.GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa())
			{
				JsonElement value5;
				int value6;
				int num = ((v.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXh(), out value5) && value5.ValueKind == JsonValueKind.Number && value5.TryGetInt32(out value6)) ? value6 : 0);
				JsonElement value7;
				int value8;
				int num2 = ((v.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXI(), out value7) && value7.ValueKind == JsonValueKind.Number && value7.TryGetInt32(out value8)) ? value8 : 0);
				minutes = num * 60 + num2;
			}
			else if (value4.ValueKind == JsonValueKind.Number)
			{
				minutes = value4.GetInt32();
			}
		}
		if (minutes < 5)
		{
			GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			return;
		}
		if (_pwStore.IsFull)
		{
			GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			return;
		}
		bool flag2 = target == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ();
		if (flag2)
		{
			flag2 = !(await ConfirmSafeModeRebootAsync());
		}
		if (!flag2)
		{
			_pwDropped = 0;
			_pwQueue.Insert(0, new LocalPowerItem
			{
				Op = opInt,
				Target = target,
				DueUtc = DateTime.UtcNow.AddMinutes(minutes),
				Immediate = false
			});
			_pwTimer.Start();
			_pwStore.Save();
			PushAppState();
		}
	}

	private string PowerWhen(LocalPowerItem item)
	{
		if (item.Immediate)
		{
			int num = Math.Max(0, (int)(item.DueUtc - DateTime.UtcNow).TotalSeconds);
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebe() + Fa(num.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebF();
		}
		int num2 = Math.Max(0, (int)Math.Round((item.DueUtc - DateTime.UtcNow).TotalMinutes));
		int num3 = num2 / 60;
		int num4 = num2 % 60;
		return string.Concat(str1: (num3 <= 0 || num4 <= 0) ? ((num3 > 0) ? (Fa(num3.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETY()) : (Fa(num4.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlz())) : (Fa(num3.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETx() + Fa(num4.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlz()), str0: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebf(), str2: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebG());
	}

	private async void ShowWebTestAsync(Func<Task<ResultReport>>? fn)
	{
		if (fn == null)
		{
			return;
		}
		try
		{
			_webModal = new
			{
				loading = true,
				badge = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxh(),
				title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()
			};
			PushAppState();
			ResultReport resultReport = await fn();
			_webModal = new
			{
				badge = resultReport.Badge,
				title = resultReport.Title,
				tone = ToneName(resultReport.Tone),
				hasBanner = resultReport.HasBanner,
				bannerAtBottom = resultReport.BannerAtBottom,
				bannerLine1 = resultReport.BannerLine1,
				bannerLine2 = resultReport.BannerLine2,
				rows = ((IEnumerable<ResultRow>)resultReport.Rows).Select((Func<ResultRow, object>)((ResultRow x) => new
				{
					label = x.Label,
					value = x.Value,
					ok = x.Ok,
					mono = x.Mono
				})).ToArray()
			};
			PushAppState();
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxI(), ex);
			_webModal = null;
			PushAppState();
		}
	}

	private static string ToneName(GcTone t)
	{
		return t switch
		{
			GcTone.Warning => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se(), 
			GcTone.Danger => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebg(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebH(), 
		};
	}

	private async void HandleTelegramConfig(GamingWebAction m)
	{
		if (base.IsDisposed)
		{
			return;
		}
		AgentSettings settings = _settings.Settings;
		// on-demand relay self-heal: any Telegram action from the settings web
		// needs the ONYX service up, so start it if it is not listening
		_ = Task.Run(() => TelegramBotService.EnsureRelayRunning(settings));
		if (m.Action == "telegramProxy")
		{
			ApplyTelegramProxy(m, settings);
			return;
		}
		if (m.Action == "telegramPing")
		{
			await TelegramBotService.PingAsync(settings);
			PushAppState();
			return;
		}
		if (m.Action == "telegramTest")
		{
			LogService.Info("telegram test: " + ((await TelegramBotService.SendAsync(settings, "ONYX: test message")) ?? "ok"));
			PushAppState();
			return;
		}
		if (m.Action == "telegramDisconnect")
		{
			// "Remove Bot": revoke the connection immediately - clears both chat
			// mirrors, the relay binding, and the panel/menu state, then returns
			// to the official-bot transport with nothing configured.
			TelegramBotService.Unpair(_settings);
			_ = TelegramBotService.ClearRelayBotTokenAsync(_settings.Settings);
			string text = await TelegramBotService.UseOfficialBotAsync(_settings);
			LogService.Info("telegram: custom bot disconnected, back on the official bot" + ((text != null) ? (" (" + text + ")") : string.Empty));
			PushAppState();
			return;
		}
		string text2 = string.Empty;
		string text3 = string.Empty;
		if (m.Value.ValueKind == JsonValueKind.Object)
		{
			if (m.Value.TryGetProperty("botToken", out var value))
			{
				text2 = (value.GetString() ?? string.Empty).Trim();
			}
			if (m.Value.TryGetProperty("chatId", out var value2))
			{
				text3 = (value2.GetString() ?? string.Empty).Trim();
			}
		}
		settings.TelegramBotToken = text2;
		settings.TelegramChatId = text3;
		bool flag = text2.Length == 0 || text3.Length == 0;
		bool flag2 = settings.TelegramUseOfficialBot != flag;
		settings.TelegramUseOfficialBot = flag;
		if (flag)
		{
			settings.TelegramBotUsername = string.Empty;
			settings.TelegramUpdateOffset = 0L;
		}
		_settings.Save();
		LogService.Info("telegram configured: " + ((text2.Length > 0 && text3.Length > 0) ? "yes" : "no"));
		if (flag2)
		{
			TelegramBotService.Stop();
			TelegramBotService.Start(_settings);
		}
		PushAppState();
	}

	// Proxy section of the Telegram settings: persist host/port/credentials (or the
	// MTProto Secret), re-route every Telegram client, mirror the config into the
	// relay service, then verify with a live ping. Empty pass/secret fields keep
	// the stored values; "system"/"none" clear them.
	private void ApplyTelegramProxy(GamingWebAction m, AgentSettings settings)
	{
		string mode = string.Empty;
		string host = string.Empty;
		int port = 0;
		string user = string.Empty;
		string pass = null;
		string secret = null;
		if (m.Value.ValueKind == JsonValueKind.Object)
		{
			if (m.Value.TryGetProperty("mode", out var jm) && jm.ValueKind == JsonValueKind.String)
			{
				mode = (jm.GetString() ?? string.Empty).Trim().ToLowerInvariant();
			}
			if (m.Value.TryGetProperty("host", out var jh) && jh.ValueKind == JsonValueKind.String)
			{
				host = (jh.GetString() ?? string.Empty).Trim();
			}
			if (m.Value.TryGetProperty("port", out var jp))
			{
				if (jp.ValueKind == JsonValueKind.Number)
				{
					jp.TryGetInt32(out port);
				}
				else if (jp.ValueKind == JsonValueKind.String)
				{
					int.TryParse(jp.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out port);
				}
			}
			if (m.Value.TryGetProperty("user", out var ju) && ju.ValueKind == JsonValueKind.String)
			{
				user = (ju.GetString() ?? string.Empty).Trim();
			}
			if (m.Value.TryGetProperty("pass", out var jpass) && jpass.ValueKind == JsonValueKind.String)
			{
				pass = jpass.GetString() ?? string.Empty;
			}
			if (m.Value.TryGetProperty("secret", out var jsec) && jsec.ValueKind == JsonValueKind.String)
			{
				secret = (jsec.GetString() ?? string.Empty).Trim();
			}
		}
		if (mode != "system" && mode != "none" && mode != "socks5" && mode != "http" && mode != "mtproto")
		{
			mode = "system";
		}
		bool explicitMode = mode == "socks5" || mode == "http" || mode == "mtproto";
		if (explicitMode)
		{
			if (host.Length == 0)
			{
				host = settings.TelegramProxyHost ?? string.Empty;
			}
			if (port <= 0)
			{
				port = settings.TelegramProxyPort;
			}
			if (user.Length == 0 && mode != "mtproto")
			{
				user = settings.TelegramProxyUser ?? string.Empty;
			}
		}
		bool off = !explicitMode;
		settings.TelegramProxyMode = mode;
		settings.TelegramProxyHost = off ? string.Empty : host;
		settings.TelegramProxyPort = off ? 0 : port;
		settings.TelegramProxyUser = (off || mode == "mtproto") ? string.Empty : user;
		if (off || mode == "mtproto")
		{
			settings.TelegramProxyPass = string.Empty;
		}
		else if (pass != null && pass.Trim().Length > 0)
		{
			settings.TelegramProxyPass = pass;
		}
		if (off)
		{
			settings.TelegramProxySecret = string.Empty;
		}
		else if (mode == "mtproto" && secret != null && secret.Length > 0)
		{
			settings.TelegramProxySecret = secret;
		}
		_settings.Save();
		TelegramBotService.ConfigureProxy(settings, ping: false);
		string problem = TelegramBotService.Proxy.Validate();
		if (problem != null)
		{
			LogService.Warn("telegram proxy: rejected - " + problem);
		}
		else
		{
			LogService.Info("telegram proxy: saved (" + TelegramBotService.Proxy.Describe() + ")");
		}
		_ = TelegramBotService.PingAsync(settings);
		PushAppState();
	}

	private void OnAppWebAction(GamingWebAction m)
	{
		if (base.IsDisposed || InstallationIdentity.Current.IsUnavailableAction(m.Action))
		{
			return;
		}
		string action = m.Action;
		if (action == "ffmpegInstall")
		{
			FfmpegDepBeginInstall();
			return;
		}
		if (action == "ffmpegCancel")
		{
			_ffDep.Cancel();
			return;
		}
		switch (action)
		{
		case "telegramConfig":
		case "telegramTest":
		case "telegramProxy":
		case "telegramPing":
		case "telegramDisconnect":
			HandleTelegramConfig(m);
			return;
		case "pingstab_toggle":
		case "pingstab_manual_rate":
		case "pingstab_block":
			HandlePingStabAction(m);
			return;
		case "rgbOffExit":
			OnRgbWebAction(m);
			PushAppState();
			return;
		case "fanOpen":
		case "fanCmd":
		case "fanLive":
			FanWebAction(m);
			return;
		case "flOpen":
		case "flCmd":
			FlWebAction(m);
			return;
		case "infoOpen":
			// Info popup is host-owned modal state (like the test/telegram modals):
			// the web cannot hold it open by itself because every state push
			// carries `modal` and overwrites the client-side value, which closed
			// the popup immediately. Register it here so it persists.
			_webModal = new { kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eInfo() };
			PushAppState();
			return;
		case "infoOpenUrl":
			// Info popup links (GitHub / Report a Bug): open the user's default
			// browser. The web posts the URL in Key; it must be an absolute
			// https URL. The webview itself cannot navigate there (trusted-host
			// navigation policy), so the URL is opened shell-side.
			OpenInfoUrl(m.Key);
			return;
		}
		if (action.StartsWith("recShot", StringComparison.Ordinal) || action.StartsWith("recBatch", StringComparison.Ordinal) || action.StartsWith("recClear", StringComparison.Ordinal))
		{
			RecShotWebAction(action, m);
			return;
		}
		uint num;
		if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edo())
		{
			num = 2911178169u; // banner-impression dispatch slot (renamed action, stable tree position)
		}
		else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edP())
		{
			num = 239865975u; // banner-click dispatch slot (renamed action, stable tree position)
		}
		else
		{
			num = _003CPrivateImplementationDetails_003E.ComputeStringHash(action);
		}
		if (num <= 2182261208u)
		{
			if (num <= 1149459453)
			{
				if (num <= 644082023)
				{
					if (num <= 387030807)
					{
						if (num <= 200788825)
						{
							if (num <= 64656958)
							{
								if (num <= 24202448)
								{
									if (num != 22910848)
									{
										if (num == 24202448 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCi())
										{
											goto IL_4b72;
										}
									}
									else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDi())
									{
										goto IL_4b93;
									}
								}
								else
								{
									switch (num)
									{
									case 60909814u:
										if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCT())
										{
											return;
										}
										break;
									case 64656958u:
										if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCU())
										{
											return;
										}
										break;
									}
								}
							}
							else if (num <= 146044782)
							{
								if (num != 86319810)
								{
									if (num == 146044782 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCl())
									{
										goto IL_4b72;
									}
								}
								else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgz())
								{
									LoadDiag(force: true);
									return;
								}
							}
							else
							{
								switch (num)
								{
								case 166332289u:
									if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebK()))
									{
										break;
									}
									return;
								case 200788825u:
									if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF())
									{
										if (m.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMO())
										{
											SendMessage(base.Handle, 274, 61472, 0);
										}
										else if (m.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RX())
										{
											SendMessage(base.Handle, 274, (base.WindowState == FormWindowState.Maximized) ? 61728 : 61488, 0);
										}
										else
										{
											Close();
										}
										return;
									}
									break;
								}
							}
						}
						else if (num <= 273498838)
						{
							if (num <= 239865975)
							{
								if (num != 224635579)
								{
									if (num == 239865975 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edP())
									{
										OnBannerClick(m.ValueInt.GetValueOrDefault(), m.Key);
										return;
									}
								}
								else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCh())
								{
									goto IL_4b72;
								}
							}
							else if (num != 272928173)
							{
								if (num == 273498838 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCW())
								{
									_settings.Settings.AutoStartEnabled = m.ValueBool;
									_settings.Save();
									try
									{
										bool startupOk;
										if (m.ValueBool)
										{
											startupOk = _startup.EnableStartup();
										}
										else
										{
											_startup.DisableStartup();
											startupOk = true;
										}
										if (!startupOk)
										{
											LogService.Warn("Startup: task registration failed — " + (_startup.LastError ?? "unknown"));
										}
									}
									catch (Exception startupEx)
									{
										LogService.Warn("Startup: task registration failed — " + startupEx.Message);
									}
									PushAppState();
									return;
								}
							}
							else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHK())
							{
								goto IL_4b93;
							}
						}
						else if (num <= 298317855)
						{
							if (num != 279668161)
							{
								if (num == 298317855 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDH())
								{
									goto IL_4b93;
								}
							}
							else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eby())
							{
								goto IL_4b72;
							}
						}
						else if (num != 304795440)
						{
							if (num != 326058104)
							{
								if (num == 387030807 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHk())
								{
									goto IL_4ba0;
								}
							}
							else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecD())
							{
								OnTrafficRange(m.ValueString, m.Key);
								return;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edb())
						{
							_overlayColorPreviewStamp = null;
							_overlayColorPreviewImage = null;
							_overlayColorScenario = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX();
							_overlayColorPreviewLayout = null;
							if (!m.ValueBool)
							{
								_overlayColorPreviewId = null;
								_overlayColorDraft = null;
							}
							else if (CanEditOverlayColors(m.Key))
							{
								_overlayColorPreviewId = m.Key;
								_overlayColorDraft = null;
							}
							PushAppState();
							return;
						}
					}
					else if (num <= 499627157)
					{
						if (num <= 399450426)
						{
							if (num <= 394594285)
							{
								if (num != 387619803)
								{
									if (num == 394594285 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCj())
									{
										goto IL_4b72;
									}
								}
								else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebj())
								{
									return;
								}
							}
							else
							{
								switch (num)
								{
								case 398783159u:
									if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDB())
									{
										OnBugClearImage();
										return;
									}
									break;
								case 399450426u:
									if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edc())
									{
										int value = 0;
										bool flag = !CanEditOverlayColors(m.Key) || _overlayColorPreviewId != m.Key || m.Value.ValueKind != JsonValueKind.Number || !m.Value.TryGetInt32(out value);
										if (!flag)
										{
											flag = ((value < 0 || value > 2) ? true : false);
										}
										if (!flag)
										{
											_overlayColorPreviewLayout = value;
											PushAppState();
										}
										return;
									}
									break;
								}
							}
						}
						else if (num <= 482975736)
						{
							if (num != 468422596)
							{
								if (num == 482975736 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebX())
								{
									goto IL_4b72;
								}
							}
							else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCR())
							{
								ResolveWebConfirm(yes: false);
								_webModal = null;
								PushAppState();
								return;
							}
						}
						else if (num != 490487301)
						{
							if (num == 499627157 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecX())
							{
								goto IL_4ba0;
							}
						}
					}
					else if (num <= 586943386)
					{
						if (num <= 527074092)
						{
							if (num != 521999595)
							{
								if (num == 527074092 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW())
								{
									goto IL_4b72;
								}
							}
							else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDD())
							{
								goto IL_4b93;
							}
						}
						else if (num != 567157325)
						{
							if (num == 586943386 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCe())
							{
								goto IL_4b72;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDE())
						{
							goto IL_4b93;
						}
					}
					else
					{
						switch (num)
						{
						case 636639262u:
							if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCS())
							{
								_webModal = null;
								PushAppState();
								ResolveWebConfirmAlt();
								return;
							}
							break;
						case 629389601u:
							if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecE())
							{
								SetTrafficLive(m.ValueBool);
								return;
							}
							break;
						case 620080646u:
							if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edC())
							{
								if (CanEditOverlayColors(m.Key) && !(_overlayColorPreviewId != m.Key) && HudColorPreview.Scenarios.Contains<string>(m.ValueString, StringComparer.Ordinal))
								{
									_overlayColorScenario = m.ValueString;
									PushAppState();
								}
								return;
							}
							break;
						case 644082023u:
							if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edi())
							{
								bool valueBool = m.ValueBool;
								AgentSettings settings = _settings.Settings;
								settings.OverlayShowFps = valueBool;
								settings.OverlayShowFrameTime = valueBool;
								settings.OverlayShowLow1 = valueBool;
								settings.OverlayShowGpuTemp = valueBool;
								settings.OverlayShowCpuTemp = valueBool;
								settings.OverlayShowSparkline = valueBool;
								settings.OverlayShowGpuClock = valueBool;
								settings.OverlayShowGpuMemClock = valueBool;
								settings.OverlayShowGpuLoad = valueBool;
								settings.OverlayShowVram = valueBool;
								settings.OverlayShowGpuFan = valueBool;
								settings.OverlayShowCpuLoad = valueBool;
								settings.OverlayShowGpuHotspot = valueBool;
								settings.OverlayShowGpuFanRpm = valueBool;
								settings.OverlayShowVramTemp = valueBool;
								settings.OverlayShowGpuPower = valueBool;
								settings.OverlayShowGpuVolt = valueBool;
								settings.OverlayShowCpuPower = valueBool;
								settings.OverlayShowCpuClock = valueBool;
								settings.OverlayShowRam = valueBool;
								settings.OverlayShowNetDown = valueBool;
								settings.OverlayShowNetUp = valueBool;
								settings.OverlayShowClock = valueBool;
								settings.OverlayShowSession = valueBool;
								_settings.Save();
								_overlay?.ApplySettings();
								PushAppState();
								return;
							}
							break;
						}
					}
				}
				else if (num <= 901546039)
				{
					if (num <= 730301710)
					{
						if (num <= 705080448)
						{
							if (num <= 662785773)
							{
								if (num != 658241193)
								{
									if (num == 662785773 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCE())
									{
										goto IL_4b72;
									}
								}
								else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebJ())
								{
									return;
								}
							}
							else if (num != 699064760)
							{
								if (num == 705080448 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHe())
								{
									OnCondSave(m.Value);
									return;
								}
							}
							else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecV())
							{
								goto IL_4ba0;
							}
						}
						else if (num <= 715243221)
						{
							if (num != 714349335)
							{
								if (num == 715243221 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDb())
								{
									OnBugSubmit(m.Value);
									return;
								}
							}
							else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHj())
							{
								goto IL_4b93;
							}
						}
						else if (num != 717418099)
						{
							if (num == 730301710 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDg())
							{
								goto IL_4b93;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebz())
						{
							goto IL_4b72;
						}
					}
					else if (num <= 794478704)
					{
						if (num <= 770935780)
						{
							if (num != 758709354)
							{
								if (num == 770935780 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCq())
								{
									OnHwOptScopeChanged((m.ValueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edp()) ? 1 : 0);
									PushAppState();
									return;
								}
							}
							else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebu())
							{
								goto IL_4b72;
							}
						}
						else if (num != 785253732)
						{
							if (num == 794478704 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHJ())
							{
								goto IL_4b93;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecJ())
						{
							OnUpdCheck();
							return;
						}
					}
					else if (num <= 859465606)
					{
						if (num != 796905325)
						{
							if (num == 859465606 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecv())
							{
								goto IL_4ba0;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHf())
						{
							OnWakeTest();
							return;
						}
					}
					else if (num != 867851820)
					{
						if (num != 882523584)
						{
							if (num == 901546039 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecL())
							{
								_cb.InstallUpdate?.Invoke();
								return;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDh())
						{
							goto IL_4b93;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgV())
					{
						OnDevWake(m.Key ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), m.ValueBool);
						return;
					}
				}
				else if (num <= 994189185)
				{
					if (num <= 944587884)
					{
						if (num <= 921470152)
						{
							if (num != 919853719)
							{
								if (num == 921470152 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHH())
								{
									goto IL_4b93;
								}
							}
						}
						else if (num != 933970983)
						{
							if (num == 944587884 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edf())
							{
								_settings.Settings.OverlayRtss = m.ValueBool;
								_settings.Save();
								_overlay?.ApplySettings();
								PushAppState();
								if (m.ValueBool)
								{
									PrepareRtss();
								}
								return;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebQ())
						{
							goto IL_4b85;
						}
					}
					else if (num <= 961774379)
					{
						switch (num)
						{
						case 961774379u:
							if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecf())
							{
								AppActions.RetryConnections?.Invoke();
								return;
							}
							break;
						case 956827996u:
							if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edJ())
							{
								_settings.Settings.OverlayGraphLine = m.ValueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciR();
								_settings.Save();
								_overlay?.ApplySettings();
								PushAppState();
								return;
							}
							break;
						}
					}
					else if (num != 980721436)
					{
						if (num == 994189185 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCF())
						{
							goto IL_4b72;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCg())
					{
						goto IL_4b72;
					}
				}
				else if (num <= 1037179538)
				{
					if (num <= 1004875035)
					{
						if (num != 999109009)
						{
							if (num == 1004875035 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebL())
							{
								return;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDM())
						{
							goto IL_4b93;
						}
					}
					else if (num != 1020152877)
					{
						if (num == 1037179538 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebZ())
						{
							goto IL_4b72;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCx())
					{
						try
						{
							if (m.Value.ValueKind != JsonValueKind.Array)
							{
								return;
							}
							foreach (JsonElement item in m.Value.EnumerateArray())
							{
								if (item.ValueKind == JsonValueKind.String)
								{
									UiLang.NoteMiss(item.GetString());
								}
							}
							return;
						}
						catch (InvalidOperationException)
						{
							return;
						}
					}
				}
				else if (num <= 1094299337)
				{
					switch (num)
					{
					case 1086203351u:
						if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDZ())
						{
							AgentSettings settings2 = _settings.Settings;
							string valueString = m.ValueString;
							int overlayMode = ((valueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edp()) ? 2 : ((valueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO()) ? 1 : 0));
							settings2.OverlayMode = overlayMode;
							if (overlayMode > 0)
							{
								settings2.OverlayLastOnMode = overlayMode;
							}
							_settings.Settings.OverlayEnabled = _settings.Settings.OverlayMode != 0;
							_settings.Save();
							_overlay?.ApplySettings();
							SyncOverlayPreview();
							PushAppState();
							return;
						}
						break;
					case 1094299337u:
					{
						if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edN()))
						{
							break;
						}
						SetGlobalHotkeysSuspended(suspended: false);
						if (m.Value.ValueKind != JsonValueKind.String)
						{
							return;
						}
						string[] array = (m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Split(',');
						if (array.Length == 2 && uint.TryParse(array[0], out var result) && uint.TryParse(array[1], out var result2))
						{
							if (RejectIfHotkeyWithoutCtrlOrAlt(result, result2))
							{
								PushAppState();
								return;
							}
							if (RejectIfHotkeyDuplicate(result, result2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz()))
							{
								PushAppState();
								return;
							}
							_overlay?.RebindEditHotkey(result, result2);
							WarnIfForeignHotkey(result, result2);
							PushAppState();
						}
						return;
					}
					}
				}
				else if (num != 1109852841)
				{
					if (num != 1110967684)
					{
						if (num == 1149459453 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCr())
						{
							_webModal = null;
							PushAppState();
							ResolveWebConfirm(yes: true);
							return;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCB())
					{
						goto IL_4b72;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDz())
				{
					_settings.Settings.OverlaySize = ((!(m.ValueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edU())) ? ((!(m.ValueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edu())) ? 1 : 2) : 0);
					_settings.Save();
					_overlay?.ApplySettings();
					PushAppState();
					return;
				}
			}
			else if (num <= 1680011748)
			{
				if (num <= 1325506502)
				{
					if (num <= 1215624884)
					{
						if (num <= 1182059246)
						{
							if (num <= 1168599580)
							{
								switch (num)
								{
								case 1168599580u:
								{
									if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDX()))
									{
										break;
									}
									int num2 = _pwQueue.FindIndex((LocalPowerItem x) => string.Equals(x.Id, m.Key, StringComparison.Ordinal));
									if (num2 >= 0)
									{
										_pwQueue.RemoveAt(num2);
										if (_pwQueue.Count == 0)
										{
											_pwTimer.Stop();
										}
										_pwDropped = 0;
										_pwStore.Save();
									}
									PushAppState();
									return;
								}
								}
							}
							else if (num != 1176045758)
							{
								if (num == 1182059246 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgT())
								{
									goto IL_4b72;
								}
							}
							else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDp())
							{
								goto IL_4b93;
							}
						}
						else
						{
							switch (num)
							{
							case 1205053201u:
								if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDW())
								{
									OnClearReports();
									return;
								}
								break;
							case 1210455440u:
								if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHF())
								{
									OnWakeSave(m.Value);
									return;
								}
								break;
							}
						}
					}
					else if (num <= 1270208589)
					{
						if (num <= 1244518128)
						{
							if (num != 1236457675)
							{
								if (num == 1244518128 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDN())
								{
									goto IL_4b93;
								}
							}
						}
						else if (num != 1245366112)
						{
							if (num == 1270208589 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHA())
							{
								OnWakeToggle(m.Key ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), m.ValueBool);
								return;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo())
						{
							goto IL_4b72;
						}
					}
					else if (num <= 1285031709)
					{
						if (num != 1284096565)
						{
							if (num == 1285031709 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edn())
							{
								SetGlobalHotkeysSuspended(suspended: false);
								if (m.Value.ValueKind != JsonValueKind.String)
								{
									return;
								}
								string[] array2 = (m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Split(',');
								if (array2.Length == 2 && uint.TryParse(array2[0], out var result3) && uint.TryParse(array2[1], out var result4))
								{
									if (RejectIfHotkeyWithoutCtrlOrAlt(result3, result4))
									{
										PushAppState();
										return;
									}
									if (RejectIfHotkeyDuplicate(result3, result4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLs()))
									{
										PushAppState();
										return;
									}
									_settings.Settings.ScreenshotHotkeyMod = result3;
									_settings.Settings.ScreenshotHotkeyVk = result4;
									_settings.Save();
									LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edy() + HotkeyRules.Text(result3, result4));
									WarnIfForeignHotkey(result3, result4);
									PushAppState();
								}
								return;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDn())
						{
							goto IL_4b93;
						}
					}
					else if (num != 1287889201)
					{
						if (num != 1318758739)
						{
							if (num == 1325506502 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebY())
							{
								goto IL_4b72;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHG())
						{
							goto IL_4b72;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecC())
					{
						if (m.Value.ValueKind != JsonValueKind.Number || !m.Value.TryGetInt32(out var value2))
						{
							return;
						}
						int? cooldownMinutes = Math.Clamp(value2, 5, 1440);
						PushAlertSettingsAsync(includeThresholds: false, null, cooldownMinutes).ContinueWith(delegate
						{
							try
							{
								if (!base.IsDisposed)
								{
									BeginInvoke(PushAppState);
								}
							}
							catch
							{
							}
						});
						return;
					}
				}
				else if (num <= 1436733862)
				{
					if (num <= 1399572710)
					{
						if (num <= 1366170341)
						{
							if (num != 1340526271)
							{
								if (num == 1366170341 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebW())
								{
									goto IL_4b72;
								}
							}
							else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDf())
							{
								goto IL_4b93;
							}
						}
						else
						{
							switch (num)
							{
							case 1377339077u:
								if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Enr())
								{
									ShowWebTestAsync(_cb.NetworkSelfTestReport);
									return;
								}
								break;
							}
						}
					}
					else if (num <= 1423599142)
					{
						if (num != 1412856321)
						{
							if (num == 1423599142 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCs())
							{
								_cb.CopyErrorReport?.Invoke();
								return;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCc())
						{
							goto IL_4b72;
						}
					}
					else if (num != 1426661715)
					{
						if (num == 1436733862 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHi())
						{
							goto IL_4b93;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecY())
					{
						goto IL_4ba0;
					}
				}
				else if (num <= 1513177702)
				{
					if (num <= 1502166129)
					{
						if (num != 1501479325)
						{
							if (num == 1502166129 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecI())
							{
								TgOpenBot();
								return;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCk())
						{
							goto IL_4b72;
						}
					}
					else
					{
						switch (num)
						{
						case 1511326650u:
							if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecH())
							{
								ShowTgLinkIntro();
								return;
							}
							break;
						case 1513177702u:
							// legacy update pause action removed with UpdateService
							break;
						}
					}
				}
				else if (num <= 1634194816)
				{
					if (num != 1536844330)
					{
						if (num == 1634194816 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCd())
						{
							goto IL_4b72;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgS())
					{
						goto IL_4b72;
					}
				}
				else if (num != 1642576188)
				{
					if (num != 1671865615)
					{
						if (num == 1680011748 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecc())
						{
							OnAlertTest();
							return;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgy())
					{
						goto IL_4b72;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDj())
				{
					goto IL_4b93;
				}
			}
			else if (num <= 1847819539)
			{
				if (num <= 1762763363)
				{
					if (num <= 1733922510)
					{
						if (num <= 1697554003)
						{
							if (num != 1688355021)
							{
								if (num == 1697554003 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDq())
								{
									goto IL_4b93;
								}
							}
							else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebm())
							{
								goto IL_4b85;
							}
						}
						else
						{
							switch (num)
							{
							case 1733922510u:
								// legacy update cancel action removed with UpdateService
								break;
							case 1723425794u:
								if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eda())
								{
									if (m.Value.ValueKind == JsonValueKind.Number && m.Value.TryGetInt32(out var value3))
									{
										_settings.Settings.OverlayContentOpacity = Math.Clamp(value3, 0, 100);
									}
									_settings.Save();
									_overlay?.ApplySettings();
									return;
								}
								break;
							}
						}
					}
					else if (num <= 1750380024)
					{
						if (num != 1738715348)
						{
							if (num == 1750380024 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebO())
							{
								goto IL_4b85;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecZ())
						{
							goto IL_4ba0;
						}
					}
					else if (num != 1757518868)
					{
						if (num == 1762763363 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDe())
						{
							goto IL_4b93;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHc())
					{
						goto IL_4b93;
					}
				}
				else if (num <= 1816516824)
				{
					if (num <= 1805020928)
					{
						if (num != 1792452845)
						{
							if (num == 1805020928 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCJ())
							{
								goto IL_4b72;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecb())
						{
							SetDiskRule(m.Key, null, m.ValueBool);
							PushAppState();
							return;
						}
					}
					else if (num != 1813780820)
					{
						if (num == 1816516824 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edg())
						{
							OpenExternal(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edV());
							return;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edd())
					{
						goto IL_4bb4;
					}
				}
				else if (num <= 1835081852)
				{
					if (num != 1821300405)
					{
						if (num == 1835081852 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecx())
						{
							goto IL_4ba0;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCb())
					{
						goto IL_4b72;
					}
				}
				else if (num != 1837300960)
				{
					if (num != 1844877404)
					{
						if (num == 1847819539 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHh())
						{
							goto IL_4b72;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgx())
					{
						goto IL_4b72;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edH())
				{
					AgentSettings settings3 = _settings.Settings;
					string key = m.Key;
					bool flag2 = ((key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edv() || key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edW()) ? true : false);
					List<string> activeIds = HudArrange.ActiveGroups(settings3).ConvertAll(((string Id, int Items) a) => a.Id);
					key = m.Key;
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edw() || ((key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edv()) ? true : false))
					{
						settings3.OverlayColumns = HudArrange.MergeColumns(HudArrange.ParseColumns(m.Value), settings3.OverlayColumns, activeIds);
					}
					else
					{
						key = m.Key;
						if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkG()) && !(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edW()))
						{
							return;
						}
						settings3.OverlayRowOrder = HudArrange.MergeRowOrder(HudArrange.ParseRowOrder(m.Value), settings3.OverlayRowOrder, activeIds);
					}
					_overlay?.ApplySettings();
					if (!flag2)
					{
						_settings.Save();
						PushAppState();
					}
					return;
				}
			}
			else if (num <= 2018511845)
			{
				if (num <= 1958031231)
				{
					if (num <= 1894398805)
					{
						if (num != 1860500104)
						{
							if (num == 1894398805 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCY())
							{
								string requested = ((m.Value.ValueKind == JsonValueKind.String) ? m.Value.GetString() : null);
								string text = InstallationIdentity.Current.ResolveLanguage(requested);
								_settings.Settings.UiLanguageAsked = true;
								UiLang.Remember(text);
								if (_settings.Settings.UiLanguage != text || UiLang.Code != text)
								{
									_settings.Settings.UiLanguage = text;
									_settings.Save();
									UiLang.Set(text);
								}
								PushAppState();
								return;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCn())
						{
							goto IL_4b72;
						}
					}
					else if (num != 1956271959)
					{
						if (num == 1958031231 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebp())
						{
							goto IL_4b85;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDU())
					{
						_tpScope = (string.IsNullOrWhiteSpace(m.ValueString) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE() : m.ValueString);
						PushAppState();
						return;
					}
				}
				else if (num <= 1992694325)
				{
					if (num != 1983775257)
					{
						if (num == 1992694325 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCN())
						{
							goto IL_4b72;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eua())
					{
						ShowWebTestAsync(_cb.FpsSelfTestReport);
						return;
					}
				}
				else if (num != 1996013476)
				{
					if (num == 2018511845 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ede())
					{
						_settings.Settings.OverlayTempAlarm = m.ValueBool;
						_settings.Save();
						_overlay?.ApplySettings();
						PushAppState();
						return;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDc())
				{
					goto IL_4b93;
				}
			}
			else if (num <= 2095285906)
			{
				if (num <= 2067543686)
				{
					switch (num)
					{
					case 2067543686u:
						if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCt())
						{
							OpenGlobalActivation();
							return;
						}
						break;
					case 2041516437u:
						if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDa())
						{
							OnBugPickImage();
							return;
						}
						break;
					}
				}
				else if (num != 2070437104)
				{
					if (num == 2095285906 && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCL())
					{
						goto IL_4b72;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX())
				{
					goto IL_4b72;
				}
			}
			else if (num <= 2161530938u)
			{
				if (num != 2111690870)
				{
					if (num == 2161530938u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebv())
					{
						goto IL_4b72;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHC())
				{
					goto IL_4b72;
				}
			}
			else if (num != 2175928086u)
			{
				if (num != 2180268144u)
				{
					if (num == 2182261208u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebq())
					{
						goto IL_4b85;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecU())
				{
					goto IL_4ba0;
				}
			}
			else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edM())
			{
				SetGlobalHotkeysSuspended(m.Value.ValueKind == JsonValueKind.True);
				return;
			}
		}
		else if (num <= 3280685949u)
		{
			if (num <= 2834462706u)
			{
				if (num <= 2607452140u)
				{
					if (num <= 2471235646u)
					{
						if (num <= 2337855467u)
						{
							if (num <= 2218677824u)
							{
								if (num != 2211042950u)
								{
									if (num == 2218677824u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebP())
									{
										goto IL_4b85;
									}
								}
								else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDw())
								{
									OnWebPowerConfirm(m.Value);
									return;
								}
							}
							else if (num != 2221141095u)
							{
								if (num == 2337855467u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edK())
								{
									_settings.Settings.OverlayCustomMode = m.ValueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa();
									_settings.Save();
									if (!_settings.Settings.OverlayCustomMode)
									{
										_overlay?.SetEditModeFromTab(on: false);
									}
									_overlay?.ApplySettings();
									PushAppState();
									return;
								}
							}
						}
						else
						{
							switch (num)
							{
							case 2457171657u:
								if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eca())
								{
									_settings.Settings.AlertWindowsNotifyOn = m.ValueBool;
									_settings.Save();
									PushAppState();
									return;
								}
								break;
							case 2471235646u:
								if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgw())
								{
									OnTrafficPurge();
									return;
								}
								break;
							case 2380341161u:
								if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edG())
								{
									PrepareRtss();
									return;
								}
								break;
							case 2383447065u:
								if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edO())
								{
									try
									{
										Directory.CreateDirectory(RecorderService.ScreenshotDir);
										Process.Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ss(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk() + RecorderService.ScreenshotDir + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
										return;
									}
									catch (Exception ex2)
									{
										LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edZ() + ex2.GetType().Name);
										return;
									}
								}
								break;
							}
						}
					}
					else if (num <= 2514586217u)
					{
						if (num <= 2501340211u)
						{
							if (num != 2487474510u)
							{
								if (num == 2501340211u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCm())
								{
									goto IL_4b72;
								}
							}
							else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecw())
							{
								goto IL_4ba0;
							}
						}
						else
						{
							switch (num)
							{
							case 2514586217u:
								if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebk()))
								{
									break;
								}
								return;
							case 2514530852u:
							{
								if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecA()))
								{
									break;
								}
								string key2 = m.Key;
								if (!(key2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()))
								{
									if (!(key2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edS()))
									{
										if (!(key2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eds()))
										{
											if (!(key2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChO()))
											{
												if (key2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI())
												{
													_settings.Settings.AlertRamOn = m.ValueBool;
												}
											}
											else
											{
												_settings.Settings.AlertCpuOn = m.ValueBool;
											}
										}
										else if (_health.GpuVramAvailable)
										{
											_settings.Settings.AlertGpuVramOn = m.ValueBool;
										}
									}
									else if (_health.GpuHotspotAvailable)
									{
										_settings.Settings.AlertGpuHotspotOn = m.ValueBool;
									}
								}
								else if (_health.GpuEdgeAvailable)
								{
									_settings.Settings.AlertGpuOn = m.ValueBool;
								}
								_settings.Save();
								PushAppState();
								return;
							}
							}
						}
					}
					else if (num <= 2564971479u)
					{
						if (num != 2519325313u)
						{
							if (num == 2564971479u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHI())
							{
								OnTariffSave(m.Value);
								return;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgt())
						{
							goto IL_4b72;
						}
					}
					else if (num != 2566336076u)
					{
						if (num != 2580104964u)
						{
							if (num == 2607452140u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHD())
							{
								goto IL_4b72;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENV())
						{
							string valueString2 = m.ValueString;
							bool flag3 = ((valueString2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBI() || valueString2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBi() || valueString2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()) ? true : false);
							_tpRange = (flag3 ? m.ValueString : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBI());
							LoadTimeplayAsync(force: true);
							return;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCp())
					{
						OnAppTabSelected(m.ValueString);
						return;
					}
				}
				else if (num <= 2667049681u)
				{
					if (num <= 2640328826u)
					{
						if (num <= 2634544162u)
						{
							switch (num)
							{
							case 2629894109u:
								if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebi()))
								{
									break;
								}
								return;
							case 2634544162u:
								if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgu())
								{
									_cond?.Remove(m.Key ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
									PushAppState();
									return;
								}
								break;
							}
						}
						else if (num != 2638812669u)
						{
							if (num == 2640328826u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDo())
							{
								goto IL_4b93;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDQ())
						{
							goto IL_4b93;
						}
					}
					else if (num <= 2655666431u)
					{
						if (num != 2649345839u)
						{
							if (num == 2655666431u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDG())
							{
								goto IL_4b93;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCo())
						{
							goto IL_4b72;
						}
					}
					else if (num != 2662314694u)
					{
						if (num == 2667049681u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebw())
						{
							goto IL_4b72;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCI())
					{
						goto IL_4b72;
					}
				}
				else if (num <= 2728985299u)
				{
					if (num <= 2691530300u)
					{
						if (num != 2677948739u)
						{
							if (num == 2691530300u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCw())
							{
								_settings.Settings.TrayNotificationsEnabled = m.ValueBool;
								_settings.Save();
								PushAppState();
								return;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UE())
						{
							goto IL_4b72;
						}
					}
					else if (num != 2698098724u)
					{
						if (num == 2728985299u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDJ())
						{
							goto IL_4b93;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDr())
					{
						goto IL_4b93;
					}
				}
				else if (num <= 2735642457u)
				{
					switch (num)
					{
					case 2735642457u:
					{
						if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCZ()))
						{
							break;
						}
						if (m.Value.ValueKind != JsonValueKind.Number || !m.Value.TryGetInt32(out var value4))
						{
							return;
						}
						string key3 = m.Key;
						if (!(key3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()))
						{
							if (!(key3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChO()))
							{
								if (!(key3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()))
								{
									if (!(key3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sv()))
									{
										if (!(key3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edS()))
										{
											if (key3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eds())
											{
												_settings.Settings.AlertGpuVramC = Math.Clamp(value4, 70, 115);
												_settings.Save();
												_health.ReloadAlertConfig();
												PushAppState();
											}
										}
										else
										{
											_settings.Settings.AlertGpuHotspotC = Math.Clamp(value4, 70, 115);
											_settings.Save();
											_health.ReloadAlertConfig();
											PushAppState();
										}
									}
									else if (_stDisk != null)
									{
										_stDisk.Value = value4;
									}
								}
								else if (_stRam != null)
								{
									_stRam.Value = value4;
								}
							}
							else if (_stCpu != null)
							{
								_stCpu.Value = value4;
							}
						}
						else if (_stGpu != null)
						{
							_stGpu.Value = value4;
						}
						return;
					}
					}
				}
				else if (num != 2757319856u)
				{
					switch (num)
					{
					case 2834462706u:
						if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCy())
						{
							string text2 = UiThemes.Normalize((m.Value.ValueKind == JsonValueKind.String) ? m.Value.GetString() : null);
							if (_settings.Settings.UiTheme != text2)
							{
								UiThemes.Select(_settings.Settings, text2);
								_settings.Save();
								ApplyWebTheme();
								_overlay?.ApplySettings();
							}
							PushAppState();
							return;
						}
						break;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebo())
				{
					goto IL_4b85;
				}
			}
			else if (num <= 3118684667u)
			{
				if (num <= 3020485294u)
				{
					if (num <= 2937049447u)
					{
						if (num <= 2910453935u)
						{
							switch (num)
							{
							case 2903574692u:
								if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCX())
								{
									if (m.Value.ValueKind == JsonValueKind.Number && m.Value.TryGetInt32(out var value5))
									{
										int uiZoomPct = Math.Clamp(value5, 50, Math.Min(200, MaxZoomPctForScreen()));
										_settings.Settings.UiZoomPct = uiZoomPct;
										_settings.Save();
										ApplyUiZoom();
										PushAppState();
									}
									return;
								}
								break;
							case 2910453935u:
								if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edk())
								{
									_overlay?.SetEditModeFromTab(m.ValueBool);
									PushAppState();
									return;
								}
								break;
							}
						}
						else if (num != 2911178169u)
						{
							if (num == 2937049447u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDk())
							{
								goto IL_4b93;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edo())
						{
							int? valueInt = m.ValueInt;
							if (valueInt.HasValue)
							{
								int valueOrDefault = valueInt.GetValueOrDefault();
								if (valueOrDefault > 0)
								{
									ReportBannerStat(click: false, valueOrDefault);
									return;
								}
							}
							if (!string.IsNullOrWhiteSpace(m.Key))
							{
								ReportSlotView(m.Key);
							}
							return;
						}
					}
					else if (num <= 2969202506u)
					{
						if (num != 2956325492u)
						{
							if (num == 2969202506u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHd())
							{
								goto IL_4b72;
							}
						}
					}
					else
					{
						string key4;
						bool flag4;
						string text3;
						int num3;
						switch (num)
						{
						case 2976988468u:
							// legacy update resume action removed with UpdateService
							break;
						case 3020485294u:
							{
								if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDu()))
								{
									break;
								}
								if (string.IsNullOrWhiteSpace(m.Key))
								{
									return;
								}
								key4 = m.Key;
								flag4 = string.Equals(m.ValueString, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE(), StringComparison.Ordinal);
								text3 = ((flag4 || _tpScope == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()) ? string.Empty : _tpScope);
								if (!flag4)
								{
									num3 = ((text3.Length == 0) ? 1 : 0);
									if (num3 == 0)
									{
										goto IL_4b2d;
									}
								}
								else
								{
									num3 = 1;
								}
								_perfHistory.DeleteGame(key4);
								goto IL_4b2d;
							}
							IL_4b2d:
							_sessionUpload.DeleteGameAsync(key4, flag4, text3).ContinueWith((Task _) => BeginInvoke(delegate
							{
								_ = LoadTimeplayAsync(force: true);
							}), TaskScheduler.Default);
							LoadTimeplayAsync(force: true);
							if (num3 != 0)
							{
								LoadReportAsync(force: true);
							}
							return;
						}
					}
				}
				else if (num <= 3058314193u)
				{
					if (num <= 3036167556u)
					{
						if (num != 3029393660u)
						{
							if (num == 3036167556u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDt())
							{
								goto IL_4b93;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edF())
						{
							_settings.Settings.OverlayTextShadow = m.ValueBool;
							_settings.Save();
							_overlay?.ApplySettings();
							PushAppState();
							return;
						}
					}
					else if (num != 3057293684u)
					{
						if (num == 3058314193u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCC())
						{
							goto IL_4b72;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ect())
					{
						goto IL_4ba0;
					}
				}
				else if (num <= 3090986567u)
				{
					if (num != 3068444334u)
					{
						
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ue())
					{
						goto IL_4b72;
					}
				}
				else if (num != 3096186179u)
				{
					if (num != 3096583395u)
					{
						if (num == 3118684667u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHB())
						{
							goto IL_4b93;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgY())
					{
						goto IL_4b72;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebt())
				{
					ReleaseCapture();
					SendMessage(base.Handle, 161, 2, 0);
					return;
				}
			}
			else if (num <= 3195509862u)
			{
				if (num <= 3152268997u)
				{
					if (num <= 3141951904u)
					{
						if (num != 3119106736u)
						{
							if (num == 3141951904u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ech())
							{
								ShowTgLinkIntro();
								return;
							}
						}
					}
					else if (num != 3151949947u)
					{
						if (num == 3152268997u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebN())
						{
							goto IL_4b85;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecg())
					{
						AppActions.OpenLogin?.Invoke();
						return;
					}
				}
				else if (num <= 3188338704u)
				{
					if (num != 3170190172u)
					{
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHb())
					{
						goto IL_4b93;
					}
				}
				else if (num != 3190485995u)
				{
					if (num == 3195509862u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHg())
					{
						goto IL_4b93;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cdw())
				{
					goto IL_4b72;
				}
			}
			else if (num <= 3225102756u)
			{
				if (num <= 3219595646u)
				{
					if (num != 3218736161u)
					{
						if (num == 3219595646u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebn())
						{
							goto IL_4b85;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCa())
					{
						goto IL_4b72;
					}
				}
				else if (num != 3222985989u)
				{
					if (num == 3225102756u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebI())
					{
						return;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCG())
				{
					goto IL_4b72;
				}
			}
			else if (num <= 3243684850u)
			{
				if (num != 3236459905u)
				{
					if (num == 3243684850u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCP())
					{
						goto IL_4b72;
					}
				}
			}
			else
			{
				switch (num)
				{
				case 3250168413u:
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgZ())
					{
						_cond?.Toggle(m.Key ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), m.ValueBool);
						PushAppState();
						return;
					}
					break;
				case 3250862962u:
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edh())
					{
						_settings.Settings.OverlayCorner = ((m.ValueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwa()) ? 1 : ((m.ValueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtX()) ? 0 : ((m.ValueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etx()) ? 3 : ((m.ValueString == "tc") ? 4 : ((m.ValueString == "bc") ? 5 : 2)))));
						_settings.Save();
						_overlay?.ApplySettings();
						PushAppState();
						return;
					}
					break;
				case 3280685949u:
				{
					if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edm()))
					{
						break;
					}
					SetGlobalHotkeysSuspended(suspended: false);
					if (m.Value.ValueKind != JsonValueKind.String)
					{
						return;
					}
					string[] array3 = (m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Split(',');
					if (array3.Length != 2 || !uint.TryParse(array3[0], out var result5) || !uint.TryParse(array3[1], out var result6))
					{
						return;
					}
					if (RejectIfHotkeyWithoutCtrlOrAlt(result5, result6))
					{
						PushAppState();
						return;
					}
					if (RejectIfHotkeyDuplicate(result5, result6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()))
					{
						PushAppState();
						return;
					}
					OverlayService overlay = _overlay;
					if (overlay == null || !overlay.RebindHotkey(result5, result6))
					{
						GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
					}
					else
					{
						WarnIfForeignHotkey(result5, result6);
					}
					PushAppState();
					return;
				}
				}
			}
		}
		else if (num <= 3761987929u)
		{
			if (num <= 3520390287u)
			{
				if (num <= 3382797586u)
				{
					if (num <= 3334659430u)
					{
						if (num <= 3317859186u)
						{
							if (num != 3297661699u)
							{
								if (num == 3317859186u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDP())
								{
									goto IL_4b93;
								}
							}
							else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCA())
							{
								goto IL_4b72;
							}
						}
						else if (num != 3333217672u)
						{
							if (num == 3334659430u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edA())
							{
								if (m.Value.ValueKind == JsonValueKind.Number && m.Value.TryGetInt32(out var value6))
								{
									_settings.Settings.OverlayOpacity = Math.Clamp(value6, 0, 100);
								}
								_settings.Save();
								_overlay?.ApplySettings();
								return;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDs())
						{
							goto IL_4b93;
						}
					}
					else if (num <= 3364579952u)
					{
						if (num != 3345019964u)
						{
							if (num == 3364579952u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDL())
							{
								goto IL_4b93;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edI())
						{
							string key5 = m.Key;
							if (key5 != null)
							{
								switch (key5.Length)
								{
								case 3:
									switch (key5[0])
									{
									case 'f':
										if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN())
										{
											_settings.Settings.OverlayShowFps = m.ValueBool;
										}
										break;
									case 'g':
										if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji())
										{
											_settings.Settings.OverlayShowGpuTemp = m.ValueBool;
										}
										break;
									case 'c':
										if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChO())
										{
											_settings.Settings.OverlayShowCpuTemp = m.ValueBool;
										}
										break;
									case 'r':
										if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI())
										{
											_settings.Settings.OverlayShowRam = m.ValueBool;
										}
										break;
									}
									break;
								case 5:
									switch (key5[0])
									{
									case 'f':
										if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC())
										{
											_settings.Settings.OverlayShowFrameTime = m.ValueBool;
										}
										break;
									case 's':
										if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajv())
										{
											_settings.Settings.OverlayShowSparkline = m.ValueBool;
										}
										break;
									case 'n':
										if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjS())
										{
											_settings.Settings.OverlayShowNetUp = m.ValueBool;
										}
										break;
									case 'c':
										if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKe())
										{
											_settings.Settings.OverlayShowClock = m.ValueBool;
										}
										break;
									}
									break;
								case 4:
									switch (key5[0])
									{
									case 'l':
										if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajV())
										{
											_settings.Settings.OverlayShowLow1 = m.ValueBool;
										}
										break;
									case 'v':
										if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa())
										{
											_settings.Settings.OverlayShowVram = m.ValueBool;
										}
										break;
									}
									break;
								case 8:
									switch (key5[0])
									{
									case 'g':
										if (!(key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjl()))
										{
											if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjM())
											{
												_settings.Settings.OverlayShowGpuPower = m.ValueBool;
											}
										}
										else
										{
											_settings.Settings.OverlayShowGpuClock = m.ValueBool;
										}
										break;
									case 'v':
										if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjP())
										{
											_settings.Settings.OverlayShowVramTemp = m.ValueBool;
										}
										break;
									case 'c':
										if (!(key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjq()))
										{
											if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjR())
											{
												_settings.Settings.OverlayShowCpuClock = m.ValueBool;
											}
										}
										else
										{
											_settings.Settings.OverlayShowCpuPower = m.ValueBool;
										}
										break;
									}
									break;
								case 7:
									switch (key5[0])
									{
									case 'g':
										if (!(key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjL()))
										{
											if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjm())
											{
												_settings.Settings.OverlayShowGpuVolt = m.ValueBool;
											}
										}
										else
										{
											_settings.Settings.OverlayShowGpuLoad = m.ValueBool;
										}
										break;
									case 'c':
										if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjQ())
										{
											_settings.Settings.OverlayShowCpuLoad = m.ValueBool;
										}
										break;
									case 'n':
										if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjr())
										{
											_settings.Settings.OverlayShowNetDown = m.ValueBool;
										}
										break;
									case 's':
										if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF())
										{
											_settings.Settings.OverlayShowSession = m.ValueBool;
										}
										break;
									}
									break;
								case 11:
									if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjo())
									{
										_settings.Settings.OverlayShowGpuMemClock = m.ValueBool;
									}
									break;
								case 10:
									if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjN())
									{
										_settings.Settings.OverlayShowGpuHotspot = m.ValueBool;
									}
									break;
								case 9:
									if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjO())
									{
										_settings.Settings.OverlayShowGpuFanRpm = m.ValueBool;
									}
									break;
								case 6:
									if (key5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjn())
									{
										_settings.Settings.OverlayShowGpuFan = m.ValueBool;
									}
									break;
								}
							}
							_settings.Save();
							_overlay?.ApplySettings();
							PushAppState();
							return;
						}
					}
					else if (num != 3365235714u)
					{
						if (num == 3382797586u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgv())
						{
							OnWakeDelete(m.Key ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
							return;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebx())
					{
						goto IL_4b72;
					}
				}
				else if (num <= 3481170497u)
				{
					if (num <= 3443926235u)
					{
						if (num != 3388038024u)
						{
							if (num == 3443926235u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDm())
							{
								goto IL_4b93;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCQ())
						{
							OnFpsSwitchChanged(m.ValueBool);
							PushAppState();
							return;
						}
					}
					else if (num != 3464623870u)
					{
						if (num == 3481170497u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecy())
						{
							goto IL_4ba0;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UD())
					{
						goto IL_4b72;
					}
				}
				else if (num <= 3507656856u)
				{
					switch (num)
					{
					case 3507083748u:
						if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDv())
						{
							_repScope = (string.IsNullOrWhiteSpace(m.ValueString) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE() : m.ValueString);
							PushAppState();
							return;
						}
						break;
					case 3507656856u:
						if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edE())
						{
							_settings.Settings.OverlayShowGroupNames = m.ValueBool;
							_settings.Save();
							_overlay?.ApplySettings();
							PushAppState();
							return;
						}
						break;
					}
				}
				else if (num != 3512193311u)
				{
					if (num != 3514612129u)
					{
						if (num == 3520390287u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCH())
						{
							goto IL_4b72;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebU())
					{
						int? num4 = HitFor(m.Key);
						if (num4.HasValue)
						{
							int valueOrDefault2 = num4.GetValueOrDefault();
							ReleaseCapture();
							SendMessage(base.Handle, 161, valueOrDefault2, 0);
						}
						return;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCD())
				{
					goto IL_4b72;
				}
			}
			else if (num <= 3639897806u)
			{
				if (num <= 3571032096u)
				{
					if (num <= 3537548128u)
					{
						if (num != 3530319335u)
						{
							if (num == 3537548128u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgs())
							{
								goto IL_4b72;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDF())
						{
							goto IL_4b93;
						}
					}
					else
					{
						switch (num)
						{
						case 3571032096u:
							if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecG())
							{
								OpenWindowsClockSettings();
								return;
							}
							break;
						case 3570253138u:
							if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgW())
							{
								PowerActionExecutor.Lock();
								return;
							}
							break;
						}
					}
				}
				else if (num <= 3591696280u)
				{
					if (num != 3572802199u)
					{
						if (num == 3591696280u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ud())
						{
							goto IL_4b72;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecz())
					{
						goto IL_4ba0;
					}
				}
				else if (num != 3602875864u)
				{
					if (num == 3639897806u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edD())
					{
						goto IL_4bb4;
					}
				}
			}
			else if (num <= 3696113941u)
			{
				if (num <= 3672514796u)
				{
					switch (num)
					{
					case 3672514796u:
						if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHa())
						{
							OnWakeRepair(m.Key ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
							return;
						}
						break;
					case 3652476643u:
						if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDy())
						{
							_settings.Settings.OverlayEnabled = m.ValueBool;
							_settings.Settings.OverlayMode = (m.ValueBool ? 1 : 0);
							_settings.Save();
							_overlay?.ApplySettings();
							SyncOverlayPreview();
							PushAppState();
							return;
						}
						break;
					}
				}
				else if (num != 3672606324u)
				{
					if (num == 3696113941u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEB())
					{
						goto IL_4b72;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDS())
				{
					goto IL_4b93;
				}
			}
			else if (num <= 3719966325u)
			{
				if (num != 3707914729u)
				{
					if (num == 3719966325u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCK())
					{
						goto IL_4b72;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edL())
				{
					_settings.Settings.OverlayIntroSeen = true;
					_settings.Save();
					return;
				}
			}
			else if (num != 3745593925u)
			{
				if (num != 3750123180u)
				{
					if (num == 3761987929u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDd())
					{
						goto IL_4b93;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eci())
				{
					TgRetryConnections();
					return;
				}
			}
		}
		else if (num <= 3977197990u)
		{
			if (num <= 3853513134u)
			{
				if (num <= 3815648705u)
				{
					if (num <= 3782066080u)
					{
						if (num != 3770920448u)
						{
							if (num == 3782066080u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCf())
							{
								goto IL_4b72;
							}
						}
						else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebV())
						{
							goto IL_4b72;
						}
					}
					else if (num != 3795058967u)
					{
						if (num == 3815648705u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDA())
						{
							goto IL_4ba0;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDx())
					{
						string key6 = m.Key;
						bool flag5 = ((key6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edT() || key6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ry() || key6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edt() || key6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bys()) ? true : false);
						_sysSec = (flag5 ? m.Key : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM());
						PushAppState();
						return;
					}
				}
				else if (num <= 3816991310u)
				{
					if (num != 3816850154u)
					{
						if (num == 3816991310u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecB())
						{
							if (m.Value.ValueKind == JsonValueKind.Number && m.Value.TryGetInt32(out var value7))
							{
								SetDiskRule(m.Key, value7, null);
								PushAppState();
							}
							return;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCO())
					{
						goto IL_4b72;
					}
				}
				else
				{
					switch (num)
					{
					case 3853513134u:
						if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edj())
						{
							AgentSettings settings4 = _settings.Settings;
							string valueString3 = m.ValueString;
							int overlayLayoutStyle = ((valueString3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edX()) ? 1 : ((valueString3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJl()) ? 2 : 0));
							settings4.OverlayLayoutStyle = overlayLayoutStyle;
							_settings.Save();
							_overlay?.ApplySettings();
							PushAppState();
							return;
						}
						break;
					}
				}
			}
			else if (num <= 3913226951u)
			{
				if (num <= 3866370010u)
				{
					if (num != 3863855716u)
					{
						if (num == 3866370010u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCv())
						{
							if (m.Value.ValueKind == JsonValueKind.Array)
							{
								HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal)
								{
									_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX(),
									_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu(),
									_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edq(),
									"tuning",
									_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edr(),
									_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl(),
									_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rZ(),
									_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq(),
									"fancontrol",
									"framelock"
								};
								_settings.Settings.HiddenMenuItems = m.Value.EnumerateArray().Where(delegate(JsonElement x)
								{
									JsonElement jsonElement2 = x;
									return jsonElement2.ValueKind == JsonValueKind.String;
								}).Select(delegate(JsonElement x)
								{
									JsonElement jsonElement = x;
									return jsonElement.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
								})
									.Where(hashSet.Contains)
									.Distinct()
									.ToList();
								_settings.Save();
								PushAppState();
							}
							return;
						}
					}
					else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDO())
					{
						goto IL_4b93;
					}
				}
				else if (num != 3892235635u)
				{
					if (num == 3913226951u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebl())
					{
						goto IL_4b85;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCV())
				{
					OnTrafficBlock(m.Key, m.ValueBool);
					return;
				}
			}
			else if (num <= 3934664071u)
			{
				if (num != 3920511903u)
				{
					if (num == 3934664071u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCu())
					{
						return;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDK())
				{
					goto IL_4b93;
				}
			}
			else if (num != 3950210877u)
			{
				switch (num)
				{
				case 3977197990u:
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecd())
					{
						_ = LoadTrafficAsync(force: true);
						return;
					}
					break;
				}
			}
			else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDC())
			{
				goto IL_4b93;
			}
		}
		else if (num <= 4143729372u)
		{
			if (num <= 4039100266u)
			{
				switch (num)
				{
				case 4039100266u:
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ece())
					{
						_ = SaveLogFilesAsync();
						return;
					}
					break;
				case 4011197854u:
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDY())
					{
						OnWakeReject(m.Key ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
						return;
					}
					break;
				case 4008560167u:
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edB())
					{
						_settings.Settings.OverlayPreset = HudPalette.ForEdition(m.ValueString, _settings.Settings.UiTheme).Id;
						_settings.Save();
						_overlay?.ApplySettings();
						PushAppState();
						return;
					}
					break;
				case 3986967587u:
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edl())
					{
						if (m.Value.ValueKind == JsonValueKind.Number && m.Value.TryGetInt32(out var value8))
						{
							_settings.Settings.OverlayRefreshMs = Math.Clamp(value8, 100, 10000);
						}
						_settings.Save();
						_overlay?.ApplySettings();
						PushAppState();
						return;
					}
					break;
				}
			}
			else if (num <= 4057612259u)
			{
				if (num != 4050040695u)
				{
					if (num == 4057612259u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDl())
					{
						goto IL_4b93;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebM())
				{
					goto IL_4b85;
				}
			}
			else if (num != 4079731449u)
			{
				if (num != 4128819640u)
				{
					if (num == 4143729372u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgU())
					{
						OnTrafficBlock(m.Key, m.ValueBool);
						return;
					}
				}
				else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDI())
				{
					goto IL_4b93;
				}
			}
			else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecW())
			{
				goto IL_4ba0;
			}
		}
		else if (num <= 4208725202u)
		{
			if (num <= 4179041667u)
			{
				if (num != 4176348168u)
				{
					if (num == 4179041667u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCz())
					{
						if (m.Value.ValueKind == JsonValueKind.Number && m.Value.TryGetInt32(out var value9))
						{
							_settings.Settings.AlertSustainSec = Math.Clamp(value9, 3, 30);
							_settings.Save();
							PushAppState();
						}
						return;
					}
				}
			}
			else if (num != 4189278918u)
			{
				if (num == 4208725202u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDV())
				{
					string valueString4 = m.ValueString;
					bool flag6 = ((valueString4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBI() || valueString4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBi() || valueString4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()) ? true : false);
					_repRange = (flag6 ? m.ValueString : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBi());
					LoadReportAsync(force: true);
					return;
				}
			}
			else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCM())
			{
				goto IL_4b72;
			}
		}
		else if (num <= 4224928282u)
		{
			if (num != 4212957561u)
			{
				if (num == 4224928282u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecu())
				{
					goto IL_4ba0;
				}
			}
		}
		else if (num != 4240486018u)
		{
			if (num != 4271641068u)
			{
				if (num == 4293985424u && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDR())
				{
					goto IL_4b93;
				}
			}
			else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu())
			{
				goto IL_4b72;
			}
		}
		else if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDT())
		{
			goto IL_4b93;
		}
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edz() + m.Action + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		return;
		IL_4b72:
		OnGamingWebAction(m);
		PushAppState();
		return;
		IL_4b93:
		HandleRecorderAction(m);
		return;
		IL_4ba0:
		OnRgbWebAction(m);
		PushAppState();
		return;
		IL_4b85:
		_ = HandleAccountHubAsync(m);
		return;
		IL_4bb4:
		if (!CanEditOverlayColors(m.Key) || _overlayColorPreviewId != m.Key || !HudPalette.TryReadColors(m.Key, m.Value, out var colors))
		{
			return;
		}
		if (m.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edD())
		{
			if (_overlayColorPreviewId != m.Key)
			{
				return;
			}
			_overlayColorDraft = colors;
		}
		else
		{
			AgentSettings settings5 = _settings.Settings;
			if (settings5.OverlayColors == null)
			{
				Dictionary<string, Dictionary<string, string>> dictionary2 = (settings5.OverlayColors = new Dictionary<string, Dictionary<string, string>>());
			}
			_settings.Settings.OverlayColors[m.Key] = colors;
			_overlayColorDraft = null;
			_settings.Save();
			_overlay?.ApplySettings();
		}
		PushAppState();
	}

	private string? FindHotkeyConflict(uint mod, uint vk, string slot)
	{
		if (vk == 0)
		{
			return null;
		}
		string[] priority = HotkeyRules.Priority;
		foreach (string text in priority)
		{
			if (!(text == slot))
			{
				var (num, num2) = ReadHotkeySlot(text);
				if (num2 != 0 && num == mod && num2 == vk)
				{
					return HotkeyRules.Label(text);
				}
			}
		}
		return null;
	}

	private bool RejectIfHotkeyDuplicate(uint mod, uint vk, string slot)
	{
		string text = FindHotkeyConflict(mod, vk, slot);
		if (text == null)
		{
			return false;
		}
		ShowWebAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEa() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebg());
		return true;
	}

	private bool RejectIfHotkeyWithoutCtrlOrAlt(uint mod, uint vk)
	{
		if (vk == 0 || HotkeyRules.HasCtrlOrAlt(mod))
		{
			return false;
		}
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEb() + HotkeyRules.Text(mod, vk) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEC());
		ShowWebAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eED(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebg());
		return true;
	}

	private void WarnIfForeignHotkey(uint mod, uint vk)
	{
		string text = HotkeyRules.ForeignOwner(mod, vk);
		if (text != null)
		{
			ShowWebAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEE() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
		}
	}

	private void NormalizeHotkeys()
	{
		AgentSettings settings = _settings.Settings;
		RecPrefs recP = RecP;
		List<string> list = new List<string>();
		bool dirtyRec = false;
		bool dirtySet = false;
		if (settings.HotkeyDefaultsRev < 2)
		{
			(uint, uint) legacyRecorderDefault = HotkeyRules.LegacyRecorderDefault;
			if (settings.HotkeyDefaultsRev < 2 && recP.HkMod == legacyRecorderDefault.Item1 && recP.HkVk == legacyRecorderDefault.Item2)
			{
				(uint Mod, uint Vk) tuple = HotkeyRules.Default(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq());
				uint item = tuple.Mod;
				uint item2 = tuple.Vk;
				recP.HkMod = item;
				recP.HkVk = item2;
				recP.HkText = HotkeyRules.Text(item, item2);
				dirtyRec = true;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEF());
				defaultInterpolatedStringHandler.AppendFormatted(HotkeyRules.Text(legacyRecorderDefault.Item1, legacyRecorderDefault.Item2));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEf());
				defaultInterpolatedStringHandler.AppendFormatted(HotkeyRules.Text(item, item2));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjf());
				list.Add(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEG());
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEg());
				defaultInterpolatedStringHandler.AppendFormatted(HotkeyRules.Text(legacyRecorderDefault.Item1, legacyRecorderDefault.Item2));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
				defaultInterpolatedStringHandler.AppendFormatted(HotkeyRules.Text(item, item2));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEH());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			settings.HotkeyDefaultsRev = 2;
			dirtySet = true;
		}
		Dictionary<string, HotkeyRules.Binding> dictionary = new Dictionary<string, HotkeyRules.Binding>();
		string[] priority = HotkeyRules.Priority;
		foreach (string text in priority)
		{
			(uint Mod, uint Vk) tuple2 = ReadHotkeySlot(text);
			uint item3 = tuple2.Mod;
			uint item4 = tuple2.Vk;
			dictionary[text] = new HotkeyRules.Binding(item3, item4);
		}
		(Dictionary<string, HotkeyRules.Binding> Result, List<HotkeyRules.Repair> Repairs) tuple3 = HotkeyRules.Resolve(dictionary);
		var (dictionary2, _) = tuple3;
		foreach (HotkeyRules.Repair item6 in tuple3.Repairs)
		{
			HotkeyRules.Binding binding = dictionary2[item6.Slot];
			WriteHotkeySlot(item6.Slot, binding.Mod, binding.Vk, ref dirtyRec, ref dirtySet);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(26, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEh());
			defaultInterpolatedStringHandler2.AppendFormatted(item6.Slot);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEI());
			defaultInterpolatedStringHandler2.AppendFormatted(HotkeyRules.Text(item6.From.Mod, item6.From.Vk));
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
			LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear() + (item6.Disabled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEJ() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEi() + HotkeyRules.Text(binding.Mod, binding.Vk))));
			string item5;
			if (!item6.Disabled)
			{
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(53, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEj());
				defaultInterpolatedStringHandler2.AppendFormatted(HotkeyRules.Label(item6.Slot));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEK());
				defaultInterpolatedStringHandler2.AppendFormatted(HotkeyRules.Text(binding.Mod, binding.Vk));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd());
				item5 = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			else
			{
				item5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEj() + HotkeyRules.Label(item6.Slot) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEk();
			}
			list.Add(item5);
		}
		if (dirtyRec)
		{
			SaveRecPrefs();
		}
		if (dirtySet)
		{
			_settings.Save();
		}
		if (dirtySet)
		{
			_overlay?.RebindHotkey(settings.OverlayHotkeyMod, settings.OverlayHotkeyVk);
			_overlay?.RebindEditHotkey(settings.OverlayEditHotkeyMod, settings.OverlayEditHotkeyVk);
		}
		if (list.Count > 0)
		{
			ShowWebAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEL(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ(), list), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
		}
	}

	private (uint Mod, uint Vk) ReadHotkeySlot(string slot)
	{
		if (!(slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()))
		{
			if (!(slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz()))
			{
				if (!(slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()))
				{
					if (slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLs())
					{
						return (Mod: _settings.Settings.ScreenshotHotkeyMod, Vk: _settings.Settings.ScreenshotHotkeyVk);
					}
					return (Mod: RecP.BufHkMod, Vk: RecP.BufHkVk);
				}
				return (Mod: RecP.HkMod, Vk: RecP.HkVk);
			}
			return (Mod: _settings.Settings.OverlayEditHotkeyMod, Vk: _settings.Settings.OverlayEditHotkeyVk);
		}
		return (Mod: _settings.Settings.OverlayHotkeyMod, Vk: _settings.Settings.OverlayHotkeyVk);
	}

	private void WriteHotkeySlot(string slot, uint mod, uint vk, ref bool dirtyRec, ref bool dirtySet)
	{
		if (!(slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()))
		{
			if (!(slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz()))
			{
				if (!(slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()))
				{
					if (slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLs())
					{
						_settings.Settings.ScreenshotHotkeyMod = mod;
						_settings.Settings.ScreenshotHotkeyVk = vk;
						dirtySet = true;
					}
					else
					{
						RecP.BufHkMod = mod;
						RecP.BufHkVk = vk;
						RecP.BufHkText = HotkeyRules.Text(mod, vk);
						dirtyRec = true;
					}
				}
				else
				{
					RecP.HkMod = mod;
					RecP.HkVk = vk;
					RecP.HkText = HotkeyRules.Text(mod, vk);
					dirtyRec = true;
				}
			}
			else
			{
				_settings.Settings.OverlayEditHotkeyMod = mod;
				_settings.Settings.OverlayEditHotkeyVk = vk;
				dirtySet = true;
			}
		}
		else
		{
			_settings.Settings.OverlayHotkeyMod = mod;
			_settings.Settings.OverlayHotkeyVk = vk;
			dirtySet = true;
		}
	}

	private void ShowWebAlert(string title, string message, string tone = "danger")
	{
		_webModal = new
		{
			kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEl(),
			tone = tone,
			title = title,
			message = message
		};
	}

	private void SetGlobalHotkeysSuspended(bool suspended)
	{
		_hkCaptureActive = suspended;
		_overlay?.SetHotkeysSuspended(suspended);
		_recHotkeys?.SetSuspended(suspended);
		if (suspended)
		{
			if (_hkCaptureTimer == null)
			{
				_hkCaptureTimer = new System.Windows.Forms.Timer
				{
					Interval = 15000
				};
			}
			_hkCaptureTimer.Tick -= OnHkCaptureTimeout;
			_hkCaptureTimer.Tick += OnHkCaptureTimeout;
			_hkCaptureTimer.Stop();
			_hkCaptureTimer.Start();
		}
		else
		{
			_hkCaptureTimer?.Stop();
		}
	}

	private void OnHkCaptureTimeout(object? s, EventArgs e)
	{
		ReleaseHkCapture(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEM());
	}

	private void ReleaseHkCapture(string why)
	{
		if (_hkCaptureActive)
		{
			SetGlobalHotkeysSuspended(suspended: false);
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEm() + why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEN());
		}
	}

	internal void NavigateToTab(string tab)
	{
		if (!_appPageReady || _appWeb == null || !_appWeb.PostNav(tab))
		{
			_pendingNavTab = tab;
		}
	}

	private void FlushPendingNav()
	{
		string pendingNavTab = _pendingNavTab;
		if (pendingNavTab != null)
		{
			_pendingNavTab = null;
			_appWeb?.PostNav(pendingNavTab);
		}
	}

	private void OnAppTabSelected(string? tab)
	{
		_curWebTab = tab;
		if (tab != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq())
		{
			_camPrevCard = false;
			_camPrevModal = false;
		}
		WebcamSyncPreview();
		if (_hkCaptureActive)
		{
			SetGlobalHotkeysSuspended(suspended: false);
		}
		if (tab != null)
		{
			switch (tab.Length)
			{
			case 6:
				switch (tab[0])
				{
				case 'r':
					if (tab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edq())
					{
						LoadReportAsync(force: true);
						_ = LoadTrafficAsync();
						LoadTimeplayAsync(force: true);
					}
					break;
				case 'g':
					if (tab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX())
					{
						LoadAdvancedStateAsync();
						LoadNetAppsAsync();
					}
					break;
				case 'u':
					if (tab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rh())
					{
						MarkUpdateSeen();
					}
					break;
				}
				break;
			case 8:
				switch (tab[1])
				{
				case 'l':
					if (tab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEO())
					{
						LoadTimeplayAsync(force: true);
					}
					break;
				case 'e':
					if (tab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq())
					{
						EnsureRecorderInit();
					}
					break;
				}
				break;
			case 7:
				if (tab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEn())
				{
					_ = HandleAccountHubAsync(new GamingWebAction
					{
						Action = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebl()
					});
				}
				break;
			}
		}
		SyncOverlayPreview();
		PushAppState();
		if (tab == null || tab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGh() || ((tab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edq()) ? true : false))
		{
			_health.KickOverlaySensors(300);
			PushLive();
		}
	}

	internal void SyncOverlayPreview()
	{
		bool flag = base.Visible && base.WindowState != FormWindowState.Minimized;
		_overlay?.ShowPreview(flag && _curWebTab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl() && _settings.Settings.OverlayEnabled);
		RgbCoordinator.Shared?.OnTabShown(flag && _curWebTab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rZ());
	}

	private Dictionary<string, string> BuildGameIcons()
	{
		IReadOnlyCollection<string> readOnlyCollection = AppIconCacheService.Instance.AvailableKeys();
		IReadOnlyList<string> readOnlyList = _gameTracker.AllGameNames();
		int count = readOnlyList.Count;
		if (_gameIconMap != null && readOnlyCollection.Count == _gameIconMapIconCount && count == _gameIconMapGameCount)
		{
			return _gameIconMap;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (string item in readOnlyList)
		{
			foreach (string item2 in _gameTracker.ExesForGame(item))
			{
				string safe = SafeIconExe(item2);
				if (safe.Length >= 1)
				{
					string text = readOnlyCollection.FirstOrDefault((string k) => k.StartsWith(safe + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb(), StringComparison.OrdinalIgnoreCase)) ?? readOnlyCollection.FirstOrDefault((string k) => k.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNT() + safe, StringComparison.OrdinalIgnoreCase));
					if (text != null)
					{
						dictionary[item.ToLowerInvariant()] = text;
						break;
					}
				}
			}
		}
		_gameIconMap = dictionary;
		_gameIconMapIconCount = readOnlyCollection.Count;
		_gameIconMapGameCount = count;
		return dictionary;
	}

	private static string SafeIconExe(string exe)
	{
		return new string((exe ?? string.Empty).Where(delegate(char ch)
		{
			bool flag = char.IsAsciiLetterOrDigit(ch);
			if (!flag)
			{
				flag = ((ch == '-' || ch == '.' || ch == '_') ? true : false);
			}
			return flag;
		}).ToArray());
	}

	private string? DashboardGpuName()
	{
		string chip = GpuInfo.ShortChip(GpuInfo.PrimaryDescription);
		string? fullName = (GpuInfo.PrimaryDescription.Length > 0) ? CleanModel(GpuInfo.PrimaryDescription) : _appGpuName;
		return GpuBoardIdentity.Display(_settings.Settings.GpuBoardName, _settings.Settings.GpuBoardIdentity, GpuInfo.PrimaryPciId, chip, fullName);
	}

	private void StartLiveTimer()
	{
		if (_liveTimer == null)
		{
			_liveTimer = new System.Windows.Forms.Timer
			{
				Interval = 1000
			};
			_liveTimer.Tick += delegate
			{
				LiveTick();
			};
			_liveTimer.Start();
		}
		if (_psTimer == null)
		{
			_psTimer = new System.Windows.Forms.Timer
			{
				Interval = 3000
			};
			_psTimer.Tick += delegate
			{
				_ = RefreshPingStabAsync();
			};
			_psTimer.Start();
			_ = RefreshPingStabAsync();
		}
	}

	private void SetWebStill(bool still)
	{
		if (_webStill != still)
		{
			_webStill = still;
			_appWeb?.PushState(new { still });
		}
	}

	private static bool ForegroundIsAnotherProcess()
	{
		try
		{
			nint foregroundWindow = GetForegroundWindow();
			if (foregroundWindow == IntPtr.Zero)
			{
				return true;
			}
			GetWindowThreadProcessId(foregroundWindow, out var pid);
			return pid != 0 && pid != (uint)Environment.ProcessId;
		}
		catch
		{
			return false;
		}
	}

	private void LiveTick()
	{
		ReplayGameWatch();
		RearmRecHookIfDue();
		if (_appWeb == null)
		{
			return;
		}
		bool flag = _curWebTab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX();
		bool flag2 = _curWebTab != null;
		if (flag2)
		{
			string curWebTab = _curWebTab;
			flag2 = (!(curWebTab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGh()) && !(curWebTab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edq())) || 1 == 0;
		}
		if ((flag2 && !flag) || !base.Visible || base.WindowState == FormWindowState.Minimized)
		{
			return;
		}
		if (flag)
		{
			if (++_liveGamingTick % 3 == 0)
			{
				PushLive();
			}
		}
		else
		{
			_health.KickOverlaySensors(800);
			PushLive();
		}
	}

	private object BuildLive()
	{
		float ramTotalGb = _health.RamTotalGb;
		float? lastGpuTempC = _health.LastGpuTempC;
		float? lastGpuHotspotC = _health.LastGpuHotspotC;
		float? lastGpuVramTempC = _health.LastGpuVramTempC;
		float? lastGpuLoadPct = _health.LastGpuLoadPct;
		string gpuName = DashboardGpuName();
		float? lastCpuTempC = _health.LastCpuTempC;
		float? lastCpuLoadPct = _health.LastCpuLoadPct;
		string appCpuName = _appCpuName;
		float? lastRamUsedGb = _health.LastRamUsedGb;
		float? ramTotal = ((ramTotalGb > 0f) ? new float?(ramTotalGb) : null);
		double? num = _netSampler?.DownMbps;
		double? down;
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			down = Math.Round(valueOrDefault, 1);
		}
		else
		{
			down = null;
		}
		num = _netSampler?.UpMbps;
		double? up;
		if (num.HasValue)
		{
			double valueOrDefault2 = num.GetValueOrDefault();
			up = Math.Round(valueOrDefault2, 1);
		}
		else
		{
			up = null;
		}
		return new
		{
			gpuTemp = lastGpuTempC,
			gpuHotspot = lastGpuHotspotC,
			gpuVramTemp = lastGpuVramTempC,
			gpuLoad = lastGpuLoadPct,
			gpuName = gpuName,
			cpuTemp = lastCpuTempC,
			cpuLoad = lastCpuLoadPct,
			cpuName = appCpuName,
			ramUsed = lastRamUsedGb,
			ramTotal = ramTotal,
			net = new { down, up }
		};
	}

	private void PushLive()
	{
		_appWeb?.PushState(new
		{
			live = BuildLive()
		});
	}

	private static string CleanModel(string? s)
	{
		if (string.IsNullOrWhiteSpace(s))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		s = s.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), StringComparison.OrdinalIgnoreCase).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), StringComparison.OrdinalIgnoreCase).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), StringComparison.OrdinalIgnoreCase);
		return Regex.Replace(s, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET()).Trim();
	}

	private static string RelAlertWhen()
	{
		DateTime? lastHealthAlertAtUtc = RuntimeStatus.LastHealthAlertAtUtc;
		if (lastHealthAlertAtUtc.HasValue)
		{
			return RelWhen(lastHealthAlertAtUtc.GetValueOrDefault());
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	private static string RelWhen(DateTime atUtc)
	{
		int num = (int)Math.Max(0.0, (DateTime.UtcNow - atUtc).TotalMinutes);
		if (num < 1)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEQ();
		}
		if (num < 60)
		{
			return Fa(num.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEq();
		}
		int num2 = num / 60;
		if (num2 < 24)
		{
			return Fa(num2.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtJ();
		}
		return Fa((num2 / 24).ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtK();
	}

	private static string GbText(int gb)
	{
		if (gb < 1024)
		{
			return gb + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkP();
		}
		return ((double)gb / 1024.0).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eER();
	}

	private static string AlertLogText(AlertLogItem a)
	{
		string text = Fa(Math.Round(a.Value).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()));
		string type = a.Type;
		if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St()))
		{
			if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU()))
			{
				if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Su()))
				{
					if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SV()))
					{
						if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()))
						{
							if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sv())
							{
								return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEU() + ((a.Drive.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEu() + a.Drive) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEV() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEv();
							}
							return a.Type;
						}
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEt() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SZ();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SY() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eES();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eET() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eES();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEs() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eES();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEr() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eES();
	}

	private object BuildMonState()
	{
		AgentSettings s = _settings.Settings;
		object[] drives = ((IEnumerable<HealthMonitorService.DriveUsage>)_health.Drives).Select((Func<HealthMonitorService.DriveUsage, object>)delegate(HealthMonitorService.DriveUsage d)
		{
			DiskAlertRule diskAlertRule = s.DiskAlerts.FirstOrDefault((DiskAlertRule r) => string.Equals(r.Drive, d.Letter, StringComparison.OrdinalIgnoreCase));
			return new
			{
				d = d.Letter,
				used = d.UsedPct,
				thr = (diskAlertRule?.ThresholdPct ?? 90),
				on = (diskAlertRule?.Enabled ?? false),
				size = GbText(d.TotalGb)
			};
		}).ToArray();
		DateTime result;
		object[] log = s.AlertLog.Take(3).Select((Func<AlertLogItem, object>)((AlertLogItem a) => new
		{
			t = AlertLogText(a),
			w = (DateTime.TryParse(a.AtUtc, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out result) ? RelWhen(result) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
			crit = (a.Severity == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sb())
		})).ToArray();
		var gpuSensors = new[]
		{
			new
			{
				k = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji(),
				cap = Cap(_health.GpuEdgeAvailable),
				on = s.AlertGpuOn
			},
			new
			{
				k = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edS(),
				cap = Cap(_health.GpuHotspotAvailable),
				on = s.AlertGpuHotspotOn
			},
			new
			{
				k = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eds(),
				cap = Cap(_health.GpuVramAvailable),
				on = s.AlertGpuVramOn
			}
		};
		return new
		{
			sust = Math.Clamp(s.AlertSustainSec, 3, 30),
			cd = Math.Max(1, _health.Settings.CooldownMinutes),
			on = new
			{
				gpu = s.AlertGpuOn,
				gpuhot = s.AlertGpuHotspotOn,
				gpuvram = s.AlertGpuVramOn,
				cpu = s.AlertCpuOn,
				ram = s.AlertRamOn
			},
			gpuSensors = gpuSensors,
			notify = s.AlertWindowsNotifyOn,
			drives = drives,
			log = log
		};
		string Cap(bool available)
		{
			if (_health.GpuSensorsProbed)
			{
				if (!available)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pm();
		}
	}

	private void SetDiskRule(string? letter, int? thresholdPct, bool? enabled)
	{
		string letter2 = letter;
		if (!string.IsNullOrWhiteSpace(letter2))
		{
			List<DiskAlertRule> diskAlerts = _settings.Settings.DiskAlerts;
			DiskAlertRule diskAlertRule = diskAlerts.FirstOrDefault((DiskAlertRule r) => string.Equals(r.Drive, letter2, StringComparison.OrdinalIgnoreCase));
			if (diskAlertRule == null)
			{
				diskAlertRule = new DiskAlertRule
				{
					Drive = letter2,
					ThresholdPct = 90,
					Enabled = false
				};
				diskAlerts.Add(diskAlertRule);
			}
			if (thresholdPct.HasValue)
			{
				int valueOrDefault = thresholdPct.GetValueOrDefault();
				diskAlertRule.ThresholdPct = Math.Clamp(valueOrDefault, 50, 99);
			}
			if (enabled.HasValue)
			{
				bool valueOrDefault2 = enabled.GetValueOrDefault();
				diskAlertRule.Enabled = valueOrDefault2;
			}
			_settings.Save();
		}
	}

	private async void OnAlertTest()
	{
		if (_alertTestBusy)
		{
			return;
		}
		_alertTestBusy = true;
		try
		{
			var (message, tone) = await _health.SendTestAlertAsync() switch
			{
				TestAlertOutcome.Sent => (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebH()), 
				TestAlertOutcome.NotPaired => (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sE()), 
				TestAlertOutcome.ServiceOff => (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sE()), 
				_ => (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebg()), 
			};
			ShowWebAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvl(), message, tone);
			PushAppState();
		}
		finally
		{
			_alertTestBusy = false;
		}
	}

	private static long? StampAgeSeconds(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return null;
		}
		if (!DateTime.TryParse(raw, null, DateTimeStyles.RoundtripKind, out var result))
		{
			return null;
		}
		long num = (long)(DateTime.UtcNow - result.ToUniversalTime()).TotalSeconds;
		return (num < 0) ? 0 : num;
	}

	private static bool ConnectionLooksAlive(AgentSettings s)
	{
		long? num = StampAgeSeconds(s.LastSuccessfulConnectionUtc);
		if (num.HasValue)
		{
			return num.GetValueOrDefault() <= 720;
		}
		return true;
	}

	internal bool TelegramLooksAlive()
	{
		AgentSettings settings = _settings.Settings;
		if (TelegramBotService.IsConfigured(settings))
		{
			return TelegramBotService.ActiveChatIdOf(settings).Length > 0;
		}
		return false;
	}

	internal static bool StampIsFresh(string? raw)
	{
		long? num = StampAgeSeconds(raw);
		if (num.HasValue)
		{
			return num.GetValueOrDefault() <= 720;
		}
		return false;
	}

	private string BuildIrState()
	{
		if (!RuntimeStatus.AccountLoggedIn)
		{
			if (!DeviceTokenStore.Exists() && !_settings.Settings.AccountEverLoggedIn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDS();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEW();
		}
		if (StampIsFresh(_settings.Settings.LastSuccessfulConnectionUtc))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		}
		if (RuntimeStatus.AccountFailStreak >= 4)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEw();
	}

	private (string Tg, string? Why) BuildTgState()
	{
		AgentSettings settings = _settings.Settings;
		if (!TelegramBotService.IsConfigured(settings))
		{
			return (Tg: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), Why: TgWhyNotConfigured());
		}
		if (TelegramBotService.ActiveChatIdOf(settings).Length <= 0)
		{
			return (Tg: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), Why: TgWhyNotBound());
		}
		if (!TelegramLooksAlive())
		{
			return (Tg: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), Why: TgWhyNotBound());
		}
		return (Tg: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH(), Why: null);
	}

	private static string TgWhyNotConfigured()
	{
		if (!UiLang.IsEn)
		{
			return "ربات هنوز تنظیم نشده است.";
		}
		return "The bot is not configured yet.";
	}

	private static string TgWhyNotBound()
	{
		if (!UiLang.IsEn)
		{
			return "ربات در حال اجراست اما این چت هنوز وصل نیست.";
		}
		return "The bot is running, but this chat is not connected yet.";
	}

	private string? IrAgoFa()
	{
		DateTime? dateTime = UtcStamp.Parse(_settings.Settings.LastSuccessfulConnectionUtc);
		if (dateTime.HasValue)
		{
			return RelWhen(dateTime.GetValueOrDefault());
		}
		return null;
	}

	private Dictionary<string, object[]> BuildBannerSlots(bool on)
	{
		Dictionary<string, object[]> dictionary = new Dictionary<string, object[]>(BannerSlotKeys.Length, StringComparer.Ordinal);
		if (!on)
		{
			return dictionary;
		}
		try
		{
			IReadOnlyDictionary<string, IReadOnlyList<BannerEntry>> readOnlyDictionary = BannerCacheService.Instance.ReadySlots();
			string[] bannerSlotKeys = BannerSlotKeys;
			foreach (string key in bannerSlotKeys)
			{
				if (!readOnlyDictionary.TryGetValue(key, out var value) || value == null)
				{
					continue;
				}
				List<object> list = new List<object>(4);
				foreach (BannerEntry item in value.OrderBy((BannerEntry x) => x.Id))
				{
					if (item.Id > 0 && !string.IsNullOrWhiteSpace(item.FileName))
					{
						list.Add(new
						{
							id = item.Id,
							file = item.FileName,
							w = item.W,
							h = item.H,
							weight = ((item.Weight <= 0) ? 1 : item.Weight),
							clickable = !string.IsNullOrWhiteSpace(item.Href)
						});
					}
				}
				if (list.Count > 0)
				{
					dictionary[key] = list.ToArray();
				}
			}
		}
		catch (Exception ex)
		{
			if (!_bannerPoolFailLogged)
			{
				_bannerPoolFailLogged = true;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEx() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEY());
			}
			dictionary.Clear();
		}
		return dictionary;
	}

	private void OpenInfoUrl(string? url)
	{
		if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url, UriKind.Absolute, out Uri result) || result.Scheme != Uri.UriSchemeHttps)
		{
			return;	// https-only, absolute; anything else is refused
		}
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = result.AbsoluteUri,
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			LogService.Warn("info: open url failed " + ex.GetType().Name + " " + ex.Message);
		}
	}

	private void OnBannerClick(int id, string? slot)
	{
		if (id <= 0)
		{
			return;
		}
		string href;
		try
		{
			if (!BannerCacheService.Instance.TryGetHref(id, out href))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEy());
				defaultInterpolatedStringHandler.AppendFormatted(id);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEZ());
				defaultInterpolatedStringHandler.AppendFormatted(slot);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return;
			}
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEz() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return;
		}
		ReportBannerStat(click: true, id);
		if (string.IsNullOrWhiteSpace(href))
		{
			return;
		}
		if (!Uri.TryCreate(href, UriKind.Absolute, out Uri result) || (result.Scheme != Uri.UriSchemeHttp && result.Scheme != Uri.UriSchemeHttps))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(49, 3);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeA());
			defaultInterpolatedStringHandler2.AppendFormatted(id);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eea());
			defaultInterpolatedStringHandler2.AppendFormatted(slot);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeB());
			defaultInterpolatedStringHandler2.AppendFormatted(href);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = result.AbsoluteUri,
				UseShellExecute = true
			});
		}
		catch (Exception ex2)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeb() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	private static void ReportBannerStat(bool click, int id)
	{
		Task.Run(delegate
		{
			try
			{
				if (click)
				{
					BannerCacheService.Instance.RecordClick(id);
				}
				else
				{
					BannerCacheService.Instance.RecordImpression(id);
				}
			}
			catch (Exception ex)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUU() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
		});
	}

	private static void ReportSlotView(string slot)
	{
		Task.Run(delegate
		{
			try
			{
				BannerCacheService.Instance.RecordSlotView(slot);
			}
			catch (Exception ex)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUu() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
		});
	}

	private void PrepareRtss()
	{
		Task.Run(async delegate
		{
			try
			{
				string text = await RtssSetup.PrepareAsync(launch: true).ConfigureAwait(continueOnCapturedContext: false);
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjA() + text);
			}
			catch (Exception ex)
			{
				LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gja(), ex);
			}
		}).ContinueWith(delegate
		{
			try
			{
				if (!base.IsDisposed)
				{
					BeginInvoke(PushAppState);
				}
			}
			catch
			{
			}
		});
	}

	private void PushAppState()
	{
		if (_appWeb != null)
		{
			EnsureTelegramUiWired();
			AccountHubTick();
			AgentSettings settings = _settings.Settings;
			(string Tg, string? Why) tuple = BuildTgState();
			object accountHubState = _accountHubState;
			bool accountHubBusy = _accountHubBusy;
			string accountHubError = _accountHubError;
			object accountHubResult = _accountHubResult;
			object obj = ScanLockForWeb();
			object webModal = _webModal;
			bool flag2 = (RuntimeStatus.AccountLoggedIn ? ConnectionLooksAlive(settings) : TelegramLooksAlive());
			string text = (RuntimeStatus.AccountLoggedIn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddz());
			string text2 = BuildIrState();
			string text3 = IrAgoFa();
			string item = tuple.Tg;
			string item2 = tuple.Why;
			string text4 = ((settings.TelegramChatId.Length > 0) ? settings.TelegramChatId : ((settings.TelegramId > 0) ? settings.TelegramId.ToString() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr()));
			string text5 = (string.IsNullOrWhiteSpace(settings.LastSuccessfulConnectionUtc) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : ToShamsiDisplay(settings.LastSuccessfulConnectionUtc));
			string text6 = (string.IsNullOrEmpty(RuntimeStatus.ActiveGameName) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : RuntimeStatus.ActiveGameName);
			var anon = (string.IsNullOrWhiteSpace(RuntimeStatus.LastHealthAlertDisplay) ? null : new
			{
				text = RuntimeStatus.LastHealthAlertDisplay,
				when = RelAlertWhen()
			});
			Dictionary<string, object[]> dictionary = BuildBannerSlots(false);
			object[] appSpecs = _appSpecs;
			object[] appSessions = _appSessions;
			object[] appGames = _appGames;
			string tpRange = _tpRange;
			object[] appTpDevices = _appTpDevices;
			string tpScope = _tpScope;
			bool appTpLocalOnly = _appTpLocalOnly;
			TimeplayDailySummary.Snapshot snapshot = ((_curWebTab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEO() || _curWebTab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edq()) ? GetTimeplayDaily() : null);
			object[] appRepDevices = _appRepDevices;
			string repScope = _repScope;
			bool appRepLocalOnly = _appRepLocalOnly;
			bool flag6 = _health.Settings.FpsEnabled == 1;
			object[] array2 = ((IEnumerable<LocalPowerItem>)_pwQueue).Select((Func<LocalPowerItem, object>)delegate(LocalPowerItem localPowerItem)
			{
				string id2 = localPowerItem.Id;
				return new
				{
					id = id2,
					op = localPowerItem.Op switch
					{
						0 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efc(), 
						2 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu(), 
						3 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfD(), 
						_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ(), 
					},
					target = localPowerItem.Target,
					immediate = localPowerItem.Immediate,
					when = PowerWhen(localPowerItem)
				};
			}).ToArray();
			int pwDropped = _pwDropped;
			object obj4 = BuildSysc();
			string text10 = ((settings.HwOptScope == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drI()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edp() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX());
			bool? networkControlAvailable = RuntimeStatus.NetworkControlAvailable;
			List<string> list = settings.HiddenMenuItems ?? new List<string>();
			bool autoStartEnabled = settings.AutoStartEnabled;
			bool trayNotificationsEnabled = settings.TrayNotificationsEnabled;
			int uiZoomPct = settings.UiZoomPct;
			int num5 = ((uiZoomPct >= 50 && uiZoomPct <= 200) ? settings.UiZoomPct : 100);
			int num6 = MaxZoomPctForScreen();
			string text11 = UiThemes.Normalize(settings.UiTheme);
			string id = StoreEdition.Id;
			string code = UiLang.Code;
			string edition = InstallationIdentity.Current.Edition;
			string text12 = settings.OverlayHotkeyText();
			string text13 = settings.OverlayEditHotkeyText();
			string text14 = HotkeyRules.Text(settings.ScreenshotHotkeyMod, settings.ScreenshotHotkeyVk);
			bool flag7 = HotkeyRules.NeedsCtrlOrAlt(settings.OverlayHotkeyMod, settings.OverlayHotkeyVk);
			bool flag8 = HotkeyRules.NeedsCtrlOrAlt(settings.OverlayEditHotkeyMod, settings.OverlayEditHotkeyVk);
			bool flag9 = HotkeyRules.NeedsCtrlOrAlt(settings.ScreenshotHotkeyMod, settings.ScreenshotHotkeyVk);
			string repRange = _repRange;
			var anon2 = new
			{
				gpu = (_stGpu?.Value ?? 83),
				cpu = (_stCpu?.Value ?? 90),
				ram = (_stRam?.Value ?? 90),
				disk = (_stDisk?.Value ?? 90),
				gpuhot = settings.AlertGpuHotspotC,
				gpuvram = settings.AlertGpuVramC
			};
			object obj5 = BuildMonState();
			object obj6 = BuildTrafficState();
			Dictionary<string, string> dictionary2 = BuildGameIcons();
			object obj7 = BuildRecorderState();
			object bugImageInfo = _bugImageInfo;
			bool bugSending = _bugSending;
			var anon4 = ((_bugResultId > 0) ? new
			{
				ok = _bugResultOk,
				msg = _bugResultMsg,
				id = _bugResultId
			} : null);
			object obj8 = BuildUpdateState();
			string version = AppInfo.Version;
			bool overlayIntroSeen = settings.OverlayIntroSeen;
			RgbWebStateDto rgbWebStateDto = BuildRgbWebState();
			bool overlayEnabled = settings.OverlayEnabled;
			object obj9 = accountHubState;
			bool flag10 = accountHubBusy;
			string text16 = accountHubError;
			object obj10 = accountHubResult;
			object obj12 = obj;
			object obj13 = webModal;
			bool flag11 = flag2;
			string text17 = text;
			string text18 = text2;
			string text19 = text3;
			string text20 = item;
			string text21 = item2;
			string text22 = text4;
			string text23 = text5;
			string text24 = text6;
			var anon5 = anon;
			object[] array4 = appSpecs;
			object[] array5 = appSessions;
			object[] array6 = appGames;
			string text30 = tpRange;
			object[] array7 = appTpDevices;
			string text31 = tpScope;
			bool flag15 = appTpLocalOnly;
			TimeplayDailySummary.Snapshot snapshot2 = snapshot;
			object[] array8 = appRepDevices;
			string text32 = repScope;
			bool flag16 = appRepLocalOnly;
			bool flag17 = flag6;
			object[] array9 = array2;
			int num12 = pwDropped;
			object obj16 = obj4;
			string text33 = text10;
			bool? flag18 = networkControlAvailable;
			List<string> list2 = list;
			bool flag19 = autoStartEnabled;
			bool flag20 = trayNotificationsEnabled;
			int num13 = num5;
			int num14 = num6;
			string text34 = text11;
			string text35 = id;
			string text36 = code;
			string text37 = edition;
			string text38 = text12;
			string text39 = text13;
			string text40 = text14;
			bool flag21 = flag7;
			bool flag22 = flag8;
			bool flag23 = flag9;
			string text41 = repRange;
			var anon6 = anon2;
			object obj17 = obj5;
			object obj18 = obj6;
			Dictionary<string, string> dictionary4 = dictionary2;
			object obj19 = obj7;
			object obj24 = bugImageInfo;
			bool flag29 = bugSending;
			var anon8 = anon4;
			object obj25 = obj8;
			string text46 = version;
			bool flag30 = overlayIntroSeen;
			RgbWebStateDto rgbWebStateDto2 = rgbWebStateDto;
			bool flag31 = overlayEnabled;
			object obj26 = ((settings.OverlayMode >= 0) ? settings.OverlayMode : (settings.OverlayEnabled ? 1 : 0)) switch
			{
				2 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edp(), 
				1 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), 
				_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), 
			};
			string text47 = ((settings.OverlaySize == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edU() : ((settings.OverlaySize == 2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeD()));
			object account = obj9;
			bool accountBusy = flag10;
			string accountError = text16;
			object accountResult = obj10;
			object scan = obj12;
			object modal = obj13;
			bool connected = flag11;
			string acct = text17;
			string ir = text18;
			string irAgo = text19;
			string tg = text20;
			string tgWhy = text21;
			string telegramId = text22;
			string lastConn = text23;
			string activeGame = text24;
			var lastAlert = anon5;
			object[] specs = array4;
			object[] sessions = array5;
			object[] games = array6;
			string period = text30;
			object[] tpDevices = array7;
			string tpScope2 = text31;
			bool tpLocalOnly = flag15;
			TimeplayDailySummary.Snapshot tpDaily = snapshot2;
			object[] repDevices = array8;
			string repScope2 = text32;
			bool repLocalOnly = flag16;
			bool fpsOn = flag17;
			object[] powerQueue = array9;
			int powerDropped = num12;
			object sysc = obj16;
			string hwScope = text33;
			bool? netAvailable = flag18;
			List<string> hiddenMenuItems = list2;
			bool autoStart = flag19;
			bool notify = flag20;
			int uiZoom = num13;
			int uiZoomMax = num14;
			string theme = text34;
			string storeEdition = text35;
			string lang = text36;
			string edition2 = text37;
			string hotkeyText = text38;
			string editHotkeyText = text39;
			string shotHotkeyText = text40;
			bool hotkeyWeak = flag21;
			bool editHotkeyWeak = flag22;
			bool shotHotkeyWeak = flag23;
			string repRange2 = text41;
			var thr = anon6;
			object mon = obj17;
			object traffic = obj18;
			Dictionary<string, string> gameIcons = dictionary4;
			object recorder = obj19;
			object bugImage = obj24;
			bool bugSending2 = flag29;
			var bugResult = anon8;
			object upd = obj25;
			string appVersion = text46;
			bool overlayIntroSeen2 = flag30;
			RgbWebStateDto rgb = rgbWebStateDto2;
			bool on = flag31;
			string mode = (string)obj26;
			string size = text47;
			int overlayOpacity = settings.OverlayOpacity;
			int overlayContentOpacity = settings.OverlayContentOpacity;
			bool overlayGraphLine = settings.OverlayGraphLine;
			int overlayRefreshMs = settings.OverlayRefreshMs;
			int overlayLayoutStyle = settings.OverlayLayoutStyle;
			bool overlayCustomMode = settings.OverlayCustomMode;
			string pos = ((settings.OverlayCorner == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtX() : ((settings.OverlayCorner == 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwa() : ((settings.OverlayCorner == 2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwC() : ((settings.OverlayCorner == 4) ? "tc" : ((settings.OverlayCorner == 5) ? "bc" : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etx())))));
			var state2 = new
			{
				account = account,
				accountBusy = accountBusy,
				accountError = accountError,
				accountResult = accountResult,
				scan = scan,
				modal = modal,
				connected = connected,
				acct = acct,
				ir = ir,
				irAgo = irAgo,
				tg = tg,
				tgWhy = tgWhy,
				telegramId = telegramId,
				lastConn = lastConn,
				activeGame = activeGame,
				lastAlert = lastAlert,
				specs = specs,
				sessions = sessions,
				games = games,
				period = period,
				tpDevices = tpDevices,
				tpScope = tpScope2,
				tpLocalOnly = tpLocalOnly,
				tpDaily = tpDaily,
				repDevices = repDevices,
				repScope = repScope2,
				repLocalOnly = repLocalOnly,
				fpsOn = fpsOn,
				powerQueue = powerQueue,
				powerDropped = powerDropped,
				sysc = sysc,
				hwScope = hwScope,
				netAvailable = netAvailable,
				hiddenMenuItems = hiddenMenuItems,
				autoStart = autoStart,
				tgBotSet = TelegramBotService.IsConfigured(_settings.Settings),
				tgChatId = (_settings.Settings.TelegramChatId ?? string.Empty),
				tgBoundChat = TelegramBotService.ActiveChatIdOf(_settings.Settings),
				tgMode = (TelegramBotService.OfficialMode(_settings.Settings) ? "official" : "custom"),
				tgStatus = TelegramBotService.LastStatus,
				tgBotName = TgActiveBotName(),
				tgBotHandle = TelegramBotService.BotUsername,
				tgQr = BuildTgQrState(),
				tgBackend = (TelegramBotService.OfficialMode(_settings.Settings) ? TelegramBotService.OfficialBackendOf(_settings.Settings) : string.Empty),
				tgProxyMode = (_settings.Settings.TelegramProxyMode ?? "system"),
				tgProxyHost = (_settings.Settings.TelegramProxyHost ?? string.Empty),
				tgProxyPort = _settings.Settings.TelegramProxyPort,
				tgProxyUser = (_settings.Settings.TelegramProxyUser ?? string.Empty),
				tgProxyPassSet = (_settings.Settings.TelegramProxyPass ?? string.Empty).Length > 0,
				tgProxySecretSet = (_settings.Settings.TelegramProxySecret ?? string.Empty).Length > 0,
				tgProxyActive = TelegramBotService.Proxy.Describe(),
				tgPing = BuildTgPingState(),
				notify = notify,
				uiZoom = uiZoom,
				uiZoomMax = uiZoomMax,
				theme = theme,
				storeEdition = storeEdition,
				lang = lang,
				edition = edition2,
				hotkeyText = hotkeyText,
				editHotkeyText = editHotkeyText,
				shotHotkeyText = shotHotkeyText,
				hotkeyWeak = hotkeyWeak,
				editHotkeyWeak = editHotkeyWeak,
				shotHotkeyWeak = shotHotkeyWeak,
				repRange = repRange2,
				thr = thr,
				mon = mon,
				traffic = traffic,
				gameIcons = gameIcons,
				recorder = recorder,
				bugImage = bugImage,
				bugSending = bugSending2,
				bugResult = bugResult,
				upd = upd,
				appVersion = appVersion,
				overlayIntroSeen = overlayIntroSeen2,
				rgb = rgb,
				overlay = new
				{
					on = on,
					mode = mode,
					size = size,
					opacity = overlayOpacity,
					opacityFg = overlayContentOpacity,
					graphLine = overlayGraphLine,
					refreshMs = overlayRefreshMs,
					layoutStyle = overlayLayoutStyle,
					customMode = overlayCustomMode,
					pos = pos,
					preset = HudPalette.ForEdition(settings.OverlayPreset, settings.UiTheme).Id,
					presets = HudPalette.WebListForEdition(settings.UiTheme),
					colors = settings.OverlayColors,
					colorDefaults = HudPalette.WebColorDefaults,
					colorPalettes = HudPalette.WebColorPalettes,
					colorPreview = BuildOverlayColorPreview(),
					names = settings.OverlayShowGroupNames,
					alarm = settings.OverlayTempAlarm,
					shadow = settings.OverlayTextShadow,
					rtss = settings.OverlayRtss,
					rtssSt = (_overlay?.RtssStateText ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eed()),
					rtssGame = (_overlay?.RtssGameExe ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
					arr = HudArrange.WebState(settings),
					editMode = (_overlay?.EditModeOn ?? false),
					editLeft = (_overlay?.EditCountdown ?? 0),
					m = new
					{
						clock = settings.OverlayShowClock,
						session = settings.OverlayShowSession,
						fps = settings.OverlayShowFps,
						frame = settings.OverlayShowFrameTime,
						gpuClock = settings.OverlayShowGpuClock,
						gpuMemClock = settings.OverlayShowGpuMemClock,
						gpuHotspot = settings.OverlayShowGpuHotspot,
						gpuFanRpm = settings.OverlayShowGpuFanRpm,
						vramTemp = settings.OverlayShowVramTemp,
						gpuLoad = settings.OverlayShowGpuLoad,
						vram = settings.OverlayShowVram,
						gpuFan = settings.OverlayShowGpuFan,
						cpuLoad = settings.OverlayShowCpuLoad,
						gpuPower = settings.OverlayShowGpuPower,
						gpuVolt = settings.OverlayShowGpuVolt,
						cpuPower = settings.OverlayShowCpuPower,
						cpuClock = settings.OverlayShowCpuClock,
						ram = settings.OverlayShowRam,
						netDown = settings.OverlayShowNetDown,
						netUp = settings.OverlayShowNetUp,
						low1 = settings.OverlayShowLow1,
						gpu = settings.OverlayShowGpuTemp,
						cpu = settings.OverlayShowCpuTemp,
						spark = settings.OverlayShowSparkline
					}
				}
			};
			_appWeb.PushState(state2);
		}
	}

	private void OnBugPickImage()
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = UiLang.T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeE()),
			Filter = UiLang.Filter(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eee())
		};
		if (openFileDialog.ShowDialog(this) != DialogResult.OK)
		{
			return;
		}
		string fileName = openFileDialog.FileName;
		if (!File.Exists(fileName))
		{
			return;
		}
		FileInfo fileInfo = new FileInfo(fileName);
		if (fileInfo.Length > 26214400)
		{
			GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eef(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			return;
		}
		string thumb = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		try
		{
			thumb = MakeThumbnailDataUri(fileName);
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeG(), ex);
		}
		_bugImagePath = fileName;
		_bugImageInfo = new
		{
			name = fileInfo.Name,
			sizeKb = (int)Math.Max(1.0, Math.Round((double)fileInfo.Length / 1024.0)),
			thumb = thumb
		};
		PushAppState();
	}

	private static string MakeThumbnailDataUri(string path)
	{
		using Image image = Image.FromFile(path);
		double num = Math.Min(1.0, 128.0 / (double)Math.Max(image.Width, image.Height));
		int width = Math.Max(1, (int)Math.Round((double)image.Width * num));
		int height = Math.Max(1, (int)Math.Round((double)image.Height * num));
		using Bitmap bitmap = new Bitmap(width, height);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.DrawImage(image, 0, 0, width, height);
		}
		ImageCodecInfo encoder = ImageCodecInfo.GetImageEncoders().First((ImageCodecInfo c) => c.FormatID == ImageFormat.Jpeg.Guid);
		using EncoderParameters encoderParameters = new EncoderParameters(1);
		encoderParameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 72L);
		using MemoryStream memoryStream = new MemoryStream();
		bitmap.Save(memoryStream, encoder, encoderParameters);
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewy() + Convert.ToBase64String(memoryStream.ToArray());
	}

	private void OnBugClearImage()
	{
		_bugImagePath = null;
		_bugImageInfo = null;
		PushAppState();
	}

	private void OnBugSubmit(JsonElement value)
	{
		if (_bugSending)
		{
			return;
		}
		JsonElement value2;
		string text = ((value.ValueKind == JsonValueKind.Object && value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cEs(), out value2) && value2.ValueKind == JsonValueKind.String) ? (value2.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		text = text.Trim();
		JsonElement value3;
		string category = ((value.ValueKind == JsonValueKind.Object && value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiq(), out value3) && value3.ValueKind == JsonValueKind.String) ? (value3.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		_ = _settings.Settings;
		(string Uuid, string Token)? acct = LogAlertService.AccountIdentity();
		if (!acct.HasValue)
		{
			SetBugResult(ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeg());
			return;
		}
		string imagePath = _bugImagePath;
		if (text.Length == 0 && string.IsNullOrEmpty(imagePath))
		{
			SetBugResult(ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeH());
			return;
		}
		_bugSending = true;
		PushAppState();
		Task.Run(async delegate
		{
			bool ok = false;
			string text2;
			try
			{
				string imageB64 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				string imageName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
				{
					try
					{
						imageB64 = EncodeImageToJpegBase64(imagePath);
						imageName = Path.GetFileNameWithoutExtension(imagePath) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSP();
					}
					catch (Exception ex)
					{
						LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjj(), ex);
						imageB64 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					}
				}
				if (imageB64.Length > 8388608)
				{
					text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjK();
				}
				else
				{
					(string Name, byte[] Bytes)? hwSection = null;
					try
					{
						string text3 = await HardwareReport.BuildAsync(_health, _gameTracker, _fanCurve, withGpuJournal: true).ConfigureAwait(continueOnCapturedContext: false);
						if (!string.IsNullOrWhiteSpace(text3))
						{
							hwSection = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zj(), Encoding.UTF8.GetBytes(text3));
						}
					}
					catch (Exception ex2)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjk() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					}
					string text4 = (await Task.Run(() => LogAlertService.BuildLogPackageBase64(hwSection)).ConfigureAwait(continueOnCapturedContext: false)) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjL());
					defaultInterpolatedStringHandler.AppendFormatted(text.Length);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjl());
					defaultInterpolatedStringHandler.AppendFormatted((imageB64.Length > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjM());
					defaultInterpolatedStringHandler.AppendFormatted((text4.Length > 0) ? (text4.Length + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjm()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					ApiResult<SimpleResponse> apiResult = await _accountApi.BugReportAsync(new BugReportRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zt(), acct.Value.Uuid, acct.Value.Token, AppInfo.Version, text, imageB64, imageName, category, text4));
					if (!apiResult.TransportOk)
					{
						text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjN();
					}
					else
					{
						SimpleResponse data = apiResult.Data;
						if (data != null && data.Ok)
						{
							ok = true;
							text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjn();
						}
						else
						{
							text2 = (string.IsNullOrWhiteSpace(apiResult.Data?.Message) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjO() : apiResult.Data.Message);
						}
					}
				}
			}
			catch (Exception ex3)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjo(), ex3);
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjO();
			}
			bool okFinal = ok;
			string msgFinal = text2;
			try
			{
				if (!base.IsDisposed)
				{
					BeginInvoke(delegate
					{
						_bugSending = false;
						if (okFinal)
						{
							_bugImagePath = null;
							_bugImageInfo = null;
						}
						SetBugResult(okFinal, msgFinal);
					});
				}
			}
			catch
			{
			}
		});
	}

	private void SetBugResult(bool ok, string msg)
	{
		_bugResultOk = ok;
		_bugResultMsg = msg;
		_bugResultId++;
		PushAppState();
	}

	private static string FriendlyError(string? serverMessage)
	{
		if (!string.IsNullOrWhiteSpace(serverMessage))
		{
			return serverMessage;
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMv();
	}

	private static string EncodeImageToJpegBase64(string path)
	{
		using Image image = Image.FromFile(path);
		double num = Math.Min(1.0, 2560.0 / (double)Math.Max(image.Width, image.Height));
		int width = Math.Max(1, (int)Math.Round((double)image.Width * num));
		int height = Math.Max(1, (int)Math.Round((double)image.Height * num));
		using Bitmap bitmap = new Bitmap(width, height);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.DrawImage(image, 0, 0, width, height);
		}
		ImageCodecInfo encoder = ImageCodecInfo.GetImageEncoders().First((ImageCodecInfo c) => c.FormatID == ImageFormat.Jpeg.Guid);
		using EncoderParameters encoderParameters = new EncoderParameters(1);
		encoderParameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 85L);
		using MemoryStream memoryStream = new MemoryStream();
		bitmap.Save(memoryStream, encoder, encoderParameters);
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	private void OpenWindowsClockSettings()
	{
		try
		{
			Process.Start(new ProcessStartInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeh())
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeI() + ex.GetType().Name);
			MessageBox.Show(this, UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eei(), UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eej(), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private Task<(GamingStateDto? State, string? Error, string? Code)> SendGamingSetAsync(int? enabled = null, string? scope = null, int? msAutoBlock = null, string? appKey = null, string? decision = null)
	{
		AgentSettings a = _settings.Settings;
		LocalGamingProfile localGamingProfile = a.GamingProfiles.FirstOrDefault((LocalGamingProfile p) => p.Id == a.ActiveProfileId);
		if (localGamingProfile == null)
		{
			return Task.FromResult<(GamingStateDto, string, string)>((null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eek(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeL()));
		}
		if (enabled.HasValue)
		{
			bool flag = enabled.GetValueOrDefault() == 1;
			if (a.GamingEnabled != flag)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eel() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vM()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eem() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.een() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeN()));
			}
			a.GamingEnabled = flag;
		}
		if (scope != null)
		{
			localGamingProfile.EnforcementScope = scope;
		}
		if (msAutoBlock.HasValue)
		{
			int valueOrDefault = msAutoBlock.GetValueOrDefault();
			localGamingProfile.MsAutoBlock = valueOrDefault == 1;
		}
		if (appKey != null && decision != null)
		{
			HashSet<string> hashSet = new HashSet<string>(localGamingProfile.BlockedKeys, StringComparer.OrdinalIgnoreCase);
			if (string.Equals(decision, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEA(), StringComparison.OrdinalIgnoreCase))
			{
				if (!IsAntiCheatKey(appKey))
				{
					hashSet.Add(appKey);
				}
				else
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeO() + appKey + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeo());
				}
			}
			else
			{
				hashSet.Remove(appKey);
			}
			localGamingProfile.BlockedKeys = hashSet.ToList();
		}
		_settings.Save();
		_gameTracker.RefreshLocalGamingState();
		_ = _gamingDiscovery.ForceStateSyncAsync();
		return Task.FromResult<(GamingStateDto, string, string)>((_gameTracker.GamingState, null, null));
	}

	private void ShowGamingSetError(string? error, string? code)
	{
		if (string.Equals(code, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeL(), StringComparison.OrdinalIgnoreCase))
		{
			OpenProfilesModal();
		}
		else if (!string.IsNullOrEmpty(error))
		{
			GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeP(), error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
		}
	}

	private async void OnGamingToggled(bool on)
	{
		if (_gmBusy)
		{
			return;
		}
		_gmBusy = true;
		try
		{
			var (gamingStateDto, error, code) = await SendGamingSetAsync(on ? 1 : 0);
			if (gamingStateDto == null)
			{
				ShowGamingSetError(error, code);
			}
			else
			{
				await WinBlock.ReconcileAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWR());
			}
		}
		finally
		{
			_gmBusy = false;
			PushGamingState();
		}
	}

	private void OnHwOptScopeChanged(int index)
	{
		string text = ((index == 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drI() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxV());
		if (!string.Equals(_settings.Settings.HwOptScope, text, StringComparison.OrdinalIgnoreCase))
		{
			_settings.Settings.HwOptScope = text;
			_settings.Save();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eep() + text);
			_hwOpt?.ClearGpuTunePin();
			_hwOpt?.RequestSync();
			CaptureActiveProfileHw();
		}
	}

	private async void OnScopeChanged(int index)
	{
		if (_gmBusy)
		{
			return;
		}
		_gmBusy = true;
		try
		{
			MainWindow mainWindow = this;
			string scope = ((index == 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drI() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxV());
			var (gamingStateDto, error, code) = await mainWindow.SendGamingSetAsync(null, scope);
			if (gamingStateDto == null)
			{
				ShowGamingSetError(error, code);
			}
			else
			{
				await WinBlock.ReconcileAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwk());
			}
		}
		finally
		{
			_gmBusy = false;
			PushGamingState();
		}
	}

	private async void OnMsAutoBlockToggled(bool on)
	{
		if (_gmBusy)
		{
			return;
		}
		_gmBusy = true;
		try
		{
			MainWindow mainWindow = this;
			int? msAutoBlock = (on ? 1 : 0);
			var (gamingStateDto, error, code) = await mainWindow.SendGamingSetAsync(null, null, msAutoBlock);
			if (gamingStateDto == null)
			{
				ShowGamingSetError(error, code);
			}
		}
		finally
		{
			_gmBusy = false;
			PushGamingState();
		}
	}

	public MainWindow(AgentSettingsService settings, HardwareInfoService hardware, StartupService startup, HealthMonitorService health, AgentApiClient api, AccountApiClient accountApi, GameTrackerService gameTracker, PerfHistoryService perfHistory, GamingDiscoveryService gamingDiscovery, OverlayService? overlay, HardwareOptimizationService? hwOpt, GpuFanCurveService fanCurve, MainWindowCallbacks callbacks, PowerConditionEngine cond, NetThroughputSampler netSampler, EnergyMeterService energy, WindowsBlockService winBlock, SessionUploadService sessionUpload)
	{
		_settings = settings;
		_hardware = hardware;
		_startup = startup;
		_health = health;
		try
		{
			// reuse the hub the startup init created (app booted minimized and the
			// fan engine may already be running); only create our own when there is
			// nothing to take over. This keeps exactly one FanControlHub per process.
			_fanHub = callbacks.TakeOverFanStartupHub?.Invoke();
			if (_fanHub == null)
			{
				_fanHub = new FanControlHub(_health);
				_fanHub.Load();
				_fanHub.StartIfEnabled();
			}
			OwnsFanHub = true;
		}
		catch (Exception ex)
		{
			LogService.Info("fanhub: init failed " + ex.GetType().Name);
		}
		try
		{
			_flHub = new FrameLockHub();
			FrameLockHub fl = _flHub;
			Task.Run(delegate
			{
				try
				{
					fl.Scan();
					fl.ApplyStored();
				}
				catch
				{
				}
			});
		}
		catch (Exception ex2)
		{
			LogService.Info("flhub: init failed " + ex2.GetType().Name);
		}
		_api = api;
		_accountApi = accountApi;
		_gameTracker = gameTracker;
		_perfHistory = perfHistory;
		_sessionUpload = sessionUpload;
		_gamingDiscovery = gamingDiscovery;
		_gameTracker.ProfileAutoSwitched += OnProfileAutoSwitched;
		_overlay = overlay;
		_overlay.EnabledChangedByHotkey += OnOverlayToggledByHotkey;
		_overlay.EditModeChanged += delegate
		{
			try
			{
				if (!base.IsDisposed && base.IsHandleCreated)
				{
					BeginInvoke(PushAppState);
				}
			}
			catch
			{
			}
		};
		_hwOpt = hwOpt;
		_fanCurve = fanCurve;
		_cb = callbacks;
		_cond = cond;
		_netSampler = netSampler;
		_energy = energy;
		_winBlock = winBlock;
		_winBlock.StateChanged += OnWinBlockStateChanged;
		BuildUi();
	}

	private void BuildUi()
	{
		Text = AppInfo.DisplayName;
		base.FormBorderStyle = FormBorderStyle.None;
		base.ClientSize = new Size(1280, 994);
		base.StartPosition = FormStartPosition.CenterScreen;
		RightToLeft = RightToLeft.Yes;
		RightToLeftLayout = false;
		base.AutoScaleMode = AutoScaleMode.None;
		BackColor = GcColors.Base;
		Font = GcFonts.Body;
		base.ShowInTaskbar = true;
		DoubleBuffered = true;
		InitThresholdSteppers();
		HookUpdateService();
		InitGamingServices();
		_pwTimer.Tick += delegate
		{
			PowerQueueTick();
		};
		InitPowerQueue();
		InitSystemTab();
		BuildAppWeb();
		_refreshTimer.Tick += delegate
		{
			if (base.Visible)
			{
				RefreshData();
			}
		};
		base.VisibleChanged += delegate
		{
			if (base.Visible)
			{
				_refreshTimer.Start();
			}
			else
			{
				_refreshTimer.Stop();
			}
		};
		try
		{
			base.Icon = AppIconProvider.Load();
		}
		catch
		{
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (!TryCaptureHotkey(e))
		{
			base.OnKeyDown(e);
		}
	}

	private static GcLabel L(string text, Font font, Color color, GcHAlign h = GcHAlign.Right, bool rtl = true, bool wrap = false, bool top = false)
	{
		return new GcLabel
		{
			Text = text,
			Font = font,
			ForeColor = color,
			HAlign = h,
			RtlReading = rtl,
			Wrap = wrap,
			TopAlign = top
		};
	}

	private static Panel Hairline()
	{
		return new Panel
		{
			Height = 1,
			BackColor = GcColors.Hairline
		};
	}

	public void RefreshData()
	{
		ReconcileActiveProfileHw();
		RestoreTuneWebState();
		SyncThresholdsFromServer();
		PushGamingState();
		PushAppState();
	}

	public void RefreshAndLayout()
	{
		RefreshData();
	}

	private static string ToShamsiDisplay(string utcIso)
	{
		if (DateTime.TryParse(utcIso, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
		{
			DateTime dateTime = result.ToLocalTime();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (UiLang.IsEn)
			{
				string text = dateTime.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERL(), CultureInfo.InvariantCulture);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgv());
				defaultInterpolatedStringHandler.AppendFormatted(dateTime, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sg());
				return text + defaultInterpolatedStringHandler.ToStringAndClear();
			}
			PersianCalendar persianCalendar = new PersianCalendar();
			int dayOfMonth = persianCalendar.GetDayOfMonth(dateTime);
			string value = ShamsiMonths[persianCalendar.GetMonth(dateTime) - 1];
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 3);
			defaultInterpolatedStringHandler.AppendFormatted(dayOfMonth);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebE());
			defaultInterpolatedStringHandler.AppendFormatted(dateTime, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sg());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return utcIso;
	}

	private async Task SaveLogFilesAsync()
	{
		if (_savingLogs)
		{
			return;
		}
		_savingLogs = true;
		try
		{
			string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
			string helper = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVC());
			LogExportService.Result result = await Task.Run(() => LogExportService.Save(desktop, LogService.LogFilePath, helper));
			if (!base.IsDisposed)
			{
				string text = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxa());
				if (result.Missing.Length != 0)
				{
					text = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxb());
				}
				ShowWebAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxc(), text + Environment.NewLine + Path.GetFileName(result.Path) + ((result.Missing.Length != 0) ? (Environment.NewLine + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), result.Missing)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), (result.Missing.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
				PushAppState();
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxD() + ex.GetType().Name);
			if (!base.IsDisposed)
			{
				ShowWebAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebg());
				PushAppState();
			}
		}
		finally
		{
			_savingLogs = false;
		}
	}

	public void AllowRealClose()
	{
		_allowClose = true;
	}

	protected override void OnShown(EventArgs e)
	{
		base.OnShown(e);
		RefreshAndLayout();
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		ResolveWebConfirm(yes: false);
		if (!_allowClose && e.CloseReason == CloseReason.UserClosing)
		{
			e.Cancel = true;
			Hide();
			this.HiddenToTray?.Invoke(this, EventArgs.Empty);
		}
		else
		{
			base.OnFormClosing(e);
		}
	}

	protected override void OnVisibleChanged(EventArgs e)
	{
		base.OnVisibleChanged(e);
		SyncOverlayPreview();
		if (!base.Visible)
		{
			WebcamPreviewOff();
		}
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		SyncOverlayPreview();
		if (base.WindowState == FormWindowState.Minimized)
		{
			WebcamPreviewOff();
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			try
			{
				_fanHub?.Dispose();
				_fanHub = null;
			}
			catch
			{
			}
			_refreshTimer.Stop();
			_refreshTimer.Dispose();
			_thrTimer.Stop();
			_thrTimer.Dispose();
			_pwTimer.Stop();
			_pwTimer.Dispose();
			_winBlock.StateChanged -= OnWinBlockStateChanged;
			if (_hwOpt != null && _ramRelHandler != null)
			{
				_hwOpt.RamReleaseChanged -= _ramRelHandler;
			}
			DisposeSystemTab();
			_replay?.Dispose();
			WebcamDisposeAll();
			_recHook?.Dispose();
			_recHotkeys?.Dispose();
			RecorderService.OutputDirChanged -= OnRecOutputDirChanged;
			_saveToast?.Dispose();
		}
		base.Dispose(disposing);
	}

	public void AttachDebloat(WindowsDebloatService debloat)
	{
		_debloat = debloat;
		debloat.StateChanged += delegate
		{
			_debloatCacheUtc = default(DateTime);
			PushGamingStateSafe();
		};
	}

	public void ShowDebloatReapplyPopup(string kind = "update")
	{
		_debloatPopup = ((kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rh());
		PushGamingStateSafe();
	}

	private void PushGamingStateSafe()
	{
		try
		{
			if (!base.IsDisposed && base.IsHandleCreated)
			{
				BeginInvoke(PushGamingState);
			}
		}
		catch
		{
		}
	}

	private object? DebloatForWeb()
	{
		WindowsDebloatService d = _debloat;
		if (d == null)
		{
			return null;
		}
		DebloatState debloat = _settings.Settings.Debloat;
		if (!_debloatSampling && DateTime.UtcNow - _debloatCacheUtc > TimeSpan.FromSeconds(10.0))
		{
			_debloatSampling = true;
			_debloatCacheUtc = DateTime.UtcNow;
			Task.Run(async delegate
			{
				try
				{
					_debloatStartup = d.ListStartup();
					d.CaptureBootSampleIfDue();
					if (_debloatBg == null)
					{
						List<NetworkHelperClient.ThirdPartyDto> list = await new NetworkHelperClient().ThirdPartyListAsync().ConfigureAwait(continueOnCapturedContext: false);
						if (list != null)
						{
							_debloatBg = list.Select((NetworkHelperClient.ThirdPartyDto i) => new
							{
								key = i.Key,
								name = i.Name,
								publisher = i.Publisher,
								ram = i.RamBytes,
								running = i.Running,
								risk = i.Risk,
								why = i.Why
							}).ToArray();
						}
					}
				}
				catch (Exception ex)
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjP() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				}
				finally
				{
					_debloatSampling = false;
				}
				PushGamingStateSafe();
			});
		}
		Version result;
		Version version = (Version.TryParse(NetworkHelperClient.LastKnownHelperVersion, out result) ? result : null);
		return new
		{
			merge = (debloat?.Merge ?? false),
			services = (debloat?.Services ?? false),
			keepPrinter = (debloat?.KeepPrinter ?? false),
			keepBluetooth = (debloat?.KeepBluetooth ?? false),
			keepXbox = (debloat?.KeepXbox ?? false),
			keepSearch = (debloat?.KeepSearch ?? true),
			keepPrefetch = (debloat?.KeepPrefetch ?? true),
			sleep = (debloat?.Sleep ?? false),
			chores = (debloat?.Chores ?? false),
			thirdParty = (debloat?.ThirdParty ?? new List<string>()),
			bgApps = _debloatBg,
			choreCount = WindowsDebloatService.ChoreCount,
			sleepApps = (debloat?.SleepApps ?? new List<string>()),
			sleepBlocked = (debloat?.SleepBlocked ?? new List<string>()),
			apps = WindowsDebloatService.SleepAppChoices.Select(((string Key, string Label) a) => new
			{
				key = a.Key,
				label = a.Label
			}).ToArray(),
			svcBase = d.ServiceCount(),
			svcPrinter = d.ServiceCount(keepPrinter: false) - d.ServiceCount(),
			svcBluetooth = d.ServiceCount(keepPrinter: true, keepBluetooth: false) - d.ServiceCount(),
			svcXbox = d.ServiceCount(keepPrinter: true, keepBluetooth: true, keepXbox: false) - d.ServiceCount(),
			svcSearch = d.ServiceCount(keepPrinter: true, keepBluetooth: true, keepXbox: true, keepSearch: false) - d.ServiceCount(),
			svcPrefetch = d.ServiceCount(keepPrinter: true, keepBluetooth: true, keepXbox: true, keepSearch: true, keepPrefetch: false) - d.ServiceCount(),
			startup = (_debloatStartup ?? Array.Empty<WindowsDebloatService.StartupItem>()).Select((WindowsDebloatService.StartupItem i) => new
			{
				id = i.Id,
				name = i.Name,
				on = i.Enabled
			}).ToArray(),
			rebootPending = d.RebootPending,
			busy = _debloatBusy,
			popup = _debloatPopup,
			helperOld = ((object)version != null && version < DebloatMinHelper)
		};
	}

	private async void OnDebloatApply(string? json)
	{
		if (_debloat == null || _debloatBusy || string.IsNullOrWhiteSpace(json))
		{
			return;
		}
		WindowsDebloatService.ApplyPlan req;
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			JsonElement r = jsonDocument.RootElement;
			string[] sleepApps = Arr(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvO());
			req = new WindowsDebloatService.ApplyPlan(B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpH()), B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUc()), B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvo()), B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvP()), B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvp()), B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efc()), sleepApps, B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpi()), B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvQ()), B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvq()), Arr(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvR()));
			string[] Arr(string k)
			{
				if (!r.TryGetProperty(k, out var value2) || value2.ValueKind != JsonValueKind.Array)
				{
					return Array.Empty<string>();
				}
				return value2.EnumerateArray().Where(delegate(JsonElement x)
				{
					JsonElement jsonElement2 = x;
					return jsonElement2.ValueKind == JsonValueKind.String;
				}).Select(delegate(JsonElement x)
				{
					JsonElement jsonElement = x;
					return jsonElement.GetString();
				})
					.ToArray();
			}
			bool B(string k)
			{
				if (r.TryGetProperty(k, out var value))
				{
					return value.ValueKind == JsonValueKind.True;
				}
				return false;
			}
		}
		catch
		{
			return;
		}
		_debloatBusy = true;
		PushGamingState();
		try
		{
			WindowsDebloatService.ApplyResult obj2 = await _debloat.ApplyAsync(req);
			if (obj2.NeedsReboot)
			{
				_debloatPopup = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU();
			}
			if (!obj2.Ok)
			{
				GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			}
		}
		finally
		{
			_debloatBusy = false;
			_debloatCacheUtc = default(DateTime);
			PushGamingState();
		}
	}

	private async void OnDebloatRestoreAll()
	{
		if (_debloat == null || _debloatBusy)
		{
			return;
		}
		_debloatBusy = true;
		PushGamingState();
		try
		{
			WindowsDebloatService.ApplyResult obj = await _debloat.RestoreAllAsync();
			if (obj.NeedsReboot)
			{
				_debloatPopup = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU();
			}
			if (!obj.Ok)
			{
				GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			}
		}
		finally
		{
			_debloatBusy = false;
			_debloatCacheUtc = default(DateTime);
			PushGamingState();
		}
	}

	private void OnDebloatStartup(string? id, bool on)
	{
		if (_debloat != null && !string.IsNullOrEmpty(id))
		{
			_debloat.SetStartup(id, on);
			_debloatCacheUtc = default(DateTime);
			PushGamingState();
		}
	}

	private void OnDebloatReboot()
	{
		_debloatPopup = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		PowerActionResult powerActionResult = PowerActionExecutor.Restart(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rx());
		if (!powerActionResult.Ok)
		{
			GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeq() + powerActionResult.ErrorMessage, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
		}
	}

	private void OnDebloatPopupClose()
	{
		_debloatPopup = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		PushGamingState();
	}

	private void SetGsMsg(string msg, bool isError)
	{
		_gsMsg = msg;
		_gsMsgIsError = isError;
	}

	private object GameSelectForWeb()
	{
		List<UserGameFolder> userGames = UserGames;
		string activeName = (_gameTracker.IsGameActive ? RuntimeStatus.ActiveGameName : null);
		return new
		{
			open = _gsOpen,
			manual = _settings.Settings.GameDetectManual,
			msg = _gsMsg,
			msgErr = _gsMsgIsError,
			items = userGames.Select((UserGameFolder g) => new
			{
				id = g.Id,
				name = g.Name,
				path = g.Path,
				running = (activeName != null && string.Equals(activeName, g.Name, StringComparison.Ordinal)),
				missing = !SafeDirExists(g.Path)
			}).ToList()
		};
	}

	private static bool SafeDirExists(string path)
	{
		try
		{
			return path.Length > 0 && Directory.Exists(path);
		}
		catch
		{
			return false;
		}
	}

	private static UserGameLibrary.FolderShape SafeFolderShape(string path)
	{
		if (path.Length == 0)
		{
			return new UserGameLibrary.FolderShape(0, HasExe: false, HasGameInternals: false);
		}
		try
		{
			List<string?> list = Directory.EnumerateDirectories(path).Take(8).Select(Path.GetFileName)
				.ToList();
			return new UserGameLibrary.FolderShape(HasExe: Directory.EnumerateFiles(path, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeR()).Any(), HasGameInternals: list.Any((string n) => n != null && UserGameLibrary.IsGameInternalFolder(n)), Subdirs: list.Count);
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(101, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eer());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRD());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeS());
			defaultInterpolatedStringHandler.AppendFormatted(path);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ees());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return new UserGameLibrary.FolderShape(0, HasExe: false, HasGameInternals: false);
		}
	}

	private void GsReset()
	{
		_gsMsg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		_gsMsgIsError = false;
	}

	private bool HandleGameSelectAction(GamingWebAction m)
	{
		string action = m.Action;
		if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCm()))
		{
			if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCN()))
			{
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCn()))
				{
					if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCO()))
					{
						if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCo()))
						{
							if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCP())
							{
								UserGameFolder userGameFolder = UserGames.FirstOrDefault((UserGameFolder x) => x.Id == m.Key);
								if (userGameFolder != null)
								{
									UserGames.Remove(userGameFolder);
									_settings.Save();
									LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eev() + userGameFolder.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
								}
								PushGamingState();
								return true;
							}
							return false;
						}
						UserGameFolder g = UserGames.FirstOrDefault((UserGameFolder x) => x.Id == m.Key);
						string name = (m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
						if (g == null)
						{
							PushGamingState();
							return true;
						}
						if (name.Length == 0)
						{
							SetGsMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeU(), isError: true);
							PushGamingState();
							return true;
						}
						if (name.Length > 60)
						{
							name = name.Substring(0, 60);
						}
						if (UserGames.Any((UserGameFolder x) => x.Id != g.Id && string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)))
						{
							SetGsMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeu(), isError: true);
							PushGamingState();
							return true;
						}
						string name2 = g.Name;
						g.Name = name;
						_settings.Save();
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeV());
						defaultInterpolatedStringHandler.AppendFormatted(name2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFB());
						defaultInterpolatedStringHandler.AppendFormatted(name);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
						SetGsMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), isError: false);
						PushGamingState();
						return true;
					}
					GsAddFolder();
					return true;
				}
				bool flag = m.ValueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr();
				AgentSettings settings = _settings.Settings;
				if (settings.GameDetectManual != flag)
				{
					settings.GameDetectManual = flag;
					_settings.Save();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(38, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeT());
					defaultInterpolatedStringHandler2.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
					defaultInterpolatedStringHandler2.AppendFormatted(UserGames.Count);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eet());
					LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
				}
				GsReset();
				PushGamingState();
				return true;
			}
			_gsOpen = false;
			GsReset();
			PushGamingState();
			return true;
		}
		GsReset();
		_gsOpen = true;
		PushGamingState();
		return true;
	}

	private void GsAddFolder()
	{
		string selectedPath;
		try
		{
			using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
			{
				Description = UiLang.T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeW()),
				UseDescriptionForTitle = true,
				ShowNewFolderButton = false
			};
			if (folderBrowserDialog.ShowDialog(this) != DialogResult.OK)
			{
				return;
			}
			selectedPath = folderBrowserDialog.SelectedPath;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eew() + ex.GetType().Name);
			SetGsMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeX(), isError: true);
			PushGamingState();
			return;
		}
		string text = UserGameLibrary.Normalize(selectedPath);
		string text2 = UserGameLibrary.RejectReason(text, UserGames.Select((UserGameFolder g) => g.Path), UserGameLibrary.SystemFolders(), SafeDirExists, SafeFolderShape);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (text2 != null)
		{
			SetGsMsg(text2, isError: true);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eex());
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeY());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			PushGamingState();
			return;
		}
		string name;
		string text3 = (name = UserGameLibrary.SuggestName(text));
		int num = 2;
		while (UserGames.Any((UserGameFolder x) => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)))
		{
			name = text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + num;
			num++;
		}
		UserGames.Add(new UserGameFolder
		{
			Id = Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 12),
			Name = name,
			Path = text
		});
		_settings.Save();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eey());
		defaultInterpolatedStringHandler.AppendFormatted(name);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adC());
		defaultInterpolatedStringHandler.AppendFormatted(UserGames.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeZ());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		SetGsMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), isError: false);
		PushGamingState();
	}

	private object ProfilesForWeb()
	{
		return new
		{
			open = _profOpen,
			busy = _profBusy,
			msg = _profMsg,
			msgErr = _profMsgIsError,
			max = _profMax,
			auto = _profAuto,
			catalog = _profCatalog,
			suggest = (from s in _profSuggest
				select new
				{
					game = s.Game,
					profileId = s.ProfileId,
					profileName = (_profiles.FirstOrDefault((GamingProfileDto p) => p.Id == s.ProfileId)?.Name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
					sessions = s.Sessions
				} into s
				where s.profileName.Length > 0
				select s).ToList(),
			items = _profiles.Select((GamingProfileDto p) => new
			{
				id = p.Id,
				name = p.Name,
				active = (p.Active == 1),
				apps = p.Apps,
				blocked = p.Blocked,
				isDefault = (p.IsDefault == 1),
				games = (p.Games ?? new List<string>())
			}).ToList()
		};
	}

	private void SetProfMsg(string msg, bool isError)
	{
		_profMsg = msg;
		_profMsgIsError = isError;
	}

	private void CaptureActiveProfileHw()
	{
		long num = _gameTracker.GamingState?.ProfileId ?? 0;
		if (num > 0)
		{
			AgentSettings settings = _settings.Settings;
			settings.ProfileHwConfigs[num] = new ProfileHwConfig
			{
				Ram = settings.HwOptRamPurge,
				Win = settings.HwOptStopServices,
				Pcie = settings.HwOptGpuMaxPerf,
				Tdp = settings.HwOptGpuPowerMax,
				GpuMode = (settings.GpuTuneMode ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
				GpuSuite = settings.GpuSuiteOn,
				MemProfile = (settings.GpuTuneMemProfile ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
				FanProfile = (settings.FanCurveProfile ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
				CcdLock = settings.HwOptCcdLock,
				CpuPriority = settings.HwOptCpuPriority,
				CpuThrottle = settings.HwOptCpuThrottle,
				GameDvr = settings.HwOptGameDvr,
				GameMode = settings.HwOptGameMode,
				MmProfile = settings.HwOptMmProfile,
				PowerPlan = settings.HwOptPowerPlan,
				HwScope = settings.HwOptScope
			};
			_settings.Save();
		}
	}

	private void ApplyProfileHwConfig(long profileId, bool userSelected = false)
	{
		AgentSettings settings = _settings.Settings;
		if (profileId <= 0 || !settings.ProfileHwConfigs.TryGetValue(profileId, out var value))
		{
			return;
		}
		bool flag = false;
		settings.HwOptRamPurge = value.Ram;
		settings.HwOptStopServices = value.Win;
		settings.HwOptGpuMaxPerf = value.Pcie;
		settings.HwOptGpuPowerMax = value.Tdp;
		settings.GpuSuiteOn = value.GpuSuite;
		settings.FanCurveProfile = value.FanProfile;
		settings.HwOptCcdLock = value.CcdLock;
		settings.HwOptCpuPriority = value.CpuPriority;
		settings.HwOptCpuThrottle = value.CpuThrottle;
		settings.HwOptGameDvr = value.GameDvr;
		settings.HwOptGameMode = value.GameMode;
		settings.HwOptMmProfile = value.MmProfile;
		settings.HwOptPowerPlan = value.PowerPlan;
		if (!string.IsNullOrEmpty(value.HwScope))
		{
			settings.HwOptScope = value.HwScope;
		}
		_settings.Save();
		if (!string.IsNullOrEmpty(value.MemProfile) && _tune != null && !_tuneBusy)
		{
			string text = GpuTuneService.ProfileUnderCrashFloor(value.MemProfile, settings.GpuTuneCrashMemFloor);
			if (text != value.MemProfile)
			{
				flag = true;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(125, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eez());
				defaultInterpolatedStringHandler.AppendFormatted(profileId);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFA());
				defaultInterpolatedStringHandler.AppendFormatted(value.MemProfile);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFa());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFB());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFb());
				defaultInterpolatedStringHandler.AppendFormatted(userSelected ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			_tune.ApplyMemProfile(text);
			_settings.Save();
		}
		string text2 = (string.IsNullOrEmpty(value.GpuMode) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() : value.GpuMode);
		if (GpuTuneService.ModeBlockedByCrash(text2, settings.GpuTuneCrashOffMode))
		{
			flag = true;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(135, 5);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eez());
			defaultInterpolatedStringHandler2.AppendFormatted(profileId);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFc());
			defaultInterpolatedStringHandler2.AppendFormatted(text2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFD());
			defaultInterpolatedStringHandler2.AppendFormatted(settings.GpuTuneMode ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFd());
			defaultInterpolatedStringHandler2.AppendFormatted(text2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFE());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFe());
			defaultInterpolatedStringHandler2.AppendFormatted(userSelected ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
			text2 = settings.GpuTuneMode ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
		}
		OnTuneModeChanged(text2);
		if (userSelected && flag)
		{
			SetProfMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFF(), isError: false);
		}
		HardwareOptimizationService hw = _hwOpt;
		if (hw != null)
		{
			Task.Run(delegate
			{
				hw.RequestSync();
			});
		}
	}

	internal static (bool Apply, long NewLast) ProfileReconcile(long lastId, long? pid)
	{
		if (pid.HasValue)
		{
			long valueOrDefault = pid.GetValueOrDefault();
			if (valueOrDefault == lastId)
			{
				return (Apply: false, NewLast: lastId);
			}
			if (lastId == -1)
			{
				return (Apply: false, NewLast: valueOrDefault);
			}
			return (Apply: valueOrDefault > 0, NewLast: valueOrDefault);
		}
		return (Apply: false, NewLast: lastId);
	}

	private void ReconcileActiveProfileHw()
	{
		GamingStateDto gamingState = _gameTracker.GamingState;
		(bool, long) tuple = ProfileReconcile(_lastProfileId, gamingState?.ProfileId);
		bool item = tuple.Item1;
		long profileId = (_lastProfileId = tuple.Item2);
		if (item)
		{
			ApplyProfileHwConfig(profileId);
		}
	}

	private void OnProfileAutoSwitched()
	{
		try
		{
			RefreshProfilesLocal(profileSwitched: true);
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFf() + ex.Message);
		}
	}

	private void PruneProfileHwConfigs()
	{
		AgentSettings settings = _settings.Settings;
		if (settings.ProfileHwConfigs.Count == 0 || _profiles.Count == 0)
		{
			return;
		}
		HashSet<long> live = _profiles.Select((GamingProfileDto p) => p.Id).ToHashSet();
		List<long> list = settings.ProfileHwConfigs.Keys.Where((long k) => !live.Contains(k)).ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (long item in list)
		{
			settings.ProfileHwConfigs.Remove(item);
		}
		_settings.Save();
	}

	private void OpenProfilesModal()
	{
		_profOpen = true;
		SetProfMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), isError: false);
		PushGamingState();
		LoadProfilesAsync();
	}

	private void CloseProfilesModal()
	{
		_profOpen = false;
		SetProfMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), isError: false);
		PushGamingState();
	}

	private Task LoadProfilesAsync()
	{
		RefreshProfilesLocal(profileSwitched: false);
		return Task.CompletedTask;
	}

	private Task ProfileOpAsync(string op, string? name = null, long? profileId = null, int? value = null, List<string>? games = null)
	{
		AgentSettings settings = _settings.Settings;
		List<LocalGamingProfile> gamingProfiles = settings.GamingProfiles;
		SetProfMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), isError: false);
		bool profileSwitched = false;
		if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMm()))
		{
			if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYD()))
			{
				if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk()))
				{
					if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFG()))
					{
						if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFg()))
						{
							if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFH() && profileId.HasValue)
							{
								long gid = profileId.GetValueOrDefault();
								LocalGamingProfile localGamingProfile = gamingProfiles.FirstOrDefault((LocalGamingProfile p) => p.Id == gid);
								if (localGamingProfile != null)
								{
									List<string>? obj = games ?? new List<string>();
									List<string> list = obj;
									localGamingProfile.Games = obj;
									List<string> collection = list;
									HashSet<string> assigned = new HashSet<string>(collection, StringComparer.OrdinalIgnoreCase);
									foreach (LocalGamingProfile item in gamingProfiles)
									{
										if (item.Id != gid)
										{
											item.Games.RemoveAll((string g) => assigned.Contains(g));
										}
									}
								}
							}
						}
						else
						{
							settings.GamingAutoSwitch = value.GetValueOrDefault() == 1;
						}
					}
					else if (profileId.HasValue)
					{
						long sid = profileId.GetValueOrDefault();
						if (settings.ActiveProfileId != sid && gamingProfiles.Any((LocalGamingProfile p) => p.Id == sid))
						{
							settings.ActiveProfileId = sid;
							profileSwitched = true;
						}
					}
				}
				else if (profileId.HasValue)
				{
					long did = profileId.GetValueOrDefault();
					LocalGamingProfile localGamingProfile2 = gamingProfiles.FirstOrDefault((LocalGamingProfile p) => p.Id == did);
					if (localGamingProfile2 != null)
					{
						if (localGamingProfile2.IsDefault)
						{
							SetProfMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFK(), isError: true);
						}
						else
						{
							gamingProfiles.Remove(localGamingProfile2);
							if (settings.ActiveProfileId == did)
							{
								settings.ActiveProfileId = gamingProfiles.FirstOrDefault((LocalGamingProfile p) => p.IsDefault)?.Id ?? ((gamingProfiles.Count > 0) ? gamingProfiles[0].Id : 1);
								profileSwitched = true;
							}
						}
					}
				}
			}
			else
			{
				string nm = (name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
				if (profileId.HasValue)
				{
					long rid = profileId.GetValueOrDefault();
					if (nm.Length == 0)
					{
						SetProfMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFj(), isError: true);
					}
					else if (gamingProfiles.Any((LocalGamingProfile p) => p.Id != rid && string.Equals(p.Name, nm, StringComparison.OrdinalIgnoreCase)))
					{
						SetProfMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFJ(), isError: true);
					}
					else
					{
						LocalGamingProfile localGamingProfile3 = gamingProfiles.FirstOrDefault((LocalGamingProfile p) => p.Id == rid);
						if (localGamingProfile3 != null)
						{
							localGamingProfile3.Name = nm;
						}
					}
				}
			}
		}
		else
		{
			string nm2 = (name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
			if (nm2.Length == 0)
			{
				SetProfMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFh(), isError: true);
			}
			else if (gamingProfiles.Count >= 10)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFI());
				defaultInterpolatedStringHandler.AppendFormatted(10);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFi());
				SetProfMsg(defaultInterpolatedStringHandler.ToStringAndClear(), isError: true);
			}
			else if (gamingProfiles.Any((LocalGamingProfile p) => string.Equals(p.Name, nm2, StringComparison.OrdinalIgnoreCase)))
			{
				SetProfMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFJ(), isError: true);
			}
			else
			{
				long id = ((gamingProfiles.Count == 0) ? 1 : gamingProfiles.Max((LocalGamingProfile p) => p.Id)) + 1;
				LocalGamingProfile localGamingProfile4 = new LocalGamingProfile
				{
					Id = id,
					Name = nm2
				};
				gamingProfiles.Add(localGamingProfile4);
				if (settings.ActiveProfileId <= 0 || gamingProfiles.Count == 1)
				{
					settings.ActiveProfileId = localGamingProfile4.Id;
					profileSwitched = true;
				}
			}
		}
		RefreshProfilesLocal(profileSwitched, userSelected: true);
		return Task.CompletedTask;
	}

	private void RefreshProfilesLocal(bool profileSwitched, bool userSelected = false)
	{
		AgentSettings a = _settings.Settings;
		_settings.Save();
		int appsCount = a.DiscoveredNetApps.Count;
		_profiles = a.GamingProfiles.Select((LocalGamingProfile p) => new GamingProfileDto
		{
			Id = p.Id,
			Name = p.Name,
			Active = ((p.Id == a.ActiveProfileId) ? 1 : 0),
			Apps = appsCount,
			Blocked = p.BlockedKeys.Count,
			IsDefault = (p.IsDefault ? 1 : 0),
			Games = new List<string>(p.Games)
		}).ToList();
		_profMax = 10;
		_profAuto = a.GamingAutoSwitch;
		_profCatalog = _gameTracker.AllGameNames().ToList();
		_profSuggest = new List<GamingProfileSuggestionDto>();
		PruneProfileHwConfigs();
		_gameTracker.RefreshLocalGamingState();
		if (profileSwitched)
		{
			long activeProfileId = a.ActiveProfileId;
			if (activeProfileId > 0)
			{
				ApplyProfileHwConfig(activeProfileId, userSelected);
			}
			_lastProfileId = ((activeProfileId > 0) ? activeProfileId : _lastProfileId);
			WinBlock.SyncToActiveProfileAsync();
		}
		_netLoaded = false;
		LoadNetAppsAsync(force: true);
		_ = _gamingDiscovery.ForceStateSyncAsync();
		PushGamingState();
	}

	private void OnProfileWebAction(GamingWebAction m)
	{
		string action = m.Action;
		if (action == null)
		{
			return;
		}
		switch (action.Length)
		{
		case 8:
			switch (action[4])
			{
			case 'O':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebx())
				{
					OpenProfilesModal();
				}
				break;
			case 'A':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCb())
				{
					string op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFg();
					int? value = (m.ValueBool ? 1 : 0);
					ProfileOpAsync(op, null, null, value);
				}
				break;
			}
			break;
		case 9:
			switch (action[4])
			{
			case 'C':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebY())
				{
					CloseProfilesModal();
				}
				break;
			case 'G':
			{
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCC()) || !long.TryParse(m.Key, out var result4))
				{
					break;
				}
				List<string> list = new List<string>();
				if (m.Value.ValueKind == JsonValueKind.Array)
				{
					foreach (JsonElement item in m.Value.EnumerateArray())
					{
						string @string = item.GetString();
						if (!string.IsNullOrWhiteSpace(@string))
						{
							list.Add(@string);
						}
					}
				}
				string op2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFH();
				long? profileId = result4;
				List<string> games = list;
				ProfileOpAsync(op2, null, profileId, null, games);
				break;
			}
			}
			break;
		case 7:
			switch (action[4])
			{
			case 'A':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eby())
				{
					string text2 = (m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
					if (text2.Length == 0)
					{
						SetProfMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFh(), isError: true);
						PushGamingState();
					}
					else
					{
						ProfileOpAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMm(), text2);
					}
				}
				break;
			case 'S':
			{
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebZ() && long.TryParse(m.Key, out var result3))
				{
					ProfileOpAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFG(), null, result3);
				}
				break;
			}
			case 'D':
			{
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebz() && long.TryParse(m.Key, out var result2))
				{
					ProfileOpAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(), null, result2);
				}
				break;
			}
			}
			break;
		case 10:
		{
			if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCB()))
			{
				break;
			}
			string text = (m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
			if (long.TryParse(m.Key, out var result))
			{
				if (text.Length == 0)
				{
					SetProfMsg(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFj(), isError: true);
					PushGamingState();
				}
				else
				{
					ProfileOpAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYD(), text, result);
				}
			}
			break;
		}
		}
	}

	private async void LoadAdvancedStateAsync()
	{
		if (_advLoaded || _adv == null)
		{
			return;
		}
		_advLoaded = true;
		_advBusy = true;
		try
		{
			AdvancedTweaksService.HagsState hags = await _adv.GetHagsAsync();
			AdvancedTweaksService.MsiState msiState = await _adv.GetMsiAsync();
			_hagsOn = hags.Enabled;
			_msiOn = msiState.Value.GetValueOrDefault() == 1;
			_hagsCanSet = hags.Supported && hags.HelperAvailable;
			_msiCanSet = msiState.HelperAvailable && msiState.Supported;
			PushGamingState();
		}
		catch
		{
		}
		finally
		{
			_advBusy = false;
		}
	}

	private void MarkAdvancedChanged(bool isHags)
	{
		string text = DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy());
		if (isHags)
		{
			_settings.Settings.HagsChangedAtUtc = text;
		}
		else
		{
			_settings.Settings.MsiChangedAtUtc = text;
		}
		_settings.Save();
	}

	private bool CleanupBlockedByGame()
	{
		bool isGameActive;
		try
		{
			isGameActive = _gameTracker.IsGameActive;
		}
		catch
		{
			return false;
		}
		if (!isGameActive)
		{
			return false;
		}
		_clBlockedBy = _gameTracker.ActiveGameExeName ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		_clPhase = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKJ();
		_clBusy = false;
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFk() + _clBlockedBy + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		PushGamingState();
		return true;
	}

	private async void OnCleanupScan()
	{
		if (_cleanup == null || _clBusy || CleanupBlockedByGame())
		{
			return;
		}
		_clBusy = true;
		_clPhase = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fXI();
		_clItems = new List<CleanupService.CleanupItem>();
		_clFreed = 0L;
		_clFiles = 0;
		_clSkipped = 0;
		_clCur = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		_clPct = 0;
		_clLocked = new List<string>();
		_clBlockedBy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		PushGamingState();
		try
		{
			CleanupService.CleanupScan cleanupScan = await _cleanup.ScanAsync();
			_clItems = cleanupScan.Items.ToList();
			_clMissing = cleanupScan.MissingPaths;
			_clTotal = cleanupScan.TotalPaths;
			_clLaunchers = await Task.Run(() => CleanupService.RunningLaunchers().ToList());
			_clPhase = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPo();
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvm(), ex);
			_clPhase = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My();
		}
		finally
		{
			_clBusy = false;
			PushGamingState();
		}
	}

	private async void OnCleanupRun(string csv)
	{
		if (_cleanup == null || _clBusy)
		{
			return;
		}
		string[] keys = csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (keys.Length == 0 || CleanupBlockedByGame())
		{
			return;
		}
		long planned = _clItems.Where((CleanupService.CleanupItem i) => keys.Contains<string>(i.Key, StringComparer.OrdinalIgnoreCase)).Sum((CleanupService.CleanupItem i) => i.Bytes);
		_clPlanned = planned;
		_clBusy = true;
		_clPhase = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm();
		_clFreed = 0L;
		_clFiles = 0;
		_clSkipped = 0;
		_clPct = 0;
		_clCur = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		PushGamingState();
		Progress<CleanupService.CleanupProgress> progress = new Progress<CleanupService.CleanupProgress>(delegate(CleanupService.CleanupProgress p)
		{
			_clCur = p.Name;
			_clFreed = p.Bytes;
			_clPct = (int)((planned > 0) ? Math.Min(100L, p.Bytes * 100 / planned) : 0);
			PushGamingState();
		});
		try
		{
			CleanupService.CleanupResult cleanupResult = await _cleanup.RunAsync(keys, progress);
			_clFreed = cleanupResult.BytesFreed;
			_clFiles = cleanupResult.FilesDeleted;
			_clSkipped = cleanupResult.Skipped;
			_clLocked = cleanupResult.LockedNames.ToList();
			_clPct = 100;
			_clPhase = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM();
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvM(), ex);
			_clPhase = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My();
		}
		finally
		{
			_clBusy = false;
			PushGamingState();
		}
	}

	private void OnCleanupClose()
	{
		if (!_clBusy)
		{
			_clPhase = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();
			_clItems = new List<CleanupService.CleanupItem>();
			_clCur = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			_clPct = 0;
			PushGamingState();
		}
	}

	private async void OnHagsToggled(bool enable)
	{
		if (_advBusy || _adv == null)
		{
			return;
		}
		_advBusy = true;
		try
		{
			var (flag, text) = await _adv.SetHagsAsync(enable);
			if (flag)
			{
				_hagsOn = enable;
				MarkAdvancedChanged(isHags: true);
			}
			else
			{
				GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWr(), text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			}
		}
		finally
		{
			_advBusy = false;
			PushGamingState();
		}
	}

	private async void OnMsiToggled(bool enable)
	{
		if (_advBusy || _adv == null)
		{
			return;
		}
		bool flag = enable;
		if (flag)
		{
			flag = !(await WebConfirmAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		}
		if (flag)
		{
			PushGamingState();
			return;
		}
		_advBusy = true;
		try
		{
			var (flag2, _, text) = await _adv.SetMsiAsync(enable);
			if (flag2)
			{
				_msiOn = enable;
				MarkAdvancedChanged(isHags: false);
			}
			else
			{
				GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWr(), text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			}
		}
		finally
		{
			_advBusy = false;
			PushGamingState();
		}
	}

	internal static string ExpiredNoteFor(string? whyKey)
	{
		if (!(whyKey == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAn()))
		{
			if (whyKey == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Baf())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfP();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfo();
	}

	private bool IdentityRefused(string title, string feature)
	{
		string text = GpuTuneService.IdentityBlockReason();
		if (text == null)
		{
			return false;
		}
		GfxAlert(title, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
		FeatureReport.Report(feature, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL(), GpuTuneService.IdentityEvidence(), DateTime.UtcNow.AddSeconds(-5.0));
		return true;
	}

	internal string? GpuRestartBusyReason(bool userAsked)
	{
		if (IsRecordingNow)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeG();
		}
		if (HardwareScanBusy)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.To();
		}
		ReplayBufferService replay = _replay;
		if (replay != null && replay.Saving)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFl();
		}
		TelegramSendService tgSend = _tgSend;
		if (tgSend != null && tgSend.Busy)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeJ();
		}
		if (_encQueue != null && _encQueue.Jobs.Any((EncodeQueueService.Job j) => j.State == EncodeQueueService.JobState.Running))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFM();
		}
		if (_bugSending)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFm();
		}
		if (!userAsked && _webModal != null)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TQ();
		}
		return null;
	}

	private void GfxAlert(string title, string message, string tone = "warning")
	{
		ShowWebAlert(title, message, tone);
		PushAppState();
	}

	internal static (string Title, string Message) CrashNoticeTextEn(GpuTuneService.CrashNotice n)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (n.Scan == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO())
		{
			string trigger = n.Trigger;
			string text = ((trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFn() : ((trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBf()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFO() : ((!(trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzb())) ? ((!(trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZT())) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFp() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFP()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFo())));
			string text2 = text;
			bool flag = n.FailMhz > 0 && n.CapMhz <= 0;
			string text3 = ((!(n.VramTo.Length == 0 || flag)) ? ((n.VramTo == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFQ()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text4 = GpuTuneService.VramSafetyCapText(n, english: true);
			string text5 = ((n.Trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzb()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			if (n.FromLevel == 0)
			{
				return (Title: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFr(), Message: text2 + (text3 + text4).TrimStart() + text5);
			}
			if (n.ToLevel == 0)
			{
				return (Title: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFr(), Message: text2 + ((n.FromLevel <= 1) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFs() + GpuTuneService.LevelNameEn(n.FromLevel) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFT()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFS()) + text3 + text4 + ((text5.Length > 0) ? text5 : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFt()));
			}
			string item = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFr();
			string[] array = new string[6] { text2, null, null, null, null, null };
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFU());
			defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.LevelNameEn(n.FromLevel));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFu());
			defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.LevelNameEn(n.ToLevel));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFV());
			array[1] = defaultInterpolatedStringHandler.ToStringAndClear();
			array[2] = text3;
			array[3] = text4;
			array[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFv();
			array[5] = text5;
			return (Title: item, Message: string.Concat(array));
		}
		string text6 = ((n.Scan == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFw() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFW());
		if (n.System)
		{
			string item2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFX();
			string item3;
			if (!n.Remembered)
			{
				item3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFx() + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFY();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(72, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFx());
				defaultInterpolatedStringHandler.AppendFormatted(text6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFy());
				defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFZ());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ());
				item3 = defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFz() + (n.Retry ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efA());
			}
			return (Title: item2, Message: item3);
		}
		if (!n.Remembered)
		{
			return (Title: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efa(), Message: n.Finished ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efB() + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efC()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efB() + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efb()));
		}
		string item4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efa();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(93, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efB());
		defaultInterpolatedStringHandler.AppendFormatted(text6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efc());
		defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFZ());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ());
		string text7 = defaultInterpolatedStringHandler.ToStringAndClear();
		string text8 = ((!n.Finished) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efE() : (n.Retry ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efD()));
		return (Title: item4, Message: text7 + text8);
	}

	private async void MaybeShowCrashNotice()
	{
		if (_crashNoticeOpen || _tune == null || _tuneBusy || _webModal != null)
		{
			return;
		}
		GpuTuneService.CrashNotice i = _tune.PendingCrashNotice();
		if ((object)i == null)
		{
			return;
		}
		_crashNoticeOpen = true;
		try
		{
			var (title, message) = GpuTuneService.CrashNoticeText(i);
			if (UiLang.IsEn)
			{
				(title, message) = CrashNoticeTextEn(i);
			}
			bool flag = GpuTuneService.CrashNoticeOffersRescan(i, GpuTuneService.CardKey, GpuTuneService.CurrentIdentityKnown);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(93, 6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gva());
			defaultInterpolatedStringHandler.AppendFormatted(i.Scan);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			string value;
			if (!i.System)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(19, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(i.Hangs);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvB());
				value = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			else
			{
				value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvb();
			}
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvC());
			defaultInterpolatedStringHandler.AppendFormatted(i.Remembered);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvc());
			defaultInterpolatedStringHandler.AppendFormatted(i.Finished);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvD());
			defaultInterpolatedStringHandler.AppendFormatted(i.Retry);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvd());
			defaultInterpolatedStringHandler.AppendFormatted(flag);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			if (!flag)
			{
				ShowWebAlert(title, message, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
				PushAppState();
				_tune.ClearCrashNotice();
				return;
			}
			WebConfirmAnswer webConfirmAnswer = await WebConfirmTriAsync(title, message, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gve(), "tuning", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			if (webConfirmAnswer == WebConfirmAnswer.Preempted)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvF());
				return;
			}
			_tune.ClearCrashNotice();
			bool flag2 = webConfirmAnswer == WebConfirmAnswer.Yes;
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvf() + (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvg() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvG()));
			if (flag2)
			{
				if (i.Scan == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa())
				{
					OnMemOcRun();
				}
				else
				{
					OnTuneRun();
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvH() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvh());
		}
		finally
		{
			_crashNoticeOpen = false;
		}
	}

	private void RestoreTuneWebState()
	{
		if (_tuneBusy)
		{
			return;
		}
		MaybeShowCrashNotice();
		AgentSettings settings = _settings.Settings;
		bool isAmd = GpuTuneService.CalibrationVendorIsAmd(settings);
		bool flag = HardwareReport.AnyProfileStored(settings, isAmd) || HardwareReport.LevelDerivedToNothing(settings, isAmd);
		GpuTuneService.CalibJudgement calibJudgement = (flag ? GpuTuneService.JudgeStored(settings) : new GpuTuneService.CalibJudgement(GpuTuneService.CalibValidity.Valid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDS()));
		switch (calibJudgement.Verdict)
		{
		case GpuTuneService.CalibValidity.Unknown:
			if (GpuTuneService.SayOnce(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efe() + calibJudgement.Why))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(92, 4);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efF());
				defaultInterpolatedStringHandler2.AppendFormatted(calibJudgement.Why);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
				defaultInterpolatedStringHandler2.AppendFormatted(GpuInfo.CurrentIdentity.Why);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drT());
				defaultInterpolatedStringHandler2.AppendFormatted(settings.GpuTuneHwSignature);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFI());
				defaultInterpolatedStringHandler2.AppendFormatted(GpuTuneService.CurrentHwSignature);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
				LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
			break;
		case GpuTuneService.CalibValidity.Expired:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(114, 3);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eff());
			defaultInterpolatedStringHandler3.AppendFormatted(settings.GpuTuneHwSignature);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DYH());
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			defaultInterpolatedStringHandler3.AppendFormatted(GpuTuneService.CurrentHwSignature);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFF());
			defaultInterpolatedStringHandler3.AppendFormatted(calibJudgement.Why);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efG());
			LogService.Warn(defaultInterpolatedStringHandler3.ToStringAndClear());
			HardwareOptimizationService hw0 = _hwOpt;
			if (hw0 != null)
			{
				Task.Run(delegate
				{
					try
					{
						hw0.ClearGpuTuneFromCard();
					}
					catch (Exception ex)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(60, 2);
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUV());
						defaultInterpolatedStringHandler4.AppendFormatted(ex.GetType().Name);
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
						defaultInterpolatedStringHandler4.AppendFormatted(ex.Message);
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						LogService.Warn(defaultInterpolatedStringHandler4.ToStringAndClear());
					}
				});
			}
			GpuTuneService.ExpireCalibration(_settings, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efg(), calibJudgement.Why);
			flag = false;
			break;
		}
		case GpuTuneService.CalibValidity.RescanSuggested:
			if (settings.GpuTuneRescanHintSig != GpuTuneService.CurrentHwSignature)
			{
				settings.GpuTuneRescanHintSig = GpuTuneService.CurrentHwSignature;
				_settings.Save();
				_uvLevelNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efH();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(83, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efh());
				defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneHwSignature);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DYH());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.CurrentHwSignature);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efI());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			break;
		}
		if (_uvWebState != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE())
		{
			if (flag && !_uvWebDismissed)
			{
				_uvWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM();
				SetUvWebResults(settings.GpuTuneOffsetKhz, settings.GpuTuneBaselineMpxs, settings.GpuTuneTunedMpxs, (settings.GpuTuneTempStockC > 0f) ? new float?(settings.GpuTuneTempStockC) : null, (settings.GpuTuneTempEffC > 0f) ? new float?(settings.GpuTuneTempEffC) : null, (settings.GpuTunePowerStockW > 0f) ? new float?(settings.GpuTunePowerStockW) : null, (settings.GpuTunePowerEffW > 0f) ? new float?(settings.GpuTunePowerEffW) : null);
			}
			else
			{
				_uvWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();
			}
		}
		_uvExpiredNote = ExpiredNoteFor(settings.GpuTuneExpiredWhy);
		if (_fanWebState != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE())
		{
			_fanWebState = ((!_fanDismissed && settings.FanCurveRec.Length > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
		}
		if (_memWebState != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE())
		{
			if (!_memWebDismissed && (settings.GpuTuneMemOffsetKhz > 0 || (settings.GpuTuneMemProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ() && settings.GpuTuneMemLastCleanKhz > 0) || (GpuTuneService.MemCrashCapNow(settings) == 0 && settings.GpuTuneMemLastCleanKhz > 0)))
			{
				_memWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM();
				_memWebResult = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + MemOffsetUnits.DisplayMhz(settings.GpuTuneMemOffsetKhz) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpl();
			}
			else
			{
				_memWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();
			}
		}
	}

	private void ResetUvCalibration()
	{
		if (_tuneBusy || _uvWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE())
		{
			return;
		}
		AgentSettings settings = _settings.Settings;
		AgentSettingsProjection.ClearTuneResults(settings);
		settings.GpuTuneMode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
		if (!settings.GpuTuneSweepDeferred)
		{
			settings.GpuTuneInProgress = false;
			settings.GpuTunePrevPowerPcm = 0;
		}
		_settings.Save();
		HardwareOptimizationService hw = _hwOpt;
		if (hw != null)
		{
			Task.Run(delegate
			{
				try
				{
					hw.ClearGpuTuneFromCard();
				}
				catch (Exception ex)
				{
					LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUv(), ex);
				}
			});
		}
		_hwOpt?.OnGpuProfileChanged(forceToCard: true);
		_hwOpt?.ClearGpuTunePin();
		_uvWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();
		_uvWebDismissed = false;
		_settings.Settings.UvPanelEmptyRunUtc = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		CaptureActiveProfileHw();
		PushGamingState();
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efi());
	}

	private void ResetVramCalibration()
	{
		bool flag = _tuneBusy;
		if (!flag)
		{
			string memWebState = _memWebState;
			flag = ((memWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE() || memWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efJ()) ? true : false);
		}
		if (!flag)
		{
			AgentSettings settings = _settings.Settings;
			settings.GpuTuneMemOffsetKhz = 0;
			settings.GpuTuneMemGainBand = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			settings.GpuTuneMemLastCleanKhz = 0;
			settings.GpuTuneMemProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ();
			settings.GpuTuneMemValidatedMin = 0;
			_settings.Save();
			_hwOpt?.RequestSync();
			_memWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();
			_memWebResult = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
			_memWebDismissed = false;
			CaptureActiveProfileHw();
			PushGamingState();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efj());
		}
	}

	private void ResetFanCalibration()
	{
		if (!_tuneBusy && !(_fanWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE()))
		{
			AgentSettings settings = _settings.Settings;
			settings.FanCurveProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
			settings.FanCurveRec = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			settings.FanScanDone = false;
			settings.FanIdleTempC = 0.0;
			settings.FanLoadTempC = 0.0;
			settings.FanDefaultPctAtLoad = 0.0;
			settings.FanCoolSlopeCPerPct = 0.0;
			settings.FanIdleMaxTempC = 0.0;
			settings.FanTempAt30C = 0.0;
			settings.FanTempAt100C = 0.0;
			settings.FanTargetMinC = 0.0;
			settings.FanTargetMaxC = 0.0;
			settings.FanMinDutyLearned = 0;
			settings.FanBurnWatts = 0.0;
			settings.FanBurnPowerPct = 0.0;
			settings.FanBurnSaturated = false;
			settings.FanCardAloneTempC = 0.0;
			settings.FanCardAlonePct = 0.0;
			settings.FanCardAloneSettled = false;
			settings.FanPinSensorMap = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			settings.FanProbePoints = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			_settings.Save();
			_hwOpt?.RequestSync();
			_fanWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
			_fanWebProgress = 0;
			_fanDismissed = false;
			CaptureActiveProfileHw();
			PushGamingState();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efK());
		}
	}

	private void OnTuneModeChanged(string mode, bool force = false)
	{
		if (_settings.Settings.GpuTuneMode == mode && !force)
		{
			return;
		}
		_settings.Settings.GpuTuneMode = mode;
		_settings.Save();
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efk() + mode + (force ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		HardwareOptimizationService hw = _hwOpt;
		if (hw != null)
		{
			Task.Run(delegate
			{
				hw.OnGpuProfileChanged(forceToCard: true);
			});
		}
	}

	private void OnTuneLevelChanged(int level)
	{
		AgentSettings settings = _settings.Settings;
		if (_tuneBusy)
		{
			return;
		}
		if (GpuTuneService.IdentityHeldNow)
		{
			_uvLevelNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfD();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(97, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKD());
			defaultInterpolatedStringHandler.AppendFormatted(level);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efl());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneLevel);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			PushGamingState();
			return;
		}
		bool flag = HardwareReport.LevelDerivedToNothing(settings, GpuTuneService.CalibrationVendorIsAmd(settings));
		int num = (int)GpuTuneService.NormalizeLevel(level);
		int num2 = GpuTuneService.EffectiveLevel(level, settings.GpuTuneRecipeMaxLevel);
		_uvLevelNote = ((num2 != num) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (settings.GpuTuneLevel != num2)
		{
			settings.GpuTuneLevel = num2;
			_settings.Save();
		}
		if (_tune.ApplyLevel(num2))
		{
			string text = settings.GpuTuneMode ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
			if (flag)
			{
				BuildProfileCards(out HashSet<string> disabledKeys, out string recommendedKey);
				string text2 = ProfileAppToWeb(text);
				if (recommendedKey != null)
				{
					string w = recommendedKey;
					if (disabledKeys.Contains(text2))
					{
						string text3 = ProfileWebToApp(w);
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(111, 3);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKD());
						defaultInterpolatedStringHandler2.AppendFormatted(num2);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efm());
						defaultInterpolatedStringHandler2.AppendFormatted(text2);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz());
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efN());
						defaultInterpolatedStringHandler2.AppendFormatted(text3);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
						LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
						text = text3;
					}
				}
			}
			OnTuneModeChanged(text, force: true);
			CaptureActiveProfileHw();
		}
		else if (_uvLevelNote.Length == 0)
		{
			_uvLevelNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efn();
		}
		PushGamingState();
	}

	private bool HaveNoise()
	{
		AgentSettings settings = _settings.Settings;
		if (settings.GpuNoiseHwSignature == GpuTuneService.CurrentHwSignature && settings.GpuNoiseScorePct > 0.0)
		{
			return settings.GpuNoisePinned;
		}
		return false;
	}

	private void SetUvWebResults(int offsetKhz, double baseline, double tuned, float? tempStock, float? tempEff, float? powerStock, float? powerEff, bool log = false)
	{
		_uvWebCore = ((offsetKhz > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + offsetKhz / 1000 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpl()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
		double num = ((baseline > 0.0) ? ((tuned - baseline) / baseline * 100.0) : 0.0);
		double num2 = (HaveNoise() ? Math.Max(2.0 * _settings.Settings.GpuNoiseScorePct, 0.15) : 0.5);
		_uvWebScore = ((num >= num2) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + num.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
		AgentSettings settings = _settings.Settings;
		float num3 = (HaveNoise() ? ((float)Math.Max(2.0 * settings.GpuNoiseTempC, settings.GpuNoiseTempQuantum)) : 2f);
		float num4 = (HaveNoise() ? ((float)Math.Max(2.0 * settings.GpuNoisePowerW, 1.0)) : 3f);
		float? num5;
		if (tempStock.HasValue)
		{
			float valueOrDefault = tempStock.GetValueOrDefault();
			if (tempEff.HasValue)
			{
				float valueOrDefault2 = tempEff.GetValueOrDefault();
				num5 = valueOrDefault - valueOrDefault2;
				goto IL_0161;
			}
		}
		num5 = null;
		goto IL_0161;
		IL_0161:
		float? num6 = num5;
		_uvWebTemp = Show(num6, num3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
		float? num7;
		if (powerStock.HasValue)
		{
			float valueOrDefault3 = powerStock.GetValueOrDefault();
			if (powerEff.HasValue)
			{
				float valueOrDefault4 = powerEff.GetValueOrDefault();
				num7 = valueOrDefault3 - valueOrDefault4;
				goto IL_01b2;
			}
		}
		num7 = null;
		goto IL_01b2;
		IL_01b2:
		float? num8 = num7;
		_uvWebWatts = Show(num8, num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
		if (log)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(72, 9);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efO());
			defaultInterpolatedStringHandler.AppendFormatted(Delta(num6, num3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efo());
			defaultInterpolatedStringHandler.AppendFormatted(Delta(num8, num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efP());
			defaultInterpolatedStringHandler.AppendFormatted(tempStock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czv());
			defaultInterpolatedStringHandler.AppendFormatted(powerStock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efp());
			defaultInterpolatedStringHandler.AppendFormatted(tempEff, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czv());
			defaultInterpolatedStringHandler.AppendFormatted(powerEff, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efQ());
			defaultInterpolatedStringHandler.AppendFormatted(num3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efq());
			defaultInterpolatedStringHandler.AppendFormatted(num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efR());
			defaultInterpolatedStringHandler.AppendFormatted(HaveNoise() ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.csr());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		static string Delta(float? d, float floor, string unit)
		{
			float? num9 = d;
			if (!num9.HasValue)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTd();
			}
			float valueOrDefault5 = num9.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2;
			if (valueOrDefault5 >= floor)
			{
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(12, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOa());
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler2.AppendFormatted(unit);
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			float num10 = valueOrDefault5;
			if (num10 <= 0f - floor)
			{
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(13, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOB());
				defaultInterpolatedStringHandler2.AppendFormatted(0f - num10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler2.AppendFormatted(unit);
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			float value = valueOrDefault5;
			defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(19, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOb());
			defaultInterpolatedStringHandler2.AppendFormatted(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOC());
			defaultInterpolatedStringHandler2.AppendFormatted(unit);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		static string Show(float? delta, float floor, string unit)
		{
			float? num11 = delta;
			if (!num11.HasValue)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			float valueOrDefault6 = num11.GetValueOrDefault();
			if (valueOrDefault6 >= floor)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + valueOrDefault6.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) + unit;
			}
			float num12 = valueOrDefault6;
			if (num12 <= 0f - floor)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + (0f - num12).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) + unit;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}

	private async void OnMemOcRun()
	{
		if (_tune == null || _tuneBusy || IdentityRefused(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs()))
		{
			return;
		}
		_tuneBusy = true;
		DateTime memoryActionStartedUtc = DateTime.UtcNow;
		try
		{
			_ = 4;
			try
			{
				if (!(await PrepareRecipeAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs(), mem: true)))
				{
					return;
				}
				string text = await CheckGpuCalibrationRecoveryAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs(), memoryOnly: true);
				if (text != null)
				{
					FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL(), text, DateTime.UtcNow.AddSeconds(-5.0));
					return;
				}
				string text2 = await _tune.BlockReasonAsync(readOnly: false, mem: true);
				if (text2 != null)
				{
					GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs(), text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
					FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL(), text2, DateTime.UtcNow.AddSeconds(-5.0));
					return;
				}
				DateTime repStart = DateTime.UtcNow;
				string repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvv();
				string repDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				_memWebDismissed = false;
				_memWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE();
				_memWebProgress = 6;
				_memWebStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOS();
				PushGamingState();
				Progress<string> progress = new Progress<string>(delegate(string t)
				{
					if (t.Length != 0)
					{
						_memWebStatus = t;
						_memWebProgress = Math.Min(90, _memWebProgress + 8);
						PushGamingState();
					}
				});
				try
				{
					_tuneCts?.Dispose();
					_tuneCts = new CancellationTokenSource();
					string text3 = await CheckGpuCalibrationRecoveryAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs(), memoryOnly: true);
					if (text3 != null)
					{
						_memWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();
						PushGamingState();
						repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL();
						repDetail = text3;
						return;
					}
					int? num = await _tune.RunMemOcAsync(progress, _tuneCts.Token, () => _health.LastGpuMemClockMhz, () => _health.GpuMemoryJunctionC());
					if (num.HasValue)
					{
						int valueOrDefault = num.GetValueOrDefault();
						if (valueOrDefault > 0)
						{
							_memWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM();
							_memWebProgress = 100;
							_memWebResult = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + MemOffsetUnits.DisplayMhz(valueOrDefault) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpl();
							AgentSettings settings = _settings.Settings;
							repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayc();
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 3);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWT());
							defaultInterpolatedStringHandler.AppendFormatted(MemOffsetUnits.DisplayMhz(valueOrDefault));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWt());
							defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneMemProfile);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWU());
							defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneMemGainBand);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
							string text4 = defaultInterpolatedStringHandler.ToStringAndClear();
							string text5;
							if (settings.GpuTuneMemLastCleanKhz <= 0)
							{
								text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
							}
							else
							{
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWu());
								defaultInterpolatedStringHandler.AppendFormatted(MemOffsetUnits.DisplayMhz(settings.GpuTuneMemLastCleanKhz));
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
								text5 = defaultInterpolatedStringHandler.ToStringAndClear();
							}
							repDetail = text4 + text5;
							goto IL_05f0;
						}
					}
					bool flag = !_tuneCts.IsCancellationRequested && _tune.LastMemStopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlx();
					_memWebState = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny());
					if (flag)
					{
						_memWebResult = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
					}
					if (_tuneCts.IsCancellationRequested)
					{
						repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWA();
						repDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWa();
					}
					else
					{
						repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayI();
						repDetail = _tune.LastStopNote ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWV();
						GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs(), GpuTuneService.MemUserLineFor(_tune.LastMemStopReason, _tune.LastMemStopLastCleanKhz, _tune.LastMeasurementFailure), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sE());
					}
					goto IL_05f0;
					IL_05f0:
					PushGamingState();
				}
				catch (Exception ex)
				{
					LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWv(), ex);
					_memWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();
					PushGamingState();
					repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvv();
					repDetail = ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message;
					GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
				}
				finally
				{
					FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs(), repOutcome, repDetail, repStart, null, null, ReportViewJson(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa()));
				}
			}
			catch (Exception ex2)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWw(), ex2);
				_memWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();
				PushGamingState();
				GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
				FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvv(), ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex2.Message, memoryActionStartedUtc);
			}
		}
		finally
		{
			HardwareOptimizationService hwBack = _hwOpt;
			if (hwBack != null)
			{
				try
				{
					await Task.Run(() => hwBack.HoldGpuTuneForFanScan(null));
				}
				catch (Exception ex3)
				{
					LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWx(), ex3);
				}
			}
			_tuneBusy = false;
		}
	}

	private async void OnMemValidateRun()
	{
		if (_tune == null || _tuneBusy || IdentityRefused(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWy()))
		{
			return;
		}
		_tuneBusy = true;
		DateTime memoryActionStartedUtc = DateTime.UtcNow;
		try
		{
			_ = 4;
			try
			{
				if (!(await PrepareRecipeAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWs(), mem: true)))
				{
					return;
				}
				string text = await CheckGpuCalibrationRecoveryAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWY(), memoryOnly: true);
				if (text != null)
				{
					FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL(), text, DateTime.UtcNow.AddSeconds(-5.0));
					return;
				}
				string text2 = await _tune.BlockReasonAsync(readOnly: false, mem: true);
				if (text2 != null)
				{
					GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWY(), text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
					FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL(), text2, DateTime.UtcNow.AddSeconds(-5.0));
					return;
				}
				DateTime repStart = DateTime.UtcNow;
				string repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvv();
				string repDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				_memWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efJ();
				_memWebProgress = 4;
				_memWebStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOS();
				PushGamingState();
				long startedMin = Environment.TickCount64;
				Progress<string> progress = new Progress<string>(delegate(string t)
				{
					if (t.Length != 0)
					{
						_memWebStatus = t;
						double num = (double)(Environment.TickCount64 - startedMin) / 1200000.0;
						_memWebProgress = Math.Clamp((int)(num * 100.0), 4, 96);
						PushGamingState();
					}
				});
				try
				{
					_tuneCts?.Dispose();
					_tuneCts = new CancellationTokenSource();
					string text3 = await CheckGpuCalibrationRecoveryAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWY(), memoryOnly: true);
					if (text3 != null)
					{
						_memWebState = ((_settings.Settings.GpuTuneMemOffsetKhz > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny());
						PushGamingState();
						repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL();
						repDetail = text3;
						return;
					}
					bool? flag = await _tune.RunMemValidateAsync(20, progress, _tuneCts.Token, () => _health.GpuMemoryJunctionC());
					AgentSettings settings = _settings.Settings;
					_memWebResult = ((settings.GpuTuneMemOffsetKhz > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + MemOffsetUnits.DisplayMhz(settings.GpuTuneMemOffsetKhz) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpl()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
					_memWebState = ((settings.GpuTuneMemOffsetKhz > 0 || _tune.LastMemValidateStopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlx()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny());
					_memWebProgress = 100;
					if (flag == false)
					{
						GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
					}
					else
					{
						string text4 = GpuTuneService.MemValidateStopUserLine(flag, _tune.LastMemValidateStopReason, _tuneCts.IsCancellationRequested, _tune.LastMeasurementFailure);
						if (text4 != null)
						{
							GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWY(), text4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sE());
						}
					}
					PushGamingState();
					string text5 = ((!flag.HasValue) ? (_tuneCts.IsCancellationRequested ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwa()) : ((!flag.GetValueOrDefault()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayc()));
					repOutcome = text5;
					if (flag.HasValue)
					{
						if (flag.GetValueOrDefault())
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 2);
							defaultInterpolatedStringHandler.AppendFormatted(20);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwB());
							defaultInterpolatedStringHandler.AppendFormatted(MemOffsetUnits.DisplayMhz(settings.GpuTuneMemOffsetKhz));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwb());
							string text6 = defaultInterpolatedStringHandler.ToStringAndClear();
							string text7;
							if (settings.GpuTuneMemValidatedMin <= 0)
							{
								text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
							}
							else
							{
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwC());
								defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneMemValidatedMin);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlz());
								text7 = defaultInterpolatedStringHandler.ToStringAndClear();
							}
							text5 = text6 + text7;
						}
						else
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(68, 1);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwc());
							defaultInterpolatedStringHandler2.AppendFormatted(MemOffsetUnits.DisplayMhz(settings.GpuTuneMemOffsetKhz));
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
							text5 = defaultInterpolatedStringHandler2.ToStringAndClear();
						}
					}
					else
					{
						text5 = (_tuneCts.IsCancellationRequested ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwD() : (_tune.LastStopNote ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWV()));
					}
					repDetail = text5;
				}
				catch (Exception ex)
				{
					LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwd(), ex);
					_memWebState = ((_settings.Settings.GpuTuneMemOffsetKhz > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny());
					PushGamingState();
					repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvv();
					repDetail = ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message;
				}
				finally
				{
					FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWy(), repOutcome, repDetail, repStart, null, null, ReportViewJson(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa()));
				}
			}
			catch (Exception ex2)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwE(), ex2);
				_memWebState = ((_settings.Settings.GpuTuneMemOffsetKhz > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny());
				PushGamingState();
				GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
				FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvv(), ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex2.Message, memoryActionStartedUtc);
			}
		}
		finally
		{
			HardwareOptimizationService hwBack = _hwOpt;
			if (hwBack != null)
			{
				try
				{
					await Task.Run(() => hwBack.HoldGpuTuneForFanScan(null));
				}
				catch (Exception ex3)
				{
					LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWx(), ex3);
				}
			}
			_tuneBusy = false;
		}
	}

	private void OnMemProfileChanged(string profile)
	{
		if (_tune != null && !_tuneBusy)
		{
			GpuTuneService.NoteUserChoseMemProfile(_settings, profile);
			int num = _tune.ApplyMemProfile(profile);
			_memWebResult = ((num > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + MemOffsetUnits.DisplayMhz(num) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpl()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
			string memWebState = _memWebState;
			if (memWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM() || ((memWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny()) ? true : false))
			{
				_memWebState = ((num > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM() : _memWebState);
			}
			PushGamingState();
			HardwareOptimizationService hw = _hwOpt;
			if (hw != null)
			{
				// Mirror the "toggle GPU Tuning off/on" path: pin the selected
				// profile and reconcile it now instead of waiting for another UI event.
				Task.Run(delegate
				{
					hw.OnGpuProfileChanged(forceToCard: true);
					hw.RequestSync();
				});
			}
		}
	}

	private async void OnFanCurveRun()
	{
		if (_fanWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE() || _fanCurve == null)
		{
			return;
		}
		if (GpuFanCurveService.AmdFanUnsafe)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvs());
			PushGamingState();
		}
		else
		{
			if (StartBlocked())
			{
				return;
			}
			string text = await CheckGpuCalibrationRecoveryAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUW());
			if (text != null)
			{
				FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL(), text, DateTime.UtcNow.AddSeconds(-5.0));
			}
			else
			{
				if (StartBlocked())
				{
					return;
				}
				bool? scanWithUv = null;
				HardwareOptimizationService hwOpt = _hwOpt;
				if (hwOpt != null && hwOpt.FanScanShouldAskAboutUndervolt())
				{
					WebConfirmAnswer webConfirmAnswer = await WebConfirmTriAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvu());
					if (webConfirmAnswer != WebConfirmAnswer.Yes && webConfirmAnswer != WebConfirmAnswer.Alt)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvV());
						defaultInterpolatedStringHandler.AppendFormatted(webConfirmAnswer);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
						return;
					}
					scanWithUv = webConfirmAnswer == WebConfirmAnswer.Yes;
					if (StartBlocked())
					{
						return;
					}
				}
				DateTime repStart = DateTime.UtcNow;
				string repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvv();
				string repDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				_tuneBusy = true;
				_fanDismissed = false;
				_fanCts?.Dispose();
				_fanCts = new CancellationTokenSource();
				CancellationToken ct = _fanCts.Token;
				_fanWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE();
				_fanWebProgress = 0;
				PushGamingState();
				Progress<int> progress = new Progress<int>(delegate(int p)
				{
					_fanWebProgress = p;
					PushGamingState();
				});
				string tuneState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSX();
				try
				{
					_ = 0;
					try
					{
						HardwareOptimizationService hwHold = _hwOpt;
						if (hwHold != null)
						{
							bool? onCard;
							bool? held;
							try
							{
								(onCard, held) = await Task.Run(() => hwHold.HoldGpuTuneForFanScan(scanWithUv));
							}
							catch (Exception ex)
							{
								LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvW(), ex);
								_fanWebState = (_settings.Settings.FanScanDone ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
								_fanWebProgress = 0;
								PushGamingState();
								repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL();
								repDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvw();
								GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUW(), repDetail, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
								goto end_IL_02ff;
							}
							tuneState = GpuFanCurveService.ScanTuneState(held, onCard);
							LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvX() + tuneState + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + _settings.Settings.GpuTuneMode + ((!scanWithUv.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvx() : string.Concat(str1: scanWithUv.GetValueOrDefault() ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvZ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvy(), str0: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvY(), str2: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvz())));
						}
						string text2 = await CheckGpuCalibrationRecoveryAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUW());
						if (text2 != null)
						{
							_fanWebState = (_settings.Settings.FanScanDone ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
							_fanWebProgress = 0;
							PushGamingState();
							repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL();
							repDetail = text2;
							return;
						}
						bool flag = await _fanCurve.RunScanAsync(progress, ct, tuneState);
						if (ct.IsCancellationRequested)
						{
							_fanWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
							_fanWebProgress = 0;
							PushGamingState();
							repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWA();
							repDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWa();
							return;
						}
						if (!flag)
						{
							_fanWebState = (_settings.Settings.FanScanDone ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
							_fanWebProgress = 0;
							PushGamingState();
							repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWB();
							object obj2;
							if (!GpuFanCurveService.AmdWriteBlocked)
							{
								if (!GpuFanCurveService.AmdFanUnsafe)
								{
									if (!GpuFanCurveService.FanOwnedByVendorTool)
									{
										if (GpuFanCurveService.ControlSupported)
										{
											string lastAbortReason = _fanCurve.LastAbortReason;
											obj2 = ((lastAbortReason != null) ? (GpuFanCurveService.LastAbortHeadline(_fanCurve) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + lastAbortReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWb());
										}
										else
										{
											obj2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWC();
										}
									}
									else
									{
										obj2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWc();
									}
								}
								else
								{
									obj2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWD();
								}
							}
							else
							{
								obj2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWd() + AmdGpuService.LastWriteError + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
							}
							repDetail = (string)obj2;
							MainWindow mainWindow = this;
							string title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUW();
							string message = (GpuFanCurveService.AmdWriteBlocked ? (TuningConflictService.UserHint() ?? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWF() + AmdGpuService.LastWriteError + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWf())) : (GpuFanCurveService.AmdFanUnsafe ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGU() : ((!GpuFanCurveService.FanOwnedByVendorTool) ? ((!GpuFanCurveService.ControlSupported) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWE() : GpuFanCurveService.LastAbortHeadline(_fanCurve)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWe())));
							mainWindow.GfxAlert(title, message, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
							return;
						}
						if ((_settings.Settings.FanCurveProfile ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() && _settings.Settings.FanCurveRec.Length > 0)
						{
							_settings.Settings.FanCurveProfile = _settings.Settings.FanCurveRec;
							_settings.Save();
							CaptureActiveProfileHw();
						}
						_fanWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH();
						PushGamingState();
						_hwOpt?.RequestSync();
						AgentSettings settings = _settings.Settings;
						repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayc();
						string[] array = new string[9];
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(42, 3);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWG());
						defaultInterpolatedStringHandler2.AppendFormatted(settings.FanIdleTempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWg());
						defaultInterpolatedStringHandler2.AppendFormatted(settings.FanLoadTempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWH());
						defaultInterpolatedStringHandler2.AppendFormatted(settings.FanDefaultPctAtLoad, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
						array[0] = defaultInterpolatedStringHandler2.ToStringAndClear();
						string text3;
						if (!(settings.FanCardAloneTempC > 0.0))
						{
							text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWh();
						}
						else
						{
							defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(17, 2);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWI());
							defaultInterpolatedStringHandler2.AppendFormatted(settings.FanCardAloneTempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czv());
							defaultInterpolatedStringHandler2.AppendFormatted(settings.FanCardAlonePct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
							string text4 = defaultInterpolatedStringHandler2.ToStringAndClear();
							GpuFanCurveService.ScanAnchors scanAnchors = GpuFanCurveService.AnchorsFrom(settings);
							text3 = text4 + ((scanAnchors.Knee.HasValue || scanAnchors.DefPct > 0.0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWi());
						}
						array[1] = text3;
						array[2] = ((!string.IsNullOrEmpty(settings.FanProbePoints)) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWJ() + settings.FanProbePoints + (GpuFanCurveService.AnchorsFrom(settings).Knee.HasValue ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWj() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
						string text5;
						if (!(settings.FanBurnWatts > 0.0))
						{
							text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
						}
						else
						{
							defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(9, 1);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWK());
							defaultInterpolatedStringHandler2.AppendFormatted(settings.FanBurnWatts, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
							text5 = defaultInterpolatedStringHandler2.ToStringAndClear();
						}
						array[3] = text5;
						string text6;
						if (!(settings.FanTargetMinC > 0.0))
						{
							text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
						}
						else
						{
							defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(16, 2);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWk());
							defaultInterpolatedStringHandler2.AppendFormatted(settings.FanTargetMinC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
							defaultInterpolatedStringHandler2.AppendFormatted(settings.FanTargetMaxC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
							text6 = defaultInterpolatedStringHandler2.ToStringAndClear();
						}
						array[4] = text6;
						string text7;
						if (Math.Max(settings.FanScanMinSpinPct, settings.FanMinDutyLearned) <= 0)
						{
							text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
						}
						else
						{
							defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(30, 3);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWL());
							defaultInterpolatedStringHandler2.AppendFormatted(Math.Max(settings.FanScanMinSpinPct, settings.FanMinDutyLearned));
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWl());
							defaultInterpolatedStringHandler2.AppendFormatted(settings.FanScanMinSpinPct);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWM());
							defaultInterpolatedStringHandler2.AppendFormatted(settings.FanMinDutyLearned);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
							text7 = defaultInterpolatedStringHandler2.ToStringAndClear();
						}
						array[5] = text7;
						array[6] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWm();
						array[7] = settings.FanCurveProfile;
						array[8] = GpuFanCurveService.ScanTuneAdminText(tuneState);
						repDetail = string.Concat(array);
						end_IL_02ff:;
					}
					catch (OperationCanceledException)
					{
						_fanWebState = (_settings.Settings.FanScanDone ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
						_fanWebProgress = 0;
						PushGamingState();
						repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWA();
						repDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWa();
					}
					catch (Exception ex3)
					{
						LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWN(), ex3);
						_fanWebState = (_settings.Settings.FanScanDone ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
						_fanWebProgress = 0;
						PushGamingState();
						repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvv();
						repDetail = ex3.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex3.Message;
						GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
					}
				}
				finally
				{
					if (scanWithUv.HasValue)
					{
						HardwareOptimizationService hwRelease = _hwOpt;
						if (hwRelease != null)
						{
							try
							{
								await Task.Run(() => hwRelease.HoldGpuTuneForFanScan(null));
							}
							catch (Exception ex4)
							{
								LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWO(), ex4);
							}
						}
					}
					_tuneBusy = false;
					// Re-reconcile on every exit path (success, failure, cancel):
					// the curve was stopped for the scan and must be re-seated.
					_hwOpt?.RequestSync();
					if (GpuFanCurveService.FanOwnedByVendorTool && repOutcome != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWA() && repOutcome != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvv())
					{
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWo());
						FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWp() + GpuFanCurveService.LastFanPctSeenText + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh(), repStart, null, _fanCurve.LastScanDiagJson);
					}
					else if (repOutcome == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWB() && GpuFanCurveService.AmdFanUnsafe && !GpuFanCurveService.AmdWriteBlocked)
					{
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWQ());
						FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWP(), repDetail, repStart, null, _fanCurve.LastScanDiagJson, ReportViewJson(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biv()));
					}
					else if (repOutcome == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWB() && GpuFanCurveService.StructurallyUnsupported(GpuFanCurveService.ControlSupported, GpuFanCurveService.AmdWriteBlocked, GpuFanCurveService.FanOwnedByVendorTool))
					{
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWq());
						FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWP(), repDetail, repStart, null, _fanCurve.LastScanDiagJson, ReportViewJson(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biv()));
					}
					else
					{
						FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUw(), repOutcome, repDetail, repStart, null, _fanCurve.LastScanDiagJson, ReportViewJson(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biv()));
					}
				}
			}
		}
		bool StartBlocked()
		{
			if (IdentityRefused(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUw()))
			{
				return true;
			}
			if (_tuneBusy || _fanWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE())
			{
				GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
				FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUx(), DateTime.UtcNow.AddSeconds(-5.0));
				return true;
			}
			if (_gameTracker.IsGameActive)
			{
				GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
				FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUy(), DateTime.UtcNow.AddSeconds(-5.0));
				return true;
			}
			return false;
		}
	}

	private void OnFanTargetChanged(int value)
	{
		AgentSettings settings = _settings.Settings;
		if (value <= 0)
		{
			if (settings.FanCurveProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZX())
			{
				settings.FanCurveProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
			}
			_settings.Save();
			PushGamingState();
			_hwOpt?.RequestSync();
		}
		else if (_fanCurve == null || !_fanCurve.TargetSupported())
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efr());
			PushGamingState();
		}
		else
		{
			(int min, int max) tuple = _fanCurve.TargetRange();
			int item = tuple.min;
			int item2 = tuple.max;
			settings.FanTargetTempC = GpuFanCurveService.CapTargetToRange(value, item, item2);
			settings.FanCurveProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZX();
			_settings.Save();
			PushGamingState();
			_hwOpt?.RequestSync();
		}
	}

	private void OnFanProfileChanged(string profile)
	{
		_settings.Settings.FanCurveProfile = (GpuFanCurveService.IsProfileKey(profile) ? profile : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
		_settings.Save();
		_fanHub?.SetSmartProfile(BuildSmartFanProfile());
		PushGamingState();
		_hwOpt?.RequestSync();
	}

	// Read-only projection of the GPU Tuning selection for the Fan Control tab.
	// Both tabs read the same settings and the same zone model; nothing here is
	// persisted or editable from Fan Control.
	private FanControlHub.SmartFanProfile BuildSmartFanProfile()
	{
		try
		{
			string key = _settings.Settings.FanCurveProfile ?? "";
			if (_fanCurve == null || !GpuFanCurveService.IsProfileKey(key))
			{
				return new FanControlHub.SmartFanProfile(key, Array.Empty<double[]>(), 0.0, 0.0, false);
			}
			GpuFanCurveService.FanZones zones = _fanCurve.ZonesFor(key);
			double[][] curve = zones.Points.Select(((double t, double p) pt) => new[] { pt.t, pt.p }).ToArray();
			return new FanControlHub.SmartFanProfile(key, curve, zones.StartC, zones.MinPct, true);
		}
		catch
		{
			return new FanControlHub.SmartFanProfile("", Array.Empty<double[]>(), 0.0, 0.0, false);
		}
	}

	private async Task<bool> PrepareRecipeAsync(string alertTitle, string reportFeature, bool mem)
	{
		_accountApi.Breaker?.Rearm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXL());
		string[] array = GpuInfo.PrimarySignature.Split('|');
		var (values, text) = await RecipeService.FetchAsync((array.Length != 0) ? array[0] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), (array.Length > 1) ? array[1] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXl() + text);
		if ((object)values == null)
		{
			GfxAlert(alertTitle, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			FeatureReport.Report(reportFeature, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXm() + text, DateTime.UtcNow.AddSeconds(-5.0));
			return false;
		}
		if (_tune != null)
		{
			_tune.ActiveRecipe = values;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(77, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXN());
		defaultInterpolatedStringHandler.AppendFormatted(values.Source);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXn());
		defaultInterpolatedStringHandler.AppendFormatted(values.FromServer);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXO());
		defaultInterpolatedStringHandler.AppendFormatted(values.TuneEnabled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vM());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXo());
		defaultInterpolatedStringHandler.AppendFormatted(values.MemOcEnabled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vM());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXP());
		defaultInterpolatedStringHandler.AppendFormatted(values.MaxLevel);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXp());
		defaultInterpolatedStringHandler.AppendFormatted(values.EngineV2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		int gpuTuneRecipeMaxLevel = _settings.Settings.GpuTuneRecipeMaxLevel;
		int num = TuneRecipeService.CeilingToPersist(gpuTuneRecipeMaxLevel, values);
		if (num != gpuTuneRecipeMaxLevel)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXQ());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djp());
			defaultInterpolatedStringHandler.AppendFormatted(gpuTuneRecipeMaxLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXq());
			defaultInterpolatedStringHandler.AppendFormatted(values.Source);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			_settings.Settings.GpuTuneRecipeMaxLevel = num;
			_settings.Save();
		}
		else if (!values.FromServer && gpuTuneRecipeMaxLevel >= 1 && gpuTuneRecipeMaxLevel < 3)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXR());
			defaultInterpolatedStringHandler.AppendFormatted(gpuTuneRecipeMaxLevel);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		bool flag = TuneRecipeService.DisabledToPersist(_settings.Settings.GpuTuneRecipeDisabled, values, mem: false);
		bool flag2 = TuneRecipeService.DisabledToPersist(_settings.Settings.GpuTuneRecipeMemDisabled, values, mem: true);
		if (_settings.Settings.GpuTuneRecipeDisabled != flag || _settings.Settings.GpuTuneRecipeMemDisabled != flag2)
		{
			_settings.Settings.GpuTuneRecipeDisabled = flag;
			_settings.Settings.GpuTuneRecipeMemDisabled = flag2;
			_settings.Save();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXr());
			defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vp());
			defaultInterpolatedStringHandler.AppendFormatted(flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXS());
			defaultInterpolatedStringHandler.AppendFormatted(values.Source);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRD());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXs());
		}
		if (mem ? (!values.MemOcEnabled) : (!values.TuneEnabled))
		{
			GfxAlert(alertTitle, values.Notice ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			FeatureReport.Report(reportFeature, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXt() + values.Source + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh(), DateTime.UtcNow.AddSeconds(-5.0));
			return false;
		}
		return true;
	}

	private string UvReportSummary()
	{
		return UvReportSummaryCore(_settings.Settings) + UvReportDiagnostics();
	}

	internal static string UvReportSummaryCore(AgentSettings s)
	{
		List<string> list = new List<string>();
		if (s.GpuTuneOffsetKhz > 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efS());
			defaultInterpolatedStringHandler.AppendFormatted(s.GpuTuneOffsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		bool flag = s.GpuTuneAmdUvDeltaMv < 0 || s.GpuTuneEffLockMhz > 0 || s.GpuTuneEffCapPcm > 0;
		if (s.GpuTuneAmdUvDeltaMv < 0)
		{
			string item;
			if (!s.GpuTuneAmdUvBoughtClock)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(10, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efs());
				defaultInterpolatedStringHandler2.AppendFormatted(s.GpuTuneAmdUvDeltaMv);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
				item = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(24, 1);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efT());
				defaultInterpolatedStringHandler3.AppendFormatted(s.GpuTuneAmdUvDeltaMv);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eft());
				item = defaultInterpolatedStringHandler3.ToStringAndClear();
			}
			list.Add(item);
		}
		else if (s.GpuTuneUvDeltaMv > 0)
		{
			string item2;
			if (!flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(43, 1);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efU());
				defaultInterpolatedStringHandler4.AppendFormatted(s.GpuTuneUvDeltaMv);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efu());
				item2 = defaultInterpolatedStringHandler4.ToStringAndClear();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(11, 1);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efV());
				defaultInterpolatedStringHandler5.AppendFormatted(s.GpuTuneUvDeltaMv);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
				item2 = defaultInterpolatedStringHandler5.ToStringAndClear();
			}
			list.Add(item2);
		}
		if (s.GpuTunePowerStockW > 0f && s.GpuTunePowerEffW > 0f)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efv());
			defaultInterpolatedStringHandler6.AppendFormatted(s.GpuTunePowerStockW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
			defaultInterpolatedStringHandler6.AppendFormatted(s.GpuTunePowerEffW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
			list.Add(defaultInterpolatedStringHandler6.ToStringAndClear());
		}
		if (s.GpuTuneTempStockC > 0f && s.GpuTuneTempEffC > 0f)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efW());
			defaultInterpolatedStringHandler7.AppendFormatted(s.GpuTuneTempStockC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
			defaultInterpolatedStringHandler7.AppendFormatted(s.GpuTuneTempEffC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
			list.Add(defaultInterpolatedStringHandler7.ToStringAndClear() + ((s.GpuTuneTempEffC > s.GpuTuneTempStockC) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efw() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		}
		string text;
		if (s.GpuTuneAmdCoolPowerPct >= 0)
		{
			if (s.GpuTuneAmdCoolDeltaMhz >= 0)
			{
				if (s.GpuTuneEffLockMhz <= 0)
				{
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler8 = new DefaultInterpolatedStringHandler(7, 1);
					defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaA());
					defaultInterpolatedStringHandler8.AppendFormatted(s.GpuTuneEffLockMhz);
					defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					text = defaultInterpolatedStringHandler8.ToStringAndClear();
				}
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler9 = new DefaultInterpolatedStringHandler(8, 1);
				defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dug());
				defaultInterpolatedStringHandler9.AppendFormatted(s.GpuTuneAmdCoolDeltaMhz);
				defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				text = defaultInterpolatedStringHandler9.ToStringAndClear();
			}
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler10 = new DefaultInterpolatedStringHandler(10, 1);
			defaultInterpolatedStringHandler10.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efX());
			defaultInterpolatedStringHandler10.AppendFormatted(s.GpuTuneAmdCoolPowerPct);
			defaultInterpolatedStringHandler10.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			text = defaultInterpolatedStringHandler10.ToStringAndClear();
		}
		string text2 = text;
		list.Add((text2.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efY() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efx());
		string item3;
		if (s.GpuTuneMaxCoolLockMhz <= 0 && s.GpuTuneAmdMaxCoolDeltaMhz >= 0)
		{
			item3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efy();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler11 = new DefaultInterpolatedStringHandler(32, 3);
			defaultInterpolatedStringHandler11.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efZ());
			defaultInterpolatedStringHandler11.AppendFormatted(s.GpuTuneMaxCoolPowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler11.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
			defaultInterpolatedStringHandler11.AppendFormatted(s.GpuTuneMaxCoolTempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler11.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efz());
			defaultInterpolatedStringHandler11.AppendFormatted(s.GpuTuneMaxCoolPerfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler11.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
			item3 = defaultInterpolatedStringHandler11.ToStringAndClear();
		}
		list.Add(item3);
		list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGA() + s.GpuTuneMode);
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list);
	}

	private string UvReportDiagnostics()
	{
		_ = _settings.Settings;
		List<string> values = new List<string>();
		List<string> list = new List<string>();
		foreach (var (text, text2) in RunDiagnostics())
		{
			list.Add((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo()) ? text2 : (DiagLabel(text) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + text2));
		}
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), values) + Environment.NewLine + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGa() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list);
	}

	private static string DiagLabel(string key)
	{
		if (key != null)
		{
			switch (key.Length)
			{
			case 6:
				switch (key[0])
				{
				case 's':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjT())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGE();
					}
					break;
				case 'r':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGB())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGF();
					}
					break;
				case 'e':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPS())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGf();
					}
					break;
				}
				break;
			case 12:
				switch (key[1])
				{
				case 'o':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGc())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGg();
					}
					break;
				case 'r':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGD())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGH();
					}
					break;
				}
				break;
			case 13:
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGb())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGe();
				}
				break;
			case 5:
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGC())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGG();
				}
				break;
			case 14:
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGd())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGh();
				}
				break;
			}
		}
		return key;
	}

	private IReadOnlyList<(string Key, string Value)> RunDiagnostics()
	{
		AgentSettings settings = _settings.Settings;
		(string Source, string EngineGen) tuple = TuneRecipeService.CacheTelemetry(_settings);
		string item = tuple.Source;
		string item2 = tuple.EngineGen;
		List<(string, string)> list = new List<(string, string)>();
		if (_shadowVerdictPending)
		{
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGI()));
		}
		else if (!string.IsNullOrEmpty(settings.GpuShadowVerdict))
		{
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjT(), settings.GpuShadowVerdict));
		}
		if (!_shadowVerdictPending && !string.IsNullOrEmpty(settings.GpuShadowMaxCoolVerdict))
		{
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGb(), settings.GpuShadowMaxCoolVerdict));
		}
		list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGB(), item));
		list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPS(), item2));
		if (settings.GpuTuneCalibLevel > 0)
		{
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGC(), settings.GpuTuneCalibLevel.ToString()));
		}
		if (settings.GpuTuneCoreFatalKhz > 0)
		{
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGc(), (settings.GpuTuneCoreFatalKhz / 1000).ToString()));
		}
		if (settings.GpuTuneCrashStrikes > 0)
		{
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGD(), settings.GpuTuneCrashStrikes.ToString()));
		}
		if (!string.IsNullOrEmpty(settings.GpuTunePowerOpenFatalSig))
		{
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk()));
		}
		if (!string.IsNullOrEmpty(settings.GpuTuneHwSignature))
		{
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo(), settings.GpuTuneHwSignature));
		}
		return list;
	}

	internal string RunDiagnosticsJson()
	{
		StringBuilder stringBuilder = new StringBuilder(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFj());
		bool flag = true;
		foreach (var (value, value2) in RunDiagnostics())
		{
			if (!flag)
			{
				stringBuilder.Append(',');
			}
			flag = false;
			stringBuilder.Append(JsonSerializer.Serialize(value)).Append(':').Append(JsonSerializer.Serialize(value2));
		}
		return stringBuilder.Append('}').ToString();
	}

	private async Task<string?> CheckGpuCalibrationRecoveryAsync(string alertTitle, bool memoryOnly = false)
	{
		HardwareOptimizationService hw = _hwOpt;
		if (hw == null)
		{
			return null;
		}
		string reason;
		try
		{
			if (await Task.Run(() => memoryOnly ? hw.CanStartGpuMemoryCalibration() : hw.CanStartGpuCalibration()))
			{
				return null;
			}
			reason = hw.GpuRecoveryBlockReason ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guv();
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuW(), ex);
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guw();
		}
		if (!(await OfferGpuSafeRecoveryAsync(alertTitle)))
		{
			GfxAlert(alertTitle, reason, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
		}
		return reason;
	}

	private async Task<bool> OfferGpuSafeRecoveryAsync(string title)
	{
		if (!GpuSafeRecovery.Supported || _cb.ExitForGpuRecovery == null || _tuneBusy || RuntimeStatus.TuneRunning || RuntimeStatus.BenchmarkRunning || _gameTracker.IsGameActive)
		{
			return false;
		}
		if (!(await WebConfirmAsync(title, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())))
		{
			return true;
		}
		if (!GpuSafeRecovery.Start())
		{
			GfxAlert(title, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			return true;
		}
		_cb.ExitForGpuRecovery();
		return true;
	}

	private async void OnTuneRun()
	{
		bool flag = _tune == null || _tuneBusy || IdentityRefused(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gww(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwX());
		if (!flag)
		{
			flag = !(await PrepareRecipeAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gww(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwX(), mem: false));
		}
		if (flag)
		{
			return;
		}
		string text = await CheckGpuCalibrationRecoveryAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gww());
		if (text != null)
		{
			FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL(), text, DateTime.UtcNow.AddSeconds(-5.0));
			return;
		}
		string reason = await _tune.BlockReasonAsync();
		if (reason != null)
		{
			bool flag2 = !AmdIoSession.IsQuarantined;
			if (!flag2)
			{
				flag2 = !(await OfferGpuSafeRecoveryAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gww()));
			}
			if (flag2)
			{
				GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gww(), reason, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			}
			FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL(), reason, DateTime.UtcNow.AddSeconds(-5.0));
		}
		else
		{
			if (_tuneBusy)
			{
				return;
			}
			DateTime repStart = DateTime.UtcNow;
			string repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvv();
			string repDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			string repNotePrefix = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			bool repSummarised = false;
			string runId = Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 12);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxP());
			defaultInterpolatedStringHandler.AppendFormatted(runId);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwx());
			defaultInterpolatedStringHandler.AppendFormatted(AppInfo.Version);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			Dictionary<string, object> dictionary = _tune.ResolvedMemory();
			string[] obj = new string[5]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwY(),
				null,
				null,
				null,
				null
			};
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZV());
			defaultInterpolatedStringHandler.AppendFormatted(Convert.ToInt32(dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYV()]) / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
			obj[1] = defaultInterpolatedStringHandler.ToStringAndClear();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwy());
			defaultInterpolatedStringHandler.AppendFormatted(Convert.ToInt32(dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYv()]) / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
			obj[2] = defaultInterpolatedStringHandler.ToStringAndClear();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwZ());
			defaultInterpolatedStringHandler.AppendFormatted<object>(dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNK()]);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwz());
			defaultInterpolatedStringHandler.AppendFormatted<object>(dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNk()]);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
			obj[3] = defaultInterpolatedStringHandler.ToStringAndClear();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXA());
			defaultInterpolatedStringHandler.AppendFormatted<object>(dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNL()]);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXa());
			defaultInterpolatedStringHandler.AppendFormatted<object>(dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNl()]);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXB());
			defaultInterpolatedStringHandler.AppendFormatted<object>(dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNM()]);
			obj[4] = defaultInterpolatedStringHandler.ToStringAndClear();
			LogService.Info(string.Concat(obj));
			using RunJournal journal = RunJournal.Open(runId);
			journal.Header(runId, AppInfo.Version, GpuTuneService.CurrentHwSignature, dictionary);
			_tune.Journal = journal;
			_tuneBusy = true;
			_uvWebDismissed = false;
			_settings.Settings.UvPanelEmptyRunUtc = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			_uvWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE();
			_uvWebStage = 1;
			_uvWebProgress = 6;
			_uvWebStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOS();
			PushGamingState();
			Progress<string> progress = new Progress<string>(delegate(string t)
			{
				if (t.Length != 0)
				{
					if (t.Length > 2 && t[0] == '@')
					{
						int num = t.IndexOf('|');
						if (num > 1 && int.TryParse(t.Substring(1, num - 1), out var result) && result >= 1 && result <= 7)
						{
							_uvWebStage = result;
							string text5 = t;
							int num2 = num + 1;
							t = text5.Substring(num2, text5.Length - num2);
						}
					}
					_uvWebStatus = t;
					PushGamingState();
				}
			});
			try
			{
				_ = 0;
				try
				{
					_tuneCts?.Dispose();
					_tuneCts = new CancellationTokenSource();
					HardwareOptimizationService hwLift = _hwOpt;
					flag = hwLift != null;
					if (flag)
					{
						flag = !(await Task.Run((Func<bool>)hwLift.LiftGpuTuneForCalibration));
					}
					if (flag)
					{
						_uvWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();
						PushGamingState();
						repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eFL();
						repDetail = hwLift.GpuRecoveryBlockReason ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guv();
						GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gww(), repDetail, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
						return;
					}
					GpuTuneService.TuneResult tuneResult = await _tune.RunAsync(progress, () => _health.LastGpuTempC, _tuneCts.Token, () => _health.LastGpuPowerW, () => _health.LastGpuClockMhz, () => _health.LastGpuThermalMaxC);
					if ((object)tuneResult == null)
					{
						_uvWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();
						PushGamingState();
						if (_tuneCts.IsCancellationRequested)
						{
							repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWA();
							repDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXb();
						}
						else
						{
							repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwa();
							repDetail = _tune.LastStopNote ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWV();
						}
						if (!_tuneCts.IsCancellationRequested)
						{
							string lastStopNote = _tune.LastStopNote;
							if (lastStopNote != null)
							{
								GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gww(), GpuTuneService.CalibrationStopAlertText(lastStopNote, _tune.LastStopLeverKey), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
							}
						}
					}
					if ((object)tuneResult != null)
					{
						repOutcome = ((tuneResult.Outcome.Length > 0) ? tuneResult.Outcome : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayI());
						string outcomeNote = tuneResult.OutcomeNote;
						repNotePrefix = ((outcomeNote != null && outcomeNote.Length > 0) ? (outcomeNote + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
						repSummarised = true;
						repDetail = repNotePrefix + UvReportSummary();
						AgentSettings settings = _settings.Settings;
						if (tuneResult.StableOffsetKhz > 0 || settings.GpuTuneAmdUvDeltaMv < 0 || settings.GpuTuneUvDeltaMv > 0 || settings.GpuTuneEffLockMhz > 0 || settings.GpuTuneEffCapPcm > 0 || settings.GpuTuneMaxCoolLockMhz > 0 || settings.GpuTuneAmdMaxCoolDeltaMhz < 0)
						{
							_uvWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM();
							_uvWebProgress = 100;
							string text2 = _settings.Settings.GpuTuneMode ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
							if ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() || (text2 != null && text2.Length == 0)) ? true : false)
							{
								OnTuneModeChanged(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO());
							}
							BuildProfileCards(out HashSet<string> disabledKeys, out string recommendedKey);
							string text3 = ProfileAppToWeb(_settings.Settings.GpuTuneMode);
							if (disabledKeys.Contains(text3))
							{
								string text4 = ProfileWebToApp(recommendedKey ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu());
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(101, 2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXC());
								defaultInterpolatedStringHandler.AppendFormatted(text3);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXc());
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXD());
								defaultInterpolatedStringHandler.AppendFormatted(text4);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
								LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
								OnTuneModeChanged(text4);
							}
							SetUvWebResults(tuneResult.StableOffsetKhz, tuneResult.BaselineMpxs, tuneResult.TunedMpxs, tuneResult.TempStockC, tuneResult.TempEffC, tuneResult.PowerStockW, tuneResult.PowerEffW, log: true);
							PushGamingState();
						}
						else
						{
							if (_tune.LastStopNote == null)
							{
								_settings.Settings.UvPanelEmptyRunUtc = DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy());
								_settings.Save();
							}
							_uvWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();
							PushGamingState();
							string lastStopNote2 = _tune.LastStopNote;
							if (lastStopNote2 != null)
							{
								repDetail = lastStopNote2;
							}
							MainWindow mainWindow = this;
							string title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gww();
							string lastStopNote3 = _tune.LastStopNote;
							mainWindow.GfxAlert(title, (lastStopNote3 != null) ? (lastStopNote3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXd()) : (tuneResult.OutcomeNote ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOr()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sE());
						}
					}
					else
					{
						repOutcome = ((_tuneCts?.IsCancellationRequested ?? false) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GWA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwa());
						repDetail = _tune.LastStopNote ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					}
				}
				catch (Exception ex)
				{
					LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXE(), ex);
					_uvWebState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();
					PushGamingState();
					repOutcome = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvv();
					repDetail = ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message;
					GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gww(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
				}
			}
			finally
			{
				HardwareOptimizationService hwBack = _hwOpt;
				if (hwBack != null)
				{
					try
					{
						await Task.Run(() => hwBack.HoldGpuTuneForFanScan(null));
					}
					catch (Exception ex2)
					{
						LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXF(), ex2);
					}
				}
				_tuneBusy = false;
				_shadowVerdictPending = true;
				try
				{
					journal.End(repOutcome, repSummarised ? (repNotePrefix + UvReportSummary()) : repDetail);
				}
				finally
				{
					_shadowVerdictPending = false;
				}
				journal.Dispose();
				_tune.Journal = null;
				EngineShadow.Compare(journal.Path, runId, _settings);
				if (repSummarised)
				{
					repDetail = repNotePrefix + UvReportSummary();
				}
				FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwX(), repOutcome, repDetail, repStart, runId, RunDiagnosticsJson(), ReportViewJson(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNS()));
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxP() + runId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXf() + repOutcome);
			}
		}
	}

	private void InitGamingServices()
	{
		if (_hwOpt != null)
		{
			_ramRelHandler = delegate
			{
				try
				{
					if (base.IsHandleCreated && !base.IsDisposed)
					{
						BeginInvoke(PushGamingState);
					}
				}
				catch
				{
				}
			};
			_hwOpt.RamReleaseChanged += _ramRelHandler;
		}
		_cleanup = new CleanupService();
		_adv = new AdvancedTweaksService();
		_tune = new GpuTuneService(_settings, _gameTracker)
		{
			FanCurve = _fanCurve,
			LiveGpuRead = () => _health.ReadGpuLive()
		};
		if (_hwOpt != null)
		{
			_bench = new GamingBenchmarkService(_hwOpt, _health, _gameTracker);
		}
	}

	private void OnHwGridToggled(string key, bool on)
	{
		if (HardwareOptimizationService.IsPersistentCard(key))
		{
			OnPersistentToggled(key, on);
			return;
		}
		if (key != null)
		{
			switch (key.Length)
			{
			case 3:
				switch (key[0])
				{
				case 'r':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI())
					{
						_settings.Settings.HwOptRamTrim = on;
					}
					break;
				case 'w':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF())
					{
						_settings.Settings.HwOptStopServices = on;
					}
					break;
				case 't':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGi())
					{
						_settings.Settings.HwOptGpuPowerMax = on;
					}
					break;
				case 'c':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGJ())
					{
						_settings.Settings.HwOptCcdLock = on;
					}
					break;
				case 'd':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGj())
					{
						_settings.Settings.HwOptGameDvr = on;
					}
					break;
				}
				break;
			case 6:
				switch (key[3])
				{
				case 'p':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGk())
					{
						_settings.Settings.HwOptCpuPriority = on;
					}
					break;
				case 't':
					if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGL())
					{
						_settings.Settings.HwOptCpuThrottle = on;
					}
					break;
				}
				break;
			case 4:
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGK())
				{
					_settings.Settings.HwOptGpuMaxPerf = on;
					_settings.Save();
					_hwOpt?.RequestSync();
					PushGamingState();
					return;
				}
				break;
			case 8:
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGl())
				{
					_settings.Settings.HwOptGameMode = on;
				}
				break;
			case 2:
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGM())
				{
					_settings.Settings.HwOptMmProfile = on;
				}
				break;
			case 9:
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGm())
				{
					_settings.Settings.HwOptPowerPlan = on;
				}
				break;
			}
		}
		_settings.Save();
		_hwOpt?.RequestSync();
		PushGamingState();
	}

	private async void OnPersistentToggled(string key, bool on)
	{
		AgentSettings s = _settings.Settings;
		bool prev;
		if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRY()))
		{
			if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRy()))
			{
				return;
			}
			prev = s.HwOptDoUpload;
			s.HwOptDoUpload = on;
		}
		else
		{
			prev = s.HwOptBgApps;
			s.HwOptBgApps = on;
		}
		_settings.Save();
		PushGamingState();
		bool ok = false;
		try
		{
			bool flag = _hwOpt != null;
			if (flag)
			{
				flag = await _hwOpt.SetPersistentTweakAsync(key, on);
			}
			ok = flag;
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwi());
			defaultInterpolatedStringHandler.AppendFormatted(key);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GOI());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (base.IsDisposed)
		{
			return;
		}
		if (!ok)
		{
			if (on && _hwOpt != null)
			{
				try
				{
					await _hwOpt.SetPersistentTweakAsync(key, on: false);
				}
				catch
				{
				}
				if (base.IsDisposed)
				{
					return;
				}
			}
			if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRY())
			{
				s.HwOptBgApps = prev;
			}
			else
			{
				s.HwOptDoUpload = prev;
			}
			_settings.Save();
			PushGamingState();
			GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
		}
		if (!base.IsDisposed)
		{
			PushGamingState();
		}
	}

	private async void OnRamReleaseNow()
	{
		if (_hwOpt == null || _ramRelClicked || _hwOpt.RamReleaseBusy)
		{
			PushGamingState();
			return;
		}
		_ramRelClicked = true;
		PushGamingState();
		try
		{
			await _hwOpt.ReleaseRamNowAsync();
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwK() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex.Message);
		}
		finally
		{
			_ramRelClicked = false;
		}
		if (!base.IsDisposed)
		{
			PushGamingState();
		}
	}

	private object RamReleaseForWeb()
	{
		RamReleaseRecord ramReleaseLast = _settings.Settings.RamReleaseLast;
		bool busy = _ramRelClicked || (_hwOpt?.RamReleaseBusy ?? false);
		bool failed = _hwOpt?.RamReleaseFailed ?? false;
		string failReason = RamFailReasonForWeb(_hwOpt?.RamReleaseFailReason ?? string.Empty);
		string failDevice = _hwOpt?.RamReleaseFailDevice ?? string.Empty;
		string lastKnownHelperVersion = NetworkHelperClient.LastKnownHelperVersion;
		bool has = ramReleaseLast != null;
		long when = ((ramReleaseLast == null) ? 0 : new DateTimeOffset(DateTime.SpecifyKind(ramReleaseLast.WhenUtc, DateTimeKind.Utc), TimeSpan.Zero).ToUnixTimeMilliseconds());
		string game = ramReleaseLast?.Game ?? string.Empty;
		bool manual = ramReleaseLast?.Manual ?? false;
		double before = ((ramReleaseLast == null) ? 0.0 : Math.Round((double)ramReleaseLast.BeforeBytes / 1073741824.0, 1));
		double after = ((ramReleaseLast == null) ? 0.0 : Math.Round((double)ramReleaseLast.AfterBytes / 1073741824.0, 1));
		double total = ((ramReleaseLast == null) ? 0.0 : Math.Round((double)ramReleaseLast.TotalBytes / 1073741824.0, 1));
		bool purged = ramReleaseLast?.Purged ?? false;
		List<string> apps = ramReleaseLast?.Apps ?? new List<string>();
		bool hasValue = (_hwOpt?.RamReleaseNotNeededUtc).HasValue;
		DateTime? dateTime = _hwOpt?.RamReleaseNotNeededUtc;
		long notNeededWhen = ((!dateTime.HasValue) ? 0 : new DateTimeOffset(DateTime.SpecifyKind(dateTime.GetValueOrDefault(), DateTimeKind.Utc), TimeSpan.Zero).ToUnixTimeMilliseconds());
		return new
		{
			busy = busy,
			failed = failed,
			failReason = failReason,
			failDevice = failDevice,
			helperVer = lastKnownHelperVersion,
			has = has,
			when = when,
			game = game,
			manual = manual,
			before = before,
			after = after,
			total = total,
			purged = purged,
			apps = apps,
			notNeeded = hasValue,
			notNeededWhen = notNeededWhen
		};
	}

	internal static string RamFailReasonForWeb(string reason, string? helperVersion = null)
	{
		if (!string.Equals(reason, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEY(), StringComparison.Ordinal))
		{
			return reason;
		}
		if (!Version.TryParse(helperVersion ?? NetworkHelperClient.LastKnownHelperVersion, out Version result) || !(result < new Version(1, 67)))
		{
			return reason;
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL();
	}

	private static void OpenExternal(string url)
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri result) || (result.Scheme != Uri.UriSchemeHttp && result.Scheme != Uri.UriSchemeHttps))
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGo() + url + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = result.AbsoluteUri,
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGS() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	private void OnGfxSuiteToggled(bool on)
	{
		if (_settings.Settings.GpuSuiteOn == on)
		{
			return;
		}
		_settings.Settings.GpuSuiteOn = on;
		_settings.Save();
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGs() + (on ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGT());
		HardwareOptimizationService hw = _hwOpt;
		if (hw != null)
		{
			Task.Run(delegate
			{
				hw.OnGpuProfileChanged(forceToCard: true);
				if (!on)
				{
					hw.ClearGpuTunePin();
				}
				hw.RequestSync();
			});
		}
		PushGamingState();
	}

	private object? MemCrashForWeb()
	{
		AgentSettings settings = _settings.Settings;
		if (settings.GpuTuneMemCrashKhz <= 0)
		{
			return null;
		}
		GpuVendor vendor = ((!GpuTuneService.MemCrashVendorIsAmd(settings)) ? GpuVendor.Nvidia : GpuVendor.Amd);
		int? num = GpuTuneService.MemCrashCapNow(settings);
		int? cap;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			cap = MemOffsetUnits.DisplayMhz(valueOrDefault, vendor);
		}
		else
		{
			cap = null;
		}
		int failed = MemOffsetUnits.DisplayMhz(settings.GpuTuneMemCrashKhz, vendor);
		bool otherCard = !num.HasValue;
		int num2;
		if (num.HasValue)
		{
			int valueOrDefault2 = num.GetValueOrDefault();
			num2 = ((GpuTuneService.MemFinalOffsetKhz(settings.GpuTuneMemLastCleanKhz, settings.GpuTuneMemProfile, null) > valueOrDefault2) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		return new
		{
			cap = cap,
			failed = failed,
			otherCard = otherCard,
			bound = ((byte)num2 != 0)
		};
	}

	private static string ProfileWebToApp(string? w)
	{
		if (!(w == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTD()))
		{
			if (!(w == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()))
			{
				if (w == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir();
	}

	private static string ProfileAppToWeb(string? a)
	{
		if (!(a == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir()))
		{
			if (!(a == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO()))
			{
				if (a == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTD();
	}

	private object FanForWeb()
	{
		MainWindow mainWindow = this;
		AgentSettings s = _settings.Settings;
		double num = Math.Round(s.FanIdleTempC);
		double num2 = Math.Round(GpuFanCurveService.LoadForDisplayOf(s));
		bool amdFanNotOfferedForPage = GpuFanCurveService.AmdFanNotOfferedForPage;
		bool flag = !GpuFanCurveService.FanOfferedForVendor(GpuInfo.Primary);
		bool flag2 = amdFanNotOfferedForPage;
		bool num3 = amdFanNotOfferedForPage || flag;
		string fanWebState = _fanWebState;
		bool offered = !num3;
		string notOfferedText = ((!flag2) ? (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGU());
		int fanWebProgress = _fanWebProgress;
		string fanCurveProfile = s.FanCurveProfile;
		string fanCurveRec = s.FanCurveRec;
		bool fanScanDone = s.FanScanDone;
		int idle = (int)num;
		int load = (int)num2;
		int? live = _fanCurve?.LiveTargetPct;
		float? lastGpuTempC = _health.LastGpuTempC;
		int? liveTemp;
		if (lastGpuTempC.HasValue)
		{
			float valueOrDefault = lastGpuTempC.GetValueOrDefault();
			liveTemp = (int)Math.Round(valueOrDefault);
		}
		else
		{
			liveTemp = null;
		}
		lastGpuTempC = _health.LastGpuFanRpm;
		int? liveRpm;
		if (lastGpuTempC.HasValue)
		{
			float valueOrDefault2 = lastGpuTempC.GetValueOrDefault();
			liveRpm = (int)Math.Round(valueOrDefault2);
		}
		else
		{
			liveRpm = null;
		}
		GpuFanCurveService fanCurve = _fanCurve;
		int? liveZone = ((fanCurve != null && fanCurve.LoopActive) ? new int?(fanCurve.LiveZone) : null);
		lastGpuTempC = _health.LastGpuFanPct;
		int? liveFanPct;
		if (lastGpuTempC.HasValue)
		{
			float valueOrDefault3 = lastGpuTempC.GetValueOrDefault();
			liveFanPct = (int)Math.Round(valueOrDefault3);
		}
		else
		{
			liveFanPct = null;
		}
		lastGpuTempC = _health.LastGpuPowerW;
		int? liveWatts;
		if (lastGpuTempC.HasValue)
		{
			float valueOrDefault4 = lastGpuTempC.GetValueOrDefault();
			if (valueOrDefault4 > 0f)
			{
				liveWatts = (int)Math.Round(valueOrDefault4);
				goto IL_01eb;
			}
		}
		liveWatts = null;
		goto IL_01eb;
		IL_01eb:
		return new
		{
			state = fanWebState,
			offered = offered,
			notOfferedText = notOfferedText,
			progress = fanWebProgress,
			profile = fanCurveProfile,
			rec = fanCurveRec,
			scanDone = fanScanDone,
			idle = idle,
			load = load,
			live = live,
			liveTemp = liveTemp,
			liveRpm = liveRpm,
			liveZone = liveZone,
			liveFanPct = liveFanPct,
			liveWatts = liveWatts,
			loopOn = (_fanCurve?.LoopActive ?? false),
			holding = (_fanCurve?.HoldingControl ?? false),
			floorPct = 30,
			whyText = FanWhyText(),
			targetMin = (int)Math.Round(s.FanTargetMinC),
			targetMax = (int)Math.Round(s.FanTargetMaxC),
			targetOn = (s.FanCurveProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZX()),
			targetTemp = (int)Math.Round(DefaultFanTarget(s)),
			targetSupported = (_fanCurve?.TargetSupported() ?? false),
			targetEstPct = (_fanCurve?.EstimateFanPctFor(DefaultFanTarget(s)) ?? 0),
			targetUnreachable = (_fanCurve?.TargetUnreachable ?? false),
			slopeTrusted = s.FanSlopeTrusted,
			burnWatts = (int)Math.Round(s.FanBurnWatts),
			burnPct = (int)Math.Round(s.FanBurnPowerPct),
			burnSaturated = s.FanBurnSaturated,
			silent = Prof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()),
			balanced = Prof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()),
			cool = Prof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu())
		};
		object Prof(string key)
		{
			if (!s.FanScanDone || _fanCurve == null)
			{
				return new
				{
					tempC = 0,
					fanPct = 0,
					dTemp = 0,
					curve = Array.Empty<object>(),
					zones = (object)null
				};
			}
			(double tempC, int fanPct) tuple = _fanCurve.PredictEquilibrium(key);
			double item = tuple.tempC;
			int item2 = tuple.fanPct;
			GpuFanCurveService.FanZones fanZones = _fanCurve.ZonesFor(key);
			var curve = fanZones.Points.Select(((double t, double p) pt) => new
			{
				t = Math.Round(pt.t, 1),
				p = Math.Round(pt.p)
			}).ToArray();
			int dTemp = (int)Math.Round(GpuFanCurveService.LoadForDisplayOf(s) - item);
			var zones = new
			{
				start = Math.Round(fanZones.StartC),
				stop = Math.Round(fanZones.StopC),
				holdEnd = Math.Round(fanZones.HoldEndC),
				recoverEnd = Math.Round(fanZones.RecoverEndC),
				safety = 85,
				fanStop = fanZones.FanStop,
				minPct = fanZones.MinPct
			};
			return new
			{
				tempC = (int)item,
				fanPct = item2,
				dTemp = dTemp,
				curve = curve,
				zones = zones
			};
		}
	}

	private static double DefaultFanTarget(AgentSettings s)
	{
		if (s.FanTargetTempC > 0.0)
		{
			return s.FanTargetTempC;
		}
		double num = GpuFanCurveService.LoadForDisplayOf(s);
		if (!(s.FanTargetMaxC > 0.0))
		{
			return num;
		}
		return Math.Clamp(num, s.FanTargetMinC, Math.Max(s.FanTargetMinC, s.FanTargetMaxC));
	}

	private string FanWhyText()
	{
		AgentSettings settings = _settings.Settings;
		if (!settings.FanScanDone || settings.FanLoadTempC <= 0.0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		int num = (int)Math.Round(GpuFanCurveService.LoadForDisplayOf(settings));
		double num2 = Math.Abs(settings.FanCoolSlopeCPerPct) * 10.0;
		string fanCurveRec = settings.FanCurveRec;
		string text = ((!(fanCurveRec == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt())) ? ((!(fanCurveRec == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu())) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGV()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGu());
		string value = text;
		string value2 = ((num2 >= 0.5) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGW() + Fa(num2.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGw()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGX());
		defaultInterpolatedStringHandler.AppendFormatted(Fa(num.ToString()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGx());
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGY());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGy());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private int _scanSeq;

	private object ScanLockForWeb()
	{
		if (_uvWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE())
		{
			return new
			{
				busy = true,
				cancel = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebV(),
				title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGZ(),
				scanId = ++_scanSeq,
				connecting = false,
				factoryRecoveryPending = false
			};
		}
		string memWebState = _memWebState;
		if (memWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE() || ((memWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efJ()) ? true : false))
		{
			return new
			{
				busy = true,
				cancel = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebv(),
				title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGz(),
				scanId = ++_scanSeq,
				connecting = false,
				factoryRecoveryPending = false
			};
		}
		if (_fanWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE())
		{
			return new
			{
				busy = true,
				cancel = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCf(),
				title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egA(),
				scanId = ++_scanSeq,
				connecting = false,
				factoryRecoveryPending = false
			};
		}
		return new
		{
			busy = false,
			cancel = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			scanId = 0,
			connecting = false,
			factoryRecoveryPending = false
		};
	}

	private string McPerfText()
	{
		double gpuTuneMaxCoolPerfPct = _settings.Settings.GpuTuneMaxCoolPerfPct;
		if (gpuTuneMaxCoolPerfPct <= 0.0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		double num = 100.0 - gpuTuneMaxCoolPerfPct;
		if (!(num < 1.0))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ega() + Fa(num.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egB();
	}

	private static string McDelta(float stockV, float effV, string unit, double floor)
	{
		if (!(stockV > 0f) || !(effV > 0f) || !((double)(stockV - effV) >= floor - 0.001))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + (stockV - effV).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) + unit;
	}

	private double ScoreFloorPct()
	{
		AgentSettings settings = _settings.Settings;
		if (!(settings.GpuNoiseHwSignature == GpuTuneService.CurrentHwSignature) || !(settings.GpuNoiseScorePct > 0.0) || !settings.GpuNoisePinned)
		{
			return 0.5;
		}
		return Math.Max(2.0 * settings.GpuNoiseScorePct, 0.15);
	}

	private object[]? BuildProfileCards()
	{
		HashSet<string> disabledKeys;
		string recommendedKey;
		return BuildProfileCards(out disabledKeys, out recommendedKey);
	}

	private object[]? BuildProfileCards(out HashSet<string> disabledKeys, out string? recommendedKey)
	{
		disabledKeys = new HashSet<string>();
		recommendedKey = null;
		AgentSettings s = _settings.Settings;
		bool flag = GpuTuneService.CalibrationVendorIsAmd(_settings.Settings);
		if (!HardwareReport.AnyProfileStored(s, flag))
		{
			return null;
		}
		(double, double) tuple = ReportFloors();
		double tF = tuple.Item1;
		double wF = tuple.Item2;
		double sF = ScoreFloorPct();
		float stockW = s.GpuTunePowerStockW;
		float stockHot = s.GpuTuneStockHotC;
		float stockFan = s.GpuTuneStockFanPct;
		double gpuTuneBaselineMpxs = s.GpuTuneBaselineMpxs;
		double gainPct = ((gpuTuneBaselineMpxs > 0.0 && s.GpuTuneTunedMpxs > 0.0) ? ((s.GpuTuneTunedMpxs / gpuTuneBaselineMpxs - 1.0) * 100.0) : 0.0);
		ProfileVec profileVec = new ProfileVec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTD(), s.GpuTuneOffsetKhz > 0 || (flag && s.GpuTuneAmdPerfWithUv), gainPct, gpuTuneBaselineMpxs > 0.0 && s.GpuTuneTunedMpxs > 0.0, s.GpuTunePerfPowerW, s.GpuTunePerfHotC, s.GpuTunePerfFanPct);
		bool flag2 = (s.GpuTuneAmdUvDeltaMv < 0 && !s.GpuTuneAmdUvBoughtClock) || s.GpuTuneAmdCoolDeltaMhz < 0 || s.GpuTuneAmdCoolPowerPct < 0;
		bool flag3 = s.GpuTuneEffLockMhz > 0 || s.GpuTuneEffCapPcm > 0;
		ProfileVec profileVec2 = new ProfileVec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu(), flag ? flag2 : flag3, flag ? s.GpuTuneAmdUvGainPct : 0.0, (!flag) ? flag3 : (flag2 && s.GpuTuneAmdUvGainPct != 0.0), s.GpuTunePowerEffW, s.GpuTuneEffHotC, s.GpuTuneEffFanPct);
		ProfileVec profileVec3 = new ProfileVec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg(), (!flag) ? (s.GpuTuneMaxCoolLockMhz > 0) : (s.GpuTuneAmdMaxCoolDeltaMhz < 0 && !GpuTuneService.AmdMaxCoolBlocked(s)), (s.GpuTuneMaxCoolPerfPct > 0.0) ? (s.GpuTuneMaxCoolPerfPct - 100.0) : 0.0, s.GpuTuneMaxCoolPerfPct > 0.0, s.GpuTuneMaxCoolPowerW, s.GpuTuneMaxCoolHotC, s.GpuTuneMaxCoolFanPct);
		ProfileVec profileVec4 = new ProfileVec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayl(), Valid: true, 0.0, gpuTuneBaselineMpxs > 0.0, stockW, stockHot, stockFan);
		ProfileVec[] all = new ProfileVec[4] { profileVec, profileVec2, profileVec3, profileVec4 };
		List<object> list = new List<object>();
		ProfileVec[] array = new ProfileVec[3] { profileVec, profileVec2, profileVec3 }.Select((ProfileVec v) => (v.Valid && DominatedBy(v) == null) ? v : v with
		{
			Valid = false
		}).ToArray();
		string text = (recommendedKey = RecommendKey(array[0], array[1], array[2], sF, wF));
		ProfileVec[] array2 = new ProfileVec[3] { profileVec, profileVec2, profileVec3 };
		foreach (ProfileVec profileVec5 in array2)
		{
			string text2;
			bool flag4;
			bool flag5;
			List<object> list2;
			string key;
			string text4;
			string text5;
			char c;
			if (!profileVec5.Valid)
			{
				text2 = ((!flag) ? s.GpuTuneCoolBlockedReason : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				if (flag && profileVec5.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())
				{
					(bool, int) tuple2 = GpuTuneService.AmdMaxCoolMemoryOf(s);
					string text3 = GpuTuneService.MaxCoolCardReason(tuple2.Item1, tuple2.Item2, s.GpuTuneAmdMaxCoolCrash, s.GpuTuneAmdMaxCoolDeltaMhz < 0 && GpuTuneService.AmdMaxCoolBlocked(s));
					if (text3 != null && text3.Length > 0)
					{
						text2 = text3;
					}
				}
				flag4 = ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egb() || text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egC() || text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSB()) ? true : false);
				flag5 = text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQj();
				disabledKeys.Add(profileVec5.Key);
				list2 = list;
				key = profileVec5.Key;
				text4 = LegacyTitle(profileVec5.Key);
				if (text2 != null)
				{
					switch (text2.Length)
					{
					case 7:
						break;
					case 10:
						goto IL_0829;
					case 13:
						goto IL_08f1;
					case 8:
						goto IL_093d;
					default:
						goto IL_0957;
					case 6:
						goto IL_0963;
					}
					c = text2[0];
					if (c != 'c')
					{
						if (c == 'n' && text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQj())
						{
							text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egd();
							goto IL_0841;
						}
					}
					else if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSb())
					{
						goto IL_0931;
					}
				}
				goto IL_0957;
			}
			string domBy = DominatedBy(profileVec5);
			if (domBy != null)
			{
				disabledKeys.Add(profileVec5.Key);
				ProfileVec profileVec6 = all.First((ProfileVec x) => x.Key == domBy);
				List<object> list3 = new List<object>();
				if (profileVec5.GainPct != 0.0 || profileVec6.GainPct != 0.0)
				{
					bool flag6 = profileVec5.GainKnown && profileVec6.GainKnown && Math.Abs(profileVec5.GainPct - profileVec6.GainPct) < sF;
					list3.Add(new
					{
						l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egJ(),
						r = Pm(profileVec5.GainPct) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egj() + Pm(profileVec6.GainPct) + (flag6 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
					});
				}
				if (profileVec5.W > 0f && profileVec6.W > 0f)
				{
					list3.Add(new
					{
						l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egk(),
						r = AbsFa(profileVec5.W, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egj() + AbsFa(profileVec6.W, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egL()
					});
				}
				if (profileVec5.Hot > 0f && profileVec6.Hot > 0f)
				{
					list3.Add(new
					{
						l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmD(),
						r = AbsFa(profileVec5.Hot, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egj() + AbsFa(profileVec6.Hot, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egl()
					});
				}
				if (profileVec5.Fan > 0f && profileVec6.Fan > 0f)
				{
					list3.Add(new
					{
						l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egM(),
						r = Ltr(AbsFa(profileVec5.Fan, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egj() + Ltr(AbsFa(profileVec6.Fan, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD())
					});
				}
				list.Add(new
				{
					key = profileVec5.Key,
					state = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ(),
					title = LegacyTitle(profileVec5.Key),
					sub = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
					msg = ((domBy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayl()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egm() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egf()),
					note = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egG(),
					why = list3.ToArray(),
					rows = Array.Empty<object>(),
					foot = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
					ic = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
					rec = false
				});
			}
			else
			{
				list.Add(BuildCard(profileVec5, Delta(profileVec5), sF, wF, tF, 3f, TempFanCell, text == profileVec5.Key));
			}
			continue;
			IL_0963:
			if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egb())
			{
				text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egc();
				goto IL_0841;
			}
			goto IL_0957;
			IL_0829:
			if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSc())
			{
				text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egF();
				goto IL_0841;
			}
			goto IL_0957;
			IL_0841:
			string key2 = key;
			string state = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ();
			string title = text4;
			string sub = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			string msg = text5;
			string note = (flag5 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egi() : (flag4 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egI() : ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSb()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egh() : ((!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSC())) ? ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSc()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egg() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egG()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egH()))));
			list2.Add(new
			{
				key = key2,
				state = state,
				title = title,
				sub = sub,
				msg = msg,
				note = note,
				why = Array.Empty<object>(),
				rows = Array.Empty<object>(),
				foot = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
				ic = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
				rec = false
			});
			continue;
			IL_0931:
			text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ege();
			goto IL_0841;
			IL_093d:
			if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egC())
			{
				text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egD();
				goto IL_0841;
			}
			goto IL_0957;
			IL_0957:
			text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egf();
			goto IL_0841;
			IL_08f1:
			c = text2[8];
			if (c != 'f')
			{
				if (c == 'r' && text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSC())
				{
					goto IL_0931;
				}
			}
			else if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSB())
			{
				text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egE();
				goto IL_0841;
			}
			goto IL_0957;
		}
		return list.ToArray();
		(float? w, float? hot, float? fan) Delta(ProfileVec v)
		{
			string key3 = v.Key;
			(float, float) tuple3 = ((!(key3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu())) ? ((!(key3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())) ? ((stockHot > 0f && v.Hot > 0f) ? stockHot : 0f, (stockHot > 0f && v.Hot > 0f) ? v.Hot : 0f) : PickTemp(v.Hot, s.GpuTuneMaxCoolTempC, s.GpuTuneTempStockC)) : PickTemp(v.Hot, s.GpuTuneTempEffC, s.GpuTuneTempStockC));
			(float, float) tuple4 = tuple3;
			float item = tuple4.Item1;
			float item2 = tuple4.Item2;
			bool gpuTuneFanPinHeld = s.GpuTuneFanPinHeld;
			return (w: (stockW > 0f && v.W > 0f) ? new float?(v.W - stockW) : null, hot: (gpuTuneFanPinHeld && item > 0f && item2 > 0f) ? new float?(item2 - item) : null, fan: (gpuTuneFanPinHeld && stockFan > 0f && v.Fan > 0f) ? new float?(v.Fan - stockFan) : null);
		}
		string? DominatedBy(ProfileVec a)
		{
			return all.FirstOrDefault((ProfileVec b) => b.Key != a.Key && Dominates(b, a))?.Key;
		}
		bool Dominates(ProfileVec b, ProfileVec a)
		{
			if (!a.Valid || !b.Valid)
			{
				return false;
			}
			bool flag10 = a.GainKnown && b.GainKnown;
			bool num = (!a.GainKnown || (b.GainKnown && b.GainPct >= a.GainPct - sF)) && (a.W <= 0f || (b.W > 0f && (double)b.W <= (double)a.W + wF)) && (a.Hot <= 0f || (b.Hot > 0f && (double)b.Hot <= (double)a.Hot + tF)) && (a.Fan <= 0f || (b.Fan > 0f && b.Fan <= a.Fan + 3f));
			bool flag11 = (flag10 && b.GainPct >= a.GainPct + sF) || (a.W > 0f && b.W > 0f && (double)b.W <= (double)a.W - wF) || (a.Hot > 0f && b.Hot > 0f && (double)b.Hot <= (double)a.Hot - tF) || (a.Fan > 0f && b.Fan > 0f && b.Fan <= a.Fan - 3f);
			return num && flag11;
		}
		(float Stock, float Prof) PickTemp(float profHot, float profEdge, float stockEdge)
		{
			if (!(stockHot > 0f) || !(profHot > 0f))
			{
				if (!(stockEdge > 0f) || !(profEdge > 0f))
				{
					return (Stock: 0f, Prof: 0f);
				}
				return (Stock: stockEdge, Prof: profEdge);
			}
			return (Stock: stockHot, Prof: profHot);
		}
		string TempFanCell(float? dHot, float? dFan)
		{
			List<string> list4 = new List<string>();
			if (dHot.HasValue)
			{
				float valueOrDefault = dHot.GetValueOrDefault();
				if ((double)Math.Abs(valueOrDefault) >= tF)
				{
					list4.Add(Ltr(((valueOrDefault > 0f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ega()) + AbsFa(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egl());
				}
			}
			if (dFan.HasValue)
			{
				float valueOrDefault2 = dFan.GetValueOrDefault();
				if (Math.Abs(valueOrDefault2) >= 3f)
				{
					list4.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUZ() + Ltr(((valueOrDefault2 > 0f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ega()) + AbsFa(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD()));
					goto IL_00f5;
				}
			}
			if (dHot.HasValue && (double)dHot.GetValueOrDefault() <= 0.0 - tF)
			{
				list4.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUz());
			}
			goto IL_00f5;
			IL_00f5:
			if (list4.Count > 0)
			{
				return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), list4);
			}
			if (dHot.HasValue && dFan.HasValue)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuA();
			}
			if (dHot.HasValue)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gua();
			}
			if (dFan.HasValue)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuB();
			}
			bool flag7 = stockHot <= 0f;
			bool flag8 = stockFan <= 0f;
			bool flag9 = !s.GpuTuneFanPinHeld && stockFan > 0f;
			if (flag7 && flag9)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gub();
			}
			if (flag9)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuC();
			}
			if (flag7 && flag8)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guc();
			}
			if (flag7)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuD();
			}
			if (flag8)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gud();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
		}
	}

	private string Pm(double pct)
	{
		return Ltr(((pct >= 0.0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ega()) + Fa(Math.Abs(pct).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD());
	}

	private static string AbsFa(double d, string fmt = "0")
	{
		return Fa(Math.Abs(d).ToString(fmt));
	}

	private static string Ltr(string s)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egN() + s + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egn();
	}

	private static string LegacyTitle(string key)
	{
		if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTD()))
		{
			if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ego();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egP();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egO();
	}

	private string? RecommendKey(ProfileVec perf, ProfileVec eff, ProfileVec mc, double sF, double wF)
	{
		float gpuTunePowerStockW = _settings.Settings.GpuTunePowerStockW;
		bool flag = gpuTunePowerStockW <= 0f || eff.W <= 0f || (double)(eff.W - gpuTunePowerStockW) < wF;
		bool flag2 = gpuTunePowerStockW > 0f && eff.W > 0f && (double)(gpuTunePowerStockW - eff.W) >= wF;
		if (eff.Valid && flag && (eff.GainPct >= sF || flag2))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu();
		}
		if (mc.Valid && gpuTunePowerStockW > 0f && mc.W > 0f && (double)(gpuTunePowerStockW - mc.W) >= Math.Max(5.0 * wF, 0.08 * (double)gpuTunePowerStockW) && mc.GainPct >= -1.0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg();
		}
		if (perf.Valid && perf.GainPct >= sF)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTD();
		}
		if (eff.Valid)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu();
		}
		return null;
	}

	private object BuildCard(ProfileVec v, (float? w, float? hot, float? fan) d, double sF, double wF, double tF, float fanF, Func<float?, float?, string> tempFanCell, bool rec)
	{
		AgentSettings s = _settings.Settings;
		bool flag = GpuTuneService.CalibrationVendorIsAmd(_settings.Settings);
		int num = (flag ? s.GpuTuneAmdUvDeltaMv : 0);
		string text = Pm(v.GainPct);
		float? item = d.w;
		int num2 = ((item.HasValue && (double)item.GetValueOrDefault() <= 0.0 - wF) ? 1 : 0);
		bool flag2 = (byte)num2 != 0;
		item = d.w;
		int num3 = ((item.HasValue && (double)item.GetValueOrDefault() >= wF) ? 1 : 0);
		bool flag3 = (byte)num3 != 0;
		bool flag4 = v.GainPct >= sF;
		bool flag5 = v.GainKnown && v.GainPct <= 0.0 - sF;
		bool flag6 = v.GainPct >= -1.0;
		List<object> list = new List<object>();
		List<string> list2 = new List<string>();
		string title;
		string ic;
		string sub;
		if (v.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() && flag4 && !flag3)
		{
			title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egp();
			ic = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egQ();
			sub = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egq();
			string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egk();
			item = d.w;
			List<object> list3 = list;
			string l = text2;
			string val = ((!item.HasValue) ? NoPower() : (flag2 ? (Ltr(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ega() + AbsFa(d.w.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egL()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egR()));
			list3.Add(new
			{
				l = l,
				val = val,
				acc = false
			});
			list.Add(new
			{
				l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egJ(),
				val = text,
				acc = true
			});
			list.Add(new
			{
				l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egr(),
				val = tempFanCell(d.hot, d.fan),
				acc = false
			});
		}
		else if (v.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() && flag2)
		{
			title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egS();
			ic = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egs();
			sub = (flag5 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egT());
			list.Add(new
			{
				l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egk(),
				val = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egU() + AbsFa(d.w.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egu(),
				acc = true
			});
			list.Add(new
			{
				l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egJ(),
				val = ((flag4 || flag5) ? text : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egV()),
				acc = false
			});
			list.Add(new
			{
				l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egr(),
				val = tempFanCell(d.hot, d.fan),
				acc = false
			});
		}
		else if (v.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu())
		{
			title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ego();
			ic = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egv();
			sub = (flag5 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egw() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egW());
			string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egk();
			item = d.w;
			List<object> list4 = list;
			string l2 = text3;
			string val2 = ((!item.HasValue) ? NoPower() : (flag2 ? (Ltr(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ega() + AbsFa(d.w.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egL()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egR()));
			list4.Add(new
			{
				l = l2,
				val = val2,
				acc = false
			});
			list.Add(new
			{
				l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egJ(),
				val = ((flag4 || flag5) ? text : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egV()),
				acc = false
			});
			list.Add(new
			{
				l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egr(),
				val = tempFanCell(d.hot, d.fan),
				acc = true
			});
		}
		else if (!(v.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTD()))
		{
			bool num4 = flag2 && (double)d.w.Value <= 0.0 - Math.Max(5.0 * wF, 0.08 * (double)Math.Max(1f, s.GpuTunePowerStockW)) && flag6;
			title = (num4 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eGu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egP());
			ic = (num4 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egz());
			string text4;
			if (!num4)
			{
				text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHa();
			}
			else
			{
				item = d.fan;
				text4 = ((!item.HasValue || !(item.GetValueOrDefault() <= 0f - fanF)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHb());
			}
			sub = text4;
			string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egk();
			item = d.w;
			List<object> list5 = list;
			string l3 = text5;
			string val3 = ((!item.HasValue) ? NoPower() : ((!flag2) ? (flag3 ? (Ltr(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + AbsFa(d.w.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egL()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egR()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egU() + AbsFa(d.w.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egu())));
			list5.Add(new
			{
				l = l3,
				val = val3,
				acc = true
			});
			list.Add(new
			{
				l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egJ(),
				val = (flag6 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHc() : (Ltr(Fa(s.GpuTuneMaxCoolPerfPct.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHC())),
				acc = false
			});
			list.Add(new
			{
				l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egr(),
				val = tempFanCell(d.hot, d.fan),
				acc = false
			});
		}
		else
		{
			title = (flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egO());
			ic = (flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egY() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egx());
			sub = (flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egZ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egy());
			string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egk();
			item = d.w;
			List<object> list6 = list;
			string l4 = text6;
			string val4 = ((!item.HasValue) ? NoPower() : (flag3 ? (Ltr(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + AbsFa(d.w.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egL()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egR()));
			list6.Add(new
			{
				l = l4,
				val = val4,
				acc = false
			});
			list.Add(new
			{
				l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egJ(),
				val = text,
				acc = true
			});
			list.Add(new
			{
				l = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egr(),
				val = tempFanCell(d.hot, d.fan),
				acc = false
			});
		}
		if (v.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg() && v.GainPct < 0.0 && Math.Abs(v.GainPct) >= 0.5)
		{
			list2.Add(Ltr(Fa(Math.Abs(v.GainPct).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHD());
		}
		if (v.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTD() && flag3)
		{
			list2.Add(Ltr(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + AbsFa(d.w.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHd());
		}
		if (flag && v.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() && (s.GpuTuneAmdCoolUvMv < 0 || s.GpuTuneAmdCoolPowerPct < 0 || s.GpuTuneAmdCoolDeltaMhz < 0))
		{
			if (s.GpuTuneAmdCoolUvMv < 0)
			{
				list2.Add(Ltr(s.GpuTuneAmdCoolUvMv + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz()));
			}
			if (s.GpuTuneAmdCoolPowerPct < 0)
			{
				list2.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efX() + Ltr(Fa(s.GpuTuneAmdCoolPowerPct.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD()));
			}
			if (s.GpuTuneAmdCoolDeltaMhz < 0)
			{
				list2.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dug() + Ltr(s.GpuTuneAmdCoolDeltaMhz + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()));
			}
		}
		else if (!flag || !(v.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg()) || HardwareOptimizationService.AmdMaxCoolUvToApply(s.GpuTuneAmdMaxCoolFactoryVolt, num) != 0)
		{
			if (flag && num < 0)
			{
				list2.Add(Ltr(num + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz()));
			}
			else if (!flag && v.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() && s.GpuTuneUvDeltaMv > 0)
			{
				list2.Add(Ltr(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + s.GpuTuneUvDeltaMv + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz()));
			}
			else if (!flag && v.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())
			{
				int num5 = ((s.GpuTuneMaxCoolUvMv > 0) ? s.GpuTuneMaxCoolUvMv : s.GpuTuneUvDeltaMv);
				if (num5 > 0)
				{
					list2.Add(Ltr(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + num5 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz()));
				}
			}
		}
		if (v.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTD())
		{
			if (s.GpuTuneOffsetKhz > 0)
			{
				list2.Add((flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dug() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHE()) + Ltr(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + s.GpuTuneOffsetKhz / 1000 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()));
			}
			if (s.GpuTunePerfPlPct > 0 && (!flag || !AmdGpuService.OverdriveNIfKnown.GetValueOrDefault()))
			{
				list2.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efX() + Ltr(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + Fa(s.GpuTunePerfPlPct.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD()));
			}
		}
		if (v.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())
		{
			list2.Add(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHe() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaA() + s.GpuTuneMaxCoolLockMhz + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()));
		}
		if (v.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu() && !flag && s.GpuTuneEffLockMhz > 0)
		{
			list2.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHF());
		}
		return new
		{
			key = v.Key,
			state = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk(),
			title = title,
			sub = sub,
			ic = ic,
			rec = rec,
			rows = list.ToArray(),
			foot = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), list2),
			msg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			note = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			why = Array.Empty<object>()
		};
		string NoPower()
		{
			if (!(s.GpuTunePowerStockW <= 0f))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOE();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOe();
		}
	}

	private string LevelEffectText()
	{
		AgentSettings settings = _settings.Settings;
		if (settings.GpuTuneCalibLevel <= 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		int num = GpuTuneService.EffectiveLevel(settings.GpuTuneLevel, settings.GpuTuneRecipeMaxLevel);
		if (num >= 3)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		if (GpuTuneService.CalibrationVendorIsAmd(_settings.Settings) && AmdGpuService.IsOverdriveN && num == 1)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHf();
		}
		GpuTuneService.TuneLevel tuneLevel = GpuTuneService.NormalizeLevel(num + 1);
		if (tuneLevel != (GpuTuneService.TuneLevel)num)
		{
			(int, int, int, int, int) tuple = GpuTuneService.DeriveLevelsFromSettings(settings, num, AmdGpuService.IsOverdriveN);
			(int CoreKhz, int UvOffKhz, int AmdUvMv, int McLockMhz, int McOffKhz) tuple2 = GpuTuneService.DeriveLevelsFromSettings(settings, (int)tuneLevel, AmdGpuService.IsOverdriveN);
			(int, int, int, int, int) tuple3 = tuple;
			(int, int, int, int, int) tuple4 = tuple2;
			if (tuple3.Item1 == tuple4.Item1 && tuple3.Item2 == tuple4.Item2 && tuple3.Item3 == tuple4.Item3 && tuple3.Item4 == tuple4.Item4 && tuple3.Item5 == tuple4.Item5)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHG();
			}
		}
		List<string> list = new List<string>(3);
		if (settings.GpuTuneL3CoreKhz > 0 && settings.GpuTuneOffsetKhz < settings.GpuTuneL3CoreKhz)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHg());
			defaultInterpolatedStringHandler.AppendFormatted((settings.GpuTuneL3CoreKhz - settings.GpuTuneOffsetKhz) / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHH());
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		string item;
		if (settings.GpuTuneL3UvOffKhz > 0 && settings.GpuTuneEffOffsetKhz < settings.GpuTuneL3UvOffKhz)
		{
			int? num2 = GpuTuneService.CurveDropAt(settings.GpuTuneUvCurveNv, settings.GpuTuneL3UvOffKhz);
			int? num3 = GpuTuneService.CurveDropAt(settings.GpuTuneUvCurveNv, settings.GpuTuneEffOffsetKhz);
			if (num2.HasValue)
			{
				int valueOrDefault = num2.GetValueOrDefault();
				if (num3.HasValue)
				{
					int valueOrDefault2 = num3.GetValueOrDefault();
					if (valueOrDefault > valueOrDefault2)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(28, 1);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHI());
						defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault - valueOrDefault2);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHi());
						item = defaultInterpolatedStringHandler2.ToStringAndClear();
						goto IL_01f1;
					}
				}
			}
			item = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHh();
			goto IL_01f1;
		}
		goto IL_01f9;
		IL_01f1:
		list.Add(item);
		goto IL_01f9;
		IL_01f9:
		if (settings.GpuTuneL3AmdUvMv < 0 && settings.GpuTuneAmdUvDeltaMv > settings.GpuTuneL3AmdUvMv)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(28, 1);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHI());
			defaultInterpolatedStringHandler3.AppendFormatted(settings.GpuTuneAmdUvDeltaMv - settings.GpuTuneL3AmdUvMv);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHi());
			list.Add(defaultInterpolatedStringHandler3.ToStringAndClear());
		}
		if (settings.GpuTuneL3McOffKhz > 0 && settings.GpuTuneMaxCoolOffsetKhz < settings.GpuTuneL3McOffKhz)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHJ());
		}
		if (list.Count != 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHj() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFR(), list) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHK();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHG();
	}

	private object? GpuHoldForWeb()
	{
		AgentSettings settings = _settings.Settings;
		GpuInfo.Identity currentIdentity = GpuInfo.CurrentIdentity;
		string text = GpuIdentityWatch.PhaseNow(!currentIdentity.Held && settings.GpuTuneHwSignature.Length > 0 && GpuTuneService.JudgeStored(settings).Verdict == GpuTuneService.CalibValidity.Unknown);
		if (text.Length == 0)
		{
			return null;
		}
		GpuIdentityWatch.WatchView view = GpuIdentityWatch.View;
		bool flag = (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFm()) ? true : false)) && (object)view != null && view.FreshKnown && !view.SuccessorFailed && AppActions.ReloadForGpuIdentity != null && AppActions.GpuReloadBlocker?.Invoke() == null;
		return new
		{
			on = true,
			phase = text,
			held = currentIdentity.Held,
			text = GpuIdentityWatch.HoldText(text, currentIdentity.Why, currentIdentity.VendorDriverListed),
			paused = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfO(),
			reload = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfn() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
		};
	}

	private (string Label, string Value, string Unit) LevelStat()
	{
		AgentSettings settings = _settings.Settings;
		int num = GpuTuneService.EffectiveLevel(settings.GpuTuneLevel, settings.GpuTuneRecipeMaxLevel);
		if (GpuTuneService.CalibrationVendorIsAmd(_settings.Settings))
		{
			if (settings.GpuTuneAmdUvDeltaMv >= 0)
			{
				return (Label: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Value: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Unit: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			return (Label: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQx(), Value: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ega() + -settings.GpuTuneAmdUvDeltaMv, Unit: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
		}
		if (num >= 3)
		{
			if (settings.GpuTuneUvDeltaMv <= 0)
			{
				return (Label: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Value: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Unit: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			return (Label: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQx(), Value: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ega() + settings.GpuTuneUvDeltaMv, Unit: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
		}
		int? num2 = GpuTuneService.CurveDropAt(settings.GpuTuneUvCurveNv, settings.GpuTuneEffOffsetKhz);
		if (num2.HasValue)
		{
			int valueOrDefault = num2.GetValueOrDefault();
			return (Label: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQx(), Value: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ega() + valueOrDefault, Unit: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
		}
		return (Label: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Value: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Unit: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private (double Temp, double Power) ReportFloors()
	{
		AgentSettings settings = _settings.Settings;
		if (!(settings.GpuNoiseHwSignature == GpuTuneService.CurrentHwSignature) || !(settings.GpuNoiseScorePct > 0.0) || !settings.GpuNoisePinned)
		{
			return (Temp: 2.0, Power: 3.0);
		}
		return (Temp: Math.Max(2.0 * settings.GpuNoiseTempC, Math.Max(settings.GpuNoiseTempQuantum, 1.0)), Power: Math.Max(2.0 * settings.GpuNoisePowerW, Math.Max(settings.GpuNoisePowerQuantum, 1.0)));
	}

	private static string Fa(string s)
	{
		return string.Concat(s.Select((char c) => (c >= '0' && c <= '9') ? ((char)(1776 + (c - 48))) : c));
	}

	internal void CancelHardwareScans()
	{
		try
		{
			_tuneCts?.Cancel();
		}
		catch
		{
		}
		try
		{
			_fanCts?.Cancel();
		}
		catch
		{
		}
	}

	private void OnGamingWebAction(GamingWebAction m)
	{
		if (base.IsDisposed || InstallationIdentity.Current.IsUnavailableAction(m.Action) || (m.Action.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHl(), StringComparison.Ordinal) && HandleGameSelectAction(m)))
		{
			return;
		}
		string action = m.Action;
		if (action != null)
		{
			switch (action.Length)
			{
			case 6:
				switch (action[2])
				{
				case 'm':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX())
					{
						OnGamingToggled(m.ValueBool);
						return;
					}
					goto end_IL_008f;
				case 'S':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCH())
					{
						OnCleanupScan();
						return;
					}
					goto end_IL_008f;
				case 'G':
					break;
				default:
					goto end_IL_008f;
				}
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCE()))
				{
					break;
				}
				goto IL_0ae8;
			case 3:
				switch (action[1])
				{
				case 'd':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebu())
					{
						if (m.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHM())
						{
							OnHagsToggled(m.ValueBool);
						}
						else if (m.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La())
						{
							OnMsiToggled(m.ValueBool);
						}
						return;
					}
					break;
				case 'p':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW())
					{
						if (m.Key != null)
						{
							_ = OnWebAppToggleAsync(m.Key, m.ValueBool);
						}
						return;
					}
					break;
				case 'n':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHh())
					{
						if (m.Key != null)
						{
							_ = OnVendorToggleAsync(m.Key, m.ValueBool);
						}
						return;
					}
					break;
				case 'u':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEB())
					{
						_gamingSub = ((m.ValueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sn()) ? 1 : 0);
						if (_gamingSub == 1)
						{
							LoadNetAppsAsync();
						}
						else
						{
							LoadAdvancedStateAsync();
						}
						return;
					}
					break;
				}
				break;
			case 10:
				switch (action[0])
				{
				case 'r':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCi())
					{
						OnRamReleaseNow();
						return;
					}
					goto end_IL_008f;
				case 'n':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCA())
					{
						_netLoaded = false;
						LoadNetAppsAsync(force: true);
						PushGamingState();
						return;
					}
					goto end_IL_008f;
				case 'f':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgy())
					{
						OnFanProfileChanged(m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
						CaptureActiveProfileHw();
						return;
					}
					goto end_IL_008f;
				case 'm':
					break;
				case 'p':
					goto IL_0af0;
				default:
					goto end_IL_008f;
				}
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgx()))
				{
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgY())
					{
						OnMemProfileChanged(m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ());
						CaptureActiveProfileHw();
						return;
					}
					break;
				}
				OnMemOcRun();
				return;
			case 14:
				switch (action[0])
				{
				case 'd':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCj())
					{
						OnDebloatStartup(m.Key, m.ValueBool);
						return;
					}
					break;
				case 'm':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebX())
					{
						GpuTuneService.ForgetMemCrash(_settings);
						RestoreTuneWebState();
						_hwOpt?.RequestSync();
						PushGamingState();
						return;
					}
					break;
				}
				break;
			case 17:
				switch (action[7])
				{
				case 'R':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCK())
					{
						OnDebloatRestoreAll();
						return;
					}
					break;
				case 'P':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCL())
					{
						OnDebloatPopupClose();
						return;
					}
					break;
				}
				break;
			case 13:
				switch (action[0])
				{
				case 'd':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCk())
					{
						OnDebloatReboot();
						return;
					}
					break;
				case 'm':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHC())
					{
						OnMemValidateRun();
						return;
					}
					break;
				case 'n':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCa())
					{
						OnNetRestoreAll();
						return;
					}
					break;
				case 'r':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCl())
					{
						CancelAdvRestart();
						return;
					}
					break;
				}
				break;
			case 7:
			{
				char c2 = action[4];
				if ((uint)c2 <= 97u)
				{
					if ((uint)c2 <= 68u)
					{
						if (c2 != 'A')
						{
							if (c2 != 'D' || !(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebz()))
							{
								break;
							}
						}
						else if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eby()))
						{
							break;
						}
					}
					else
					{
						if (c2 != 'S')
						{
							if (c2 != 'W')
							{
								if (c2 == 'a')
								{
									if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgS())
									{
										OnTuneRun();
										return;
									}
									if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu())
									{
										EnqueueRestartWithWarning();
										return;
									}
								}
								break;
							}
							if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCe()))
							{
								break;
							}
							goto IL_0ae8;
						}
						if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebZ()))
						{
							break;
						}
					}
					goto IL_0afd;
				}
				switch (c2)
				{
				case 'i':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgT())
					{
						GpuTuneService.NoteUserChoseMode(_settings, ProfileWebToApp(m.ValueString));
						OnTuneModeChanged(ProfileWebToApp(m.ValueString));
						CaptureActiveProfileHw();
						PushGamingState();
						return;
					}
					break;
				case 'v':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgs())
					{
						OnTuneLevelChanged(int.TryParse(m.ValueString, out var result) ? result : 0);
						return;
					}
					break;
				case 'c':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgt())
					{
						OnNetScan();
						return;
					}
					break;
				case 's':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebW())
					{
						ResetUvCalibration();
						return;
					}
					break;
				case 'o':
					if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCI()))
					{
						if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCM())
						{
							if (m.Key == null || m.Key.Length == 0 || m.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHn())
							{
								OnMsAutoBlockToggled(m.ValueBool);
							}
							else
							{
								_ = OnWinBlockToggleAsync(m.Key, m.ValueBool);
							}
							return;
						}
						break;
					}
					OnCleanupClose();
					return;
				}
				break;
			}
			case 8:
			{
				char c = action[4];
				if ((uint)c <= 101u)
				{
					if (c != 'A')
					{
						if (c != 'O')
						{
							if (c == 'e')
							{
								if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCG())
								{
									ResetFanCalibration();
									return;
								}
								if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebw())
								{
									ResetVramCalibration();
									return;
								}
							}
							break;
						}
						if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebx()))
						{
							break;
						}
					}
					else if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCb()))
					{
						break;
					}
					goto IL_0afd;
				}
				switch (c)
				{
				case 'n':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebV())
					{
						_tuneCts?.Cancel();
						return;
					}
					break;
				case 'u':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHD())
					{
						OnGfxSuiteToggled(m.ValueBool);
						CaptureActiveProfileHw();
						return;
					}
					break;
				case 't':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHd())
					{
						OnFanCurveRun();
						return;
					}
					break;
				}
				break;
			}
			case 9:
			{
				char c3 = action[5];
				if ((uint)c3 <= 97u)
				{
					if (c3 != 'a' || !(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCC()))
					{
						break;
					}
				}
				else
				{
					if (c3 != 'l')
					{
						switch (c3)
						{
						case 'n':
							if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCf())
							{
								_fanCts?.Cancel();
								return;
							}
							break;
						case 'r':
							if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHG())
							{
								OnFanTargetChanged(m.ValueInt.GetValueOrDefault());
								CaptureActiveProfileHw();
								return;
							}
							break;
						}
						break;
					}
					if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebY()))
					{
						if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCg())
						{
							Action reloadForGpuIdentity = AppActions.ReloadForGpuIdentity;
							if (reloadForGpuIdentity != null)
							{
								reloadForGpuIdentity();
							}
							else
							{
								LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHN());
							}
							return;
						}
						break;
					}
				}
				goto IL_0afd;
			}
			case 5:
				switch (action[2])
				{
				case 'R':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCh())
					{
						OnCleanupRun(m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
						return;
					}
					break;
				case 'o':
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cdw())
					{
						OnScopeChanged((m.ValueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edp()) ? 1 : 0);
						return;
					}
					break;
				}
				break;
			case 2:
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo())
				{
					if (m.Key != null)
					{
						OnHwGridToggled(m.Key, m.ValueBool);
					}
					CaptureActiveProfileHw();
					return;
				}
				break;
			case 12:
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCJ())
				{
					OnDebloatApply(m.ValueString);
					return;
				}
				break;
			case 11:
				{
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebv())
					{
						_tuneCts?.Cancel();
						return;
					}
					break;
				}
				IL_0afd:
				OnProfileWebAction(m);
				return;
				IL_0ae8:
				return;
				IL_0af0:
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCB()))
				{
					break;
				}
				goto IL_0afd;
				end_IL_008f:
				break;
			}
		}
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHO() + m.Action + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
	}

	private async Task OnWebAppToggleAsync(string appKey, bool wantBlock)
	{
		GamingAppDto app = _netApps.FirstOrDefault((GamingAppDto a) => a.AppKey == appKey);
		if (app == null)
		{
			return;
		}
		int previous = app.Blocked;
		app.Blocked = (wantBlock ? 1 : 0);
		PushGamingState();
		MainWindow mainWindow = this;
		string appKey2 = app.AppKey;
		string decision = (wantBlock ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHl());
		var (gamingStateDto, text, _) = await mainWindow.SendGamingSetAsync(null, null, null, appKey2, decision);
		if (gamingStateDto == null)
		{
			app.Blocked = previous;
			if (!string.IsNullOrEmpty(text))
			{
				GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwU(), text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			}
		}
		else
		{
			List<string> list = gamingStateDto.BlockedKeys ?? new List<string>();
			foreach (GamingAppDto netApp in _netApps)
			{
				netApp.Blocked = (list.Contains(netApp.AppKey) ? 1 : 0);
			}
		}
		PushGamingState();
	}

	private void HandlePingStabAction(GamingWebAction m)
	{
		AgentSettings settings = _settings.Settings;
		string action = m.Action;
		if (action == "pingstab_toggle")
		{
			settings.PingStabEnabled = m.ValueBool;
			_settings.Save();
		}
		else if (action == "pingstab_manual_rate")
		{
			double num = m.ValueDouble ?? 3.0;
			if (!double.IsFinite(num))
			{
				num = 3.0;
			}
			settings.PingStabManualUpMbps = Math.Clamp(num, 0.5, 50.0);
			_settings.Save();
		}
		else if (action == "pingstab_block")
		{
			string text = Path.GetFileName((m.Key ?? string.Empty).Trim());
			bool wantBlock = m.ValueBool;
			if (text.Length > 0 && _netApps != null)
			{
				GamingAppDto gamingAppDto = _netApps.FirstOrDefault((GamingAppDto a) => string.Equals(Path.GetFileName(a.Exe ?? string.Empty), text, StringComparison.OrdinalIgnoreCase));
				if (gamingAppDto != null && ((gamingAppDto.Blocked == 1) != wantBlock))
				{
					_ = OnWebAppToggleAsync(gamingAppDto.AppKey, wantBlock);
				}
			}
		}
		_ = RefreshPingStabAsync();
	}

	private async Task RefreshPingStabAsync()
	{
		if (_psBusy)
		{
			return;
		}
		_psBusy = true;
		try
		{
			AgentSettings settings = _settings.Settings;
			string text = _gameTracker.ActiveGameExeName ?? string.Empty;
			bool gameActive = text.Length > 0;
			NetworkHelperClient.HelperResponse resp = await new NetworkHelperClient().PingStabStatusAsync(settings.PingStabEnabled, gameActive, _gameTracker.ActiveGameName, text, _gameTracker.GetActiveGameExeNames(), settings.PingStabManualUpMbps).ConfigureAwait(continueOnCapturedContext: false);
			object web = BuildPsWeb(resp);
			string json = JsonSerializer.Serialize(web);
			if (json != _psLastJson)
			{
				_psLastJson = json;
				_psWeb = web;
				PushGamingStateSafe();
			}
		}
		catch
		{
		}
		finally
		{
			_psBusy = false;
		}
	}

	private object BuildPsWeb(NetworkHelperClient.HelperResponse? resp)
	{
		if (resp == null || resp.PingStab == null)
		{
			bool flag2 = resp?.Error != null && resp.Error.IndexOf("unauthorized", StringComparison.OrdinalIgnoreCase) >= 0;
			return new
			{
				available = false,
				reason = (flag2 ? "unauthorized" : string.Empty),
				enabled = _settings.Settings.PingStabEnabled,
				manualUp = _settings.Settings.PingStabManualUpMbps,
				hogs = new object[0],
				history = new object[0]
			};
		}
		NetworkHelperClient.PsStatusDto psStatusDto = resp.PingStab;
		HashSet<string> blockedExes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (_netApps != null)
		{
			foreach (GamingAppDto netApp in _netApps)
			{
				if (netApp.Blocked == 1 && !string.IsNullOrEmpty(netApp.Exe))
				{
					blockedExes.Add(Path.GetFileName(netApp.Exe));
				}
			}
		}
		var hogs = (psStatusDto.Hogs ?? new List<NetworkHelperClient.PsHogDto>()).Select((NetworkHelperClient.PsHogDto h) => new
		{
			name = h.Name,
			exe = h.Exe,
			up = h.UpMbps,
			down = h.DownMbps,
			blocked = blockedExes.Contains(Path.GetFileName(h.Exe ?? string.Empty)),
			state = h.State,
			cap = h.CapMbps
		}).ToArray();
		var history = (psStatusDto.History ?? new List<NetworkHelperClient.PsSessionDto>()).Select((NetworkHelperClient.PsSessionDto s2) => new
		{
			game = s2.Game,
			endedTs = s2.EndedTs,
			durSec = s2.DurationSec,
			apps = (s2.Apps ?? new List<NetworkHelperClient.PsSessionAppDto>()).Select((NetworkHelperClient.PsSessionAppDto ap) => new
			{
				exe = ap.Exe,
				up = ap.UpBytes,
				down = ap.DownBytes,
				blocked = blockedExes.Contains(Path.GetFileName(ap.Exe ?? string.Empty))
			}).ToArray()
		}).ToArray();
		return new
		{
			available = true,
			enabled = psStatusDto.Enabled,
			phase = psStatusDto.Phase,
			note = psStatusDto.Note,
			vpn = psStatusDto.Vpn,
			gameActive = psStatusDto.GameActive,
			gameName = psStatusDto.GameName,
			gameExe = psStatusDto.GameExe,
			rttBase = psStatusDto.RttBaseMs,
			rttNow = psStatusDto.RttNowMs,
			addedMs = psStatusDto.AddedMs,
			manualUp = psStatusDto.ManualUpMbps,
			manualLocked = psStatusDto.ManualLocked != 0,
			protectedSec = psStatusDto.ProtectedSec,
			hogs,
			history
		};
	}

	private async Task OnVendorToggleAsync(string vendorKey, bool wantBlock)
	{
		VendorSoftwareService.VendorGroup group = VendorSoftwareService.Group(_netApps).FirstOrDefault((VendorSoftwareService.VendorGroup g) => g.Key == vendorKey);
		if ((object)group == null || group.Count == 0)
		{
			return;
		}
		List<GamingAppDto> targets = _netApps.Where((GamingAppDto a) => group.AppKeys.Contains(a.AppKey)).ToList();
		Dictionary<string, int> previous = targets.ToDictionary((GamingAppDto a) => a.AppKey, (GamingAppDto a) => a.Blocked);
		foreach (GamingAppDto item in targets)
		{
			item.Blocked = (wantBlock ? 1 : 0);
		}
		PushGamingState();
		GamingStateDto last = null;
		string firstError = null;
		foreach (GamingAppDto item2 in targets)
		{
			MainWindow mainWindow = this;
			string appKey = item2.AppKey;
			string decision = (wantBlock ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHl());
			var (gamingStateDto, text, _) = await mainWindow.SendGamingSetAsync(null, null, null, appKey, decision);
			if (gamingStateDto == null)
			{
				if (firstError == null)
				{
					firstError = text;
				}
			}
			else
			{
				last = gamingStateDto;
			}
		}
		if (last != null)
		{
			List<string> list = last.BlockedKeys ?? new List<string>();
			foreach (GamingAppDto netApp in _netApps)
			{
				netApp.Blocked = (list.Contains(netApp.AppKey) ? 1 : 0);
			}
		}
		else
		{
			foreach (GamingAppDto item3 in targets)
			{
				item3.Blocked = previous[item3.AppKey];
			}
			if (!string.IsNullOrEmpty(firstError))
			{
				GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwU(), firstError, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			}
		}
		PushGamingState();
	}

	private void PushGamingState()
	{
		bool hagsPending;
		bool msiPending;
		if (_appWeb != null)
		{
			_gameTracker.RefreshLocalGamingState();
			AgentSettings settings = _settings.Settings;
			GamingStateDto gamingState = _gameTracker.GamingState;
			bool flag = gamingState != null && gamingState.Enabled == 1;
			hagsPending = AdvancedTweaksService.IsPendingReboot(settings.HagsChangedAtUtc);
			msiPending = AdvancedTweaksService.IsPendingReboot(settings.MsiChangedAtUtc);
			var apps = (from a in VendorSoftwareService.NonVendorApps(_netApps)
				select new
				{
					name = a.Name,
					key = a.AppKey,
					blocked = (a.Blocked == 1),
					kind = (a.Kind ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
				}).ToArray();
			var vendors = (from v in VendorSoftwareService.Group(_netApps)
				select new
				{
					key = v.Key,
					count = v.Count,
					items = v.Items,
					blocked = v.Blocked
				}).ToArray();
			bool netLoaded = _netLoaded;
			IReadOnlyCollection<string> iconKeys = AppIconCacheService.Instance.AvailableKeys();
			bool gaming = flag;
			var hw = new
			{
				ram = settings.HwOptRamTrim,
				win = settings.HwOptStopServices,
				pcie = settings.HwOptGpuMaxPerf,
				tdp = settings.HwOptGpuPowerMax,
				ccd = settings.HwOptCcdLock,
				cpupri = settings.HwOptCpuPriority,
				cputhr = settings.HwOptCpuThrottle,
				dvr = settings.HwOptGameDvr,
				gamemode = settings.HwOptGameMode,
				mm = settings.HwOptMmProfile,
				powerplan = settings.HwOptPowerPlan,
				bgapps = settings.HwOptBgApps,
				doup = settings.HwOptDoUpload
			};
			var hwEnabled = new
			{
				ram = flag,
				win = flag,
				pcie = flag,
				tdp = (flag && (GpuInfo.HasNvidia || AmdGpuService.Available)),
				ccd = (flag && CcdTopology.Applicable),
				cpupri = flag,
				cputhr = flag,
				dvr = flag,
				gamemode = flag,
				mm = flag,
				powerplan = flag,
				bgapps = true,
				doup = true
			};
			bool applicable = CcdTopology.Applicable;
			string kind = CcdTopology.Kind;
			var adv = new
			{
				hags = _hagsOn,
				msi = _msiOn
			};
			var advBadge = new
			{
				hags = HagsBadge(),
				msi = MsiBadge()
			};
			bool advPending = hagsPending || msiPending;
			int advRestartCountdownSec = AdvRestartCountdownSec;
			object ramRel = RamReleaseForWeb();
			object debloat = DebloatForWeb();
			string profile = ProfileAppToWeb(settings.GpuTuneMode);
			string crashOffMode = ((settings.GpuTuneMode != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() || settings.GpuTuneCrashOffMode.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : ProfileAppToWeb(settings.GpuTuneCrashOffMode));
			bool gfxOn = settings.GpuSuiteOn;
			object gpuHold = GpuHoldForWeb();
			object prof = ProfilesForWeb();
			object gameSel = GameSelectForWeb();
			object fan = FanForWeb();
			object scan = ScanLockForWeb();
			HashSet<string> disabledKeys;
			string recommendedKey;
			object uv = new
			{
				state = _uvWebState,
				expiredNote = ((_uvWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny()) ? _uvExpiredNote : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
				emptyRun = (_settings.Settings.UvPanelEmptyRunUtc.Length > 0 && !HardwareReport.AnyProfileStored(_settings.Settings, GpuTuneService.CalibrationVendorIsAmd(_settings.Settings))),
				ocOnly = (HardwareReport.OnlyOverclockStored(_settings.Settings, GpuTuneService.CalibrationVendorIsAmd(_settings.Settings)) || HardwareReport.LevelNilOcOnly(_settings.Settings, GpuTuneService.CalibrationVendorIsAmd(_settings.Settings))),
				levelNil = HardwareReport.LevelDerivedToNothing(_settings.Settings, GpuTuneService.CalibrationVendorIsAmd(_settings.Settings)),
				memFloor = (GpuTuneService.CalibrationVendorIsAmd(_settings.Settings) && _settings.Settings.GpuTuneAmdMemFloorBound),
				progress = _uvWebProgress,
				statusText = _uvWebStatus,
				stations = ((!GpuTuneService.CalibrationVendorIsAmd(_settings.Settings)) ? null : new string[7]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHo(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHP(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQx(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHp(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHQ(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHq(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHR()
				}),
				core = _uvWebCore,
				score = _uvWebScore,
				temp = _uvWebTemp,
				watts = _uvWebWatts,
				volt = ((_settings.Settings.GpuTuneUvDeltaMv > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + _settings.Settings.GpuTuneUvDeltaMv + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
				stage = _uvWebStage,
				mcPerf = McPerfText(),
				mcTemp = McDelta(_settings.Settings.GpuTuneTempStockC, _settings.Settings.GpuTuneMaxCoolTempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl(), ReportFloors().Temp),
				mcWatts = McDelta(_settings.Settings.GpuTunePowerStockW, _settings.Settings.GpuTuneMaxCoolPowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC(), ReportFloors().Power),
				mcVolt = ((_settings.Settings.GpuTuneMaxCoolUvMv > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + _settings.Settings.GpuTuneMaxCoolUvMv + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
				mcReady = (GpuTuneService.CalibrationVendorIsAmd(_settings.Settings) ? (_settings.Settings.GpuTuneAmdMaxCoolDeltaMhz < 0) : (_settings.Settings.GpuTuneMaxCoolLockMhz > 0)),
				cards = BuildProfileCards(out disabledKeys, out recommendedKey),
				recKey = (recommendedKey ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
				level = GpuTuneService.EffectiveLevel(_settings.Settings.GpuTuneLevel, _settings.Settings.GpuTuneRecipeMaxLevel),
				levelCeiling = _settings.Settings.GpuTuneRecipeMaxLevel,
				calibLevel = _settings.Settings.GpuTuneCalibLevel,
				levelNote = _uvLevelNote,
				levelStatLabel = LevelStat().Label,
				levelStatValue = LevelStat().Value,
				levelStatUnit = LevelStat().Unit,
				levelEffect = LevelEffectText()
			};
			object memoc = new
			{
				state = _memWebState,
				progress = _memWebProgress,
				statusText = _memWebStatus,
				result = ((_hwOpt?.VramOcBlockReason != null && _memWebState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM()) ? (_memWebResult + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHr()) : _memWebResult),
				blockedReason = _hwOpt?.VramOcBlockReason,
				profile = _settings.Settings.GpuTuneMemProfile,
				band = _settings.Settings.GpuTuneMemGainBand,
				validatedMin = _settings.Settings.GpuTuneMemValidatedMin,
				crash = MemCrashForWeb()
			};
			var clean = new
			{
				phase = _clPhase,
				items = _clItems.Select((CleanupService.CleanupItem i) => new
				{
					key = i.Key,
					name = i.Name,
					bytes = i.Bytes,
					files = i.Files,
					paths = i.Paths
				}).ToList(),
				missing = _clMissing,
				total = _clTotal,
				planned = _clPlanned,
				freed = _clFreed,
				files = _clFiles,
				skipped = _clSkipped,
				cur = _clCur,
				pct = _clPct,
				locked = _clLocked,
				launchers = _clLaunchers,
				blockedBy = _clBlockedBy
			};
			string scope = ((_gameTracker.GamingState?.EnforcementScope == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drI()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edp() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX());
			gamingState = _gameTracker.GamingState;
			bool msBlock = gamingState != null && gamingState.MsAutoBlock == 1;
			Dictionary<string, bool> msCards = WindowsBlockService.CardKeys.ToDictionary((string k) => k, (string k) => ActiveProfileNetCards().Contains(k));
			bool gateOpen = WinBlock.GateOpen;
			Dictionary<string, string> first = WindowsBlockService.CardKeys.ToDictionary((string k) => k, (string k) => WinBlock.CardState(k));
			KeyValuePair<string, string>[] array = new KeyValuePair<string, string>[1];
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHn();
			gamingState = _gameTracker.GamingState;
			ref KeyValuePair<string, string> reference = ref array[0];
			string key = text;
			string value = ((gamingState != null && gamingState.MsAutoBlock == 1) ? (WinBlock.GateOpen ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euf()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
			reference = new KeyValuePair<string, string>(key, value);
			var state = new
			{
				gaming = gaming,
				hw = hw,
				hwEnabled = hwEnabled,
				ccdApplicable = applicable,
				ccdKind = kind,
				adv = adv,
				advBadge = advBadge,
				advPending = advPending,
				advRestartIn = advRestartCountdownSec,
				ramRel = ramRel,
				debloat = debloat,
				profile = profile,
				crashOffMode = crashOffMode,
				gfxOn = gfxOn,
				gfxDevice = new
				{
					name = DashboardGpuName()
				},
				gfxAppliedAxes = new
				{
					uv = true,
					vram = true,
					fan = true
				},
				gfxUvSelecting = false,
				gfxTransitioning = false,
				gfxApplyUnconfirmed = false,
				gpuHold = gpuHold,
				prof = prof,
				gameSel = gameSel,
				fan = fan,
				scan = scan,
				uv = uv,
				memoc = memoc,
				clean = clean,
				scope = scope,
				msBlock = msBlock,
				apps = apps,
				vendors = vendors,
				msCards = msCards,
				netGateOpen = gateOpen,
				msCardStates = first.Concat(array).ToDictionary((KeyValuePair<string, string> kv) => kv.Key, (KeyValuePair<string, string> kv) => kv.Value),
				netLoaded = netLoaded,
				netScanning = _netScanning,
				netScanFound = _netScanFound,
				iconKeys = iconKeys,
			pingstab = _psWeb,
				profileName = ((!string.IsNullOrEmpty(_gameTracker.GamingState?.ProfileName)) ? _gameTracker.GamingState.ProfileName : (_profiles.FirstOrDefault((GamingProfileDto p) => p.Active == 1)?.Name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))
			};
			_appWeb?.PushState(state);
		}
		string HagsBadge()
		{
			if (!hagsPending)
			{
				if (!_hagsOn)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY();
		}
		string MsiBadge()
		{
			if (!msiPending)
			{
				if (!_msiOn)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY();
		}
	}

	internal string ReportViewJson(string kind)
	{
		try
		{
			AgentSettings settings = _settings.Settings;
			object obj;
			object obj2;
			if (!(kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNS()))
			{
				if (kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa())
				{
					if (settings.GpuTuneMemOffsetKhz <= 0)
					{
						string gpuTuneMemProfile = settings.GpuTuneMemProfile;
						if (gpuTuneMemProfile == null || gpuTuneMemProfile.Length <= 0)
						{
							obj = null;
							goto IL_01e6;
						}
					}
					obj = new
					{
						v = 1,
						kind = kind,
						profile = (settings.GpuTuneMemProfile ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
						result = ((settings.GpuTuneMemOffsetKhz > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + MemOffsetUnits.DisplayMhz(settings.GpuTuneMemOffsetKhz) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpl()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
						band = (settings.GpuTuneMemGainBand ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
						validatedMin = settings.GpuTuneMemValidatedMin,
						blocked = (_hwOpt?.VramOcBlockReason ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
					};
					goto IL_01e6;
				}
				obj2 = ((!(kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biv())) ? null : ((settings.FanScanDone && _fanCurve != null) ? new
				{
					v = 1,
					kind = kind,
					profile = (settings.FanCurveProfile ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
					rec = (settings.FanCurveRec ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
					idle = (int)Math.Round(settings.FanIdleTempC),
					load = (int)Math.Round(GpuFanCurveService.LoadForDisplayOf(settings)),
					burnWatts = (int)Math.Round(settings.FanBurnWatts),
					burnSaturated = settings.FanBurnSaturated,
					slopeTrusted = settings.FanSlopeTrusted,
					profiles = new string[3]
					{
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()
					}.Select((string k) => FanReportProfile(k)).ToArray()
				} : null));
			}
			else
			{
				HashSet<string> disabledKeys;
				string recommendedKey;
				object[] array = BuildProfileCards(out disabledKeys, out recommendedKey);
				obj2 = ((array != null) ? new
				{
					v = 1,
					kind = kind,
					profile = ProfileAppToWeb(settings.GpuTuneMode),
					rec = (recommendedKey ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
					level = GpuTuneService.EffectiveLevel(settings.GpuTuneLevel, settings.GpuTuneRecipeMaxLevel),
					cards = array
				} : null);
			}
			goto IL_01cb;
			IL_01e6:
			obj2 = obj;
			goto IL_01cb;
			IL_01cb:
			object obj3 = obj2;
			return (obj3 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : JsonSerializer.Serialize(obj3, ReportViewJsonOpts);
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHS());
			defaultInterpolatedStringHandler.AppendFormatted(kind);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHs());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHT());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}

	private object FanReportProfile(string key)
	{
		(double tempC, int fanPct) tuple = _fanCurve.PredictEquilibrium(key);
		double item = tuple.tempC;
		int item2 = tuple.fanPct;
		GpuFanCurveService.FanZones fanZones = _fanCurve.ZonesFor(key);
		return new
		{
			key = key,
			tempC = (int)item,
			fanPct = item2,
			dTemp = (int)Math.Round(GpuFanCurveService.LoadForDisplayOf(_settings.Settings) - item),
			zones = new
			{
				start = Math.Round(fanZones.StartC),
				holdEnd = Math.Round(fanZones.HoldEndC),
				recoverEnd = Math.Round(fanZones.RecoverEndC),
				safety = 85,
				fanStop = fanZones.FanStop,
				minPct = fanZones.MinPct
			},
			curve = fanZones.Points.Select(((double t, double p) pt) => new
			{
				t = Math.Round(pt.t, 1),
				p = Math.Round(pt.p)
			}).ToArray()
		};
	}

	private async void OnNetScan()
	{
		if (_netScanning)
		{
			return;
		}
		_netScanning = true;
		PushGamingState();
		try
		{
			List<GamingDiscoveryService.ScanHit> hits = await Task.Run((Func<List<GamingDiscoveryService.ScanHit>>)GamingDiscoveryService.CollectVendorCandidates);
			int added = (_netScanFound = _gamingDiscovery.ApplyScan(hits));
			_netLoaded = false;
			await LoadNetAppsAsync(force: true);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwg());
			defaultInterpolatedStringHandler.AppendFormatted(hits.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwH());
			defaultInterpolatedStringHandler.AppendFormatted(added);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwI() + ex.GetType().Name);
			_netScanFound = 0;
		}
		finally
		{
			_netScanning = false;
			PushGamingState();
		}
	}

	private void OpenGlobalActivation()
	{
		if (!InstallationIdentity.Current.IsGlobal)
		{
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHt(),
				UseShellExecute = true
			});
			this.AccountRefreshRequested?.Invoke();
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHU() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			ShowWebAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			PushAppState();
		}
	}

	private WebcamDevices.Device? BufCamSelected()
	{
		return WebcamDevices.Resolve(_camDevs, RecP.BufCamDevPath, RecP.BufCamDevName);
	}

	private WebcamDevices.Layout BufCamLayoutPref()
	{
		RecPrefs recP = RecP;
		string bufCamCorner = recP.BufCamCorner;
		return new WebcamDevices.Layout((bufCamCorner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwa() || bufCamCorner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtX() || bufCamCorner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etx() || ((bufCamCorner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwC()) ? true : false)) ? recP.BufCamCorner : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), recP.BufCamX, recP.BufCamY, Math.Clamp(recP.BufCamSize, 12.0, 45.0), (recP.BufCamShape == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHX(), recP.BufCamMirror, WebcamDevices.NormalizeRotate(recP.BufCamRotate));
	}

	private Task StopCamPreviewAsync()
	{
		WebcamCapture camPrev = _camPrev;
		if (camPrev != null)
		{
			_camPrev = null;
			Task camPreviewStop = _camPreviewStop;
			_camPreviewStop = StopAfterAsync(camPreviewStop, camPrev);
		}
		return _camPreviewStop;
		static async Task StopAfterAsync(Task previous, WebcamCapture old)
		{
			try
			{
				await previous.ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
			await CamStopAndDispose(old).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task JoinCameraStopsAsync()
	{
		await _camPreviewStop.ConfigureAwait(continueOnCapturedContext: false);
		await _bufCamStop.ConfigureAwait(continueOnCapturedContext: false);
		Task camRecStop = _camRecStop;
		if (camRecStop != null)
		{
			await camRecStop.ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private Task StopBufCamAsync()
	{
		_bufCamGeneration++;
		HighlightWebcamBuffer bufCam = _bufCam;
		if (bufCam != null)
		{
			RememberBufCamClockLoss(bufCam);
			_bufCam = null;
			_bufCamCaptureIdentity = null;
			Task bufCamStop = _bufCamStop;
			_bufCamStop = StopAfterAsync(bufCamStop, bufCam);
		}
		return _bufCamStop;
		static async Task StopAfterAsync(Task previous, HighlightWebcamBuffer old)
		{
			try
			{
				await previous.ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
			try
			{
				await old.StopAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
			old.Dispose();
		}
	}

	private void RememberBufCamClockLoss(HighlightWebcamBuffer cap)
	{
		if (cap.SourceClockChanged && _bufCamClockReset != cap)
		{
			_bufCamClockReset = cap;
			_bufCamNeedsClockReset = true;
			_bufCamRetryUtc = DateTime.MaxValue;
		}
	}

	private async Task StopBufCamForRecordingAsync()
	{
		Task stop = StopBufCamAsync();
		await _camAccess.WaitAsync();
		try
		{
			await stop;
			await _bufCamStop;
		}
		finally
		{
			_camAccess.Release();
		}
	}

	private async void WebcamSyncReplay(bool force = false)
	{
		if (!BufCamWanted)
		{
			if (_bufCam != null || _bufCamStarting)
			{
				_ = StopBufCamAsync();
			}
		}
		else
		{
			if (_bufCamStarting || (_bufCam?.Running ?? false) || (!force && DateTime.UtcNow < _bufCamRetryUtc))
			{
				return;
			}
			FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
			if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
			{
				return;
			}
			string exe = ffmpegStatus.Path;
			if (exe == null)
			{
				return;
			}
			if (_bufCam != null)
			{
				_ = StopBufCamAsync();
			}
			_bufCamStarting = true;
			int generation = ++_bufCamGeneration;
			_bufCamRetryUtc = DateTime.UtcNow.AddSeconds(120.0);
			await _camAccess.WaitAsync();
			try
			{
				await _bufCamStop;
				await StopCamPreviewAsync();
				await JoinCameraStopsAsync();
				if (!BufCamWanted || generation != _bufCamGeneration)
				{
					return;
				}
				if (WebcamDevices.PrivacyBlocksNow())
				{
					_camPrivacy = true;
					_bufCamError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxY();
					return;
				}
				RecPrefs p = RecP;
				WebcamDevices.Device sel = BufCamSelected();
				IReadOnlyList<WebcamDevices.Choice> modes = CamModesOf(sel);
				if ((object)sel == null || (!WebcamDevices.UsesDeviceDefaults(sel) && modes.Count == 0))
				{
					_camDevs = WebcamDevices.ParseDeviceList(await WebcamCapture.RunCaptureAsync(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRo()));
					_camRefreshedUtc = DateTime.UtcNow;
					sel = BufCamSelected() ?? ((p.BufCamDevPath.Length == 0 && p.BufCamDevName.Length == 0) ? _camDevs.FirstOrDefault() : null);
					if ((object)sel != null && !WebcamDevices.UsesDeviceDefaults(sel))
					{
						modes = WebcamDevices.Choices(WebcamDevices.ParseOptions(await WebcamCapture.RunCaptureAsync(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRQ() + CamKey(sel).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk())));
						if (modes.Count > 0)
						{
							_camModes[CamKey(sel)] = modes;
						}
					}
				}
				WebcamDevices.Choice choice = WebcamDevices.ResolveCaptureMode(sel, modes, p.BufCamQ);
				if ((object)sel == null || (object)choice == null)
				{
					_bufCamError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxy();
					return;
				}
				if (!BufCamWanted || generation != _bufCamGeneration)
				{
					return;
				}
				if (p.BufCamDevPath != sel.Path || p.BufCamDevName != sel.Name)
				{
					p.BufCamDevPath = sel.Path;
					p.BufCamDevName = sel.Name;
					SaveRecPrefs();
				}
				string text = HwEncoder.PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx(), _ffmpegStatus.Encoders);
				if (text == null)
				{
					_bufCamError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxZ();
					return;
				}
				HighlightWebcamBuffer cap = new HighlightWebcamBuffer();
				cap.Changed += delegate
				{
					try
					{
						if (!base.IsDisposed && base.IsHandleCreated)
						{
							BeginInvoke(delegate
							{
								if (_bufCam == cap)
								{
									if ((uint)(cap.State - 2) <= 1u)
									{
										_bufCamError = ((cap.Failure == WebcamDevices.OpenFailure.Busy) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gue() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuE());
										if (cap.SourceClockChanged && _bufCamClockReset != cap)
										{
											RememberBufCamClockLoss(cap);
											ResetReplayClockIfNeeded();
										}
									}
									PushAppState();
								}
							});
						}
					}
					catch
					{
					}
				};
				if (!cap.Start(exe, new HighlightWebcamBuffer.Options(sel, choice, text, p.BufPreRoll, p.BufPostRoll)))
				{
					_bufCamError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxz();
					cap.Dispose();
					return;
				}
				_bufCam = cap;
				cap.SetPreviewEnabled(ReplayCameraPreviewVisible() && ReplayCameraMatches(InspectedCamera()));
				_bufCamCaptureIdentity = HighlightWebcamPolicy.Identity(sel, choice, p.BufCamQ);
				_bufCamNeedsSourceRestart = false;
				_bufCamLayout = BufCamLayoutPref();
				_bufCamError = null;
			}
			catch (Exception ex)
			{
				_bufCamError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxz();
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYA() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
			}
			finally
			{
				_camAccess.Release();
				_bufCamStarting = false;
				if (!base.IsDisposed)
				{
					PushAppState();
				}
			}
		}
	}

	private async void RestartBufCam(bool sourceOnly = false)
	{
		if (_replayWebcamSaving || (_replay?.Saving ?? false))
		{
			if (sourceOnly)
			{
				_bufCamNeedsSourceRestart = true;
			}
			else
			{
				_bufCamNeedsSettingsRestart = true;
			}
		}
		else
		{
			_bufCamNeedsSettingsRestart = false;
			_bufCamNeedsSourceRestart = false;
			await StopBufCamAsync();
			_bufCamRetryUtc = default(DateTime);
			WebcamSyncReplay(force: true);
		}
	}

	private void RestartReplaySettingsWhenIdle()
	{
		if (_replayWebcamSaving)
		{
			return;
		}
		ReplayBufferService replay = _replay;
		if (replay != null && replay.Saving)
		{
			return;
		}
		if (_replayNeedsSettingsRestart)
		{
			_replayNeedsSettingsRestart = false;
			ReplayBufferService replay2 = _replay;
			if (replay2 != null && replay2.Running)
			{
				Replay.PauseForRecordingAsync().ContinueWith(delegate
				{
					try
					{
						if (!base.IsDisposed)
						{
							BeginInvoke(delegate
							{
								_replay?.Restart();
							});
						}
					}
					catch
					{
					}
				}, TaskScheduler.Default);
			}
		}
		if (_bufCamNeedsSettingsRestart || _bufCamNeedsSourceRestart)
		{
			RestartBufCam();
		}
	}

	private async void ResetReplayClockIfNeeded()
	{
		if (!_bufCamNeedsClockReset || _bufCamClockResetting || _replayWebcamSaving || (_replay?.Saving ?? false) || _bufCamForRecording || (_recorder?.State ?? RecorderService.RecState.Idle) != 0)
		{
			return;
		}
		_bufCamNeedsClockReset = false;
		_bufCamClockResetting = true;
		try
		{
			await StopBufCamAsync();
			ReplayBufferService replay = _replay;
			if (replay != null && replay.Running)
			{
				await Replay.PauseForRecordingAsync();
			}
			if (!base.IsDisposed && RecP.BufArmed && (!RecP.BufAuto || _gameTracker.IsGameActive))
			{
				_replay?.Restart();
			}
		}
		finally
		{
			_bufCamClockResetting = false;
			_bufCamRetryUtc = default(DateTime);
			WebcamSyncReplay(force: true);
		}
	}

	private double BufCamBufferMb()
	{
		if (!RecP.BufCam)
		{
			return 0.0;
		}
		HighlightWebcamBuffer bufCam = _bufCam;
		if (bufCam != null && bufCam.Running)
		{
			return bufCam.CapacityMb;
		}
		WebcamDevices.Device device = BufCamSelected();
		WebcamDevices.Choice choice = WebcamDevices.ResolveCaptureMode(device, CamModesOf(device), RecP.BufCamQ);
		if ((object)choice != null)
		{
			return HighlightWebcamBuffer.EstimateBufferMb(choice, RecP.BufPreRoll, RecP.BufPostRoll);
		}
		return 0.0;
	}

	private object BuildCameraInfo(WebcamDevices.Device? sel, string scope, string selection, string name, bool modal = false)
	{
		IReadOnlyList<WebcamDevices.Choice> readOnlyList = CamModesOf(sel);
		bool flag = (object)sel != null && WebcamDevices.UsesDeviceDefaults(sel);
		WebcamDevices.Choice choice = WebcamDevices.PickAuto(readOnlyList);
		WebcamCapture webcamCapture = CamLive();
		string text = (_camPrivacy ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHY() : (((object)sel != null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : ((!(_camRefreshedUtc == default(DateTime))) ? ((selection.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEU()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHx())));
		if (scope == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA() && _bufCamError != null)
		{
			HighlightWebcamBuffer bufCam = _bufCam;
			if (bufCam == null || !bufCam.Running)
			{
				text = _bufCam?.Failure switch
				{
					WebcamDevices.OpenFailure.Busy => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt(), 
					WebcamDevices.OpenFailure.Denied => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHY(), 
					WebcamDevices.OpenFailure.Missing => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEU(), 
					_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHy(), 
				};
			}
		}
		if (scope == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sm())
		{
			text = CamStateNow(sel);
		}
		if (modal && _camInspectLoading)
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHx();
		}
		bool flag2 = modal && ReplayCameraPreviewVisible() && ReplayCameraMatches(sel);
		int num;
		if (modal && !flag2)
		{
			HighlightWebcamBuffer bufCam2 = _bufCam;
			num = (((bufCam2 != null && bufCam2.Running) || _camRec != null || _camStarting || _bufCamStarting) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag3 = (byte)num != 0;
		HighlightWebcamBuffer bufCam3 = _bufCam;
		string previewOwner = (((bufCam3 == null || !bufCam3.Running) && !_bufCamStarting) ? ((_camRec != null || _camStarting) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeG() : null) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA());
		WebcamDevices.Choice choice2 = (flag2 ? _bufCam?.ActiveMode : webcamCapture?.Mode);
		bool known = _camRefreshedUtc != default(DateTime);
		object[] devs = ((IEnumerable<WebcamDevices.Device>)_camDevs).Select((Func<WebcamDevices.Device, object>)((WebcamDevices.Device d) => new
		{
			id = CamKey(d),
			name = d.Name
		})).ToArray();
		string sel2 = (((object)sel == null) ? selection : CamKey(sel));
		string selName = sel?.Name ?? name;
		string state = text;
		IReadOnlyList<WebcamDevices.Choice> source = ((modal && _camInspectLoading) ? Array.Empty<WebcamDevices.Choice>() : readOnlyList);
		object[] modes = ((IEnumerable<WebcamDevices.Choice>)source).Select((Func<WebcamDevices.Choice, object>)((WebcamDevices.Choice c) => new
		{
			id = c.Id,
			res = c.Res,
			fps = c.Fps
		})).ToArray();
		bool deviceDefaults = flag;
		bool broadcastWindowsVirtual = flag && sel.Name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHZ(), StringComparison.OrdinalIgnoreCase);
		string auto = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dju() : choice?.Label);
		string autoRes = choice?.Res;
		int autoFps = ((!flag) ? (choice?.Fps ?? 30) : 0);
		string liveRes = (((object)choice2 == null || choice2.DeviceDefaults) ? null : choice2.Res);
		double liveFps = ((!flag2 && !(scope == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA())) ? ((webcamCapture == null) ? 0.0 : Math.Round(webcamCapture.Fps)) : Math.Round(_bufCam?.Fps ?? 0.0));
		bool camPrevCard = _camPrevCard;
		int num2;
		WebcamCapture camPrev;
		if (!flag2)
		{
			if (!flag3)
			{
				camPrev = _camPrev;
				num2 = ((camPrev != null && camPrev.State == WebcamCapture.Phase.Running) ? 1 : 0);
			}
			else
			{
				num2 = 0;
			}
		}
		else
		{
			num2 = (((object)_bufCam?.GetPreviewFrame() != null) ? 1 : 0);
		}
		string prevUrl = (flag2 ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehA() + _bufCamGeneration + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eha()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHz());
		bool previewBlocked = flag3;
		bool previewShared = flag2;
		camPrev = _camRec;
		string rec;
		if (camPrev == null || camPrev.State != WebcamCapture.Phase.Running)
		{
			camPrev = _camRec;
			if (camPrev == null || camPrev.State != WebcamCapture.Phase.Lost)
			{
				if (!_camStarting)
				{
					camPrev = _camRec;
					if (camPrev == null || camPrev.State != 0)
					{
						rec = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
						goto IL_0463;
					}
				}
				rec = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehB();
			}
			else
			{
				rec = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHy();
			}
		}
		else
		{
			rec = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv();
		}
		goto IL_0463;
		IL_0463:
		object edit = ((modal || scope == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()) ? null : _camEdit);
		object modalInfo;
		if (!modal && _camInspectScope != null)
		{
			object obj = _camDevs.FirstOrDefault((WebcamDevices.Device d) => CamKey(d) == _camInspectDev);
			if (obj == null)
			{
				string camInspectDev = _camInspectDev;
				obj = ((camInspectDev != null && camInspectDev.Length == 0) ? _camDevs.FirstOrDefault() : null);
			}
			modalInfo = BuildCameraInfo((WebcamDevices.Device)obj, _camInspectScope, _camInspectDev ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), modal: true);
		}
		else
		{
			modalInfo = null;
		}
		return new
		{
			known = known,
			scope = scope,
			dev = selection,
			devs = devs,
			sel = sel2,
			selName = selName,
			state = state,
			modes = modes,
			deviceDefaults = deviceDefaults,
			broadcastWindowsVirtual = broadcastWindowsVirtual,
			auto = auto,
			autoRes = autoRes,
			autoFps = autoFps,
			liveRes = liveRes,
			liveFps = liveFps,
			prevOn = camPrevCard,
			prevOk = ((byte)num2 != 0),
			prevUrl = prevUrl,
			previewBlocked = previewBlocked,
			previewOwner = previewOwner,
			previewShared = previewShared,
			rec = rec,
			edit = edit,
			modalInfo = modalInfo,
			err = ((scope == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()) ? (_bufCamSaveNotice ?? _bufCamError) : null)
		};
	}

	private object BuildBufCamInfo()
	{
		RecPrefs recP = RecP;
		return BuildCameraInfo(BufCamSelected(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA(), (recP.BufCamDevPath.Length > 0) ? recP.BufCamDevPath : recP.BufCamDevName, recP.BufCamDevName);
	}

	private async void WebcamInspect(GamingWebAction m)
	{
		JsonElement value = m.Value;
		if (value.ValueKind != JsonValueKind.Object)
		{
			return;
		}
		JsonElement value2;
		string text = ((value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cdw(), out value2) && value2.ValueKind == JsonValueKind.String && value2.GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sm());
		JsonElement value3;
		string dev = ((value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehb(), out value3) && value3.ValueKind == JsonValueKind.String) ? (value3.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		_camInspectScope = text;
		_camInspectDev = dev;
		_camInspectQ = ((value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSA(), out var value4) && value4.ValueKind == JsonValueKind.String) ? (value4.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh());
		int generation = ++_camInspectGeneration;
		_camInspectLoading = true;
		await StopCamPreviewAsync();
		PushAppState();
		await _camAccess.WaitAsync();
		try
		{
			await JoinCameraStopsAsync();
			if (generation != _camInspectGeneration)
			{
				return;
			}
			FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
			if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
			{
				return;
			}
			string exe = ffmpegStatus.Path;
			if (exe == null)
			{
				return;
			}
			if (_camDevs.Count == 0)
			{
				_camDevs = WebcamDevices.ParseDeviceList(await WebcamCapture.RunCaptureAsync(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRo()));
				_camRefreshedUtc = DateTime.UtcNow;
			}
			WebcamDevices.Device sel = _camDevs.FirstOrDefault((WebcamDevices.Device x) => CamKey(x) == dev) ?? ((dev.Length == 0) ? _camDevs.FirstOrDefault() : null);
			if ((object)sel != null && !CamOwnerBusy && !WebcamDevices.UsesDeviceDefaults(sel))
			{
				IReadOnlyList<WebcamDevices.Choice> value5 = WebcamDevices.Choices(WebcamDevices.ParseOptions(await WebcamCapture.RunCaptureAsync(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRQ() + CamKey(sel).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk())));
				if (generation == _camInspectGeneration)
				{
					_camModes[CamKey(sel)] = value5;
				}
			}
			_camPrivacy = WebcamDevices.PrivacyBlocksNow();
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxO() + ex.GetType().Name);
		}
		finally
		{
			_camAccess.Release();
			if (generation == _camInspectGeneration)
			{
				_camInspectLoading = false;
				WebcamSyncPreview();
				if (!base.IsDisposed)
				{
					PushAppState();
				}
			}
		}
	}

	private void WebcamSettings(GamingWebAction m)
	{
		JsonElement value = m.Value;
		if (value.ValueKind != JsonValueKind.Object || !value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dV(), out var value2))
		{
			return;
		}
		WebcamDevices.Layout layout = CamLayoutFrom(value2);
		if ((object)layout == null)
		{
			return;
		}
		JsonElement value3;
		bool flag = value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cdw(), out value3) && value3.ValueKind == JsonValueKind.String && value3.GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA();
		if (!value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehb(), out var d) || d.ValueKind != JsonValueKind.String)
		{
			return;
		}
		object obj = _camDevs.FirstOrDefault((WebcamDevices.Device x) => CamKey(x) == d.GetString());
		if (obj == null)
		{
			string @string = d.GetString();
			obj = ((@string != null && @string.Length == 0) ? _camDevs.FirstOrDefault() : null);
		}
		WebcamDevices.Device device = (WebcamDevices.Device)obj;
		if ((object)device == null)
		{
			PushAppState();
			return;
		}
		JsonElement value4;
		string q = ((value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSA(), out value4) && value4.ValueKind == JsonValueKind.String) ? (value4.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh());
		if (WebcamDevices.UsesDeviceDefaults(device) || !CamModesOf(device).Any((WebcamDevices.Choice x) => x.Id == q))
		{
			q = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh();
		}
		RecPrefs recP = RecP;
		WebcamDevices.Device device2 = (flag ? BufCamSelected() : null);
		HighlightWebcamPolicy.CaptureIdentity previous = (flag ? HighlightWebcamPolicy.Identity(device2, WebcamDevices.ResolveCaptureMode(device2, CamModesOf(device2), recP.BufCamQ), recP.BufCamQ) : null);
		HighlightWebcamPolicy.CaptureIdentity requested = (flag ? HighlightWebcamPolicy.RequestedIdentity(device, WebcamDevices.ResolveCaptureMode(device, CamModesOf(device), q), q, _bufCamCaptureIdentity, recP.BufCamQ) : null);
		int num;
		if (!flag)
		{
			num = 0;
		}
		else
		{
			HighlightWebcamPolicy.CaptureIdentity? bufCamCaptureIdentity = _bufCamCaptureIdentity;
			HighlightWebcamBuffer bufCam = _bufCam;
			num = (int)HighlightWebcamPolicy.Settings(bufCamCaptureIdentity, previous, requested, (bufCam != null && bufCam.Running) || _bufCamStarting, _replayWebcamSaving || (_replay?.Saving ?? false));
		}
		HighlightWebcamPolicy.SettingsAction settingsAction = (HighlightWebcamPolicy.SettingsAction)num;
		if (flag)
		{
			_bufCamSaveNotice = null;
			recP.BufCamDevPath = device.Path;
			recP.BufCamDevName = device.Name;
			recP.BufCamQ = q;
			recP.BufCamCorner = layout.Corner;
			recP.BufCamX = layout.X;
			recP.BufCamY = layout.Y;
			recP.BufCamSize = layout.Size;
			recP.BufCamShape = layout.Shape;
			recP.BufCamMirror = layout.Mirror;
			recP.BufCamRotate = layout.Rotate;
		}
		else
		{
			recP.CamDevPath = device.Path;
			recP.CamDevName = device.Name;
			recP.CamQ = q;
			recP.CamCorner = layout.Corner;
			recP.CamX = layout.X;
			recP.CamY = layout.Y;
			recP.CamSize = layout.Size;
			recP.CamShape = layout.Shape;
			recP.CamMirror = layout.Mirror;
			recP.CamRotate = layout.Rotate;
		}
		SaveRecPrefs();
		_camOpenFail = WebcamDevices.OpenFailure.None;
		WebcamInspectionClose();
		if (flag)
		{
			_bufCamLayout = layout;
			if ((uint)(settingsAction - 2) <= 1u)
			{
				RestartBufCam(sourceOnly: true);
			}
			else
			{
				_bufCamNeedsSourceRestart = false;
				if (settingsAction == HighlightWebcamPolicy.SettingsAction.Start)
				{
					_bufCamRetryUtc = default(DateTime);
					WebcamSyncReplay(force: true);
				}
			}
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehC() + settingsAction.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehc());
		}
		PushAppState();
	}

	private void WebcamInspectionClose()
	{
		_camInspectGeneration++;
		_camInspectScope = null;
		_camInspectDev = null;
		_camInspectLoading = false;
		_camPrevModal = false;
		StopCamPreviewAsync();
		_bufCam?.SetPreviewEnabled(enabled: false);
	}

	private void OnReplayClipCaptured(string path, IReadOnlyList<WebcamDevices.Segment> timeline)
	{
		lock (_bufCamSaveLock)
		{
			_bufCamSavePath = path;
			_bufCamSaveOwner = _bufCam;
			HighlightWebcamBuffer bufCam = _bufCam;
			object obj;
			if (bufCam == null || !bufCam.Running)
			{
				HighlightWebcamBuffer bufCam2 = _bufCam;
				if (bufCam2 == null)
				{
					obj = (_bufCamStarting ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWy());
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehD());
					defaultInterpolatedStringHandler.AppendFormatted(bufCam2.State);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmm());
					defaultInterpolatedStringHandler.AppendFormatted(bufCam2.Failure);
					obj = defaultInterpolatedStringHandler.ToStringAndClear();
				}
			}
			else
			{
				obj = null;
			}
			_bufCamSaveMissingReason = (string)obj;
			HighlightWebcamBuffer bufCam3 = _bufCam;
			_bufCamSave = ((bufCam3 != null && bufCam3.Running) ? bufCam3.SaveAsync(timeline, CamSidePath(path)) : null);
		}
	}

	private async Task<string?> SaveReplayWithWebcamAsync()
	{
		_bufCamSaveNotice = null;
		lock (_bufCamSaveLock)
		{
			_bufCamSaveLayout = _bufCamLayout;
			_bufCamSave = null;
			_bufCamSavePath = null;
			_bufCamSaveOwner = null;
			_bufCamSaveMissingReason = null;
		}
		string path = null;
		IReadOnlyList<WebcamDevices.Segment> gameTimeline = Array.Empty<WebcamDevices.Segment>();
		try
		{
			path = await Replay.SaveAsync().ConfigureAwait(continueOnCapturedContext: false);
			gameTimeline = Replay.LastClipTimeline.ToArray();
		}
		finally
		{
			Task<HighlightWebcamBuffer.SavedClip?> task;
			string planned;
			WebcamDevices.Layout layout;
			HighlightWebcamBuffer owner;
			string missingReason;
			lock (_bufCamSaveLock)
			{
				task = _bufCamSave;
				planned = _bufCamSavePath;
				layout = _bufCamSaveLayout;
				owner = _bufCamSaveOwner;
				missingReason = _bufCamSaveMissingReason;
			}
			HighlightWebcamBuffer.SavedClip cam = null;
			string failureReason = null;
			try
			{
				if (task != null)
				{
					cam = await task.ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (Exception ex)
			{
				failureReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxE() + ex.GetType().Name;
			}
			if ((object)cam != null && path != null && string.Equals(path, planned, StringComparison.OrdinalIgnoreCase))
			{
				CamMeta camMeta = new CamMeta
				{
					CamT0 = cam.CamT0Utc,
					Segments = gameTimeline.Select((WebcamDevices.Segment t) => new CamSeg
					{
						T0 = t.T0Utc,
						Sec = t.Sec
					}).ToList()
				};
				camMeta.SetLayout(layout);
				try
				{
					CamMetaSave(CamPrefixOf(path), camMeta, RecorderService.HighlightDir);
				}
				catch (Exception ex2)
				{
					CamTryDelete(cam.Path);
					_bufCamSaveNotice = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxe();
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxF() + ex2.GetType().Name);
				}
			}
			else
			{
				if ((object)cam != null)
				{
					CamTryDelete(cam.Path);
				}
				if (path != null && RecP.BufCam)
				{
					if (failureReason == null)
					{
						failureReason = ((task == null) ? (missingReason ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWy()) : (owner?.LastSaveError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxf()));
					}
					if (failureReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWx() && !(owner?.T0Utc).HasValue)
					{
						failureReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWR();
					}
					_bufCamSaveNotice = HighlightWebcamPolicy.SaveFailureNotice(failureReason);
					string text = ((gameTimeline.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP() : FormattableString.Invariant(FormattableStringFactory.Create(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxG(), gameTimeline.Min((WebcamDevices.Segment t) => t.T0Utc), gameTimeline.Max((WebcamDevices.Segment t) => t.T0Utc.AddSeconds(t.Sec)))));
					LogService.Warn(FormattableString.Invariant(FormattableStringFactory.Create(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxg(), failureReason, text, owner?.T0Utc, owner?.State, owner?.Failure, owner?.HeldSeconds)));
					if (task == null)
					{
						string text2 = owner?.ErrTail;
						if (text2 != null && text2.Length > 0)
						{
							string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxH();
							int num = Math.Min(text2.Length, 500);
							int length = text2.Length;
							int num2 = length - num;
							LogService.Warn(text3 + text2.Substring(num2, length - num2));
						}
					}
				}
			}
		}
		return path;
	}

	private bool ConfirmHydroShift2Power(bool on)
	{
		string text = (UiLang.IsEn ? ((on ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehF()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehG()) : ((on ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehd()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehe()));
		return MessageBox.Show(this, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehg(), MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
	}

	private bool ConfirmHydroShift2Upload(bool animation = false)
	{
		string text = ((!animation) ? (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehh() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehH()) : (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehi() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehI()));
		return MessageBox.Show(this, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehg(), MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
	}

	private List<string> ActiveProfileNetCards()
	{
		AgentSettings a = _settings.Settings;
		return a.GamingProfiles.FirstOrDefault((LocalGamingProfile p) => p.Id == a.ActiveProfileId)?.NetBlockCards ?? new List<string>();
	}

	private void OnWinBlockStateChanged()
	{
		if (base.IsDisposed)
		{
			return;
		}
		try
		{
			if (base.InvokeRequired)
			{
				BeginInvoke(PushGamingState);
			}
			else
			{
				PushGamingState();
			}
		}
		catch
		{
		}
	}

	private async Task OnWinBlockToggleAsync(string key, bool on)
	{
		try
		{
			await WinBlock.ToggleAsync(key, on);
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXj() + key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBG() + ex.Message);
		}
		PushGamingState();
	}

	private async void OnNetRestoreAll()
	{
		_ = 1;
		try
		{
			await WinBlock.RestoreAllAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tS());
			Func<Task> networkEmergencyRestore = _cb.NetworkEmergencyRestore;
			if (networkEmergencyRestore != null)
			{
				await networkEmergencyRestore();
			}
			_cb.Notify?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DFA());
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwG() + ex.Message);
		}
		PushGamingState();
	}

	private Task LoadNetAppsAsync(bool force = false)
	{
		if (_netLoading || (_netLoaded && !force))
		{
			return Task.CompletedTask;
		}
		_netLoading = true;
		try
		{
			PurgeInertBlockedKeys();
			AgentSettings a = _settings.Settings;
			LocalGamingProfile localGamingProfile = a.GamingProfiles.FirstOrDefault((LocalGamingProfile p) => p.Id == a.ActiveProfileId);
			HashSet<string> blocked = new HashSet<string>(localGamingProfile?.BlockedKeys ?? new List<string>(), StringComparer.OrdinalIgnoreCase);
			_netApps = a.DiscoveredNetApps.Select((NetAppRecord r) => new GamingAppDto
			{
				AppKey = r.AppKey,
				Name = r.DisplayName,
				Exe = r.ExeName,
				Publisher = r.Publisher,
				Blocked = (blocked.Contains(r.AppKey) ? 1 : 0),
				Kind = _gameTracker.ExeKind(r.ExeName)
			}).ToList();
			_netProfileName = localGamingProfile?.Name ?? string.Empty;
			_netLoaded = true;
			_gameTracker.RefreshLocalGamingState();
			PushGamingState();
		}
		finally
		{
			_netLoading = false;
		}
		return Task.CompletedTask;
	}

	private bool IsAntiCheatKey(string appKey)
	{
		if (string.IsNullOrEmpty(appKey))
		{
			return false;
		}
		NetAppRecord netAppRecord = _settings.Settings.DiscoveredNetApps.FirstOrDefault((NetAppRecord r) => string.Equals(r.AppKey, appKey, StringComparison.OrdinalIgnoreCase));
		if (netAppRecord != null)
		{
			return GameTrackerService.IsAntiCheatExe(netAppRecord.ExeName);
		}
		return false;
	}

	private void PurgeInertBlockedKeys()
	{
		try
		{
			AgentSettings settings = _settings.Settings;
			HashSet<string> inert = new HashSet<string>(from r in settings.DiscoveredNetApps
				where GameTrackerService.IsAntiCheatExe(r.ExeName)
				select r.AppKey, StringComparer.OrdinalIgnoreCase);
			if (inert.Count == 0)
			{
				return;
			}
			int num = 0;
			foreach (LocalGamingProfile gamingProfile in settings.GamingProfiles)
			{
				num += gamingProfile.BlockedKeys.RemoveAll((string k) => inert.Contains(k));
			}
			if (num != 0)
			{
				_settings.Save();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(78, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehJ());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehj());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehK() + ex.Message);
		}
	}

	private void OnOverlayTabShown()
	{
		SyncOverlayPreview();
	}

	private void OnOverlayToggledByHotkey()
	{
		if (base.IsDisposed)
		{
			return;
		}
		try
		{
			if (base.InvokeRequired)
			{
				BeginInvoke(ApplyOverlayHotkeyToggle);
			}
			else
			{
				ApplyOverlayHotkeyToggle();
			}
		}
		catch
		{
		}
	}

	private void ApplyOverlayHotkeyToggle()
	{
		SyncOverlayPreview();
		PushAppState();
	}

	private void BeginHotkeyCapture()
	{
		_ovCapturingHotkey = true;
		base.KeyPreview = true;
	}

	private bool TryCaptureHotkey(KeyEventArgs e)
	{
		if (!_ovCapturingHotkey)
		{
			return false;
		}
		e.SuppressKeyPress = true;
		e.Handled = true;
		if (e.KeyCode == Keys.Escape)
		{
			_ovCapturingHotkey = false;
			base.KeyPreview = false;
			return true;
		}
		Keys keyCode = e.KeyCode;
		if ((uint)(keyCode - 16) <= 2u || (uint)(keyCode - 91) <= 1u)
		{
			return true;
		}
		uint num = 0u;
		if (e.Alt)
		{
			num |= 1u;
		}
		if (e.Control)
		{
			num |= 2u;
		}
		if (e.Shift)
		{
			num |= 4u;
		}
		uint keyCode2 = (uint)e.KeyCode;
		_ovCapturingHotkey = false;
		base.KeyPreview = false;
		OverlayService overlay = _overlay;
		if (overlay == null || !overlay.RebindHotkey(num, keyCode2))
		{
			GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
		}
		return true;
	}

	private static Color PwColor(int op)
	{
		return op switch
		{
			0 => GcColors.Violet, 
			1 => GcColors.Danger, 
			_ => GcColors.Warning, 
		};
	}

	private void InitPowerQueue()
	{
		_pwStore.Load();
		_pwDropped = _pwStore.DroppedOnLoad;
		if (_pwQueue.Count > 0)
		{
			_pwTimer.Start();
		}
	}

	private static string FormatDeltaFa(TimeSpan delta)
	{
		int num = (int)Math.Round(delta.TotalMinutes);
		if (num < 1)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEQ();
		}
		int num2 = num / 60;
		int num3 = num % 60;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (num2 < 1)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
			defaultInterpolatedStringHandler.AppendFormatted(num3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehl());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		if (num3 <= 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehM());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETx());
		defaultInterpolatedStringHandler.AppendFormatted(num3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehl());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private void EnqueueRestartWithWarning()
	{
		if (!AdvRestartPending)
		{
			_pwQueue.Insert(0, new LocalPowerItem
			{
				Op = 2,
				DueUtc = DateTime.UtcNow.AddSeconds(30.0),
				Immediate = true
			});
			_pwTimer.Start();
			_pwStore.Save();
			PushAppState();
			PushGamingState();
		}
	}

	private void CancelAdvRestart()
	{
		if (_pwQueue.RemoveAll((LocalPowerItem i) => i.Immediate && i.Op == 2) != 0)
		{
			if (_pwQueue.Count == 0)
			{
				_pwTimer.Stop();
			}
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehm());
			PushAppState();
			PushGamingState();
		}
	}

	private async Task ExecutePowerOpAsync(int op)
	{
		if (_pwExecBusy)
		{
			return;
		}
		_pwExecBusy = true;
		try
		{
			PowerActionResult powerActionResult = op switch
			{
				0 => await PowerActionExecutor.SleepAsync(5000, null), 
				1 => PowerActionExecutor.Shutdown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()), 
				3 => await PowerActionExecutor.HibernateAsync(5000), 
				_ => PowerActionExecutor.Restart(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()), 
			};
			if (!powerActionResult.Ok)
			{
				GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guz() + PwNames[op] + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVA() + powerActionResult.ErrorMessage, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			}
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVa(), ex);
		}
		finally
		{
			_pwExecBusy = false;
		}
	}

	private void ExecuteDuePowerItem(LocalPowerItem item)
	{
		string text = PowerQueueStore.NormalizeTarget(item.Op, item.Target);
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF())
		{
			_ = ExecutePowerOpAsync(item.Op);
		}
		else
		{
			OnTargetedReboot(text, askConfirm: false);
		}
	}

	private void PowerQueueTick()
	{
		if (_pwQueue.Count == 0)
		{
			_pwTimer.Stop();
			return;
		}
		bool advRestartPending = AdvRestartPending;
		List<LocalPowerItem> list = _pwQueue.Where((LocalPowerItem i) => i.DueUtc <= DateTime.UtcNow).ToList();
		foreach (LocalPowerItem item in list)
		{
			_pwQueue.Remove(item);
			ExecuteDuePowerItem(item);
		}
		if (list.Count > 0)
		{
			_pwStore.Save();
		}
		if (_pwQueue.Count == 0)
		{
			_pwTimer.Stop();
		}
		PushAppState();
		if (advRestartPending)
		{
			PushGamingState();
		}
	}

	private int? ResScale()
	{
		if (!int.TryParse(RecP.Res, out var result) || result < 240 || result > 4320)
		{
			return null;
		}
		return result;
	}

	internal static int CapFps(int fps, int refreshHz)
	{
		if (refreshHz <= 1 || fps <= refreshHz)
		{
			return fps;
		}
		if (fps - refreshHz > 2)
		{
			return refreshHz;
		}
		return fps;
	}

	internal static int PipelineFpsCap(int capW, int capH, bool zeroCopy, long learned = 0L)
	{
		long num = (long)capW * (long)capH;
		if (num <= 0)
		{
			return 240;
		}
		return (int)Math.Clamp(((learned > 0) ? learned : (zeroCopy ? 900000000 : 450000000)) / num, 30L, 240L);
	}

	private long LearnedBudget(bool zeroCopy)
	{
		if (!zeroCopy)
		{
			return _settings.Settings.RecPixelBudgetBridge;
		}
		return _settings.Settings.RecPixelBudget;
	}

	internal static int NextFpsRung(int fps)
	{
		int num = 0;
		int[] fpsRungs = FpsRungs;
		foreach (int num2 in fpsRungs)
		{
			if (num2 > fps && (num == 0 || num2 < num))
			{
				num = num2;
			}
		}
		return num;
	}

	internal static object[] BuildFpsOpts(int refreshHz, int pipelineCap = 240)
	{
		List<int> list = new List<int>(FpsRungs);
		list.RemoveAll((int v) => CapFps(v, refreshHz) != v || v > pipelineCap);
		if (refreshHz > 30 && refreshHz <= pipelineCap && !list.Any((int v) => Math.Abs(v - refreshHz) <= 5))
		{
			list.Add(refreshHz);
		}
		if (list.Count == 0)
		{
			list.Add(30);
		}
		list.Sort((int a, int b) => b.CompareTo(a));
		return ((IEnumerable<int>)list).Select((Func<int, object>)((int v) => new MenuOpt(v.ToString(), v + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRV()))).ToArray();
	}

	internal static bool FpsCapProbe()
	{
		int pass = 0;
		int fail = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehq());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehR(), CapFps(240, 60), 60);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehr(), CapFps(144, 60), 60);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehS(), CapFps(60, 60), 60);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehs(), CapFps(30, 60), 30);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehT(), CapFps(240, 144), 144);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eht(), CapFps(120, 144), 120);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehU(), CapFps(60, 59), 60);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehu(), CapFps(240, 0), 240);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehV(), Keys(BuildFpsOpts(60)[0]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehv());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehW(), Keys(BuildResOpts()[0]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehv());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehw(), Keys(BuildBufResOpts()[0]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehX());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehx(), JsonSerializer.SerializeToNode(BuildBufResOpts()[0]).AsObject()[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsJ()].ToJsonString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehY());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehy(), Opts(60), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehZ());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehz(), Opts(144), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIA());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIa(), Opts(165), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIB());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIb(), Opts(75), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIC());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIc(), Opts(240), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eID());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eId(), Opts(0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eID());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIE());
		int[] array = new int[6] { 15, 30, 60, 120, 144, 240 };
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (int num in array)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 2);
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIe());
			Check(defaultInterpolatedStringHandler.ToStringAndClear(), RecorderService.GrabRate(num), num);
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIF(), RecorderService.GrabRate(300), 240);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIf(), RecorderService.GrabRate(0), 1);
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIG());
		array = new int[6] { 15, 30, 60, 120, 144, 240 };
		foreach (int num2 in array)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIg());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIH());
			Check(defaultInterpolatedStringHandler.ToStringAndClear(), ReplayBufferService.GrabRate(num2), RecorderService.GrabRate(num2));
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIh(), ReplayBufferService.GrabRate(144), 144);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eII(), ReplayBufferService.GrabRate(240), 240);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIi(), ReplayBufferService.GrabRate(60), 60);
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIJ());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIj(), PipelineFpsCap(5120, 1440, zeroCopy: false, 0L), 61);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIK(), PipelineFpsCap(5120, 1440, zeroCopy: true, 0L), 122);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIk(), PipelineFpsCap(1920, 1080, zeroCopy: false, 0L), 217);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIL(), PipelineFpsCap(1920, 1080, zeroCopy: true, 0L), 240);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIl(), PipelineFpsCap(5120, 1440, zeroCopy: false, 260000000L), 35);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIM(), PipelineFpsCap(0, 0, zeroCopy: false, 0L), 240);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIm(), PipelineFpsCap(5120, 1440, zeroCopy: true, 0L), 122);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIN(), PipelineFpsCap(5120, 1440, zeroCopy: false, 626000000L), 84);
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIn());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIO(), BudgetEvidenceProblem(ratePadded: false, capFull: false, 6.0) == null, false);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIo(), BudgetEvidenceProblem(ratePadded: false, capFull: true, 60.0) == null, false);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIP(), BudgetEvidenceProblem(ratePadded: true, capFull: false, 60.0) == null, false);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIp(), BudgetEvidenceProblem(ratePadded: true, capFull: true, 4.9) == null, false);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIQ(), BudgetEvidenceProblem(ratePadded: true, capFull: true, 5.0) == null, true);
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIq());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIR(), BudgetGrowTo(30, 0), 60);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIr(), BudgetGrowTo(60, 0), 120);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIS(), BudgetGrowTo(120, 0), 144);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIs(), BudgetGrowTo(240, 0), 0);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIT(), BudgetGrowTo(165, 0), 240);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIt(), BudgetGrowTo(60, 120), 0);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIU(), BudgetGrowTo(30, 120), 60);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIu(), MergeFailedRung(120, 60), 60);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIV(), MergeFailedRung(60, 120), 60);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIv(), MergeFailedRung(0, 144), 144);
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIW());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIw(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), from o in BuildFpsOpts(240, PipelineFpsCap(5120, 1440, zeroCopy: false, 0L))
			select ((MenuOpt)o).V.ToString()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehZ());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIX(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), from o in BuildFpsOpts(240, PipelineFpsCap(5120, 1440, zeroCopy: true, 0L))
			select ((MenuOpt)o).V.ToString()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIx());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIY(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), from o in BuildFpsOpts(240, PipelineFpsCap(1920, 1080, zeroCopy: true, 0L))
			select ((MenuOpt)o).V.ToString()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eID());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIy(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), from o in BuildFpsOpts(240, PipelineFpsCap(5120, 1440, zeroCopy: true, 68571696L))
			select ((MenuOpt)o).V.ToString()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVE());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIZ());
		List<MonitorEnum.MonInfo> list = MonitorEnum.List();
		foreach (MonitorEnum.MonInfo item in list)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eIz());
			defaultInterpolatedStringHandler.AppendFormatted(item.Adapter);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uA());
			defaultInterpolatedStringHandler.AppendFormatted(item.Output);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(item.Width);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKz());
			defaultInterpolatedStringHandler.AppendFormatted(item.Height);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUg());
			defaultInterpolatedStringHandler.AppendFormatted((item.RefreshHz > 0) ? (item.RefreshHz + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJg()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.csc());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + (item.Primary ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eia(), list.Count > 0 && list.All((MonitorEnum.MonInfo m) => m.RefreshHz > 0), true);
		MonitorEnum.MonInfo monInfo = list.FirstOrDefault((MonitorEnum.MonInfo m) => m.Primary);
		if ((object)monInfo != null || (object)(monInfo = list.FirstOrDefault()) != null)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiB() + Menu(monInfo.RefreshHz, PipelineFpsCap(monInfo.Width, monInfo.Height, zeroCopy: false, 0L)));
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eib() + Menu(monInfo.RefreshHz, PipelineFpsCap(monInfo.Width, monInfo.Height, zeroCopy: true, 0L)));
			var (num3, value) = StoredPixelBudget();
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiC());
			string value2;
			if (num3 <= 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(105, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eic());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiD());
				defaultInterpolatedStringHandler.AppendFormatted(450L);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eid());
				defaultInterpolatedStringHandler.AppendFormatted(900L);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiE());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				value2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eie());
				defaultInterpolatedStringHandler.AppendFormatted(num3 / 1000000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiF());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				value2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			Console.WriteLine(value2);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eif());
			defaultInterpolatedStringHandler.AppendFormatted(monInfo.Width);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKz());
			defaultInterpolatedStringHandler.AppendFormatted(monInfo.Height);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiG());
			defaultInterpolatedStringHandler.AppendFormatted(PipelineFpsCap(monInfo.Width, monInfo.Height, zeroCopy: false, num3));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eig());
			defaultInterpolatedStringHandler.AppendFormatted(PipelineFpsCap(monInfo.Width, monInfo.Height, zeroCopy: true, num3));
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiH() + Menu(monInfo.RefreshHz, PipelineFpsCap(monInfo.Width, monInfo.Height, zeroCopy: false, num3)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eih() + Menu(monInfo.RefreshHz, PipelineFpsCap(monInfo.Width, monInfo.Height, zeroCopy: true, num3)));
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiI());
		defaultInterpolatedStringHandler.AppendFormatted(pass);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddy());
		defaultInterpolatedStringHandler.AppendFormatted(fail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPf());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return fail == 0;
		void Check(string what, object got, object want)
		{
			string text = got.ToString();
			string text2 = want.ToString();
			if (text == text2)
			{
				pass++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyj() + what + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx() + text);
			}
			else
			{
				fail++;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(22, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
				defaultInterpolatedStringHandler2.AppendFormatted(what);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
				defaultInterpolatedStringHandler2.AppendFormatted(text);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyK());
				defaultInterpolatedStringHandler2.AppendFormatted(text2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				Console.WriteLine(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
		}
		static string Keys(object o)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), JsonSerializer.SerializeToNode(o).AsObject().Select<KeyValuePair<string, JsonNode>, string>(delegate(KeyValuePair<string, JsonNode> kv)
			{
				KeyValuePair<string, JsonNode> keyValuePair = kv;
				return keyValuePair.Key;
			}));
		}
		static string Menu(int hz, int cap)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), from o in BuildFpsOpts(hz, cap)
				select ((MenuOpt)o).V.ToString());
		}
		static string Opts(int hz)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), from o in BuildFpsOpts(hz)
				select ((MenuOpt)o).V.ToString());
		}
	}

	private static (long Budget, string Where) StoredPixelBudget()
	{
		string text = Path.Combine(MachineProfilePaths.PreviewCurrent().RoamingDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwJ());
		try
		{
			if (!File.Exists(text))
			{
				return (Budget: 0L, Where: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eii() + text);
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(text));
			long num = 0L;
			long num2 = 0L;
			foreach (JsonProperty item2 in jsonDocument.RootElement.EnumerateObject())
			{
				if (string.Equals(item2.Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiJ(), StringComparison.OrdinalIgnoreCase))
				{
					num = (item2.Value.TryGetInt64(out var value) ? value : 0);
				}
				else if (string.Equals(item2.Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eij(), StringComparison.OrdinalIgnoreCase))
				{
					num2 = (item2.Value.TryGetInt64(out var value2) ? value2 : 0);
				}
			}
			long item = num;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 3);
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiK());
			defaultInterpolatedStringHandler.AppendFormatted(num / 1000000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eik());
			defaultInterpolatedStringHandler.AppendFormatted(num2 / 1000000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiL());
			return (Budget: item, Where: defaultInterpolatedStringHandler.ToStringAndClear());
		}
		catch (Exception ex)
		{
			return (Budget: 0L, Where: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eil() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkZ() + text);
		}
	}

	public static bool MicProbe(IEnumerable<string>? what = null)
	{
		(string, string)[] array = AudioCaptureService.ListMics();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiM());
		defaultInterpolatedStringHandler.AppendFormatted(array.Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eim());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk() + tuple.Item2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiN() + tuple.Item1);
		}
		if (array.Length == 0)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ein());
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiO() + AudioCaptureService.DefaultMicName());
		string[] array3 = what?.ToArray() ?? Array.Empty<string>();
		if (array3.Length != 0)
		{
			(string Id, bool Missing) tuple2 = AudioCaptureService.ResolveMic(array, array3[0], (array3.Length > 1) ? array3[1] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string item = tuple2.Id;
			bool item2 = tuple2.Missing;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eio());
			defaultInterpolatedStringHandler.AppendFormatted(array3[0]);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiP());
			defaultInterpolatedStringHandler.AppendFormatted((array3.Length > 1) ? array3[1] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			string value = ((!item2) ? ((item != array3[0]) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiQ() + item) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eip()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiq());
			Console.WriteLine(value);
			return !item2;
		}
		string text = Path.Combine(MachineProfilePaths.PreviewCurrent().RoamingDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwJ());
		RecPrefs recPrefs = null;
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(text));
			foreach (JsonProperty item3 in jsonDocument.RootElement.EnumerateObject())
			{
				if (string.Equals(item3.Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiR(), StringComparison.OrdinalIgnoreCase))
				{
					recPrefs = JsonSerializer.Deserialize<RecPrefs>(item3.Value.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eir() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkZ() + text);
		}
		if (recPrefs == null)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiS());
			return array.Length != 0;
		}
		bool result = true;
		(string, string, string, bool)[] array4 = new(string, string, string, bool)[2]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eis(), recPrefs.MicDevId, recPrefs.MicDevName, recPrefs.Mic),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiT(), recPrefs.BufMicDevId, recPrefs.BufMicDevName, recPrefs.BufMic)
		};
		for (int j = 0; j < array4.Length; j++)
		{
			var (text2, text3, text4, flag) = array4[j];
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eit() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiU() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.csB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.csb()));
			if (text3.Length == 0)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiu());
				continue;
			}
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiV() + ((text4.Length > 0) ? text4 : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiv()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiW() + text3);
			(string Id, bool Missing) tuple4 = AudioCaptureService.ResolveMic(array, text3, text4);
			var (text5, _) = tuple4;
			if (tuple4.Missing)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiw());
				result = false;
			}
			else if (text5 != text3)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiX() + text5);
			}
			else
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eip());
			}
		}
		return result;
	}

	private static object[] BuildResOpts()
	{
		if (_resOptsCache != null)
		{
			return _resOptsCache;
		}
		Rectangle rectangle = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
		List<object> list = new List<object>
		{
			new MenuOpt(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DfH())
		};
		(int, string)[] array = new(int, string)[4]
		{
			(2160, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eix()),
			(1440, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiY()),
			(1080, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiy()),
			(720, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiZ())
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (num, label) = array[i];
			if (num < rectangle.Height)
			{
				list.Add(new MenuOpt(num.ToString(), label));
			}
		}
		return _resOptsCache = list.ToArray();
	}

	private static object[] BuildBufResOpts()
	{
		if (_bufResOptsCache != null)
		{
			return _bufResOptsCache;
		}
		Rectangle rectangle = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
		List<object> list = new List<object>
		{
			new MenuOpt(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eiz(), rectangle.Width + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKz() + rectangle.Height)
		};
		int[] array = new int[2] { 1080, 720 };
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i];
			if (num < rectangle.Height)
			{
				int num2 = (int)Math.Round((double)rectangle.Width * (double)num / (double)rectangle.Height) & -2;
				list.Add(new MenuOpt(num, num + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKI(), num2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKz() + num));
			}
		}
		return _bufResOptsCache = list.ToArray();
	}

	private double BufResFactor()
	{
		int srcH = Screen.PrimaryScreen?.Bounds.Height ?? 1440;
		return ReplayBufferService.ResFactor(RecP.BufResH, srcH);
	}

	private static (int Adapter, int Output, Rectangle Local, int RefreshHz)? ResolveMonitorForRect(Rectangle globalRect)
	{
		MonitorEnum.MonInfo monInfo = null;
		long num = 0L;
		foreach (MonitorEnum.MonInfo item2 in MonitorEnum.List())
		{
			Rectangle rectangle = Rectangle.Intersect(new Rectangle(item2.X, item2.Y, item2.Width, item2.Height), globalRect);
			long num2 = (long)rectangle.Width * (long)rectangle.Height;
			if (num2 > num)
			{
				num = num2;
				monInfo = item2;
			}
		}
		if ((object)monInfo == null || num <= 0)
		{
			return null;
		}
		Rectangle rectangle2 = Rectangle.Intersect(new Rectangle(monInfo.X, monInfo.Y, monInfo.Width, monInfo.Height), globalRect);
		return new ValueTuple<int, int, Rectangle, int>(item3: new Rectangle(rectangle2.X - monInfo.X, rectangle2.Y - monInfo.Y, rectangle2.Width, rectangle2.Height), item1: monInfo.Adapter, item2: monInfo.Output, item4: monInfo.RefreshHz);
	}

	private static bool CaptureOnEncoderGpu(string enc, MonitorEnum.MonInfo? m)
	{
		bool flag = (object)m != null;
		if (flag)
		{
			flag = HwEncoder.Of(enc) switch
			{
				HwEncoder.Backend.Nvenc => m.NvidiaAdapter, 
				HwEncoder.Backend.Amf => m.AmdAdapter, 
				_ => false, 
			};
		}
		return flag;
	}

	private static bool CaptureOnEncoderGpu(string enc, int adapterIdx)
	{
		try
		{
			return CaptureOnEncoderGpu(enc, MonitorEnum.List().FirstOrDefault((MonitorEnum.MonInfo x) => x.Adapter == adapterIdx));
		}
		catch
		{
			return false;
		}
	}

	private static void ApplyAudioMix(RecPrefs p)
	{
		AudioCaptureService.Mix.SysGain = (float)Math.Clamp(p.SysVol, 0, 100) / 100f;
		AudioCaptureService.Mix.MicGain = (float)Math.Clamp(p.MicVol, 0, 200) / 100f;
		AudioCaptureService.Mix.MicGate = p.MicGate;
		AudioCaptureService.Mix.MicAutoLevel = p.MicAutoLevel;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJb());
		defaultInterpolatedStringHandler.AppendFormatted(p.SysVol);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJC());
		defaultInterpolatedStringHandler.AppendFormatted(p.MicVol);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJc());
		defaultInterpolatedStringHandler.AppendFormatted(p.MicAutoLevel ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJD());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJE());
		defaultInterpolatedStringHandler.AppendFormatted(p.MicAutoLevel ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJe());
		defaultInterpolatedStringHandler.AppendFormatted(p.MicGate ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		if (text != _lastMixLog && (_lastMixLog != null || p.SysVol != 100 || p.MicVol != 100 || !p.MicGate || !p.MicAutoLevel))
		{
			LogService.Info(text);
		}
		_lastMixLog = text;
	}

	private void OnRecOutputDirChanged()
	{
		try
		{
			if (!base.IsDisposed && base.IsHandleCreated)
			{
				BeginInvoke(delegate
				{
					_recClipsCache = null;
					_appWeb?.MapClipHosts();
					PushAppState();
				});
			}
		}
		catch
		{
		}
	}

	private void LearnPixelBudget()
	{
		RecorderService recorder = _recorder;
		if (recorder == null || _recCapPx <= 0)
		{
			return;
		}
		bool flag = recorder.State == RecorderService.RecState.Recording;
		if (flag)
		{
			_recPeakSec = Math.Max(_recPeakSec, recorder.ElapsedSec);
		}
		if (!_budgetLearned && recorder != null && recorder.SlowEncode && recorder.LastRealFps > 0.0)
		{
			_budgetLearned = true;
			string text = BudgetEvidenceProblem(recorder);
			if (text != null)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJF() + text);
			}
			else
			{
				Remember((long)((double)_recCapPx * recorder.LastRealFps), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJf());
				MarkRungFailed(_recTargetFps);
			}
		}
		if (_recWasRecording && !flag)
		{
			_recWasRecording = false;
			if (!recorder.SlowEncode && _recTargetFps > 0 && _recWasInGame && BudgetEvidenceProblem(recorder) == null)
			{
				GrowBudgetOneRung();
			}
			if (_recWasInGame && _recTargetFps > 0 && _recPeakSec >= 5.0)
			{
				string lastFile = recorder.LastFile;
				if (lastFile != null && lastFile.Length > 0)
				{
					QueueBudgetMeasurement(lastFile, _recCapPx, _recTargetFps, GameFpsOverRecording());
				}
			}
			ReportRecorderPath(recorder);
		}
		_recWasRecording = flag;
		void Remember(long measured, string why)
		{
			RememberBudget(measured, why, _recCapPx);
		}
	}

	internal static string? BudgetEvidenceProblem(bool ratePadded, bool capFull, double sec)
	{
		if (!ratePadded)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJG();
		}
		if (!capFull)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJg();
		}
		if (sec < 5.0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJH());
			defaultInterpolatedStringHandler.AppendFormatted(sec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJh());
			defaultInterpolatedStringHandler.AppendFormatted(5.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJI());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return null;
	}

	private string? BudgetEvidenceProblem(RecorderService r)
	{
		return BudgetEvidenceProblem(r.LastSrcRatePadded, _recCapFull, _recPeakSec);
	}

	internal static int BudgetGrowTo(int targetFps, int failedFps)
	{
		int num = NextFpsRung(targetFps);
		if (num <= 0)
		{
			return 0;
		}
		if (failedFps <= 0 || num < failedFps)
		{
			return num;
		}
		return 0;
	}

	private void GrowBudgetOneRung()
	{
		int recBudgetFailedFps = _settings.Settings.RecBudgetFailedFps;
		int num = BudgetGrowTo(_recTargetFps, recBudgetFailedFps);
		if (num <= 0)
		{
			int num2 = NextFpsRung(_recTargetFps);
			if (num2 > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJi());
				defaultInterpolatedStringHandler.AppendFormatted(_recTargetFps);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJJ());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJj());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJK());
			}
		}
		else
		{
			long measured = _recCapPx * num;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(21, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAw());
			defaultInterpolatedStringHandler2.AppendFormatted(_recTargetFps);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJk());
			defaultInterpolatedStringHandler2.AppendFormatted(num);
			RememberBudget(measured, defaultInterpolatedStringHandler2.ToStringAndClear(), _recCapPx, up: true);
		}
	}

	internal static int MergeFailedRung(int cur, int fps)
	{
		if (fps > 0)
		{
			if (cur <= 0 || cur > fps)
			{
				return fps;
			}
			return cur;
		}
		return cur;
	}

	private void MarkRungFailed(int fps)
	{
		AgentSettings settings = _settings.Settings;
		int num = MergeFailedRung(settings.RecBudgetFailedFps, fps);
		if (num != settings.RecBudgetFailedFps)
		{
			settings.RecBudgetFailedFps = num;
			_settings.Save();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHe());
			defaultInterpolatedStringHandler.AppendFormatted(fps);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJL());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJl());
		}
	}

	private void RememberBudget(long measured, string why, long capPx, bool up = false)
	{
		if (measured <= 0)
		{
			return;
		}
		bool flag = _recorder?.LastPathZeroCopy ?? true;
		AgentSettings settings = _settings.Settings;
		long num = (flag ? settings.RecPixelBudget : settings.RecPixelBudgetBridge);
		bool flag2;
		if (!up)
		{
			if (num == 0L)
			{
				goto IL_004e;
			}
			flag2 = measured < num;
		}
		else
		{
			flag2 = measured > num;
		}
		if (!flag2)
		{
			return;
		}
		goto IL_004e;
		IL_004e:
		if (flag)
		{
			settings.RecPixelBudget = measured;
		}
		else
		{
			settings.RecPixelBudgetBridge = measured;
		}
		settings.RecBudgetGen = 4;
		_settings.Save();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHe());
		defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJM());
		defaultInterpolatedStringHandler.AppendFormatted((num > 0) ? (num / 1000000 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqX());
		defaultInterpolatedStringHandler.AppendFormatted(measured / 1000000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJm());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		defaultInterpolatedStringHandler.AppendFormatted((double)capPx / 1000000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJN());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private void MigrateBudgetGen()
	{
		AgentSettings settings = _settings.Settings;
		if (settings.RecBudgetGen < 4)
		{
			long recPixelBudget = settings.RecPixelBudget;
			long recPixelBudgetBridge = settings.RecPixelBudgetBridge;
			settings.RecPixelBudget = 0L;
			settings.RecPixelBudgetBridge = 0L;
			settings.RecBudgetFailedFps = 0;
			settings.RecBudgetGen = 4;
			_settings.Save();
			if (recPixelBudget > 0 || recPixelBudgetBridge > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(96, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJn());
				defaultInterpolatedStringHandler.AppendFormatted(recPixelBudget / 1000000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJO());
				defaultInterpolatedStringHandler.AppendFormatted(recPixelBudgetBridge / 1000000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJo());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJP());
			}
		}
	}

	private double? GameFpsOverRecording()
	{
		try
		{
			(long, double)? recFpsCountersAtStart = _recFpsCountersAtStart;
			if (recFpsCountersAtStart.HasValue)
			{
				(long, double) valueOrDefault = recFpsCountersAtStart.GetValueOrDefault();
				recFpsCountersAtStart = _gameTracker?.GameFrameCounters();
				if (recFpsCountersAtStart.HasValue)
				{
					(long, double) valueOrDefault2 = recFpsCountersAtStart.GetValueOrDefault();
					long num = valueOrDefault2.Item1 - valueOrDefault.Item1;
					double num2 = valueOrDefault2.Item2 - valueOrDefault.Item2;
					if (num < 60 || num2 <= 1.0)
					{
						return null;
					}
					return 1000.0 * (double)num / num2;
				}
				return null;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private void ReportRecorderPath(RecorderService r)
	{
		try
		{
			string lastFile = r.LastFile;
			if (lastFile == null || lastFile.Length <= 0 || r.ElapsedSec < 5.0 || _recEncUsed.Length == 0)
			{
				return;
			}
			bool lastPathZeroCopy = r.LastPathZeroCopy;
			bool flag = HwEncoder.ZeroCopyDenied(_recAdapterUsed);
			bool flag2 = HwEncoder.Of(_recEncUsed) == HwEncoder.Backend.Cpu;
			string text = (lastPathZeroCopy ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSB() : ((!flag) ? (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJp()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJq()));
			int? num = ResScale();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
			defaultInterpolatedStringHandler.AppendFormatted(_recEncUsed);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler.AppendFormatted(_recFpsUsed);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler.AppendFormatted(num?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg());
			string item = defaultInterpolatedStringHandler.ToStringAndClear();
			if (_recPathReported.Add(item))
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				double? num2 = GameFpsOverRecording();
				double num3 = ((r.ElapsedSec > 1.0) ? (r.LiveSizeMb * 60.0 / r.ElapsedSec) : 0.0);
				Dictionary<string, string> value = new Dictionary<string, string>
				{
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJR()] = _recEncUsed,
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsr()] = (lastPathZeroCopy ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSa()),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ca()] = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJr()] = (HwEncoder.AmfZeroCopyGranted(_recEncUsed) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJS()] = GpuInfo.Primary.ToString(),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN()] = _recFpsUsed.ToString(invariantCulture),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJs()] = _recCapPx.ToString(invariantCulture),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJT()] = num?.ToString(invariantCulture) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg(),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJt()] = r.ElapsedSec.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ(), invariantCulture),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJU()] = num3.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), invariantCulture),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJu()] = ((!num2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : num2.GetValueOrDefault().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ(), invariantCulture)),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewg()] = (_recWasInGame ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJV()] = (r.SlowEncode ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJv()] = r.DipCount.ToString(invariantCulture),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJW()] = Environment.ProcessorCount.ToString(invariantCulture),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJw()] = ((RecP.CapBackend.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh() : RecP.CapBackend)
				};
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 7);
				defaultInterpolatedStringHandler.AppendFormatted(_recEncUsed);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
				defaultInterpolatedStringHandler.AppendFormatted(lastPathZeroCopy ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJp());
				defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
				defaultInterpolatedStringHandler.AppendFormatted(_recFpsUsed);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHc());
				defaultInterpolatedStringHandler.AppendFormatted((!num.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJx() : (num.GetValueOrDefault() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKI()));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
				defaultInterpolatedStringHandler.AppendFormatted(num3.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), invariantCulture));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJY());
				defaultInterpolatedStringHandler.AppendFormatted(r.ElapsedSec.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ(), invariantCulture));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
				string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
				string text3;
				if (num2.HasValue)
				{
					double valueOrDefault = num2.GetValueOrDefault();
					text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJy() + valueOrDefault.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ(), invariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJZ();
				}
				else
				{
					text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				string summary = text2 + text3;
				FeatureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJz(), text, summary, _recStartedUtc, Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 12), JsonSerializer.Serialize(value));
			}
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejA() + ex.GetType().Name);
		}
	}

	private void QueueBudgetMeasurement(string file, long capPx, int targetFps, double? gameFps)
	{
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
		if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
		{
			return;
		}
		string exe = ffmpegStatus.Path;
		if (exe == null || capPx <= 0 || targetFps <= 0)
		{
			return;
		}
		if (gameFps.HasValue)
		{
			double g = gameFps.GetValueOrDefault();
			if (g < (double)targetFps * 0.95)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(130, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejB());
				defaultInterpolatedStringHandler.AppendFormatted(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejb());
				defaultInterpolatedStringHandler.AppendFormatted(targetFps);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejC());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return;
			}
			Task.Run(async delegate
			{
				try
				{
					for (int i = 0; i < 180; i++)
					{
						bool flag;
						try
						{
							flag = _gameTracker?.IsGameActive ?? false;
						}
						catch
						{
							flag = false;
						}
						if (!flag)
						{
							break;
						}
						await Task.Delay(10000).ConfigureAwait(continueOnCapturedContext: false);
						if (i == 179)
						{
							LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjp());
							return;
						}
					}
					if (File.Exists(file))
					{
						(double, int, double)? tuple = MeasureRealFps(exe, file);
						if (tuple.HasValue)
						{
							(double, int, double) valueOrDefault = tuple.GetValueOrDefault();
							if (!(valueOrDefault.Item1 <= 0.0))
							{
								long measured = (long)((double)capPx * valueOrDefault.Item1);
								int pct = (int)Math.Round(100.0 * valueOrDefault.Item1 / (double)targetFps);
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(120, 6);
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjQ());
								defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA());
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHK());
								defaultInterpolatedStringHandler2.AppendFormatted(targetFps);
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
								defaultInterpolatedStringHandler2.AppendFormatted(pct);
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjq());
								defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault.Item2);
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjR());
								defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault.Item3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA());
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjr());
								defaultInterpolatedStringHandler2.AppendFormatted(g, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ());
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjS());
								LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
								if (!base.IsDisposed)
								{
									BeginInvoke(delegate
									{
										ApplyBudgetMeasurement(pct, measured, capPx, targetFps);
									});
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjs() + ex.GetType().Name);
				}
			});
		}
		else
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eja());
		}
	}

	private void ApplyBudgetMeasurement(int pct, long measured, long capPx, int targetFps)
	{
		try
		{
			if (pct < 90)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(65, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejc());
				defaultInterpolatedStringHandler.AppendFormatted(pct);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejD());
				defaultInterpolatedStringHandler.AppendFormatted(targetFps);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejd());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejE());
			}
		}
		catch
		{
		}
	}

	private static (double fps, int distinct, double seconds)? MeasureRealFps(string ffmpegExe, string file)
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo(ffmpegExe)
			{
				Arguments = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eje() + file + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejF(),
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true
			});
			if (process == null)
			{
				return null;
			}
			string input = process.StandardError.ReadToEnd();
			if (!process.WaitForExit(120000))
			{
				try
				{
					process.Kill(entireProcessTree: true);
				}
				catch
				{
				}
				return null;
			}
			int num = 0;
			foreach (Match item in Regex.Matches(input, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgS()))
			{
				num = int.Parse(item.Groups[1].Value);
			}
			double num2 = 0.0;
			foreach (Match item2 in Regex.Matches(input, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejf()))
			{
				num2 = (double)(int.Parse(item2.Groups[1].Value) * 3600 + int.Parse(item2.Groups[2].Value) * 60) + double.Parse(item2.Groups[3].Value, CultureInfo.InvariantCulture);
			}
			if (num <= 0 || num2 <= 0.5)
			{
				return null;
			}
			return ((double)num / num2, num, num2);
		}
		catch
		{
			return null;
		}
	}

	private static string MicNameFor(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		(string, string)[] array = AudioCaptureService.ListMics();
		for (int i = 0; i < array.Length; i++)
		{
			(string, string) tuple = array[i];
			if (tuple.Item1 == id)
			{
				return tuple.Item2;
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	private void SaveRecPrefs()
	{
		try
		{
			_settings.Settings.RecorderPrefsJson = JsonSerializer.Serialize(_recPrefs);
			_settings.Save();
		}
		catch
		{
		}
	}

	private void TgOpen(string? key)
	{
		string text = SafeClipPath(key) ?? SafeShotPath(key);
		if (text != null)
		{
			if (TgSend.Busy)
			{
				PushAppState();
				return;
			}
			TgSend.Reset();
			_tgPath = text;
			_tgDur = ClipDuration(text);
			_tgOpen = true;
			PushAppState();
		}
	}

	private void TgClose()
	{
		if (TgSend.Busy)
		{
			TgSend.Cancel();
		}
		_tgOpen = false;
		_tgPath = null;
		TgSend.Reset();
		PushAppState();
	}

	private void TgStart()
	{
		string tgPath = _tgPath;
		if (tgPath != null && !TgSend.Busy)
		{
			var (width, height) = ClipDimensions(tgPath);
			_ = TgSend.SendAsync(tgPath, (int)Math.Round(_tgDur), width, height);
			PushAppState();
		}
	}

	private void ReplayArmToggle()
	{
		RecPrefs recP = RecP;
		if (recP.BufArmed)
		{
			recP.BufArmed = false;
			SaveRecPrefs();
			StopBufCamAsync();
			SetBufError(null);
			ReplayBufferService replay = _replay;
			if ((replay != null && (replay.Running || replay.Recovering)) ? true : false)
			{
				_ = Replay.StopAsync();
			}
			else
			{
				PushAppState();
			}
			return;
		}
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
		if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
		{
			SetBufError(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejG());
			PushAppState();
			return;
		}
		recP.BufArmed = true;
		SaveRecPrefs();
		SetBufError(null);
		EvaluateReplay(userInitiated: true);
		PushAppState();
	}

	private void SetBufError(string? why)
	{
		_recStartErr = why;
		_bufStartErr = why;
	}

	private bool StartReplayNow()
	{
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
		if ((object)ffmpegStatus != null && ffmpegStatus.Found)
		{
			string path = ffmpegStatus.Path;
			if (path != null)
			{
				ReplayBufferService.BufOptions bufOptions = BuildBufOptions();
				if ((object)bufOptions == null)
				{
					return false;
				}
				if (!Replay.Start(path, bufOptions))
				{
					SetBufError(Replay.LastError);
					return false;
				}
				SetBufError(null);
				WebcamSyncReplay(force: true);
				return true;
			}
		}
		SetBufError(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejg());
		return false;
	}

	private ReplayBufferService.BufOptions? BuildBufOptions()
	{
		RecPrefs recP = RecP;
		IReadOnlyList<string> available = _ffmpegStatus?.Encoders ?? Array.Empty<string>();
		string text = HwEncoder.Resolve(recP.Enc, available);
		if (text == null || HwEncoder.Of(text) == HwEncoder.Backend.Cpu)
		{
			text = HwEncoder.PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VD(), available) ?? HwEncoder.PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx(), available);
		}
		if (text == null)
		{
			SetBufError(FfmpegProvisioner.NvDriverTooOld ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejh() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejH());
			return null;
		}
		int fps = Math.Clamp(recP.BufFps, 15, 240);
		int? scaleH = ((recP.BufResH >= 240) ? new int?(recP.BufResH) : null);
		Rectangle? rectangle = null;
		int adapterIdx = 0;
		int outputIdx = 0;
		if (recP.BufSrc == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuB() && recP.BufWinH != 0L && IsWindow((nint)recP.BufWinH) && DwmGetWindowAttribute((nint)recP.BufWinH, 9, out RECT rect, Marshal.SizeOf<RECT>()) == 0)
		{
			(int, int, Rectangle, int)? tuple = ResolveMonitorForRect(new Rectangle(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top));
			if (tuple.HasValue)
			{
				(int, int, Rectangle, int) valueOrDefault = tuple.GetValueOrDefault();
				if (valueOrDefault.Item3.Width >= 32 && valueOrDefault.Item3.Height >= 32)
				{
					rectangle = valueOrDefault.Item3;
					(adapterIdx, outputIdx, _, _) = valueOrDefault;
				}
			}
		}
		else if (recP.BufSrc == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejI() && recP.BufRgW >= 2 && recP.BufRgH >= 2)
		{
			(int, int, Rectangle, int)? tuple3 = ResolveMonitorForRect(new Rectangle(recP.BufRgX, recP.BufRgY, recP.BufRgW, recP.BufRgH));
			if (tuple3.HasValue)
			{
				(int, int, Rectangle, int) valueOrDefault2 = tuple3.GetValueOrDefault();
				if (valueOrDefault2.Item3.Width >= 2 && valueOrDefault2.Item3.Height >= 2)
				{
					rectangle = valueOrDefault2.Item3;
					(adapterIdx, outputIdx, _, _) = valueOrDefault2;
				}
			}
		}
		Rectangle rectangle2 = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
		int num = rectangle?.Width ?? rectangle2.Width;
		int num2 = rectangle?.Height ?? rectangle2.Height;
		int num3;
		if (scaleH.HasValue)
		{
			int valueOrDefault3 = scaleH.GetValueOrDefault();
			if (valueOrDefault3 < num2)
			{
				num3 = (int)Math.Round((double)num * (double)valueOrDefault3 / (double)num2);
				goto IL_02d4;
			}
		}
		num3 = num;
		goto IL_02d4;
		IL_02d4:
		int outWidth = num3;
		text = HwEncoder.EnsureWidthSupported(text, outWidth, available);
		if (HwEncoder.Of(text) == HwEncoder.Backend.Cpu)
		{
			SetBufError(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eji());
			return null;
		}
		bool captureOnEncGpu = CaptureOnEncoderGpu(text, adapterIdx);
		return new ReplayBufferService.BufOptions(fps, recP.BufMbPerMin, recP.BufPreRoll, recP.BufPostRoll, text, recP.SysAudio, recP.BufMic, recP.SepTrack, recP.Codec, recP.Abr, rectangle, recP.BufMicDevId, recP.BufLowRam, scaleH, captureOnEncGpu, CappedCq(recP.BufMbPerMin, cpuEnc: false), adapterIdx, outputIdx, recP.ShowCursor, recP.BufCam);
	}

	private void EvaluateReplay(bool userInitiated = false)
	{
		RecPrefs recP = RecP;
		{
			if (!recP.BufArmed || (_recorder != null && _recorder.State != 0))
			{
				return;
			}
			bool flag = !recP.BufAuto || _gameTracker.IsGameActive;
			ReplayBufferService replay2 = _replay;
			bool flag2 = ((replay2 != null && (replay2.Running || replay2.Recovering)) ? true : false);
			if (flag && !flag2)
			{
				if (StartReplayNow())
				{
					_startFailWhy = null;
					if (userInitiated)
					{
						try
						{
							SystemSounds.Asterisk.Play();
						}
						catch
						{
						}
					}
				}
				else
				{
					string text = _recStartErr ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();
					if (_startFailWhy != text || (DateTime.UtcNow - _startFailUtc).TotalSeconds >= 300.0)
					{
						_startFailWhy = text;
						_startFailUtc = DateTime.UtcNow;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejj());
						defaultInterpolatedStringHandler.AppendFormatted(text);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejK());
						defaultInterpolatedStringHandler.AppendFormatted(recP.BufAuto);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejk());
						defaultInterpolatedStringHandler.AppendFormatted(_gameTracker.IsGameActive);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
				PushAppState();
			}
			else if (!flag && flag2)
			{
				_ = Replay.StopAsync();
			}
		}
	}

	private void PrimeReplayIfArmed()
	{
		if (RecP.BufArmed)
		{
			_lastGameActiveForReplay = false;
			EnsureRecorderInit();
			EvaluateReplay();
		}
	}

	private void ReplayGameWatch()
	{
		RestartReplaySettingsWhenIdle();
		ResetReplayClockIfNeeded();
		WebcamSyncReplay();
		bool flag = false;
		try
		{
			flag = _gameTracker.IsGameActive;
		}
		catch
		{
		}
		bool flag2 = flag != _lastGameActiveForReplay;
		_lastGameActiveForReplay = flag;
		RecPrefs recP = RecP;
		if (!recP.BufArmed)
		{
			return;
		}
		if (flag2 && recP.BufAuto)
		{
			EvaluateReplay();
			return;
		}
		bool num2 = !recP.BufAuto || flag;
		ReplayBufferService replay = _replay;
		bool flag3 = replay == null || (!replay.Running && !replay.Recovering) || 1 == 0;
		if (num2 && flag3 && (DateTime.UtcNow - _replayReviveUtc).TotalSeconds >= 120.0)
		{
			_replayReviveUtc = DateTime.UtcNow;
			replay = _replay;
			if (replay != null && replay.GaveUp)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejl());
			}
			EvaluateReplay();
		}
	}

	private void RecBufSet(GamingWebAction m)
	{
		RecPrefs recP = RecP;
		bool flag = false;
		string key = m.Key;
		if (key == null)
		{
			return;
		}
		switch (key.Length)
		{
		default:
			return;
		case 6:
			switch (key[3])
			{
			default:
				return;
			case 'C':
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejM())
				{
					recP.BufCam = m.ValueBool;
					SaveRecPrefs();
					_bufCamError = null;
					_bufCamSaveNotice = null;
					StopBufCamAsync();
					if (recP.BufCam)
					{
						WebcamRefresh(force: true);
					}
					_replayNeedsSettingsRestart = true;
					RestartReplaySettingsWhenIdle();
					PushAppState();
				}
				return;
			case 'S':
			{
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejm()))
				{
					return;
				}
				string valueString = m.ValueString;
				recP.BufSrc = ((valueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuB() || ((valueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejI()) ? true : false)) ? m.ValueString : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq());
				flag = true;
				break;
			}
			case 'W':
			{
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejN()))
				{
					return;
				}
				recP.BufWinH = (long.TryParse(m.ValueString, out var result) ? result : 0);
				flag = true;
				break;
			}
			case 'F':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejn()))
				{
					return;
				}
				recP.BufFps = (((m.ValueInt ?? recP.BufFps) <= 30) ? 30 : 60);
				flag = true;
				break;
			case 'R':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejO()))
				{
					if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejo()))
					{
						return;
					}
					recP.BufLowRam = m.Value.ValueKind == JsonValueKind.True;
					flag = true;
				}
				else
				{
					recP.BufResH = m.ValueInt.GetValueOrDefault();
					flag = true;
				}
				break;
			case 'M':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejP()))
				{
					return;
				}
				recP.BufMic = m.Value.ValueKind == JsonValueKind.True;
				flag = true;
				break;
			}
			break;
		case 8:
			switch (key[0])
			{
			default:
				return;
			case 'm':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejQ()))
				{
					return;
				}
				recP.BufMbPerMin = Math.Clamp(m.ValueInt ?? recP.BufMbPerMin, 10, 100);
				flag = true;
				break;
			case 'p':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejq()))
				{
					return;
				}
				recP.BufPostRoll = Math.Clamp(m.ValueInt ?? recP.BufPostRoll, 0, 60);
				flag = true;
				break;
			}
			break;
		case 7:
			if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejp()))
			{
				return;
			}
			recP.BufPreRoll = Math.Clamp(m.ValueInt ?? recP.BufPreRoll, 10, 600);
			flag = true;
			break;
		case 9:
			if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejR()))
			{
				return;
			}
			recP.BufMicDevId = m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			recP.BufMicDevName = MicNameFor(recP.BufMicDevId);
			flag = true;
			break;
		case 4:
			if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh())
			{
				recP.BufAuto = m.Value.ValueKind == JsonValueKind.True;
				SaveRecPrefs();
				EvaluateReplay();
				PushAppState();
			}
			return;
		case 5:
			return;
		}
		SaveRecPrefs();
		key = m.Key;
		if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejp() || ((key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejq()) ? true : false))
		{
			RestartBufCam();
		}
		if (flag)
		{
			ReplayBufferService replay = _replay;
			if (replay != null && replay.Running)
			{
				_replayNeedsSettingsRestart = true;
				RestartReplaySettingsWhenIdle();
			}
		}
		PushAppState();
	}

	private void MaybeResumeReplay()
	{
		ReplayBufferService replay = _replay;
		if (replay != null && !replay.Running && replay.Recovering && (_recorder == null || _recorder.State == RecorderService.RecState.Idle))
		{
			RecPrefs recP = RecP;
			if (!recP.BufArmed || (recP.BufAuto && !_gameTracker.IsGameActive))
			{
				_ = Replay.StopAsync();
			}
			else
			{
				_replay.Restart();
			}
		}
	}

	private SaveToastWindow? EnsureToast(bool evenIfCaptured = false)
	{
		SaveToastWindow saveToast = _saveToast;
		if (saveToast != null && !saveToast.IsDisposed)
		{
			if (!(_saveToast.HiddenFromCapture || evenIfCaptured))
			{
				return null;
			}
			return _saveToast;
		}
		try
		{
			SaveToastWindow saveToastWindow = new SaveToastWindow();
			_ = saveToastWindow.Handle;
			_saveToast = saveToastWindow;
			return (saveToastWindow.HiddenFromCapture || evenIfCaptured) ? saveToastWindow : null;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejr() + ex.GetType().Name);
			return null;
		}
	}

	private bool OurCaptureRunning()
	{
		ReplayBufferService replay = _replay;
		if (replay == null || (!replay.Running && !replay.Recovering && !replay.Saving))
		{
			if (_recorder != null)
			{
				return _recorder.State != RecorderService.RecState.Idle;
			}
			return false;
		}
		return true;
	}

	private static Rectangle GameMonitorBounds()
	{
		try
		{
			nint foregroundWindow = GetForegroundWindow();
			if (foregroundWindow != IntPtr.Zero)
			{
				return Screen.FromHandle(foregroundWindow).Bounds;
			}
		}
		catch
		{
		}
		return Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
	}

	[DllImport("user32.dll")]
	private static extern nint GetForegroundWindow();

	private void LogReplaySaveDenied(string kind, string why)
	{
		DateTime utcNow = DateTime.UtcNow;
		if (!(_bufDenyKind == kind) || !((utcNow - _bufDenyUtc).TotalSeconds < 5.0))
		{
			_bufDenyKind = kind;
			_bufDenyUtc = utcNow;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejS() + kind + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkZ() + why);
			TryShowDenyToast(kind);
		}
	}

	private void TryShowDenyToast(string kind)
	{
		try
		{
			ReplayBufferService replay = _replay;
			string text = ((kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EEi()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejs() : ((!RecP.BufArmed) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejT() : (((replay == null || !replay.Saving) && !_replayWebcamSaving) ? ((replay != null && replay.Recovering) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejU() : ((replay != null && replay.GaveUp) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eju() : ((!RecP.BufAuto || _gameTracker.IsGameActive) ? ((replay != null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejW() : (_recStartErr ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejv())) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejV()))) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejt())));
			string text2 = text;
			SaveToastWindow saveToastWindow = EnsureToast(!OurCaptureRunning());
			if (saveToastWindow == null)
			{
				try
				{
					SystemSounds.Hand.Play();
					return;
				}
				catch
				{
					return;
				}
			}
			saveToastWindow.Show(GameMonitorBounds(), SaveToastWindow.ToastState.Failed, 0.0, text2);
			saveToastWindow.DismissAfter(2800);
		}
		catch
		{
		}
	}

	private void ReplaySave()
	{
		ReplayBufferService replay = _replay;
		if (replay == null || !replay.CanSave || _replayWebcamSaving)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWQ());
			defaultInterpolatedStringHandler.AppendFormatted(RecP.BufArmed);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejX());
			defaultInterpolatedStringHandler.AppendFormatted(RecP.BufAuto);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejk());
			defaultInterpolatedStringHandler.AppendFormatted(_gameTracker.IsGameActive);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejx());
			defaultInterpolatedStringHandler.AppendFormatted(_recStartErr ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			string kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv();
			string why;
			if (RecP.BufArmed)
			{
				if (replay != null)
				{
					if (!replay.Saving && !_replayWebcamSaving)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejY());
						defaultInterpolatedStringHandler.AppendFormatted(text);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejy());
						defaultInterpolatedStringHandler.AppendFormatted(replay.Recovering);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejZ());
						defaultInterpolatedStringHandler.AppendFormatted(replay.GaveUp);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						why = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejz() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
					}
				}
				else
				{
					why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKA() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
				}
			}
			else
			{
				why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKa() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
			}
			LogReplaySaveDenied(kind, why);
			return;
		}
		Rectangle rectangle = GameMonitorBounds();
		SaveToastWindow saveToastWindow = EnsureToast();
		if (saveToastWindow != null)
		{
			if (!_saveToastHooked)
			{
				_saveToastHooked = true;
				Replay.SaveProgress += OnReplaySaveProgress;
			}
			_toastMon = rectangle;
			saveToastWindow.Show(rectangle, SaveToastWindow.ToastState.Saving, 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UU());
		}
		_replayWebcamSaving = true;
		SaveReplayWithWebcamAsync().ContinueWith(delegate(Task<string?> t)
		{
			try
			{
				if (!base.IsDisposed)
				{
					BeginInvoke(delegate
					{
						_replayWebcamSaving = false;
						bool flag = t.Status == TaskStatus.RanToCompletion && t.Result != null;
						SaveToastWindow saveToast = _saveToast;
						if (saveToast != null && !saveToast.IsDisposed && saveToast.HiddenFromCapture)
						{
							if (flag)
							{
								bool flag2 = _replay?.LastClipSilent ?? false;
								string text2 = _bufCamSaveNotice ?? _replay?.LastError;
								saveToast.Show(_toastMon, SaveToastWindow.ToastState.Done, 1.0, text2 ?? (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UX()));
								saveToast.DismissAfter((flag2 || text2 != null) ? 2600 : 1600);
							}
							else
							{
								saveToast.Show(_toastMon, SaveToastWindow.ToastState.Failed, 0.0, _replay?.LastError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guf());
								saveToast.DismissAfter(2800);
							}
						}
						else if (flag)
						{
							UiSound.PlaySaved();
						}
						else
						{
							UiSound.PlayFailed();
						}
						_recClipsCache = null;
						PushAppState();
					});
				}
			}
			catch
			{
			}
		}, TaskScheduler.Default);
	}

	private void OnReplaySaveProgress(double pct, string text)
	{
		try
		{
			if (base.IsDisposed || !base.IsHandleCreated)
			{
				return;
			}
			BeginInvoke(delegate
			{
				SaveToastWindow saveToast = _saveToast;
				if (saveToast != null && !saveToast.IsDisposed && saveToast.HiddenFromCapture)
				{
					ReplayBufferService replay = _replay;
					if (replay != null && replay.Saving)
					{
						saveToast.Show(_toastMon, SaveToastWindow.ToastState.Saving, pct, text);
					}
				}
			});
		}
		catch
		{
		}
	}

	private string ResolveEnc(string code, bool allowCpuFallback = true, bool realtime = true)
	{
		IReadOnlyList<string> available = _ffmpegStatus?.Encoders ?? Array.Empty<string>();
		if (!allowCpuFallback && HwEncoder.Resolve(code, available) == null)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return HwEncoder.ResolveLive(code, available, Environment.ProcessorCount, delegate(string m)
		{
			if (!(m == _lastEncDecision))
			{
				_lastEncDecision = m;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOf() + m);
			}
		}, realtime);
	}

	private int RecCq(bool cpuEnc)
	{
		return RecCappedCq(RecP.TargetMbMin, cpuEnc);
	}

	public static int RecCappedCq(double mbMin, bool cpuEnc)
	{
		double num = Math.Clamp(mbMin, 10.0, 200.0);
		double num2 = (cpuEnc ? 24 : 30);
		double num3 = (cpuEnc ? 21 : 24);
		double num4 = (cpuEnc ? 18 : 19);
		double a = ((num <= 30.0) ? num2 : ((!(num <= 75.0)) ? ((num <= 150.0) ? (num3 + (num - 75.0) / 75.0 * (num4 - num3)) : num4) : (num2 + (num - 30.0) / 45.0 * (num3 - num2))));
		return (int)Math.Round(a);
	}

	internal static double MigrateRecMb(double old)
	{
		double num = Math.Clamp(old, 10.0, 100.0);
		double a = ((num <= 15.0) ? (10.0 + (num - 10.0) / 5.0 * 20.0) : ((!(num <= 35.0)) ? ((num <= 70.0) ? (75.0 + (num - 35.0) / 35.0 * 75.0) : (150.0 + (num - 70.0) / 30.0 * 50.0)) : (30.0 + (num - 15.0) / 20.0 * 45.0)));
		return Math.Round(a);
	}

	public static int CappedCq(double mbMin, bool cpuEnc)
	{
		double num = Math.Clamp(mbMin, 10.0, 100.0);
		double num2 = (cpuEnc ? 26 : 34);
		double num3 = (cpuEnc ? 22 : 28);
		double num4 = (cpuEnc ? 19 : 22);
		double a = ((num <= 15.0) ? num2 : ((!(num <= 35.0)) ? ((num <= 70.0) ? (num3 + (num - 35.0) / 35.0 * (num4 - num3)) : num4) : (num2 + (num - 15.0) / 20.0 * (num3 - num2))));
		return (int)Math.Round(a);
	}

	private static HwEncoder.Effort SpeedEffort(string? speed)
	{
		if (!(speed == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKB()))
		{
			if (speed == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU())
			{
				return HwEncoder.Effort.Balanced;
			}
			return HwEncoder.Effort.Quality;
		}
		return HwEncoder.Effort.Turbo;
	}

	private int? RecKbps()
	{
		double num = Math.Clamp(RecP.TargetMbMin, 10.0, 200.0);
		return Math.Max(200, (int)Math.Round(num * 8192.0 / 60.0) - RecAudioKbps());
	}

	private int RecAudioKbps()
	{
		RecPrefs recP = RecP;
		int num = ((recP.SysAudio || recP.Mic) ? (1 + (recP.SepTrack ? ((recP.SysAudio ? 1 : 0) + (recP.Mic ? 1 : 0)) : 0)) : 0);
		return recP.Abr * num;
	}

	private static double FloorVideoKbps(string encFamily, int fps)
	{
		string text = ((!encFamily.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx())) ? (encFamily.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVE()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VD()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx());
		return (FfmpegProvisioner.MeasuredFloorBase60(text) ?? ((double)((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx()) ? 1030 : ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVE()) ? 400 : 470)))) * Math.Sqrt((double)Math.Clamp(fps, 15, 240) / 60.0);
	}

	private double RecFloorMbMin(string encFamily, int fps)
	{
		return Math.Round((FloorVideoKbps(encFamily, fps) + (double)RecAudioKbps()) * 60.0 / 8192.0, 1);
	}

	private bool _ffDepHooked;

	private void EnsureRecorderInit(bool force = false)
	{
		EnsureRecHook();
		RegionWebForm.Prewarm();
		if (!_ffDepHooked)
		{
			_ffDepHooked = true;
			_ffDep.Changed += delegate
			{
				try
				{
					if (!base.IsDisposed)
					{
						BeginInvoke(delegate
						{
							PushAppState();
						});
					}
				}
				catch
				{
				}
			};
		}
		EnsureFfmpegProbe(force);
	}

	private void FfmpegDepBeginInstall()
	{
		if (_ffDep.Busy)
		{
			return;
		}
		if (_ffDep.IsInstalled())
		{
			// Already present and byte-identical to the pin (e.g. installed in a
			// previous session): skip the download and just re-probe.
			EnsureFfmpegProbe(force: true);
			return;
		}
		Task.Run(async delegate
		{
			bool installed = true;
			try
			{
				installed = await _ffDep.InstallAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				LogService.Warn("ffmpeg dep install crashed: " + ex.GetType().Name + ": " + ex.Message);
			}
			try
			{
				if (!base.IsDisposed)
				{
					BeginInvoke(delegate
					{
						if (installed)
						{
							EnsureFfmpegProbe(force: true);
						}
						else
						{
							PushAppState();
						}
					});
				}
			}
			catch
			{
			}
		});
	}

	private void EnsureFfmpegProbe(bool force = false)
	{
		if (_ffmpegProbing || ((object)_ffmpegStatus != null && !force))
		{
			return;
		}
		_ffmpegProbing = true;
		PushAppState();
		Task.Run(delegate
		{
			// the manual ffmpeg drop folder (toolsfmpeg) ships empty in every
			// distribution, but recreate it on demand so it is always present
			try
			{
				FfmpegProvisioner.EnsureManualTargetDir();
			}
			catch
			{
			}
			FfmpegProvisioner.FfmpegStatus status;
			try
			{
				status = _ffmpegProv.Probe();
			}
			catch
			{
				status = new FfmpegProvisioner.FfmpegStatus(Found: false, null, null, Array.Empty<string>(), Probed: false);
			}
			try
			{
				if (!base.IsDisposed)
				{
					BeginInvoke(delegate
					{
						_ffmpegStatus = status;
						_ffmpegProbing = false;
						if (_recPrefsFresh && WeakRecordRig && RecP.Fps == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVs())
						{
							RecP.Fps = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVE();
							SaveRecPrefs();
						}
						if (RecP.BufArmed)
						{
							EvaluateReplay();
						}
						PushAppState();
						AutoFinalizeRawLeftovers();
						DateTime? recStartAfterProbeUtc = _recStartAfterProbeUtc;
						if (recStartAfterProbeUtc.HasValue)
						{
							DateTime valueOrDefault = recStartAfterProbeUtc.GetValueOrDefault();
							_recStartAfterProbeUtc = null;
							double totalSeconds = (DateTime.UtcNow - valueOrDefault).TotalSeconds;
							if (totalSeconds > 15.0)
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 1);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuG());
								defaultInterpolatedStringHandler.AppendFormatted(totalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
								LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
							}
							else
							{
								FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
								if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
								{
									LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gug());
								}
								else if (_recorder == null || _recorder.State == RecorderService.RecState.Idle)
								{
									DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(63, 1);
									defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuH());
									defaultInterpolatedStringHandler2.AppendFormatted(totalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
									defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdt());
									LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
									RecStart();
									string recStartErr = _recStartErr;
									if (recStartErr != null)
									{
										LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elx() + recStartErr);
									}
								}
							}
						}
						if (FfmpegProvisioner.HwEncodersSuspect && !_ffmpegSuspectRetried)
						{
							_ffmpegSuspectRetried = true;
							if (FfmpegProvisioner.NvDriverTooOld)
							{
								LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guh());
							}
							else
							{
								LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuI());
								Task.Run(async delegate
								{
									await Task.Delay(TimeSpan.FromSeconds(20.0));
									try
									{
										if (!base.IsDisposed)
										{
											BeginInvoke(delegate
											{
												if (!_gameTracker.IsGameActive)
												{
													EnsureFfmpegProbe(force: true);
												}
											});
										}
									}
									catch
									{
									}
								});
							}
						}
					});
				}
			}
			catch
			{
				_ffmpegProbing = false;
			}
		});
	}

	[DllImport("user32.dll")]
	private static extern bool EnumWindows(EnumProc cb, nint l);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(nint h);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetWindowTextW(nint h, StringBuilder sb, int max);

	[DllImport("user32.dll")]
	private static extern int GetWindowLongW(nint h, int idx);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint h, out uint pid);

	[DllImport("dwmapi.dll")]
	private static extern int DwmGetWindowAttribute(nint h, int attr, out int val, int size);

	private object[] BuildWindowsList()
	{
		List<object> list = new List<object>();
		StringBuilder sb = new StringBuilder(256);
		uint myPid = (uint)Environment.ProcessId;
		EnumWindows(delegate(nint h, nint _)
		{
			if (list.Count >= 25 || !IsWindowVisible(h))
			{
				return true;
			}
			if (((uint)GetWindowLongW(h, -20) & 0x80u) != 0)
			{
				return true;
			}
			if (DwmGetWindowAttribute(h, 14, out int val, 4) == 0 && val != 0)
			{
				return true;
			}
			GetWindowThreadProcessId(h, out var pid);
			if (pid == myPid)
			{
				return true;
			}
			sb.Clear();
			if (GetWindowTextW(h, sb, 256) <= 0)
			{
				return true;
			}
			List<object> list2 = list;
			nint num = h;
			list2.Add(new
			{
				h = ((IntPtr)num).ToInt64().ToString(),
				t = sb.ToString(),
				app = ProcNameOf(pid)
			});
			return true;
		}, IntPtr.Zero);
		return list.ToArray();
	}

	private static string ProcNameOf(uint pid)
	{
		try
		{
			string processName = Process.GetProcessById((int)pid).ProcessName;
			string result;
			if (processName.Length != 0)
			{
				char reference = char.ToUpperInvariant(processName[0]);
				ReadOnlySpan<char> readOnlySpan = new ReadOnlySpan<char>(ref reference);
				string text = processName;
				result = string.Concat(readOnlySpan, text.Substring(1, text.Length - 1));
			}
			else
			{
				result = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			return result;
		}
		catch
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}

	private static string ThumbPathOf(string clipPath)
	{
		return Path.Combine(RecorderService.ThumbDir, Path.GetFileName(clipPath) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSP());
	}

	private static void DeleteThumb(string clipPath)
	{
		try
		{
			string path = ThumbPathOf(clipPath);
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
	}

	private static void PruneThumbs(string thumbDir, IEnumerable<string> aliveThumbNames)
	{
		try
		{
			if (!Directory.Exists(thumbDir))
			{
				return;
			}
			HashSet<string> hashSet = new HashSet<string>(aliveThumbNames, StringComparer.OrdinalIgnoreCase);
			string[] files = Directory.GetFiles(thumbDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKb());
			foreach (string path in files)
			{
				if (!hashSet.Contains(Path.GetFileName(path)))
				{
					try
					{
						File.Delete(path);
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
	}

	private static string ThumbNameOf(string relKey)
	{
		return relKey.Replace('\\', '_').Replace('/', '_') + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSP();
	}

	internal static string ThumbUrl(string thumbName, DateTime writeUtc)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKC() + Uri.EscapeDataString(thumbName) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKc() + writeUtc.Ticks.ToString(CultureInfo.InvariantCulture);
	}

	private static void MigrateClipFolders(string root)
	{
		if (_clipsFoldered)
		{
			return;
		}
		_clipsFoldered = true;
		try
		{
			if (!Directory.Exists(root))
			{
				return;
			}
			FileInfo[] files = new DirectoryInfo(root).GetFiles(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvX());
			if (files.Length == 0)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				string text = (fileInfo.Name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKD(), StringComparison.OrdinalIgnoreCase) ? RecorderService.HighlightDir : RecorderService.RecordDir);
				try
				{
					Directory.CreateDirectory(text);
					string text2 = Path.Combine(text, fileInfo.Name);
					if (File.Exists(text2))
					{
						num2++;
						continue;
					}
					fileInfo.MoveTo(text2);
					num++;
				}
				catch
				{
					num2++;
				}
			}
			if (num > 0 || num2 > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKd());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lz());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKE() + ex.GetType().Name);
		}
	}

	private static void MigrateLegacyThumbs(string clipDir)
	{
		if (_thumbsMigrated)
		{
			return;
		}
		_thumbsMigrated = true;
		try
		{
			string path = Path.Combine(clipDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKe());
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
		}
		catch
		{
		}
	}

	private void EnsureThumb(string clipPath, string thumbPath)
	{
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
		if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
		{
			return;
		}
		string exe = ffmpegStatus.Path;
		if (exe == null)
		{
			return;
		}
		lock (_thumbBusy)
		{
			if (_thumbBusy.Count >= 2 || !_thumbBusy.Add(thumbPath))
			{
				return;
			}
		}
		Task.Run(delegate
		{
			try
			{
				string fileName = exe;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gui());
				defaultInterpolatedStringHandler.AppendFormatted(clipPath);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuJ());
				defaultInterpolatedStringHandler.AppendFormatted(thumbPath);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
				using Process process = Process.Start(new ProcessStartInfo(fileName, defaultInterpolatedStringHandler.ToStringAndClear())
				{
					UseShellExecute = false,
					CreateNoWindow = true
				});
				process?.WaitForExit(15000);
				if (!File.Exists(thumbPath))
				{
					string fileName2 = exe;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvr());
					defaultInterpolatedStringHandler.AppendFormatted(clipPath);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuJ());
					defaultInterpolatedStringHandler.AppendFormatted(thumbPath);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
					using Process process2 = Process.Start(new ProcessStartInfo(fileName2, defaultInterpolatedStringHandler.ToStringAndClear())
					{
						UseShellExecute = false,
						CreateNoWindow = true
					});
					process2?.WaitForExit(15000);
					return;
				}
			}
			catch
			{
			}
			finally
			{
				lock (_thumbBusy)
				{
					_thumbBusy.Remove(thumbPath);
				}
				try
				{
					if (!base.IsDisposed && File.Exists(thumbPath))
					{
						BeginInvoke(delegate
						{
							_recClipsCache = null;
							PushAppState();
						});
					}
				}
				catch
				{
				}
			}
		});
	}

	private void EnsureDur(string path, string name)
	{
		lock (_durBusy)
		{
			if (_durCache.ContainsKey(name) || _durBusy.Count >= 3 || !_durBusy.Add(name))
			{
				return;
			}
		}
		Task.Run(delegate
		{
			double item = ProbeMedia(path).Dur;
			lock (_durBusy)
			{
				_durBusy.Remove(name);
				if (item > 0.0)
				{
					_durCache[name] = TimeSpan.FromSeconds(item).ToString((item >= 3600.0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLT());
				}
			}
			try
			{
				if (!base.IsDisposed && item > 0.0)
				{
					BeginInvoke(delegate
					{
						_recClipsCache = null;
						PushAppState();
					});
				}
			}
			catch
			{
			}
		});
	}

	private void RecStateSync()
	{
		RecorderService.RecState recState = _recorder?.State ?? RecorderService.RecState.Idle;
		if (recState != _recStateSeen)
		{
			_recStateSeen = recState;
			_recClipsCache = null;
		}
	}

	private void RecWindowWatch()
	{
		if (_recWinHandle == IntPtr.Zero)
		{
			return;
		}
		RecorderService recorder = _recorder;
		if (recorder == null || recorder.State != RecorderService.RecState.Recording)
		{
			if (_recWinDrift != null)
			{
				_recWinDrift = null;
			}
			return;
		}
		string text = null;
		nint recWinHandle = _recWinHandle;
		RECT rect;
		if (RecWindowCaptureReal)
		{
			text = ((!IsWindow(recWinHandle)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHd() : (IsIconic(recWinHandle) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKF() : null));
		}
		else if (!IsWindow(recWinHandle))
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHd();
		}
		else if (IsIconic(recWinHandle))
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKf();
		}
		else if (DwmGetWindowAttribute(recWinHandle, 9, out rect, Marshal.SizeOf<RECT>()) == 0)
		{
			Rectangle rectangle = new Rectangle(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
			if (Math.Abs(rectangle.X - _recWinRect.X) > 4 || Math.Abs(rectangle.Y - _recWinRect.Y) > 4 || Math.Abs(rectangle.Width - _recWinRect.Width) > 4 || Math.Abs(rectangle.Height - _recWinRect.Height) > 4)
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKG();
			}
		}
		if (!(text == _recWinDrift))
		{
			_recWinDrift = text;
			if (text != null && !_recWinDriftLogged)
			{
				_recWinDriftLogged = true;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKg());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKH());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKh());
				defaultInterpolatedStringHandler.AppendFormatted(_recWinRect.X);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
				defaultInterpolatedStringHandler.AppendFormatted(_recWinRect.Y);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(_recWinRect.Width);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				defaultInterpolatedStringHandler.AppendFormatted(_recWinRect.Height);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgO());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKI());
			}
		}
	}

	private object[] BuildRecClips()
	{
		if (_recClipsCache != null && (DateTime.UtcNow - _recClipsStamp).TotalSeconds < 5.0)
		{
			return _recClipsCache;
		}
		try
		{
			string dir = RecorderService.OutputDir;
			if (!Directory.Exists(dir))
			{
				return _recClipsCache = Array.Empty<object>();
			}
			string thumbDir = RecorderService.ThumbDir;
			Directory.CreateDirectory(thumbDir);
			MigrateLegacyThumbs(dir);
			MigrateClipFolders(dir);
			FileInfo[] source = (from f in Grab(RecorderService.RecordDir).Concat(Grab(RecorderService.HighlightDir)).Concat(Grab(dir))
				where !IsCamSideName(f.Name) && !TrimPlanner.IsTempName(f.Name)
				select f).ToArray();
			HashSet<string> busyOut = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (_encQueue != null)
			{
				foreach (EncodeQueueService.Job job in _encQueue.Jobs)
				{
					if ((uint)job.State <= 2u && job.OutPath.Length > 0)
					{
						busyOut.Add(job.OutPath);
					}
				}
			}
			List<string> liveTemps = (_encQueue?.Jobs ?? Array.Empty<EncodeQueueService.Job>()).Where((EncodeQueueService.Job j) => (uint)j.State <= 2u).SelectMany((EncodeQueueService.Job j) => j.Temps).ToList();
			string[] array = new string[3]
			{
				RecorderService.RecordDir,
				RecorderService.HighlightDir,
				dir
			};
			for (int i = 0; i < array.Length; i++)
			{
				TrimPlanner.SweepStaleTemps(array[i], liveTemps);
			}
			FileInfo[] source2 = (from f in source
				where !busyOut.Contains(f.FullName)
				orderby f.LastWriteTimeUtc descending
				select f).Take(30).ToArray();
			PruneThumbs(thumbDir, source.Select((FileInfo f) => ThumbNameOf(ClipKeyOf(f.FullName))));
			_recClipsCache = ((IEnumerable<FileInfo>)source2).Select((Func<FileInfo, object>)delegate(FileInfo f)
			{
				string text = ClipKeyOf(f.FullName);
				string text2 = Path.Combine(thumbDir, ThumbNameOf(text));
				bool flag = File.Exists(text2);
				if (!flag)
				{
					EnsureThumb(f.FullName, text2);
				}
				string value;
				lock (_durBusy)
				{
					_durCache.TryGetValue(text, out value);
				}
				if (value == null)
				{
					EnsureDur(f.FullName, text);
				}
				bool num = string.Equals(f.DirectoryName?.TrimEnd('\\', '/'), Path.GetFullPath(RecorderService.HighlightDir).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase);
				bool flag2 = ClipHasCam(f.FullName);
				string name = f.Name;
				string dur = value;
				double sizeMb = Math.Round((double)f.Length / 1048576.0, (f.Length < 104857600) ? 1 : 0);
				string dateFa = FaDate(f.LastWriteTimeUtc.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy()));
				int daysAgo = (int)(DateTime.Now.Date - f.LastWriteTime.Date).TotalDays;
				bool raw = f.Name.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeJ(), StringComparison.OrdinalIgnoreCase);
				bool pending = f.Name.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGT(), StringComparison.OrdinalIgnoreCase);
				bool compressed = IsCompressedName(f.Name);
				int num2;
				if (!num)
				{
					string directoryName = f.DirectoryName;
					num2 = ((directoryName != null && string.Equals(directoryName.TrimEnd('\\', '/'), Path.GetFullPath(dir).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase) && f.Name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKD(), StringComparison.OrdinalIgnoreCase)) ? 1 : 0);
				}
				else
				{
					num2 = 1;
				}
				return new RecClip(text, name, dur, sizeMb, dateFa, daysAgo, raw, pending, compressed, (byte)num2 != 0, flag ? ThumbUrl(ThumbNameOf(text), File.GetLastWriteTimeUtc(text2)) : null, flag2, flag2 && !ClipCamAttached(f.FullName));
			}).ToArray();
			_recClipsStamp = DateTime.UtcNow;
		}
		catch
		{
			if (_recClipsCache == null)
			{
				_recClipsCache = Array.Empty<object>();
			}
		}
		return _recClipsCache;
		static FileInfo[] Grab(string d)
		{
			try
			{
				return Directory.Exists(d) ? new DirectoryInfo(d).GetFiles(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvX()) : Array.Empty<FileInfo>();
			}
			catch
			{
				return Array.Empty<FileInfo>();
			}
		}
	}

	private object? BuildRecorderState()
	{
		if ((object)_ffmpegStatus == null && !_ffmpegProbing)
		{
			return null;
		}
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
		RecorderService recorder = _recorder;
		RecPrefs recP = RecP;
		(string, string)[] array5 = ((recP.Mic || recP.BufMic) ? AudioCaptureService.ListMics() : null);
		bool flag = false;
		bool flag2 = false;
		if (array5 != null)
		{
			(string Id, bool Missing) tuple = AudioCaptureService.ResolveMic(array5, recP.MicDevId, recP.MicDevName);
			string item = tuple.Id;
			bool item2 = tuple.Missing;
			(string Id, bool Missing) tuple2 = AudioCaptureService.ResolveMic(array5, recP.BufMicDevId, recP.BufMicDevName);
			string item3 = tuple2.Id;
			bool item4 = tuple2.Missing;
			flag = item2;
			flag2 = item4;
			bool flag3 = false;
			if (item != recP.MicDevId)
			{
				recP.MicDevId = item;
				flag3 = true;
			}
			if (item3 != recP.BufMicDevId)
			{
				recP.BufMicDevId = item3;
				flag3 = true;
			}
			if (flag3)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKi());
				defaultInterpolatedStringHandler.AppendFormatted(recP.MicDevName);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKJ());
				defaultInterpolatedStringHandler.AppendFormatted(recP.BufMicDevName);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (!item2 && recP.MicDevId.Length > 0 && recP.MicDevName.Length == 0)
			{
				string text = NameIn(array5, recP.MicDevId);
				if (text != null && text.Length > 0)
				{
					recP.MicDevName = text;
					flag3 = true;
				}
			}
			if (!item4 && recP.BufMicDevId.Length > 0 && recP.BufMicDevName.Length == 0)
			{
				string text2 = NameIn(array5, recP.BufMicDevId);
				if (text2 != null && text2.Length > 0)
				{
					recP.BufMicDevName = text2;
					flag3 = true;
				}
			}
			if (flag3)
			{
				SaveRecPrefs();
			}
		}
		bool flag4 = false;
		double num = 0.0;
		try
		{
			long availableFreeSpace = new DriveInfo(Path.GetPathRoot(RecorderService.OutputDir)).AvailableFreeSpace;
			flag4 = availableFreeSpace < 5368709120L;
			num = Math.Round((double)availableFreeSpace / 1073741824.0, (availableFreeSpace < 10737418240L) ? 1 : 0);
		}
		catch
		{
		}
		Rectangle rectangle = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
		string[] savingKeys = ((recorder == null) ? Array.Empty<string>() : recorder.InFlightPaths.Select(ClipKeyOf).ToArray());
		object[] array6 = ((_curWebTab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()) ? BuildRecClips() : (_recClipsCache ?? Array.Empty<object>()));
		try
		{
			string[] array7 = (from c in array6
				select (c as RecClip)?.Rel into k
				where k?.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeJ(), StringComparison.OrdinalIgnoreCase) ?? false
				select k).ToArray();
			if (array7.Length != 0 || savingKeys.Length != 0)
			{
				string text3 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), savingKeys) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKj() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), array7) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKj() + (recorder?.State.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
				if (text3 != _lastSavingSig)
				{
					_lastSavingSig = text3;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(43, 3);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKK());
					defaultInterpolatedStringHandler2.AppendFormatted(recorder?.State.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKk());
					defaultInterpolatedStringHandler2.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKL(), savingKeys));
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKl());
					defaultInterpolatedStringHandler2.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKL(), array7));
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
					LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear() + ((savingKeys.Length != 0 && array7.Length != 0 && !array7.Any((string rk) => savingKeys.Contains<string>(rk, StringComparer.OrdinalIgnoreCase))) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
				}
			}
		}
		catch
		{
		}
		List<MonitorEnum.MonInfo> list = ((_curWebTab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq() && (recP.Src == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq() || recP.Src == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejI())) ? MonitorEnum.List() : new List<MonitorEnum.MonInfo>());
		int num2 = ((recP.MonIdx >= 0 && recP.MonIdx < list.Count) ? recP.MonIdx : 0);
		int width = rectangle.Width;
		int height = rectangle.Height;
		if (num2 < list.Count)
		{
			width = list[num2].Width;
			height = list[num2].Height;
		}
		int num3 = ((num2 < list.Count) ? list[num2].RefreshHz : MonitorEnum.RefreshOf(Screen.PrimaryScreen?.DeviceName));
		string enc = ResolveEnc(recP.Enc);
		MonitorEnum.MonInfo monInfo = ((num2 < list.Count) ? list[num2] : null);
		bool zeroCopy = HwEncoder.WouldZeroCopy(enc, recP.Res.Length == 0 || recP.Res == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg(), CaptureOnEncoderGpu(enc, monInfo), monInfo?.Adapter ?? 0);
		int pipelineCap = PipelineFpsCap(width, height, zeroCopy, LearnedBudget(zeroCopy));
		bool ffmpegProbing = _ffmpegProbing;
		FfmpegDependencyManager.DepSnapshot ffDep = _ffDep.Snapshot();
		bool ffUpgrade = ((object)ffmpegStatus != null && ffmpegStatus.Found) && _ffDep.DetectUpgrade(ffmpegStatus.Found);
		var ffmpeg = (((object)ffmpegStatus == null) ? null : new
		{
			found = ffmpegStatus.Found,
			path = ffmpegStatus.Path,
			version = ffmpegStatus.Version,
			probed = ffmpegStatus.Probed
		});
		IReadOnlyList<string> encoders = ffmpegStatus?.Encoders ?? Array.Empty<string>();
		bool nvDriverTooOld = FfmpegProvisioner.NvDriverTooOld;
		bool flag5 = HwEncoder.WeakHwH264(ffmpegStatus?.Encoders ?? Array.Empty<string>());
		bool flag6 = recorder?.SlowEncode ?? false;
		string winDrift = ((recorder != null && recorder.State == RecorderService.RecState.Recording) ? _recWinDrift : null);
		bool recWindowCaptureReal = RecWindowCaptureReal;
		string recFpsCapWhy = _recFpsCapWhy;
		int recFpsAsked = _recFpsAsked;
		int recFpsUsed = _recFpsUsed;
		string ffmpegDir = FfmpegProvisioner.ManualTargetDir();
		string status = recorder?.State switch
		{
			RecorderService.RecState.Recording => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeG(), 
			RecorderService.RecState.Finalizing => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKm(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny(), 
		};
		int elapsed = (int)(recorder?.DisplayElapsedSec ?? 0.0);
		string[] saving = savingKeys;
		bool flag7 = recorder?.Recovering ?? false;
		double sizeMb = Math.Round(recorder?.LiveSizeMb ?? 0.0, 1);
		string text4 = recorder?.LastFile;
		string lastFile = ((text4 != null) ? Path.GetFileName(text4) : null);
		string recError = _recStartErr ?? recorder?.LastError;
		object[] resOpts = BuildResOpts();
		object[] fpsOpts = BuildFpsOpts(num3, pipelineCap);
		int refreshHz = num3;
		object[] windows = ((recP.Src == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuB() || recP.BufSrc == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuB()) ? BuildWindowsList() : null);
		bool flag8 = flag4;
		double freeGb = num;
		string outputDir = RecorderService.OutputDir;
		bool flag9 = recP.OutDir.Length == 0;
		string dirFallbackNote = RecorderService.DirFallbackNote;
		int screenW = width;
		int screenH = height;
		object[] monitors = ((IEnumerable<MonitorEnum.MonInfo>)list).Select((Func<MonitorEnum.MonInfo, int, object>)((MonitorEnum.MonInfo m, int i) => new
		{
			idx = i,
			w = m.Width,
			h = m.Height,
			primary = m.Primary
		})).ToArray();
		int monIdx = num2;
		string hkText = recP.HkText;
		bool flag10 = HotkeyRules.NeedsCtrlOrAlt(recP.HkMod, recP.HkVk);
		int result;
		bool flag11 = WeakRecordRig && !recP.Hint30Off && int.TryParse(recP.Fps, out result) && result > 30;
		object obj3;
		if (!_tgOpen)
		{
			obj3 = null;
		}
		else
		{
			string tgPath = _tgPath;
			string text5 = ((tgPath != null) ? Path.GetFileName(tgPath) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string tgPath2 = _tgPath;
			double num4 = ((tgPath2 != null) ? Math.Round((double)SafeLen(tgPath2) / 1048576.0, 1) : 0.0);
			string text6 = FmtDur(_tgDur);
			string name = text5;
			double sizeMb2 = num4;
			string dur = text6;
			obj3 = new
			{
				name = name,
				sizeMb = sizeMb2,
				dur = dur,
				maxMb = 50,
				phase = (_tgSend?.Phase ?? TelegramSendService.SendPhase.Idle) switch
				{
					TelegramSendService.SendPhase.Uploading => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), 
					TelegramSendService.SendPhase.Delivering => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKN(), 
					TelegramSendService.SendPhase.Done => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM(), 
					TelegramSendService.SendPhase.Failed => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), 
					_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKn(), 
				},
				pct = Math.Round(_tgSend?.Pct ?? 0.0),
				sentMb = Math.Round((double)(_tgSend?.SentBytes ?? 0) / 1048576.0, 1),
				totalMb = Math.Round((double)(_tgSend?.TotalBytes ?? 0) / 1048576.0, 1),
				speed = Math.Round(_tgSend?.MbPerSec ?? 0.0, 1),
				err = _tgSend?.Error
			};
		}
		bool nvDriverOld = nvDriverTooOld;
		bool weakH = flag5;
		bool slowEnc = flag6;
		bool winReal = recWindowCaptureReal;
		bool recovering = flag7;
		bool diskLow = flag8;
		bool outDirDefault = flag9;
		bool hotkeyWeak = flag10;
		bool fpsHint = flag11;
		object tg = obj3;
		bool armed = recP.BufArmed;
		int num5;
		if (recP.BufArmed && recP.BufAuto)
		{
			ReplayBufferService replay = _replay;
			if (replay == null || !replay.Running)
			{
				ReplayBufferService replay2 = _replay;
				if (replay2 == null || !replay2.Recovering)
				{
					num5 = ((!_gameTracker.IsGameActive) ? 1 : 0);
					goto IL_0a43;
				}
			}
		}
		num5 = 0;
		goto IL_0a43;
		IL_0ae7:
		bool locked = _replay?.PagesLocked ?? false;
		int heldSec = (int)(_replay?.HeldSeconds ?? 0.0);
		double heldMb = Math.Round(_replay?.HeldMb ?? 0.0, 1);
		ReplayBufferService replay3 = _replay;
		double capMb = Math.Round((replay3 != null && replay3.Running) ? _replay.CapacityMb : ReplayBufferService.EstimateRamMb(recP.BufMbPerMin, recP.BufPreRoll, recP.BufFps, BufResFactor(), recP.BufPostRoll), 0);
		replay3 = _replay;
		double videoBufferMb = Math.Round((replay3 != null && replay3.Running) ? _replay.CapacityMb : ReplayBufferService.EstimateRamMb(recP.BufMbPerMin, recP.BufPreRoll, recP.BufFps, BufResFactor(), recP.BufPostRoll), 0);
		double camBufferMb = Math.Round(BufCamBufferMb(), 0);
		double camRamMb = Math.Round((_bufCam?.CapacityMb ?? 0.0) + (_bufCam?.EngineMb ?? 0.0), 0);
		bool bufCam = recP.BufCam;
		string camDev = ((recP.BufCamDevPath.Length > 0) ? recP.BufCamDevPath : recP.BufCamDevName);
		string bufCamQ = recP.BufCamQ;
		object camLayout = CamLayoutJs(BufCamLayoutPref());
		object camInfo = BuildBufCamInfo();
		replay3 = _replay;
		double engineMb = Math.Round((replay3 != null && replay3.Running && _replay.EngineMb > 0.0) ? _replay.EngineMb : ((double)ReplayBufferService.EngineMbFor(recP.BufLowRam)), 0);
		replay3 = _replay;
		bool on;
		bool canSave;
		bool saving2;
		int num6;
		var buf = new
		{
			armed = armed,
			waiting = ((byte)num5 != 0),
			on = on,
			canSave = canSave,
			saving = saving2,
			recovering = ((byte)num6 != 0),
			locked = locked,
			heldSec = heldSec,
			heldMb = heldMb,
			capMb = capMb,
			videoBufferMb = videoBufferMb,
			camBufferMb = camBufferMb,
			camRamMb = camRamMb,
			cam = bufCam,
			camDev = camDev,
			camQ = bufCamQ,
			camLayout = camLayout,
			camInfo = camInfo,
			engineMb = engineMb,
			totalMb = Math.Round(((replay3 != null && replay3.Running && _replay.EngineMb > 0.0) ? _replay.TotalMb : ReplayBufferService.EstimateTotalMb(recP.BufMbPerMin, recP.BufPreRoll, recP.BufFps, BufResFactor(), recP.BufLowRam, recP.BufPostRoll)) + BufCamBufferMb() + (_bufCam?.EngineMb ?? 0.0), 0),
			preRoll = recP.BufPreRoll,
			postRoll = recP.BufPostRoll,
			mbPerMin = recP.BufMbPerMin,
			bufFps = recP.BufFps,
			lowRam = recP.BufLowRam,
			bufFpsReal = Math.Round(_replay?.LiveFps ?? 0.0, 1),
			bufResH = recP.BufResH,
			bufResOpts = BuildBufResOpts(),
			screenH = (Screen.PrimaryScreen?.Bounds.Height ?? 1440),
			auto = recP.BufAuto,
			mic = recP.BufMic,
			micSel = recP.BufMicDevId,
			micSelName = recP.BufMicDevName,
			micGone = flag2,
			src = recP.BufSrc,
			win = recP.BufWinH.ToString(),
			region = ((recP.BufRgW >= 2) ? new
			{
				x = recP.BufRgX,
				y = recP.BufRgY,
				w = recP.BufRgW,
				h = recP.BufRgH
			} : null),
			hotkeyText = recP.BufHkText,
			hotkeyWeak = HotkeyRules.NeedsCtrlOrAlt(recP.BufHkMod, recP.BufHkVk),
			err = (_replay?.LastError ?? _replay?.ResetNotice ?? _bufStartErr ?? _bufCamSaveNotice ?? _bufCamError)
		};
		object cam = BuildCamState();
		object[] micDevs = array5?.Select<(string, string), object>(((string Id, string Name) d) => new
		{
			id = d.Id,
			name = d.Name
		}).ToArray();
		string micDevId = recP.MicDevId;
		string micDevName = recP.MicDevName;
		bool micGone = flag;
		string micDefName = ((flag || flag2) ? AudioCaptureService.DefaultMicName() : null);
		Rectangle? savedRegion = SavedRegion;
		object region;
		if (savedRegion.HasValue)
		{
			Rectangle valueOrDefault = savedRegion.GetValueOrDefault();
			region = new
			{
				x = valueOrDefault.X,
				y = valueOrDefault.Y,
				w = valueOrDefault.Width,
				h = valueOrDefault.Height
			};
		}
		else
		{
			region = null;
		}
		return new
		{
			checking = ffmpegProbing,
			ffmpeg = ffmpeg,
			ffdep = new
			{
				st = ffDep.State,
				pct = ffDep.Percent,
				err = ffDep.Error,
				ver = ffDep.Version,
				dir = ffDep.TargetDir,
				upg = ffUpgrade
			},
			encoders = encoders,
			nvDriverOld = nvDriverOld,
			weakH264 = weakH,
			slowEnc = slowEnc,
			winDrift = winDrift,
			winReal = winReal,
			fpsCapWhy = recFpsCapWhy,
			fpsCapFrom = recFpsAsked,
			fpsCapTo = recFpsUsed,
			dir = ffmpegDir,
			status = status,
			elapsed = elapsed,
			saving = saving,
			recovering = recovering,
			sizeMb = sizeMb,
			lastFile = lastFile,
			recError = recError,
			resOpts = resOpts,
			fpsOpts = fpsOpts,
			refreshHz = refreshHz,
			windows = windows,
			diskLow = diskLow,
			freeGb = freeGb,
			outDir = outputDir,
			outDirDefault = outDirDefault,
			outDirNote = dirFallbackNote,
			screenW = screenW,
			screenH = screenH,
			monitors = monitors,
			monIdx = monIdx,
			hotkeyText = hkText,
			hotkeyWeak = hotkeyWeak,
			fpsHint = fpsHint,
			tg = tg,
			buf = buf,
			cam = cam,
			micDevs = micDevs,
			micSel = micDevId,
			micSelName = micDevName,
			micGone = micGone,
			micDefName = micDefName,
			region = region,
			s = new
			{
				src = recP.Src,
				fps = recP.Fps,
				enc = recP.Enc,
				res = recP.Res,
				win = recP.WinH.ToString(),
				sysAudio = recP.SysAudio,
				mic = recP.Mic,
				sepTrack = recP.SepTrack,
				codec = recP.Codec,
				abr = recP.Abr,
				sysVol = recP.SysVol,
				micVol = recP.MicVol,
				micGate = recP.MicGate,
				micAutoLevel = recP.MicAutoLevel,
				preset = recP.Preset,
				manual = (recP.QMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr()),
				rf = recP.Rf,
				qMode = recP.QMode,
				targetMb = recP.TargetMbMin,
				procMode = recP.ProcMode,
				gpuAccel = recP.GpuAccel,
				speed = recP.Speed,
				hidePill = recP.HidePill,
				showCursor = recP.ShowCursor,
				capBackend = recP.CapBackend,
				repRange = recP.RepRange,
				cam = recP.Cam,
				camDev = ((recP.CamDevPath.Length > 0) ? recP.CamDevPath : recP.CamDevName),
				camQ = recP.CamQ,
				camLayout = CamLayoutJs(CamLayoutPref())
			},
			clips = array6,
			shots = BuildRecShots(),
			batch = BatchTgJs(),
			queue = ((_encQueue?.Jobs)?.Select((Func<EncodeQueueService.Job, object>)delegate(EncodeQueueService.Job j)
			{
				int id2 = j.Id;
				string title = j.Title;
				string kind = j.Kind;
				double num7 = Math.Round(j.Pct);
				string eta = j.Eta;
				string text7 = ((j.SrcPath.Length > 0) ? ClipKeyOf(j.SrcPath) : null);
				string text8 = ((j.OutPath.Length > 0) ? ClipKeyOf(j.OutPath) : null);
				string obj4 = ((InHighlightDir(j.OutPath) || InHighlightDir(j.SrcPath)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guj() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sm());
				int id3 = id2;
				string title2 = title;
				string kind2 = kind;
				double pct = num7;
				string eta2 = eta;
				string srcRel = text7;
				string outRel = text8;
				string tab = obj4;
				return new
				{
					id = id3,
					title = title2,
					kind = kind2,
					pct = pct,
					eta = eta2,
					srcRel = srcRel,
					outRel = outRel,
					tab = tab,
					st = j.State switch
					{
						EncodeQueueService.JobState.Running => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), 
						EncodeQueueService.JobState.Paused => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pt(), 
						EncodeQueueService.JobState.Waiting => (!j.HoldWhileGame || !_encQueue.GameActiveNow) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kz(), 
						EncodeQueueService.JobState.Done => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM(), 
						EncodeQueueService.JobState.Failed => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZQ(), 
						_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIJ(), 
					},
					err = j.Error
				};
			}).ToArray() ?? Array.Empty<object>()),
			queueCpu = Math.Round(_encQueue?.LiveCpuPct ?? 0.0),
			imp = _impInfo,
			impEst = ((_impInfo == null) ? null : new
			{
				key = _impEstKey,
				points = _impEstPoints,
				busy = _impEstBusy,
				rough = _impEstRough,
				swapTo = _impEstSwapTo,
				cqOf = _impCqOf
			}),
			impPrev = ((_impInfo == null || _impPrevKey == null) ? null : new
			{
				key = _impPrevKey,
				scenes = _impPrevScenes,
				after = _impPrevAfter.ToDictionary((KeyValuePair<int, string[]> kv) => kv.Key.ToString(CultureInfo.InvariantCulture), (KeyValuePair<int, string[]> kv) => kv.Value),
				probing = _impPrevProbing,
				busyCq = _impPrevBusyCq,
				failed = _impPrevFailed.ToArray()
			}),
			trim = _trimInfo
		};
		IL_0a43:
		on = _replay?.Running ?? false;
		canSave = _replay?.CanSave ?? false;
		ReplayBufferService replay4 = _replay;
		saving2 = (replay4 != null && replay4.Saving) || _replayWebcamSaving;
		ReplayBufferService replay5 = _replay;
		if (replay5 == null || !replay5.Recovering)
		{
			if (recP.BufArmed)
			{
				ReplayBufferService replay6 = _replay;
				if (replay6 != null && replay6.GaveUp)
				{
					num6 = ((!recP.BufAuto || _gameTracker.IsGameActive) ? 1 : 0);
					goto IL_0ae7;
				}
			}
			num6 = 0;
		}
		else
		{
			num6 = 1;
		}
		goto IL_0ae7;
		static string NameIn((string Id, string Name)[] array4, string id)
		{
			for (int l = 0; l < array4.Length; l++)
			{
				(string, string) tuple3 = array4[l];
				if (tuple3.Item1 == id)
				{
					return tuple3.Item2;
				}
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}

	private void OnRecSet(GamingWebAction m)
	{
		RecPrefs recP = RecP;
		JsonElement value = m.Value;
		string key = m.Key;
		if (key == null)
		{
			return;
		}
		switch (key.Length)
		{
		default:
			return;
		case 3:
			switch (key[0])
			{
			case 's':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKO()))
				{
					return;
				}
				recP.Src = m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq();
				_recStartErr = null;
				break;
			case 'm':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKo()))
				{
					if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKP()))
					{
						return;
					}
					recP.Mic = m.ValueBool;
				}
				else
				{
					if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var value6))
					{
						recP.MonIdx = Math.Max(0, value6);
					}
					_recStartErr = null;
				}
				break;
			case 'f':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN()))
				{
					return;
				}
				recP.Fps = m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVs();
				break;
			case 'r':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKp()))
				{
					return;
				}
				recP.Res = m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg();
				break;
			case 'w':
			{
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF()))
				{
					return;
				}
				recP.WinH = (long.TryParse(m.ValueString, out var result) ? result : 0);
				_recStartErr = null;
				break;
			}
			case 'c':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKQ()))
				{
					return;
				}
				recP.Cam = m.ValueBool;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekC() + (recP.Cam ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()));
				if (recP.Cam)
				{
					_camOpenFail = WebcamDevices.OpenFailure.None;
					WebcamRefresh(force: true);
				}
				else
				{
					_camPrevCard = false;
					_camPrevModal = false;
				}
				WebcamSyncPreview();
				break;
			case 'e':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJR()))
				{
					return;
				}
				recP.Enc = m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve();
				break;
			case 'a':
			{
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKq()))
				{
					return;
				}
				if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var value5))
				{
					recP.Abr = value5;
				}
				break;
			}
			default:
				return;
			}
			break;
		case 6:
			switch (key[0])
			{
			default:
				return;
			case 'm':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKR()))
				{
					if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKr()))
					{
						return;
					}
					if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var value4))
					{
						recP.MicVol = Math.Clamp(value4, 0, 200);
					}
					ApplyAudioMix(recP);
				}
				else
				{
					recP.MicDevId = m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					recP.MicDevName = MicNameFor(recP.MicDevId);
				}
				break;
			case 'c':
			{
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKS()))
				{
					return;
				}
				WebcamDevices.Device device = _camDevs.FirstOrDefault((WebcamDevices.Device d) => CamKey(d) == m.ValueString);
				if ((object)device == null)
				{
					return;
				}
				recP.CamDevPath = device.Path;
				recP.CamDevName = device.Name;
				_camOpenFail = WebcamDevices.OpenFailure.None;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekc() + device.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				WebcamRestartPreview();
				WebcamRefresh(force: true);
				break;
			}
			case 's':
			{
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKs()))
				{
					return;
				}
				if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var value3))
				{
					recP.SysVol = Math.Clamp(value3, 0, 100);
				}
				ApplyAudioMix(recP);
				break;
			}
			case 'p':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()))
				{
					return;
				}
				recP.Preset = m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU();
				recP.QMode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL();
				recP.Manual = false;
				break;
			}
			break;
		case 8:
			switch (key[4])
			{
			default:
				return;
			case 'c':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKT()))
				{
					return;
				}
				recP.GpuAccel = m.ValueBool;
				break;
			case 'P':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKt()))
				{
					return;
				}
				recP.HidePill = m.ValueBool;
				SyncRecIndicator();
				break;
			case 'a':
			{
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKU()))
				{
					return;
				}
				string valueString = m.ValueString;
				recP.RepRange = ((valueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBI() || ((valueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBi()) ? true : false)) ? m.ValueString : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE());
				break;
			}
			case 'u':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKu()))
				{
					return;
				}
				recP.SysAudio = m.ValueBool;
				break;
			case 'r':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKV()))
				{
					return;
				}
				recP.SepTrack = m.ValueBool;
				break;
			case 'e':
			{
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKv()))
				{
					return;
				}
				if (value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var value7))
				{
					recP.TargetMbMin = Math.Clamp(Math.Round(value7), 10.0, 200.0);
				}
				break;
			}
			case 'M':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKW()))
				{
					return;
				}
				recP.ProcMode = ((m.ValueString == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RX()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz());
				break;
			}
			break;
		case 10:
			switch (key[0])
			{
			default:
				return;
			case 's':
			{
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKw()))
				{
					return;
				}
				recP.ShowCursor = m.ValueBool;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekb() + (recP.ShowCursor ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()));
				ReplayBufferService replay = _replay;
				if (replay == null || !replay.Running)
				{
					break;
				}
				Replay.PauseForRecordingAsync().ContinueWith(delegate
				{
					try
					{
						if (!base.IsDisposed)
						{
							BeginInvoke(delegate
							{
								_replay?.Restart();
							});
						}
					}
					catch
					{
					}
				}, TaskScheduler.Default);
				break;
			}
			case 'c':
			{
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKX()))
				{
					return;
				}
				string valueString2 = m.ValueString;
				recP.CapBackend = ((valueString2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ug() || valueString2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VR() || ((valueString2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrP()) ? true : false)) ? m.ValueString : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekD() + ((recP.CapBackend.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh() : recP.CapBackend) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				break;
			}
			}
			break;
		case 9:
			switch (key[0])
			{
			default:
				return;
			case 'c':
			{
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKY()))
				{
					return;
				}
				WebcamDevices.Layout layout = CamLayoutFrom(value);
				if ((object)layout == null)
				{
					return;
				}
				recP.CamCorner = layout.Corner;
				recP.CamX = layout.X;
				recP.CamY = layout.Y;
				recP.CamSize = layout.Size;
				recP.CamShape = layout.Shape;
				recP.CamMirror = layout.Mirror;
				recP.CamRotate = layout.Rotate;
				break;
			}
			case 'h':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKy()))
				{
					return;
				}
				recP.Hint30Off = true;
				break;
			}
			break;
		case 5:
			switch (key[0])
			{
			default:
				return;
			case 'c':
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekA()))
				{
					return;
				}
				recP.Codec = m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO();
				break;
			case 'q':
			{
				if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eka()))
				{
					return;
				}
				string valueString3 = m.ValueString;
				recP.QMode = ((valueString3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr() || ((valueString3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJa()) ? true : false)) ? m.ValueString : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL());
				recP.Manual = recP.QMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr();
				break;
			}
			}
			break;
		case 4:
		{
			if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKx()))
			{
				return;
			}
			string valueString4 = m.ValueString;
			recP.CamQ = ((valueString4 != null && valueString4.Length > 0) ? valueString4 : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh());
			WebcamRestartPreview();
			break;
		}
		case 7:
			if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKZ()))
			{
				return;
			}
			recP.MicGate = m.ValueBool;
			ApplyAudioMix(recP);
			break;
		case 12:
			if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKz()))
			{
				return;
			}
			recP.MicAutoLevel = m.ValueBool;
			ApplyAudioMix(recP);
			break;
		case 2:
		{
			if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekB()))
			{
				return;
			}
			if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var value2))
			{
				recP.Rf = Math.Clamp(value2, 0, 51);
			}
			break;
		}
		case 11:
			return;
		}
		SaveRecPrefs();
		PushAppState();
	}

	private static string? SafeClipPath(string? key)
	{
		if (string.IsNullOrWhiteSpace(key))
		{
			return null;
		}
		if (!key.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV(), StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		string text = Path.GetFullPath(RecorderService.OutputDir).TrimEnd('\\', '/');
		string text2 = key.Replace('/', '\\').TrimStart('\\');
		if (!text2.Contains('\\'))
		{
			string[] array = new string[3]
			{
				Path.Combine(RecorderService.RecordDir, text2),
				Path.Combine(RecorderService.HighlightDir, text2),
				Path.Combine(text, text2)
			};
			foreach (string text3 in array)
			{
				if (File.Exists(text3))
				{
					return text3;
				}
			}
			return null;
		}
		string fullPath;
		try
		{
			fullPath = Path.GetFullPath(Path.Combine(text, text2));
		}
		catch
		{
			return null;
		}
		if (!fullPath.StartsWith(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESH(), StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		if (!File.Exists(fullPath))
		{
			return null;
		}
		return fullPath;
	}

	private static string? SafeShotPath(string? key)
	{
		if (string.IsNullOrWhiteSpace(key))
		{
			return null;
		}
		if (!key.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || key.EndsWith(".orig.png", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		string text = Path.GetFullPath(RecorderService.ScreenshotDir).TrimEnd('\\', '/');
		string text2 = key.Replace('/', '\\').TrimStart('\\');
		if (!text2.Contains('\\'))
		{
			text2 = Path.Combine("Screenshot", text2);
		}
		string fullPath;
		try
		{
			fullPath = Path.GetFullPath(Path.Combine(Path.GetFullPath(RecorderService.OutputDir).TrimEnd('\\', '/'), text2));
		}
		catch
		{
			return null;
		}
		if (!fullPath.StartsWith(text + "\\", StringComparison.OrdinalIgnoreCase) && !string.Equals(fullPath, text, StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		if (!File.Exists(fullPath))
		{
			return null;
		}
		return fullPath;
	}

	private static (int W, int H) PngDims(string path)
	{
		try
		{
			using FileStream fileStream = File.OpenRead(path);
			byte[] array = new byte[24];
			if (fileStream.Read(array, 0, 24) != 24 || array[0] != 137 || array[1] != 80 || array[2] != 78 || array[3] != 71)
			{
				return (0, 0);
			}
			return (array[16] << 24 | (array[17] << 16) | (array[18] << 8) | array[19], array[20] << 24 | (array[21] << 16) | (array[22] << 8) | array[23]);
		}
		catch
		{
			return (0, 0);
		}
	}

	private static bool _shotCutMigrated;

	private static void MigrateShotCutBackups()
	{
		if (_shotCutMigrated)
		{
			return;
		}
		_shotCutMigrated = true;
		try
		{
			string dir = RecorderService.ScreenshotDir;
			if (!Directory.Exists(dir))
			{
				return;
			}
			foreach (string text in Directory.GetFiles(dir, "*.orig.png"))
			{
				try
				{
					string text2 = text.Substring(0, text.Length - ".orig.png".Length) + ".png";
					if (!File.Exists(text2))
					{
						File.Delete(text);
						continue;
					}
					if (new FileInfo(text).Length == new FileInfo(text2).Length)
					{
						File.Delete(text);
						continue;
					}
					string directoryName = Path.GetDirectoryName(text2) ?? dir;
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text2);
					string value = Path.Combine(directoryName, fileNameWithoutExtension + "_cut.png");
					int num = 2;
					while (File.Exists(value))
					{
						value = Path.Combine(directoryName, fileNameWithoutExtension + "_cut_" + num + ".png");
						num++;
					}
					File.Move(text2, value);
					File.Move(text, text2);
					LogService.Info("recshot: legacy overwrite-crop migrated to " + Path.GetFileName(value));
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private object[] BuildRecShots()
	{
		if (_recShotsCache != null && (DateTime.UtcNow - _recShotsStamp).TotalSeconds < 5.0)
		{
			return _recShotsCache;
		}
		try
		{
			MigrateShotCutBackups();
			string dir = RecorderService.ScreenshotDir;
			if (!Directory.Exists(dir))
			{
				return _recShotsCache = Array.Empty<object>();
			}
			string root = Path.GetFullPath(RecorderService.OutputDir).TrimEnd('\\', '/');
			FileInfo[] array = (from f in new DirectoryInfo(dir).GetFiles("*.png")
				where !f.Name.EndsWith(".orig.png", StringComparison.OrdinalIgnoreCase) && !f.Name.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase)
				orderby f.LastWriteTimeUtc descending
				select f).Take(30).ToArray();
			_recShotsCache = ((IEnumerable<FileInfo>)array).Select(delegate(FileInfo f)
			{
				string rel = f.FullName.Substring(root.Length + 1).Replace('/', '\\');
				var dims = PngDims(f.FullName);
				return new
				{
					name = f.Name,
					rel = rel,
					url = "https://onyx.clips/Screenshot/" + Uri.EscapeDataString(f.Name) + "?v=" + f.LastWriteTimeUtc.Ticks.ToString(CultureInfo.InvariantCulture),
					sizeMb = Math.Round((double)f.Length / 1048576.0, (f.Length < 104857600) ? 2 : 1),
					w = dims.W,
					h = dims.H,
					dateFa = FaDate(f.LastWriteTimeUtc.ToString("o")),
					daysAgo = (int)(DateTime.Now.Date - f.LastWriteTime.Date).TotalDays
				};
			}).ToArray();
			_recShotsStamp = DateTime.UtcNow;
		}
		catch
		{
			if (_recShotsCache == null)
			{
				_recShotsCache = Array.Empty<object>();
			}
		}
		return _recShotsCache;
	}

	private void RecShotWebAction(string action, GamingWebAction m)
	{
		switch (action)
		{
		case "recBatchDel":
		{
			int num6 = 0;
			int num7 = 0;
			foreach (string item in WebKeys(m))
			{
				string text10 = SafeClipPath(item) ?? SafeShotPath(item);
				if (text10 == null || ClipJobBusyPath(text10) || !DeleteRecOrShot(text10))
				{
					num7++;
					continue;
				}
				num6++;
			}
			LogService.Info("recBatchDel: deleted " + num6 + ", skipped " + num7);
			_recClipsCache = null;
			_recShotsCache = null;
			PushAppState();
			return;
		}
		case "recBatchTg":
		{
			BatchTgState batchTg = _batchTg;
			if (batchTg != null && batchTg.Active)
			{
				return;
			}
			List<string> list = new List<string>();
			foreach (string item2 in WebKeys(m))
			{
				string text11 = SafeClipPath(item2) ?? SafeShotPath(item2);
				if (text11 != null && File.Exists(text11) && !list.Contains(text11))
				{
					list.Add(text11);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			AgentSettings settings = _settings.Settings;
			if (!TelegramBotService.IsConfigured(settings) || TelegramBotService.ActiveChatIdOf(settings).Length <= 0)
			{
				_batchTg = new BatchTgState
				{
					Total = list.Count,
					Fail = list.Count,
					Err = "not-connected"
				};
				PushAppState();
				return;
			}
			BatchTgState state = (_batchTg = new BatchTgState
			{
				Total = list.Count,
				Active = true,
				Current = Path.GetFileName(list[0])
			});
			_batchTgCts = new CancellationTokenSource();
			CancellationToken token = _batchTgCts.Token;
			List<string> paths = new List<string>(list);
			Task.Run(async delegate
			{
				foreach (string path in paths)
				{
					if (token.IsCancellationRequested)
					{
						state.Err = "cancelled";
						break;
					}
					state.Current = Path.GetFileName(path);
					PushBatchUi();
					string text12 = null;
					try
					{
						text12 = await TelegramBotService.SendDocumentAsync(_settings.Settings, path, null, null, token).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch (OperationCanceledException)
					{
						state.Err = "cancelled";
						break;
					}
					catch (Exception ex6)
					{
						text12 = ex6.GetType().Name;
					}
					if (!string.IsNullOrEmpty(text12))
					{
						state.Fail++;
					}
					else
					{
						state.Done++;
					}
					PushBatchUi();
				}
				state.Active = false;
				state.Current = null;
				LogService.Info("recBatchTg: sent " + state.Done + "/" + state.Total + (state.Fail > 0 ? (", failed " + state.Fail) : string.Empty));
				PushBatchUi();
			});
			return;
		}
		case "recBatchTgCancel":
		{
			try
			{
				CancellationTokenSource batchTgCts = _batchTgCts;
				if (batchTgCts != null)
				{
					batchTgCts.Cancel();
				}
			}
			catch
			{
			}
			return;
		}
		case "recClearClips":
		{
			if (_batchTg != null && _batchTg.Active)
			{
				return;
			}
			int[] arr = ClearClipsSafe();
			LogService.Info("recClearClips: deleted " + arr[0] + ", skipped " + arr[1]);
			_recClipsCache = null;
			PushAppState();
			return;
		}
		case "recClearShots":
		{
			if (_batchTg != null && _batchTg.Active)
			{
				return;
			}
			int[] arr2 = ClearShotsSafe();
			LogService.Info("recClearShots: deleted " + arr2[0] + ", skipped " + arr2[1]);
			_recShotsCache = null;
			PushAppState();
			return;
		}
		case "recClearAll":
		{
			if (_batchTg != null && _batchTg.Active)
			{
				return;
			}
			int[] arr3 = ClearClipsSafe();
			int[] arr4 = ClearShotsSafe();
			LogService.Info("recClearAll: deleted " + (arr3[0] + arr4[0]) + ", skipped " + (arr3[1] + arr4[1]));
			_recClipsCache = null;
			_recShotsCache = null;
			PushAppState();
			return;
		}
		case "recShotOpen":
		{
			string text = SafeShotPath(m.Key);
			if (text == null)
			{
				return;
			}
			try
			{
				Process.Start(new ProcessStartInfo(text)
				{
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				LogService.Warn("recShotOpen " + ex.GetType().Name);
			}
			return;
		}
		case "recShotFolder":
		{
			try
			{
				string text2 = SafeShotPath(m.Key);
				if (text2 != null)
				{
					Process.Start("explorer.exe", "/select," + "\"" + text2.Replace('/', '\\') + "\"");
				}
				else
				{
					Directory.CreateDirectory(RecorderService.ScreenshotDir);
					Process.Start("explorer.exe", "\"" + RecorderService.ScreenshotDir + "\"");
				}
			}
			catch (Exception ex2)
			{
				LogService.Warn("recShotFolder " + ex2.GetType().Name);
			}
			return;
		}
		case "recShotDel":
		{
			string text3 = SafeShotPath(m.Key);
			if (text3 == null)
			{
				return;
			}
			try
			{
				File.Delete(text3);
				string text4 = Path.Combine(Path.GetDirectoryName(text3) ?? RecorderService.ScreenshotDir, Path.GetFileNameWithoutExtension(text3) + ".orig.png");
				if (File.Exists(text4))
				{
					File.Delete(text4);
				}
			}
			catch (Exception ex3)
			{
				LogService.Warn("recShotDel " + ex3.GetType().Name);
			}
			_recShotsCache = null;
			PushAppState();
			return;
		}
		case "recShotCrop":
		{
			string text5 = SafeShotPath(m.Key);
			if (text5 == null)
			{
				return;
			}
			try
			{
				JsonElement value = m.Value;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				if (value.ValueKind == JsonValueKind.Object)
				{
					JsonElement jsonElement;
					num = (value.TryGetProperty("t", out jsonElement) && jsonElement.TryGetInt32(out var result) ? result : 0);
					JsonElement jsonElement2;
					num2 = (value.TryGetProperty("r", out jsonElement2) && jsonElement2.TryGetInt32(out var result2) ? result2 : 0);
					JsonElement jsonElement3;
					num3 = (value.TryGetProperty("b", out jsonElement3) && jsonElement3.TryGetInt32(out var result3) ? result3 : 0);
					JsonElement jsonElement4;
					num4 = (value.TryGetProperty("l", out jsonElement4) && jsonElement4.TryGetInt32(out var result4) ? result4 : 0);
				}
				if (num < 0)
				{
					num = 0;
				}
				if (num2 < 0)
				{
					num2 = 0;
				}
				if (num3 < 0)
				{
					num3 = 0;
				}
				if (num4 < 0)
				{
					num4 = 0;
				}
				using (System.Drawing.Image image = System.Drawing.Image.FromFile(text5))
				{
					int width = image.Width;
					int height = image.Height;
					if (num4 + num2 > width - 8 || num + num3 > height - 8 || width <= 0 || height <= 0)
					{
						return;
					}
					if (num == 0 && num2 == 0 && num3 == 0 && num4 == 0)
					{
						return;
					}
					string text6 = Path.GetDirectoryName(text5) ?? RecorderService.ScreenshotDir;
					string text7 = Path.GetFileNameWithoutExtension(text5);
					string text8 = Path.Combine(text6, text7 + "_cut.png");
					int num5 = 2;
					while (File.Exists(text8))
					{
						text8 = Path.Combine(text6, text7 + "_cut_" + num5 + ".png");
						num5++;
					}
					string text9 = text8 + ".tmp";
					using Bitmap bitmap = new Bitmap(width - num4 - num2, height - num - num3);
					using (Graphics graphics = Graphics.FromImage(bitmap))
					{
						graphics.DrawImage(image, new Rectangle(0, 0, bitmap.Width, bitmap.Height), new Rectangle(num4, num, bitmap.Width, bitmap.Height), GraphicsUnit.Pixel);
					}
					bitmap.Save(text9, ImageFormat.Png);
					if (File.Exists(text9))
					{
						File.Move(text9, text8);
						File.SetLastWriteTimeUtc(text8, DateTime.UtcNow);
					}
				}
			}
			catch (Exception ex4)
			{
				LogService.Warn("recShotCrop " + ex4.GetType().Name);
			}
			_recShotsCache = null;
			PushAppState();
			return;
		}
		}
	}

	private static IEnumerable<string> WebKeys(GamingWebAction m)
	{
		JsonElement value = m.Value;
		JsonElement jsonElement;
		if (value.ValueKind == JsonValueKind.Object && value.TryGetProperty("keys", out jsonElement) && jsonElement.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item in jsonElement.EnumerateArray())
			{
				if (item.ValueKind == JsonValueKind.String)
				{
					yield return item.GetString() ?? string.Empty;
				}
			}
		}
		else if (value.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item2 in value.EnumerateArray())
			{
				if (item2.ValueKind == JsonValueKind.String)
				{
					yield return item2.GetString() ?? string.Empty;
				}
			}
		}
		else if (value.ValueKind == JsonValueKind.String)
		{
			yield return value.GetString() ?? string.Empty;
		}
	}

	private static IEnumerable<FileInfo> EnumFilesSafe(string dir, string pattern)
	{
		try
		{
			if (!Directory.Exists(dir))
			{
				return Array.Empty<FileInfo>();
			}
			return new DirectoryInfo(dir).GetFiles(pattern);
		}
		catch
		{
			return Array.Empty<FileInfo>();
		}
	}

	private bool ClipJobBusyPath(string path)
	{
		try
		{
			IReadOnlyList<EncodeQueueService.Job> jobs = _encQueue?.Jobs;
			if (jobs == null)
			{
				return false;
			}
			foreach (EncodeQueueService.Job job in jobs)
			{
				if ((uint)job.State > 2u)
				{
					continue;
				}
				if (string.Equals(job.OutPath, path, StringComparison.OrdinalIgnoreCase) || string.Equals(job.SrcPath, path, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				List<string> temps = job.Temps;
				if (temps != null)
				{
					foreach (string temp in temps)
					{
						if (string.Equals(temp, path, StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private int[] ClearClipsSafe()
	{
		int num = 0;
		int num2 = 0;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string[] array = new string[3] { RecorderService.RecordDir, RecorderService.HighlightDir, RecorderService.OutputDir };
		foreach (string d in array)
		{
			foreach (FileInfo file in EnumFilesSafe(d, "*.mp4"))
			{
				if (IsCamSideName(file.Name) || TrimPlanner.IsTempName(file.Name))
				{
					continue;
				}
				string fullName = file.FullName;
				if (!hashSet.Add(fullName))
				{
					continue;
				}
				if (ClipJobBusyPath(fullName))
				{
					num2++;
					continue;
				}
				if (DeleteRecOrShot(fullName))
				{
					num++;
				}
				else
				{
					num2++;
				}
			}
		}
		return new int[] { num, num2 };
	}

	private int[] ClearShotsSafe()
	{
		int num = 0;
		int num2 = 0;
		string screenshotDir = RecorderService.ScreenshotDir;
		foreach (FileInfo file in EnumFilesSafe(screenshotDir, "*.png"))
		{
			string name = file.Name;
			if (name.EndsWith(".orig.png", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (DeleteRecOrShot(file.FullName))
			{
				num++;
			}
			else
			{
				num2++;
			}
		}
		foreach (FileInfo file2 in EnumFilesSafe(screenshotDir, "*.orig.png").Concat(EnumFilesSafe(screenshotDir, "*.png.tmp")))
		{
			try
			{
				File.Delete(file2.FullName);
			}
			catch
			{
			}
		}
		return new int[] { num, num2 };
	}

	private bool DeleteRecOrShot(string path)
	{
		try
		{
			File.Delete(path);
		}
		catch (Exception ex)
		{
			LogService.Warn("recbatch: " + Path.GetFileName(path) + " " + ex.GetType().Name);
			return false;
		}
		try
		{
			DeleteThumb(path);
			if (path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
			{
				string text = Path.Combine(Path.GetDirectoryName(path) ?? RecorderService.ScreenshotDir, Path.GetFileNameWithoutExtension(path) + ".orig.png");
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
			else
			{
				WebcamDeleteCompanions(path);
			}
		}
		catch
		{
		}
		return true;
	}

	private void PushBatchUi()
	{
		try
		{
			if (!base.IsDisposed)
			{
				BeginInvoke(PushAppState);
			}
		}
		catch
		{
		}
	}

	private object? BatchTgJs()
	{
		BatchTgState batchTg = _batchTg;
		if (batchTg == null)
		{
			return null;
		}
		return new
		{
			total = batchTg.Total,
			done = batchTg.Done,
			fail = batchTg.Fail,
			active = batchTg.Active,
			current = batchTg.Current,
			err = batchTg.Err
		};
	}

	internal static bool RecFoldersProbe()
	{
		string text = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekd() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 8));
		string outputDir = RecorderService.OutputDir;
		int pass = 0;
		int fail = 0;
		try
		{
			Directory.CreateDirectory(text);
			RecorderService.SetOutputDir(text);
			string[] array = new string[5]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekE(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eke(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekF(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekf(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekG()
			};
			foreach (string path in array)
			{
				File.WriteAllBytes(Path.Combine(text, path), new byte[16]);
			}
			Directory.CreateDirectory(RecorderService.HighlightDir);
			File.WriteAllBytes(Path.Combine(RecorderService.HighlightDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekf()), new byte[999]);
			_clipsFoldered = false;
			MigrateClipFolders(text);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekg(), File.Exists(Path.Combine(RecorderService.RecordDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekE())));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekH(), File.Exists(Path.Combine(RecorderService.RecordDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eke())));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekh(), File.Exists(Path.Combine(RecorderService.RecordDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekG())));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekI(), File.Exists(Path.Combine(RecorderService.HighlightDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekF())));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eki(), new FileInfo(Path.Combine(RecorderService.HighlightDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekf())).Length == 999);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekJ(), File.Exists(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekf())));
			string text2 = Path.Combine(RecorderService.RecordDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekE());
			string text3 = ClipKeyOf(text2);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekj() + text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG(), text3 == Path.Combine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekE()));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekK(), SafeClipPath(text3) == text2);
			string text4 = Path.Combine(RecorderService.HighlightDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekF());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekk(), SafeClipPath(ClipKeyOf(text4)) == text4);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekL(), SafeClipPath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekE()) == text2);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekl(), SafeClipPath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekM()) == text2);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekm(), SafeClipPath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekN()) == null);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekn(), SafeClipPath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekO()) == null);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eko(), SafeClipPath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekP()) == null);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekp(), SafeClipPath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekQ()) == null);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekq(), ThumbNameOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekR()) != ThumbNameOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekr()));
			DateTime writeUtc = new DateTime(2026, 9, 15, 16, 6, 12, DateTimeKind.Utc);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekS(), ThumbUrl(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eks(), writeUtc) != ThumbUrl(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eks(), writeUtc.AddSeconds(1.0)));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekT(), ThumbUrl(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eks(), writeUtc) == ThumbUrl(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eks(), new DateTime(writeUtc.Ticks, DateTimeKind.Utc)));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekt(), IsCompressedName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekU()));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eku(), IsCompressedName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekV()));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekv(), !IsCompressedName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekW()));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekw(), !IsCompressedName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekX()));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekx(), !IsCompressedName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekY()));
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eky());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddy());
			defaultInterpolatedStringHandler.AppendFormatted(fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPf());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			return fail == 0;
		}
		catch (Exception ex)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGR() + ex);
			return false;
		}
		finally
		{
			RecorderService.SetOutputDir(outputDir);
			try
			{
				Directory.Delete(text, recursive: true);
			}
			catch
			{
			}
		}
		void Check(string what, bool ok)
		{
			if (ok)
			{
				pass++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyj() + what);
			}
			else
			{
				fail++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + what);
			}
		}
	}

	private static bool IsCompressedName(string name)
	{
		return Regex.IsMatch(name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekZ(), RegexOptions.IgnoreCase);
	}

	private static bool InHighlightDir(string? path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		try
		{
			string text = Path.GetFullPath(RecorderService.HighlightDir).TrimEnd('\\', '/');
			return Path.GetFullPath(path).StartsWith(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESH(), StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	private static string ClipKeyOf(string fullPath)
	{
		string text = Path.GetFullPath(RecorderService.OutputDir).TrimEnd('\\', '/');
		string fullPath2 = Path.GetFullPath(fullPath);
		if (!fullPath2.StartsWith(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESH(), StringComparison.OrdinalIgnoreCase))
		{
			return Path.GetFileName(fullPath2);
		}
		string text2 = fullPath2;
		int num = text.Length + 1;
		return text2.Substring(num, text2.Length - num);
	}

	private void OpenRegionSelector()
	{
		try
		{
			BeginInvoke(OpenRegionSelectorCore);
		}
		catch
		{
		}
	}

	private void OpenRegionSelectorCore()
	{
		if (_regionOpen)
		{
			return;
		}
		RecorderService recorder = _recorder;
		if (recorder != null && recorder.State == RecorderService.RecState.Recording)
		{
			return;
		}
		_regionOpen = true;
		List<MonitorEnum.MonInfo> list = MonitorEnum.List();
		int num = ((RecP.MonIdx >= 0 && RecP.MonIdx < list.Count) ? RecP.MonIdx : 0);
		int adapter = 0;
		int output = 0;
		int monHz = 0;
		Rectangle monBounds = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
		if (num < list.Count)
		{
			MonitorEnum.MonInfo i = list[num];
			adapter = i.Adapter;
			output = i.Output;
			monHz = i.RefreshHz;
			monBounds = Screen.AllScreens.FirstOrDefault((Screen s) => s.Bounds.Contains(i.X + 1, i.Y + 1))?.Bounds ?? new Rectangle(i.X, i.Y, i.Width, i.Height);
		}
		RegionWebForm.Open(monBounds, SavedRegion, delegate(bool ok, Rectangle rect, Rectangle lastRect)
		{
			_regionOpen = false;
			if (lastRect.Width >= 2 && lastRect.Height >= 2)
			{
				RecPrefs recP = RecP;
				if (recP.RgX != lastRect.X || recP.RgY != lastRect.Y || recP.RgW != lastRect.Width || recP.RgH != lastRect.Height)
				{
					recP.RgX = lastRect.X;
					recP.RgY = lastRect.Y;
					recP.RgW = lastRect.Width;
					recP.RgH = lastRect.Height;
					SaveRecPrefs();
					PushAppState();
				}
			}
			if (ok)
			{
				RecPrefs recP2 = RecP;
				recP2.RgX = rect.X;
				recP2.RgY = rect.Y;
				recP2.RgW = rect.Width;
				recP2.RgH = rect.Height;
				if (recP2.Src != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejI())
				{
					recP2.Src = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejI();
				}
				SaveRecPrefs();
				PushAppState();
				Rectangle value = new Rectangle(rect.X - monBounds.X, rect.Y - monBounds.Y, rect.Width, rect.Height);
				RecStartCore(new RecStartArgs(value, adapter, output, monHz));
			}
		});
	}

	private void OpenBufRegionSelectorCore()
	{
		if (_regionOpen)
		{
			return;
		}
		RecorderService recorder = _recorder;
		if (recorder != null && recorder.State == RecorderService.RecState.Recording)
		{
			return;
		}
		_regionOpen = true;
		Rectangle monitorBounds = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
		RecPrefs recP = RecP;
		Rectangle? initial = ((recP.BufRgW >= 2 && recP.BufRgH >= 2) ? new Rectangle?(new Rectangle(recP.BufRgX, recP.BufRgY, recP.BufRgW, recP.BufRgH)) : null);
		RegionWebForm.Open(monitorBounds, initial, delegate(bool ok, Rectangle rect, Rectangle lastRect)
		{
			_regionOpen = false;
			RecPrefs recP2 = RecP;
			Rectangle rectangle = (ok ? rect : lastRect);
			if (rectangle.Width >= 2 && rectangle.Height >= 2)
			{
				Rectangle rectangle2 = rectangle;
				recP2.BufRgX = rectangle2.X;
				recP2.BufRgY = rectangle2.Y;
				recP2.BufRgW = rectangle2.Width;
				recP2.BufRgH = rectangle2.Height;
				if (ok)
				{
					recP2.BufSrc = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejI();
				}
				SaveRecPrefs();
				if (ok)
				{
					ReplayBufferService replay = _replay;
					if (replay != null && replay.Running)
					{
						Replay.PauseForRecordingAsync().ContinueWith(delegate
						{
							try
							{
								if (!base.IsDisposed)
								{
									BeginInvoke(delegate
									{
										_replay?.Restart();
									});
								}
							}
							catch
							{
							}
						}, TaskScheduler.Default);
					}
				}
			}
			PushAppState();
		});
	}

	private void EnqueueRecordCompress(string srcPath, bool hold = true)
	{
		if (!File.Exists(srcPath) || (_encQueue != null && _encQueue.Jobs.Any((EncodeQueueService.Job j) => (uint)j.State <= 2u && string.Equals(j.DeleteOnDone, srcPath, StringComparison.OrdinalIgnoreCase))))
		{
			return;
		}
		RecPrefs recP = RecP;
		string text = ResolveEnc(recP.Enc, allowCpuFallback: true, realtime: false);
		(int W, int H) tuple = ClipDimensions(srcPath);
		int item = tuple.W;
		int item2 = tuple.H;
		int? num = ResScale();
		int num2;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (item2 > 0)
			{
				num2 = (int)Math.Round((double)item * (double)valueOrDefault / (double)item2);
				goto IL_00a7;
			}
		}
		num2 = item;
		goto IL_00a7;
		IL_00a7:
		int num3 = num2;
		if (num3 > 0)
		{
			text = HwEncoder.EnsureWidthSupported(text, num3, _ffmpegStatus?.Encoders ?? Array.Empty<string>());
		}
		bool cpuEnc = text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VE());
		int num4 = RecCq(cpuEnc);
		HwEncoder.Effort e = SpeedEffort(recP.Speed);
		num = RecKbps();
		string text2;
		if (num.HasValue)
		{
			int valueOrDefault2 = num.GetValueOrDefault();
			text2 = HwEncoder.VideoCapped(text, num4, valueOrDefault2, e);
		}
		else
		{
			text2 = HwEncoder.VideoCq(text, num4, e);
		}
		string value = text2;
		num = ResScale();
		string text3;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (num.HasValue)
		{
			int valueOrDefault3 = num.GetValueOrDefault();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekz());
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA());
			text3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		string value2 = text3;
		string text4;
		if (!srcPath.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGT(), StringComparison.OrdinalIgnoreCase))
		{
			text4 = srcPath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLA();
		}
		else
		{
			string text5 = srcPath;
			text4 = text5.Substring(0, text5.Length - 8) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV();
		}
		string text6 = text4;
		int num5 = 2;
		while (RecorderOutputPathTaken(text6))
		{
			text6 = Path.Combine(Path.GetDirectoryName(srcPath) ?? RecorderService.RecordDir, Path.GetFileNameWithoutExtension(text6.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb() + num5 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
			num5++;
		}
		double item3 = ProbeMedia(srcPath).Dur;
		string label;
		string value3 = HwEncoder.FileDeviceArgs(text, RecP.GpuAccel, out label);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(102, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vf());
		defaultInterpolatedStringHandler.AppendFormatted(value3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VH());
		defaultInterpolatedStringHandler.AppendFormatted(srcPath);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA());
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLB());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqB());
		defaultInterpolatedStringHandler.AppendFormatted(text6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		string args = defaultInterpolatedStringHandler.ToStringAndClear();
		long num6 = 0L;
		try
		{
			num6 = new FileInfo(srcPath).Length;
		}
		catch
		{
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLb());
		defaultInterpolatedStringHandler.AppendFormatted(text);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLC());
		defaultInterpolatedStringHandler.AppendFormatted(num4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIe());
		defaultInterpolatedStringHandler.AppendFormatted(recP.Preset);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLc());
		defaultInterpolatedStringHandler.AppendFormatted(recP.QMode);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DV());
		defaultInterpolatedStringHandler.AppendFormatted(recP.Speed);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgS());
		defaultInterpolatedStringHandler.AppendFormatted(((double)num6 / 1048576.0).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), invariantCulture));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUd());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLD());
		defaultInterpolatedStringHandler.AppendFormatted(item3.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ(), invariantCulture));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSO());
		defaultInterpolatedStringHandler.AppendFormatted(label);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLd());
		string detail = defaultInterpolatedStringHandler.ToStringAndClear();
		EncQueue.Enqueue(Path.GetFileName(text6), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLE(), args, text6, item3, srcPath, hold, detail, 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), srcPath);
		_recClipsCache = null;
		PushAppState();
	}

	[DllImport("user32.dll")]
	private static extern bool IsWindow(nint h);

	[DllImport("user32.dll")]
	private static extern bool IsIconic(nint h);

	[DllImport("dwmapi.dll")]
	private static extern int DwmGetWindowAttribute(nint h, int attr, out RECT rect, int size);

	private void RecStart()
	{
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
		if ((object)ffmpegStatus == null || !ffmpegStatus.Found || ffmpegStatus.Path == null)
		{
			return;
		}
		RecPrefs recP = RecP;
		_recStartErr = null;
		Rectangle? region = null;
		if (recP.Src == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejI())
		{
			OpenRegionSelector();
		}
		else if (recP.Src == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuB())
		{
			nint num = (nint)recP.WinH;
			if (recP.WinH == 0L || !IsWindow(num))
			{
				_recStartErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLe();
				PushAppState();
				return;
			}
			if (DwmGetWindowAttribute(num, 9, out RECT rect, Marshal.SizeOf<RECT>()) != 0)
			{
				_recStartErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLF();
				PushAppState();
				return;
			}
			if (IsIconic(num))
			{
				_recStartErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLf();
				PushAppState();
				return;
			}
			Rectangle rectangle = new Rectangle(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
			(int, int, Rectangle, int)? tuple = ResolveMonitorForRect(rectangle);
			if (tuple.HasValue)
			{
				(int, int, Rectangle, int) valueOrDefault = tuple.GetValueOrDefault();
				if (valueOrDefault.Item3.Width >= 32 && valueOrDefault.Item3.Height >= 32)
				{
					_recWinHandle = num;
					_recWinRect = rectangle;
					_recWinDrift = null;
					_recWinDriftLogged = false;
					RecStartCore(new RecStartArgs(valueOrDefault.Item3, valueOrDefault.Item1, valueOrDefault.Item2, valueOrDefault.Item4, num));
					return;
				}
			}
			_recStartErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLG();
			PushAppState();
		}
		else
		{
			RecStartCore(new RecStartArgs(region));
		}
	}

	private void RecStartCore(RecStartArgs a)
	{
		Rectangle? region = a.Region;
		int num = a.AdapterIdx;
		int num2 = a.OutputIdx;
		int num3 = a.RefreshHz;
		nint windowHandle = a.WindowHandle;
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
		if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
		{
			return;
		}
		string path = ffmpegStatus.Path;
		if (path == null)
		{
			return;
		}
		if (!_replayWebcamSaving)
		{
			ReplayBufferService replay = _replay;
			if (replay == null || !replay.Saving)
			{
				_bufCamForRecording = true;
				ReplayBufferService replay2 = _replay;
				if (replay2 != null && replay2.Running)
				{
					Replay.PauseForRecordingAsync().ContinueWith(delegate
					{
						try
						{
							if (!base.IsDisposed)
							{
								BeginInvoke(delegate
								{
									RecStartCore(a);
								});
							}
						}
						catch
						{
						}
					}, TaskScheduler.Default);
					return;
				}
				if (_bufCam != null || !_bufCamStop.IsCompleted || _bufCamStarting)
				{
					StopBufCamForRecordingAsync().ContinueWith(delegate
					{
						try
						{
							if (!base.IsDisposed)
							{
								BeginInvoke(delegate
								{
									RecStartCore(a);
								});
							}
						}
						catch
						{
						}
					}, TaskScheduler.Default);
					return;
				}
				RecPrefs recP = RecP;
				if (recP.Src != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuB())
				{
					_recWinHandle = IntPtr.Zero;
					_recWinRect = default(Rectangle);
					_recWinDrift = null;
					_recWinDriftLogged = false;
				}
				string enc = ResolveEnc(recP.Enc);
				int result;
				int num4 = (int.TryParse(recP.Fps, out result) ? Math.Clamp(result, 15, 240) : 60);
				int? num5 = ResScale();
				int num6 = region?.Width ?? 0;
				int num7 = region?.Height ?? 0;
				if (recP.Src == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq())
				{
					List<MonitorEnum.MonInfo> list = MonitorEnum.List();
					if (recP.MonIdx >= 0 && recP.MonIdx < list.Count)
					{
						num = list[recP.MonIdx].Adapter;
						num2 = list[recP.MonIdx].Output;
						num6 = list[recP.MonIdx].Width;
						num7 = list[recP.MonIdx].Height;
						num3 = list[recP.MonIdx].RefreshHz;
					}
				}
				if (num6 <= 0)
				{
					num6 = Screen.PrimaryScreen?.Bounds.Width ?? 1920;
				}
				if (num7 <= 0)
				{
					num7 = Screen.PrimaryScreen?.Bounds.Height ?? 1080;
				}
				if (num3 <= 0)
				{
					num3 = MonitorEnum.RefreshOf(Screen.PrimaryScreen?.DeviceName);
					if (recP.Src != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq())
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(95, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLH());
						defaultInterpolatedStringHandler.AppendFormatted(recP.Src);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLh());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLI());
						defaultInterpolatedStringHandler.AppendFormatted(num3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLi());
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
				_recFpsAsked = num4;
				_recFpsCapWhy = null;
				int num8 = CapFps(num4, num3);
				if (num8 != num4)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(43, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHe());
					defaultInterpolatedStringHandler2.AppendFormatted(num4);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLJ());
					defaultInterpolatedStringHandler2.AppendFormatted(num3);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLj());
					LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLK());
					num4 = num8;
					_recFpsCapWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLk();
				}
				bool flag = CaptureOnEncoderGpu(enc, num);
				bool flag2 = HwEncoder.WouldZeroCopy(enc, !num5.HasValue, flag, num);
				long num9 = LearnedBudget(flag2);
				int num10 = PipelineFpsCap(num6, num7, flag2, num9);
				if (num4 > num10)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(68, 5);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHe());
					defaultInterpolatedStringHandler3.AppendFormatted(num4);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLL());
					defaultInterpolatedStringHandler3.AppendFormatted(num10);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
					defaultInterpolatedStringHandler3.AppendFormatted(num6);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKz());
					defaultInterpolatedStringHandler3.AppendFormatted(num7);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLl());
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLM());
					defaultInterpolatedStringHandler3.AppendFormatted(flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSa());
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLm());
					string text = defaultInterpolatedStringHandler3.ToStringAndClear();
					string text2;
					if (num9 <= 0)
					{
						defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(25, 1);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLN());
						defaultInterpolatedStringHandler3.AppendFormatted((long)(flag2 ? 900000000 : 450000000) / 1000000L);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLn());
						text2 = defaultInterpolatedStringHandler3.ToStringAndClear();
					}
					else
					{
						defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(37, 1);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLN());
						defaultInterpolatedStringHandler3.AppendFormatted(num9 / 1000000);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLO());
						text2 = defaultInterpolatedStringHandler3.ToStringAndClear();
					}
					LogService.Info(text + text2);
					num4 = num10;
					_recFpsCapWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLo();
				}
				_recFpsUsed = num4;
				try
				{
					_recWasInGame = _gameTracker?.IsGameActive ?? false;
				}
				catch
				{
					_recWasInGame = false;
				}
				try
				{
					_recFpsCountersAtStart = _gameTracker?.GameFrameCounters();
				}
				catch
				{
					_recFpsCountersAtStart = null;
				}
				_recCapPx = (long)num6 * (long)num7;
				_recTargetFps = num4;
				_budgetLearned = false;
				_recPeakSec = 0.0;
				_recCapFull = recP.Src == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq();
				IReadOnlyList<string> available = _ffmpegStatus?.Encoders ?? Array.Empty<string>();
				enc = (_recEncUsed = HwEncoder.EnsureWidthSupported(enc, num6, available));
				_recAdapterUsed = num;
				_recStartedUtc = DateTime.UtcNow;
				int fps = num4;
				int cq = RecCq(enc.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VE()));
				string encoder = enc;
				bool sysAudio = recP.SysAudio;
				bool mic = recP.Mic;
				bool sepTrack = recP.SepTrack;
				string codec = recP.Codec;
				int abr = recP.Abr;
				Rectangle? region2 = region;
				int? scaleH = num5;
				string micDevId = recP.MicDevId;
				int? kbps = RecKbps();
				int adapterIdx = num;
				int outputIdx = num2;
				bool weakRecordRig = WeakRecordRig;
				bool flag3 = flag;
				int capH = num7;
				bool recWasInGame = _recWasInGame;
				string capBackend = recP.CapBackend;
				RecorderService.CaptureBackend backend = ((capBackend == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ug()) ? RecorderService.CaptureBackend.Wgc : ((!(capBackend == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VR())) ? (((RecWindowCaptureReal ? windowHandle : 0) != 0L && WgcCaptureService.Supported) ? RecorderService.CaptureBackend.Wgc : RecorderService.CaptureBackend.Ddagrab) : RecorderService.CaptureBackend.Ddagrab));
				bool sysAudio2 = sysAudio;
				bool mic2 = mic;
				bool sepTrack2 = sepTrack;
				bool lightIntermediate = weakRecordRig;
				bool captureOnEncGpu = flag3;
				bool lowImpact = recWasInGame;
				bool allowWgcFallback = recP.CapBackend.Length == 0;
				long windowHandle2 = (RecWindowCaptureReal ? windowHandle : 0);
				RecorderService.RecOptions opt = new RecorderService.RecOptions(fps, cq, encoder, sysAudio2, mic2, sepTrack2, codec, abr, region2, scaleH, Intermediate: false, micDevId, kbps, adapterIdx, outputIdx, lightIntermediate, captureOnEncGpu, capH, lowImpact, backend, allowWgcFallback, num3, windowHandle2, recP.ShowCursor);
				if (Recorder.Start(path, opt))
				{
					_recClipsCache = null;
					WebcamStartWithRecording();
				}
				else
				{
					_bufCamForRecording = false;
					MaybeResumeReplay();
					WebcamSyncReplay();
				}
				PushAppState();
				return;
			}
		}
		_recStartErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLg();
		PushAppState();
		try
		{
			SystemSounds.Hand.Play();
		}
		catch
		{
		}
	}

	private void RecStop()
	{
		_recClipsCache = null;
		_ = Recorder.StopAsync();
	}

	private void HandleRecorderAction(GamingWebAction m)
	{
		string action = m.Action;
		if (action == null)
		{
			return;
		}
		if (action == "ffmpegInstall")
		{
			FfmpegDepBeginInstall();
			return;
		}
		if (action == "ffmpegCancel")
		{
			_ffDep.Cancel();
			return;
		}
		switch (action.Length)
		{
		case 8:
			switch (action[3])
			{
			case 'P':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDC())
				{
					EnsureRecorderInit(force: true);
				}
				break;
			case 'S':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDD())
				{
					RecStart();
				}
				break;
			}
			break;
		case 10:
			switch (action[6])
			{
			case 'n':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDc())
				{
					try
					{
						if (string.Equals(m.Key, "recs", StringComparison.Ordinal))
						{
							Directory.CreateDirectory(RecorderService.RecordDir);
							Directory.CreateDirectory(RecorderService.HighlightDir);
							Process.Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ss(), RecorderService.RecordDir);
						}
						else
						{
							// The ffmpeg manual-drop folder: toolsfmpeg beside the app by
							// default (created on demand); per-user fallback when the app
							// folder is not writable. Both are locations the probe searches.
							string manualDir = FfmpegProvisioner.EnsureManualTargetDir();
							Process.Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ss(), manualDir);
						}
						break;
					}
					catch (Exception ex2)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLP() + ex2.GetType().Name);
						break;
					}
				}
				break;
			case 'P':
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDI()))
				{
					if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDL()))
					{
						if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDQ())
						{
							WebcamPreviewAction(m);
						}
					}
					else
					{
						RecImpPreview(m);
					}
				}
				else
				{
					RecImpPick();
				}
				break;
			case 't':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHb())
				{
					TgStart();
				}
				break;
			case 'l':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDO())
				{
					TgClose();
				}
				break;
			case 'S':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHB())
				{
					ReplaySave();
				}
				break;
			case 'E':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDr())
				{
					WebcamEditOpen(m.Key);
				}
				break;
			case 'k':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDe())
				{
					RecPickDir();
				}
				break;
			}
			break;
		case 7:
			switch (action[3])
			{
			case 'S':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDd())
				{
					RecStop();
				}
				break;
			case 'P':
			{
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDG()))
				{
					break;
				}
				string text = SafeClipPath(m.Key);
				if (text != null)
				{
					try
					{
						Process.Start(new ProcessStartInfo(text)
						{
							UseShellExecute = true
						});
						break;
					}
					catch (Exception ex)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLr() + ex.GetType().Name);
						break;
					}
				}
				break;
			}
			}
			break;
		case 13:
			switch (action[6])
			{
			case 'k':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDh())
				{
					OpenRegionSelector();
				}
				break;
			case 'o':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDi())
				{
					string text6 = SafeClipPath(m.Key);
					if (text6 != null)
					{
						SetImportSource(text6);
					}
				}
				break;
			case 'c':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDj())
				{
					string text4 = SafeClipPath(m.Key);
					if (text4 != null && text4.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGT(), StringComparison.OrdinalIgnoreCase))
					{
						EnqueueRecordCompress(text4, hold: false);
					}
				}
				break;
			case 'n':
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDE()))
				{
					break;
				}
				try
				{
					Directory.CreateDirectory(RecorderService.RecordDir);
					Directory.CreateDirectory(RecorderService.HighlightDir);
					string text5 = SafeClipPath(m.Key);
					if (text5 != null && File.Exists(text5))
					{
						Process.Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ss(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLp() + text5.Replace('/', '\\') + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
					}
					else
					{
						Process.Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ss(), RecorderService.OutputDir);
					}
					break;
				}
				catch (Exception ex5)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLQ() + ex5.GetType().Name);
					break;
				}
			case 'I':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHc())
				{
					WebcamInspect(m);
				}
				break;
			case 'P':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDR())
				{
					try
					{
						Process.Start(new ProcessStartInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLq())
						{
							UseShellExecute = true
						});
						break;
					}
					catch (Exception ex4)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLR() + ex4.GetType().Name);
						break;
					}
				}
				break;
			}
			break;
		case 14:
			switch (action[3])
			{
			case 'F':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDJ())
				{
					RecFinalizeRaw(m.Key);
				}
				break;
			case 'C':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHK())
				{
					WebcamSettings(m);
				}
				break;
			case 'S':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDq())
				{
					WebcamInspectionClose();
					PushAppState();
				}
				break;
			}
			break;
		case 11:
			switch (action[7])
			{
			case 't':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDK())
				{
					RecImpStart(m);
				}
				break;
			case 'l':
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDl()))
				{
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDt())
					{
						_camEdit = null;
						_camEditPath = null;
						PushAppState();
					}
					break;
				}
				try
				{
					_impEstCts?.Cancel();
				}
				catch
				{
				}
				ResetImpPreview(null);
				_impInfo = null;
				_impPath = null;
				_impRange = CompressionExportRange.Full(0.0);
				_impEstKey = null;
				_impEstRough = null;
				_impEstBusy = false;
				PushAppState();
				break;
			case 'O':
			{
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDM()))
				{
					break;
				}
				string text3 = SafeClipPath(m.Key);
				if (text3 != null)
				{
					double item = ProbeMedia(text3).Dur;
					long num = 0L;
					try
					{
						num = new FileInfo(text3).Length;
					}
					catch
					{
					}
					_trimInfo = new TrimInfo(Path.GetFileName(text3), ClipKeyOf(text3), Math.Max(1.0, item), Math.Round((double)num / 1048576.0, (num < 104857600) ? 1 : 0));
					PushAppState();
				}
				break;
			}
			case 'S':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDN())
				{
					RecTrimSave(m);
				}
				break;
			case 'a':
			{
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDP() && int.TryParse(m.Key, out var result6))
				{
					EncQueue.TogglePause(result6);
				}
				break;
			}
			case 'p':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDS())
				{
					WebcamEditApply(m);
				}
				break;
			case 'e':
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDT()))
				{
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDF())
					{
						RecSetDir(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
				}
				else
				{
					WebcamRetry(m.Key);
				}
				break;
			}
			break;
		case 9:
			switch (action[3])
			{
			case 'I':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDk())
				{
					RecImpEstimate(m);
				}
				break;
			case 'T':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHH())
				{
					TgOpen(m.Key);
				}
				break;
			case 'B':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHg())
				{
					RecBufSet(m);
				}
				break;
			case 'D':
			{
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDg()))
				{
					break;
				}
				string text2 = SafeClipPath(m.Key);
				if (text2 != null)
				{
					try
					{
						File.Delete(text2);
					}
					catch (Exception ex3)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLS() + ex3.GetType().Name);
					}
					DeleteThumb(text2);
					WebcamDeleteCompanions(text2);
					_recClipsCache = null;
					PushAppState();
				}
				break;
			}
			case 'H':
			{
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDH()))
				{
					break;
				}
				SetGlobalHotkeysSuspended(suspended: false);
				if (m.Value.ValueKind != JsonValueKind.String)
				{
					break;
				}
				string[] array2 = (m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Split(',');
				if (array2.Length != 2 || !uint.TryParse(array2[0], out var result4) || !uint.TryParse(array2[1], out var result5) || result5 == 0)
				{
					break;
				}
				if (RejectIfHotkeyWithoutCtrlOrAlt(result4, result5))
				{
					PushAppState();
					break;
				}
				if (RejectIfHotkeyDuplicate(result4, result5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()))
				{
					PushAppState();
					break;
				}
				RecPrefs recP2 = RecP;
				recP2.HkMod = result4;
				recP2.HkVk = result5;
				if (!string.IsNullOrWhiteSpace(m.Key))
				{
					recP2.HkText = m.Key;
				}
				SaveRecPrefs();
				WarnIfForeignHotkey(result4, result5);
				PushAppState();
				break;
			}
			}
			break;
		case 12:
			switch (action[6])
			{
			case 'm':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDm())
				{
					_trimInfo = null;
					PushAppState();
				}
				break;
			case 'T':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHi())
				{
					ReplayArmToggle();
				}
				break;
			case 'H':
			{
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHJ()))
				{
					break;
				}
				SetGlobalHotkeysSuspended(suspended: false);
				if (m.Value.ValueKind != JsonValueKind.String)
				{
					break;
				}
				string[] array = (m.ValueString ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Split(',');
				if (array.Length != 2 || !uint.TryParse(array[0], out var result) || !uint.TryParse(array[1], out var result2) || result2 == 0)
				{
					break;
				}
				if (RejectIfHotkeyWithoutCtrlOrAlt(result, result2))
				{
					PushAppState();
					break;
				}
				if (RejectIfHotkeyDuplicate(result, result2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()))
				{
					PushAppState();
					break;
				}
				RecPrefs recP = RecP;
				recP.BufHkMod = result;
				recP.BufHkVk = result2;
				if (!string.IsNullOrWhiteSpace(m.Key))
				{
					recP.BufHkText = m.Key;
				}
				SaveRecPrefs();
				WarnIfForeignHotkey(result, result2);
				PushAppState();
				break;
			}
			case 'C':
			{
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDo() && int.TryParse(m.Key, out var result3))
				{
					EncQueue.Cancel(result3);
				}
				break;
			}
			case 's':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDp())
				{
					EncQueue.ClearFinished();
				}
				break;
			case 'R':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDs())
				{
					WebcamRemove(m.Key);
				}
				break;
			}
			break;
		case 16:
			if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHj())
			{
				try
				{
					BeginInvoke(OpenBufRegionSelectorCore);
					break;
				}
				catch
				{
					break;
				}
			}
			break;
		case 15:
			if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDn())
			{
				RecTrimCompress(m);
			}
			break;
		case 6:
			if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDf())
			{
				OnRecSet(m);
			}
			break;
		}
	}

	private void SyncRecIndicator()
	{
		RecorderService recorder = _recorder;
		if (recorder != null && recorder.State == RecorderService.RecState.Recording && !RecP.HidePill)
		{
			bool flag = RecIndicatorForm.PillAllowed(RecIndicatorForm.QueryNotificationState());
			if (_recPill == null || _recPill.IsDisposed)
			{
				_recPill = new RecIndicatorForm(RecStop);
				if (flag)
				{
					_recPill.ShowPassive();
				}
				else
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLs());
				}
			}
			else if (flag && !_recPill.Visible)
			{
				_recPill.ShowPassive();
			}
			else if (!flag && _recPill.Visible)
			{
				_recPill.Hide();
			}
			TimeSpan timeSpan = TimeSpan.FromSeconds((int)recorder.ElapsedSec);
			_recPill.SetTimer(timeSpan.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKh()));
		}
		else
		{
			RecIndicatorForm recPill = _recPill;
			if (recPill != null && !recPill.IsDisposed)
			{
				_recPill.Close();
				_recPill.Dispose();
				_recPill = null;
			}
		}
	}

	private static long SafeLen(string path)
	{
		try
		{
			return new FileInfo(path).Length;
		}
		catch
		{
			return 0L;
		}
	}

	private static string FmtDur(double sec)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(Math.Max(0.0, sec));
		if (timeSpan.Hours <= 0)
		{
			return timeSpan.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLT());
		}
		return timeSpan.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLt());
	}

	private double ClipDuration(string path)
	{
		return ProbeMedia(path).Dur;
	}

	private (int W, int H) ClipDimensions(string path)
	{
		try
		{
			Match match = Regex.Match(ProbeMedia(path).Meta, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLU());
			if (match.Success && int.TryParse(match.Groups[1].Value, out var result) && int.TryParse(match.Groups[2].Value, out var result2))
			{
				return (W: result, H: result2);
			}
		}
		catch
		{
		}
		return (W: 0, H: 0);
	}

	private (double Dur, string Meta) ProbeMedia(string path)
	{
		ImportAudioPlan audio;
		return ProbeMedia(path, out audio);
	}

	private (double Dur, string Meta) ProbeMedia(string path, out ImportAudioPlan audio)
	{
		audio = ImportAudioPlan.Unreadable;
		try
		{
			string text = _ffmpegStatus?.Path;
			if (string.IsNullOrEmpty(text) || !File.Exists(text) || !File.Exists(path))
			{
				return (Dur: 0.0, Meta: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			using Process process = Process.Start(new ProcessStartInfo(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsI() + path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk())
			{
				UseShellExecute = false,
				RedirectStandardError = true,
				CreateNoWindow = true
			});
			if (process == null)
			{
				return (Dur: 0.0, Meta: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			Task<string> task = process.StandardError.ReadToEndAsync();
			if (!process.WaitForExit(8000))
			{
				try
				{
					process.Kill(entireProcessTree: true);
				}
				catch
				{
				}
				return (Dur: 0.0, Meta: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			string result = task.GetAwaiter().GetResult();
			audio = ImportAudioPlan.Parse(result);
			return ParseFfmpegInfo(result);
		}
		catch
		{
			return (Dur: 0.0, Meta: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	private static (double Dur, string Meta) ParseFfmpegInfo(string err)
	{
		double item = 0.0;
		string item2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		Match match = Regex.Match(err, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgR());
		if (match.Success && int.TryParse(match.Groups[1].Value, out var result) && int.TryParse(match.Groups[2].Value, out var result2) && double.TryParse(match.Groups[3].Value, NumberStyles.Float, invariantCulture, out var result3))
		{
			item = (double)(result * 3600 + result2 * 60) + result3;
		}
		Match match2 = Regex.Match(err, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLu());
		if (match2.Success)
		{
			int num = err.IndexOf('\n', match2.Index);
			string input = ((num < 0) ? err.Substring(match2.Index) : err.Substring(match2.Index, num - match2.Index));
			string value = match2.Groups[1].Value.ToUpperInvariant();
			Match match3 = Regex.Match(input, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLV());
			if (match3.Success)
			{
				Match match4 = Regex.Match(input, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLv());
				if (!match4.Success)
				{
					match4 = Regex.Match(input, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLW());
				}
				double result4;
				int value2 = ((match4.Success && double.TryParse(match4.Groups[1].Value, NumberStyles.Float, invariantCulture, out result4)) ? ((int)Math.Round(result4)) : 0);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 4);
				defaultInterpolatedStringHandler.AppendFormatted(match3.Groups[1].Value);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKz());
				defaultInterpolatedStringHandler.AppendFormatted(match3.Groups[2].Value);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
				defaultInterpolatedStringHandler.AppendFormatted(value2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHc());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				item2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
		}
		return (Dur: item, Meta: item2);
	}

	private void RecPickDir()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
		{
			Description = UiLang.T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLw()),
			UseDescriptionForTitle = true,
			SelectedPath = RecorderService.OutputDir,
			ShowNewFolderButton = true
		};
		if (folderBrowserDialog.ShowDialog(this) == DialogResult.OK)
		{
			RecSetDir(folderBrowserDialog.SelectedPath);
		}
	}

	private void RecSetDir(string dir)
	{
		if (!_replayWebcamSaving)
		{
			ReplayBufferService replay = _replay;
			if (replay == null || !replay.Saving)
			{
				Task camRecStop = _camRecStop;
				if (camRecStop == null || camRecStop.IsCompleted)
				{
					if (_recorder != null && _recorder.State != 0)
					{
						_recStartErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLx();
						PushAppState();
						return;
					}
					if (_encQueue != null && _encQueue.Jobs.Any((EncodeQueueService.Job j) => (uint)j.State <= 2u))
					{
						_recStartErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLY();
						PushAppState();
						return;
					}
					dir = (dir ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
					if (dir.Length > 0)
					{
						try
						{
							Directory.CreateDirectory(dir);
							string path = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGe());
							File.WriteAllText(path, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
							File.Delete(path);
						}
						catch
						{
							_recStartErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLy();
							PushAppState();
							return;
						}
						if (string.Equals(dir.TrimEnd('\\', '/'), RecorderService.DefaultOutputDir.TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase))
						{
							dir = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
						}
					}
					RecPrefs recP = RecP;
					if (!(recP.OutDir == dir))
					{
						recP.OutDir = dir;
						SaveRecPrefs();
						RecorderService.SetOutputDir(dir);
						_recStartErr = null;
						_recClipsCache = null;
						_appWeb?.MapClipHosts();
						PushAppState();
					}
					return;
				}
			}
		}
		_recStartErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLX();
		PushAppState();
	}

	private void RecImpPick()
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = UiLang.T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLZ()),
			Filter = UiLang.Filter(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLz())
		};
		if (openFileDialog.ShowDialog(this) == DialogResult.OK)
		{
			SetImportSource(openFileDialog.FileName);
		}
	}

	private void SetImportSource(string path, CompressionExportRange? selection = null)
	{
		if (!File.Exists(path))
		{
			return;
		}
		FileInfo fileInfo = new FileInfo(path);
		var (num, meta) = ProbeMedia(path, out var audio);
		if ((object)selection != null && !CompressionExportRange.TrySelection(num, selection.Start, selection.Start + selection.Duration, out selection))
		{
			_recStartErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elA();
			PushAppState();
			return;
		}
		_impAudio = audio;
		_impPath = path;
		_impRange = selection ?? CompressionExportRange.Full(num);
		_impDur = _impRange.Duration;
		try
		{
			_impEstCts?.Cancel();
		}
		catch
		{
		}
		_impEstKey = null;
		_impEstRough = null;
		_impEstBusy = false;
		_impEstPoints = null;
		_impEstSwapTo = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		_impCqOf = null;
		ResetImpPreview(null);
		(int W, int H) tuple2 = ClipDimensions(path);
		int item = tuple2.W;
		int item2 = tuple2.H;
		_impInfo = new
		{
			name = fileInfo.Name,
			audioBlocked = audio.Blocked,
			audioNotice = audio.Notice(UiLang.IsEn),
			meta = meta,
			sizeMb = Math.Round((double)fileInfo.Length / 1048576.0, (fileInfo.Length < 104857600) ? 1 : 0),
			durTxt = ((_impDur > 0.0) ? TimeSpan.FromSeconds(_impDur).ToString((_impDur >= 3600.0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLT()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
			rangeKey = _impRange.Key,
			rangeTxt = (_impRange.Selected ? (ImpClock(_impRange.Start) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx() + ImpClock(_impRange.Start + _impDur)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
			selectedFraction = ((_impRange.Selected && num > 0.0) ? (_impDur / num) : 1.0),
			w = item,
			h = item2,
			h264MaxW = 4096
		};
		PushAppState();
	}

	private ImpPlan? BuildImpPlan(JsonElement v)
	{
		if (_impPath == null || v.ValueKind != JsonValueKind.Object)
		{
			return null;
		}
		string text = S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvF());
		string text2 = ResolveEnc(text, allowCpuFallback: true, realtime: false);
		(int W, int H) tuple = ClipDimensions(_impPath);
		int item = tuple.W;
		int item2 = tuple.H;
		int num = ((S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ela()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUu() && item2 > 0) ? ((int)Math.Round((double)item * 720.0 / (double)item2)) : item);
		string text3 = text2;
		if (num > 0)
		{
			text2 = HwEncoder.EnsureWidthSupported(text2, num, _ffmpegStatus?.Encoders ?? Array.Empty<string>());
		}
		bool swapped = text2 != text3;
		bool flag = text2.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VE());
		bool num2 = B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr());
		int num3 = Math.Clamp(I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ekB(), 22), 0, 51);
		string text4 = S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU());
		int num4;
		if (num2)
		{
			num4 = Math.Clamp(flag ? num3 : (num3 + 6), 0, 51);
		}
		else
		{
			int num5 = ((text4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwp()) ? (flag ? 19 : 22) : ((!(text4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwU())) ? (flag ? 22 : 28) : (flag ? 26 : 34)));
			num4 = num5;
		}
		int cqNow = num4;
		string text5 = S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kp(), RecP.Speed);
		List<string> list = new List<string>();
		if (S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ela()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUu())
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elB());
		}
		if (S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ela()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVE())
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elb());
		}
		string vfArg = ((list.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWC() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elC()) && _impAudio.Blocked)
		{
			return null;
		}
		string aud = (B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elC()) ? _impAudio.Arguments : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyn());
		string text6 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), Path.GetFileName(_impPath), text, S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ela()), S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ela()), B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elC()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), text5);
		if (_impRange.Selected)
		{
			text6 = text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + _impRange.Key;
		}
		int[] cqPoints = (flag ? new int[3] { 19, 22, 26 } : new int[3] { 22, 28, 34 });
		return new ImpPlan(text2, vfArg, aud, flag, swapped, text6, cqNow, cqPoints, SpeedEffort(text5), _impRange);
		bool B(string k)
		{
			if (v.TryGetProperty(k, out var value3))
			{
				return value3.ValueKind == JsonValueKind.True;
			}
			return false;
		}
		int I(string k, int dv)
		{
			if (!v.TryGetProperty(k, out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var value2))
			{
				return dv;
			}
			return value2;
		}
		string S(string k, string dv)
		{
			if (!v.TryGetProperty(k, out var value4) || value4.ValueKind != JsonValueKind.String)
			{
				return dv;
			}
			return value4.GetString() ?? dv;
		}
	}

	private void RecImpStart(GamingWebAction m)
	{
		if (_impPath == null)
		{
			return;
		}
		ImpPlan impPlan = BuildImpPlan(m.Value);
		if ((object)impPlan != null)
		{
			string text = S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kp(), RecP.Speed);
			if (text != RecP.Speed)
			{
				RecP.Speed = text;
				SaveRecPrefs();
			}
			string video = impPlan.Venc(impPlan.CqNow);
			string vfArg = impPlan.VfArg;
			string aud = impPlan.Aud;
			string directoryName = Path.GetDirectoryName(_impPath);
			string text2 = ((directoryName != null && string.Equals(directoryName.TrimEnd('\\', '/'), Path.GetFullPath(RecorderService.HighlightDir).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase)) ? RecorderService.HighlightDir : RecorderService.RecordDir);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(_impPath);
			string text3 = (impPlan.Range.Selected ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elD() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elc());
			string text4 = Path.Combine(text2, fileNameWithoutExtension + text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
			int num = 2;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			while (RecorderOutputPathTaken(text4))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 3);
				defaultInterpolatedStringHandler.AppendFormatted(fileNameWithoutExtension);
				defaultInterpolatedStringHandler.AppendFormatted(text3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
				text4 = Path.Combine(text2, defaultInterpolatedStringHandler.ToStringAndClear());
				num++;
			}
			Directory.CreateDirectory(text2);
			string label;
			string device = HwEncoder.FileDeviceArgs(impPlan.Enc, RecP.GpuAccel, out label);
			string args = CompressionExportPlan.Arguments(_impPath, text4, impPlan.Range, device, vfArg, aud, video);
			JsonElement value;
			double estMb = ((m.Value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eld(), out value) && value.ValueKind == JsonValueKind.Number) ? value.GetDouble() : 0.0);
			string estKind = S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			long num2 = 0L;
			try
			{
				num2 = new FileInfo(_impPath).Length;
			}
			catch
			{
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 9);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLb());
			defaultInterpolatedStringHandler.AppendFormatted(impPlan.Enc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLC());
			defaultInterpolatedStringHandler.AppendFormatted(impPlan.CqNow);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIe());
			defaultInterpolatedStringHandler.AppendFormatted(S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DV());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKd());
			defaultInterpolatedStringHandler.AppendFormatted(S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ela()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nQ());
			defaultInterpolatedStringHandler.AppendFormatted(S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ela()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgS());
			defaultInterpolatedStringHandler.AppendFormatted(((double)num2 / 1048576.0).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), invariantCulture));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ele());
			defaultInterpolatedStringHandler.AppendFormatted(_impDur.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ(), invariantCulture));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSO());
			defaultInterpolatedStringHandler.AppendFormatted(label);
			string text5 = defaultInterpolatedStringHandler.ToStringAndClear();
			if (impPlan.Range.Selected)
			{
				text5 = text5 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elF() + impPlan.Range.Key;
			}
			try
			{
				_impEstCts?.Cancel();
			}
			catch
			{
			}
			EncQueue.Enqueue(Path.GetFileName(_impPath) + (impPlan.Range.Selected ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elG() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elf()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elg(), args, text4, _impDur, null, holdWhileGame: false, text5, estMb, estKind, _impPath);
			if (impPlan.Range.Selected)
			{
				_trimInfo = null;
			}
			_impInfo = null;
			_impPath = null;
			_impRange = CompressionExportRange.Full(0.0);
			ResetImpPreview(null);
			PushAppState();
		}
		string S(string k, string dv)
		{
			if (!m.Value.TryGetProperty(k, out var value2) || value2.ValueKind != JsonValueKind.String)
			{
				return dv;
			}
			return value2.GetString() ?? dv;
		}
	}

	private static (int Slice, double Pos, double At)[] ImpScenes(double dur)
	{
		if (dur <= 12.0)
		{
			return new(int, double, double)[2]
			{
				(0, 0.0, dur * 0.38),
				(0, 0.0, dur * 0.62)
			};
		}
		return new(int, double, double)[2]
		{
			(1, Pos(1), 2.0),
			(2, Pos(2), 2.0)
		};
		double Pos(int i)
		{
			return Math.Min((0.15 + (double)i * 0.2333333333333333) * dur, Math.Max(0.0, dur - 3.0));
		}
	}

	private static string ImpClock(double sec)
	{
		return TimeSpan.FromSeconds(Math.Max(0.0, sec)).ToString((sec >= 3600.0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLT());
	}

	private static string ImpPrevUrl(string png)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elh() + Uri.EscapeDataString(Path.GetFileName(png));
	}

	private static Task<int> ImpFrameAsync(string exe, string input, double at, string png)
	{
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(108, 3, invariantCulture);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWO());
		handler.AppendFormatted(at, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTP());
		handler.AppendFormatted(input);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elI());
		handler.AppendFormatted(png);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		return FfmpegRunner.RunAsync(exe, string.Create(invariantCulture, ref handler), 30000);
	}

	private void ResetImpPreview(string? key)
	{
		_impPrevSeq++;
		_impPrevKey = key;
		_impPrevScenes = null;
		_impPrevAfter.Clear();
		_impPrevFailed.Clear();
		_impPrevProbing = false;
		_impPrevBusyCq = -1;
		_impPrevPendingPlan = null;
		try
		{
			if (!Directory.Exists(ImpPrevDir))
			{
				return;
			}
			foreach (string item in Directory.EnumerateFiles(ImpPrevDir))
			{
				try
				{
					File.Delete(item);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private void RecImpPreview(GamingWebAction m)
	{
		if (_impPath == null || _impInfo == null)
		{
			return;
		}
		ImpPlan impPlan = BuildImpPlan(m.Value);
		if ((object)impPlan == null)
		{
			return;
		}
		if (_impPrevKey != impPlan.ProbeKey)
		{
			if (_impEstBusy && _impEstBusyKey == impPlan.ProbeKey)
			{
				_impPrevPendingPlan = impPlan;
				return;
			}
			ResetImpPreview(impPlan.ProbeKey);
		}
		int cqNow = impPlan.CqNow;
		if (_impPrevAfter.ContainsKey(cqNow) || _impPrevFailed.Contains(cqNow) || _impPrevBusyCq == cqNow)
		{
			PushAppState();
		}
		else if (_impPrevProbing || _impPrevBusyCq >= 0)
		{
			_impPrevPendingPlan = impPlan;
		}
		else
		{
			StartImpPreviewCq(impPlan);
		}
	}

	private void StartImpPreviewCq(ImpPlan plan)
	{
		string src = _impPath;
		if (src == null)
		{
			return;
		}
		string exe = _ffmpegStatus?.Path;
		if (exe == null || exe.Length <= 0)
		{
			return;
		}
		int cq = plan.CqNow;
		int seq = _impPrevSeq;
		bool withOrig = _impPrevScenes == null;
		double dur = _impDur;
		_impPrevBusyCq = cq;
		PushAppState();
		Task.Run(async delegate
		{
			(string[]? After, object[]? Scenes) res = (After: null, Scenes: null);
			Stopwatch sw = Stopwatch.StartNew();
			try
			{
				res = await ImpPreviewCqAsync(exe, src, dur, plan, cq, seq, withOrig).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjT() + ex.GetType().Name);
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjt());
			defaultInterpolatedStringHandler.AppendFormatted(cq);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted((res.After == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frB());
			defaultInterpolatedStringHandler.AppendFormatted(sw.Elapsed.TotalSeconds.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), CultureInfo.InvariantCulture));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQN());
			defaultInterpolatedStringHandler.AppendFormatted(plan.Enc);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			try
			{
				if (!base.IsDisposed)
				{
					BeginInvoke(delegate
					{
						if (seq == _impPrevSeq)
						{
							if (_impPrevBusyCq == cq)
							{
								_impPrevBusyCq = -1;
							}
							if (res.After == null)
							{
								_impPrevFailed.Add(cq);
							}
							else
							{
								_impPrevAfter[cq] = res.After;
								if (_impPrevScenes == null)
								{
									_impPrevScenes = res.Scenes;
								}
							}
							RunPendingImpPreview();
							PushAppState();
						}
					});
				}
			}
			catch
			{
			}
		});
	}

	private void RunPendingImpPreview()
	{
		ImpPlan impPrevPendingPlan = _impPrevPendingPlan;
		if ((object)impPrevPendingPlan != null)
		{
			_impPrevPendingPlan = null;
			if (impPrevPendingPlan.ProbeKey == _impPrevKey && !_impPrevAfter.ContainsKey(impPrevPendingPlan.CqNow) && !_impPrevFailed.Contains(impPrevPendingPlan.CqNow))
			{
				StartImpPreviewCq(impPrevPendingPlan);
			}
		}
	}

	private static async Task<(string[]? After, object[]? Scenes)> ImpPreviewCqAsync(string exe, string src, double dur, ImpPlan plan, int cq, int seq, bool withOrig)
	{
		Directory.CreateDirectory(ImpPrevDir);
		_ = CultureInfo.InvariantCulture;
		(int Slice, double Pos, double At)[] scenes = ImpScenes(dur);
		bool whole = dur <= 12.0;
		int sliceSec = (whole ? ((int)Math.Ceiling(dur) + 1) : 3);
		Dictionary<int, string> mp4 = scenes.Select(((int Slice, double Pos, double At) s) => s.Slice).Distinct().ToDictionary((int i) => i, delegate(int i)
		{
			string impPrevDir3 = ImpPrevDir;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(11, 3);
			defaultInterpolatedStringHandler3.AppendFormatted(seq);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuK());
			defaultInterpolatedStringHandler3.AppendFormatted(i);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guk());
			defaultInterpolatedStringHandler3.AppendFormatted(cq);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
			return Path.Combine(impPrevDir3, defaultInterpolatedStringHandler3.ToStringAndClear());
		});
		try
		{
			if ((await Task.WhenAll(mp4.Select(delegate(KeyValuePair<int, string> kv)
			{
				(int, double, double) tuple = scenes.First(((int Slice, double Pos, double At) s) => s.Slice == kv.Key);
				string value = plan.Range.InputArguments(src, whole ? 0.0 : tuple.Item2, sliceSec);
				string ffmpegExe = exe;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(59, 4);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuL());
				defaultInterpolatedStringHandler2.AppendFormatted(value);
				defaultInterpolatedStringHandler2.AppendFormatted(plan.VfArg);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gul());
				defaultInterpolatedStringHandler2.AppendFormatted(plan.Venc(cq));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VK());
				defaultInterpolatedStringHandler2.AppendFormatted(kv.Value);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
				return FfmpegRunner.RunAsync(ffmpegExe, defaultInterpolatedStringHandler2.ToStringAndClear());
			}).ToArray()).ConfigureAwait(continueOnCapturedContext: false)).Any((int c) => c != 0) || mp4.Values.Any((string f) => !File.Exists(f)))
			{
				return (After: null, Scenes: null);
			}
			string[] after = new string[scenes.Length];
			string[] orig = new string[scenes.Length];
			if ((await Task.WhenAll(scenes.Select(async delegate((int Slice, double Pos, double At) sc, int si)
			{
				string[] array = after;
				string impPrevDir = ImpPrevDir;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 3);
				defaultInterpolatedStringHandler.AppendFormatted(seq);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjU());
				defaultInterpolatedStringHandler.AppendFormatted(si);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guk());
				defaultInterpolatedStringHandler.AppendFormatted(cq);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy());
				array[si] = Path.Combine(impPrevDir, defaultInterpolatedStringHandler.ToStringAndClear());
				bool flag = await ImpFrameAsync(exe, mp4[sc.Slice], sc.At, after[si]).ConfigureAwait(continueOnCapturedContext: false) == 0 && File.Exists(after[si]);
				if (withOrig)
				{
					string[] array2 = orig;
					string impPrevDir2 = ImpPrevDir;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
					defaultInterpolatedStringHandler.AppendFormatted(seq);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjU());
					defaultInterpolatedStringHandler.AppendFormatted(si);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gju());
					array2[si] = Path.Combine(impPrevDir2, defaultInterpolatedStringHandler.ToStringAndClear());
					bool flag2 = flag;
					bool flag3 = flag2;
					flag = flag3 & (await ImpFrameAsync(exe, src, plan.Range.At(sc.Pos + sc.At), orig[si]).ConfigureAwait(continueOnCapturedContext: false) == 0 && File.Exists(orig[si]));
				}
				return flag;
			}).ToArray()).ConfigureAwait(continueOnCapturedContext: false)).Any((bool ok) => !ok))
			{
				return (After: null, Scenes: null);
			}
			object[] item = (withOrig ? ((IEnumerable<(int, double, double)>)scenes).Select((Func<(int, double, double), int, object>)(((int Slice, double Pos, double At) sc, int i) => new
			{
				t = ImpClock(plan.Range.At(sc.Pos + sc.At)),
				orig = ImpPrevUrl(orig[i])
			})).ToArray() : null);
			return (After: after.Select(ImpPrevUrl).ToArray(), Scenes: item);
		}
		finally
		{
			foreach (string value2 in mp4.Values)
			{
				try
				{
					File.Delete(value2);
				}
				catch
				{
				}
			}
		}
	}

	private static async Task<(object[] Scenes, Dictionary<int, string[]> After)?> ImpPreviewFromProbeAsync(string exe, string src, double dur, ImpPlan plan, string[,] files, bool[] okSlice, int seq)
	{
		(int Slice, double Pos, double At)[] scenes = ImpScenes(dur);
		if (scenes.Any(((int Slice, double Pos, double At) s) => s.Slice >= okSlice.Length || !okSlice[s.Slice]))
		{
			return null;
		}
		Directory.CreateDirectory(ImpPrevDir);
		int q = plan.CqPoints.Length;
		string[,] after = new string[q, scenes.Length];
		string[] orig = new string[scenes.Length];
		if ((await Task.WhenAll(scenes.Select(async delegate((int Slice, double Pos, double At) sc, int si)
		{
			string[] array = orig;
			string impPrevDir = ImpPrevDir;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
			defaultInterpolatedStringHandler.AppendFormatted(seq);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjU());
			defaultInterpolatedStringHandler.AppendFormatted(si);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gju());
			array[si] = Path.Combine(impPrevDir, defaultInterpolatedStringHandler.ToStringAndClear());
			bool flag = await ImpFrameAsync(exe, src, plan.Range.At(sc.Pos + sc.At), orig[si]).ConfigureAwait(continueOnCapturedContext: false) == 0 && File.Exists(orig[si]);
			for (int j = 0; j < q; j++)
			{
				string[,] array2 = after;
				int num = j;
				string impPrevDir2 = ImpPrevDir;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 3);
				defaultInterpolatedStringHandler.AppendFormatted(seq);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjU());
				defaultInterpolatedStringHandler.AppendFormatted(si);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guk());
				defaultInterpolatedStringHandler.AppendFormatted(plan.CqPoints[j]);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy());
				array2[num, si] = Path.Combine(impPrevDir2, defaultInterpolatedStringHandler.ToStringAndClear());
				bool flag2 = flag;
				bool flag3 = flag2;
				flag = flag3 & (await ImpFrameAsync(exe, files[sc.Slice, j], sc.At, after[j, si]).ConfigureAwait(continueOnCapturedContext: false) == 0 && File.Exists(after[j, si]));
			}
			return flag;
		}).ToArray()).ConfigureAwait(continueOnCapturedContext: false)).Any((bool ok) => !ok))
		{
			return null;
		}
		Dictionary<int, string[]> dictionary = new Dictionary<int, string[]>();
		int qi;
		for (qi = 0; qi < q; qi++)
		{
			dictionary[plan.CqPoints[qi]] = (from si in Enumerable.Range(0, scenes.Length)
				select ImpPrevUrl(after[qi, si])).ToArray();
		}
		return (((IEnumerable<(int, double, double)>)scenes).Select((Func<(int, double, double), int, object>)(((int Slice, double Pos, double At) sc, int i) => new
		{
			t = ImpClock(plan.Range.At(sc.Pos + sc.At)),
			orig = ImpPrevUrl(orig[i])
		})).ToArray(), dictionary);
	}

	private void PostImpEstimate(ImpPlan plan, double[]? mbPoints, int prevSeq, CancellationToken ct)
	{
		double[] mbPoints2 = mbPoints;
		try
		{
			if (base.IsDisposed)
			{
				return;
			}
			BeginInvoke(delegate
			{
				if (!ct.IsCancellationRequested)
				{
					_impEstBusy = false;
					_impEstBusyKey = null;
					if (mbPoints2 != null && mbPoints2.Length != 0 && mbPoints2[0] > 0.0)
					{
						_impEstPoints = ((IEnumerable<int>)plan.CqPoints).Zip((IEnumerable<double>)mbPoints2, (Func<int, double, object>)((int cq, double mb) => new
						{
							cq = cq,
							mb = Math.Round(mb, 1)
						})).ToArray();
						_impEstKey = plan.ProbeKey;
						_impEstRough = null;
					}
					else
					{
						_impEstRough = plan.ProbeKey;
						if (prevSeq == _impPrevSeq)
						{
							_impPrevProbing = false;
							RunPendingImpPreview();
						}
					}
					PushAppState();
				}
			});
		}
		catch
		{
		}
	}

	private void PostImpPreviewFrames(int seq, (object[] Scenes, Dictionary<int, string[]> After)? frames)
	{
		try
		{
			if (base.IsDisposed)
			{
				return;
			}
			BeginInvoke(delegate
			{
				if (seq == _impPrevSeq)
				{
					_impPrevProbing = false;
					if (frames.HasValue)
					{
						(object[], Dictionary<int, string[]>) valueOrDefault = frames.GetValueOrDefault();
						if (_impPrevScenes == null)
						{
							_impPrevScenes = valueOrDefault.Item1;
						}
						foreach (KeyValuePair<int, string[]> item in valueOrDefault.Item2)
						{
							_impPrevAfter[item.Key] = item.Value;
						}
					}
					RunPendingImpPreview();
					PushAppState();
				}
			});
		}
		catch
		{
		}
	}

	private void RecImpEstimate(GamingWebAction m)
	{
		if (_impPath == null || _impInfo == null)
		{
			return;
		}
		ImpPlan impPlan = BuildImpPlan(m.Value);
		if ((object)impPlan == null)
		{
			return;
		}
		ref string impEstSwapTo = ref _impEstSwapTo;
		string text = ((!impPlan.Swapped) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : ((!impPlan.Enc.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVE())) ? ((impPlan.Enc.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Del()) || impPlan.Enc.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eli())) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elj()));
		impEstSwapTo = text;
		_impCqOf = new
		{
			high = impPlan.CqPoints[0],
			balanced = impPlan.CqPoints[1],
			low = impPlan.CqPoints[2],
			manualAdd = ((!impPlan.Cpu) ? 6 : 0)
		};
		if (_impEstKey == impPlan.ProbeKey || _impEstRough == impPlan.ProbeKey)
		{
			PushAppState();
			return;
		}
		try
		{
			_impEstCts?.Cancel();
		}
		catch
		{
		}
		_impEstCts?.Dispose();
		bool flag = _encQueue != null && _encQueue.Jobs.Any((EncodeQueueService.Job j) => (uint)(j.State - 1) <= 1u);
		if (impPlan.Cpu || flag || _impDur < 2.0)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elK() + impPlan.Enc + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + (impPlan.Cpu ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + ((_impDur < 2.0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ell() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			_impEstRough = impPlan.ProbeKey;
			_impEstKey = null;
			_impEstBusy = false;
			if (_impPrevKey != impPlan.ProbeKey)
			{
				ResetImpPreview(impPlan.ProbeKey);
			}
			PushAppState();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elM());
			defaultInterpolatedStringHandler.AppendFormatted(impPlan.Enc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLC());
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL(), impPlan.CqPoints));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elm());
			defaultInterpolatedStringHandler.AppendFormatted(4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			defaultInterpolatedStringHandler.AppendFormatted(3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elN());
			defaultInterpolatedStringHandler.AppendFormatted(_impDur.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ(), CultureInfo.InvariantCulture));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			CancellationTokenSource cancellationTokenSource = (_impEstCts = new CancellationTokenSource());
			_impEstBusy = true;
			_impEstKey = null;
			_impEstRough = null;
			_impEstBusyKey = impPlan.ProbeKey;
			ResetImpPreview(impPlan.ProbeKey);
			_impPrevProbing = true;
			PushAppState();
			_ = EstimateImpSizeAsync(_impPath, _impDur, impPlan, _impPrevSeq, cancellationTokenSource.Token);
		}
	}

	private async Task EstimateImpSizeAsync(string src, double dur, ImpPlan plan, int prevSeq, CancellationToken ct)
	{
		string[,] probeFiles = null;
		bool posted = false;
		bool framesPosted = false;
		Stopwatch swAll = Stopwatch.StartNew();
		try
		{
			string exe = _ffmpegStatus?.Path;
			if (string.IsNullOrEmpty(exe))
			{
				return;
			}
			string text = Path.Combine(Path.GetTempPath(), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuX());
			Directory.CreateDirectory(text);
			bool whole = dur <= 12.0;
			int i = (whole ? 1 : 4);
			int sliceSec = (whole ? ((int)Math.Ceiling(dur) + 1) : 3);
			int q = plan.CqPoints.Length;
			string[,] files = new string[i, q];
			probeFiles = files;
			Task<int>[] array = new Task<int>[i];
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			for (int j = 0; j < i; j++)
			{
				double num = ((i > 1) ? (0.15 + (double)j * (0.7 / (double)(i - 1))) : 0.0);
				double num2 = (whole ? 0.0 : Math.Min(num * dur, Math.Max(0.0, dur - (double)sliceSec)));
				string value = plan.Range.InputArguments(src, whole ? 0.0 : num2, sliceSec);
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuL());
				handler.AppendFormatted(value);
				stringBuilder3.Append(ref handler);
				for (int k = 0; k < q; k++)
				{
					int num3 = j;
					int num4 = k;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuX());
					defaultInterpolatedStringHandler.AppendFormatted(j);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb());
					defaultInterpolatedStringHandler.AppendFormatted(k);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
					files[num3, num4] = Path.Combine(text, defaultInterpolatedStringHandler.ToStringAndClear());
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(15, 4, stringBuilder2);
					handler.AppendFormatted(plan.VfArg);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsu());
					handler.AppendFormatted(plan.Aud);
					handler.AppendFormatted(plan.Venc(plan.CqPoints[k]));
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VK());
					handler.AppendFormatted(files[j, k]);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA());
					stringBuilder4.Append(ref handler);
				}
				array[j] = FfmpegRunner.RunAsync(exe, stringBuilder.ToString(), 120000, null, ct);
			}
			int[] array2 = await Task.WhenAll(array).ConfigureAwait(continueOnCapturedContext: false);
			if (ct.IsCancellationRequested)
			{
				return;
			}
			long[] array3 = new long[q];
			int num5 = 0;
			bool[] array4 = new bool[i];
			for (int l = 0; l < i; l++)
			{
				if (array2[l] != 0)
				{
					continue;
				}
				bool flag = true;
				for (int m = 0; m < q; m++)
				{
					if (!File.Exists(files[l, m]))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					for (int n = 0; n < q; n++)
					{
						array3[n] += new FileInfo(files[l, n]).Length;
					}
					array4[l] = true;
					num5++;
				}
			}
			if (num5 == 0)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gux());
				return;
			}
			double[] array5 = new double[q];
			for (int num6 = 0; num6 < q; num6++)
			{
				array5[num6] = (whole ? ((double)array3[num6]) : ((double)array3[num6] / (double)(num5 * sliceSec) * dur / 1.035)) / 1048576.0;
			}
			CultureInfo estInv = CultureInfo.InvariantCulture;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuY());
			defaultInterpolatedStringHandler.AppendFormatted(swAll.Elapsed.TotalSeconds.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), estInv));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSO());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elm());
			defaultInterpolatedStringHandler.AppendFormatted(num5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(i);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), plan.CqPoints.Zip(array5, delegate(int c, double mb)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(5, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuM());
				defaultInterpolatedStringHandler2.AppendFormatted(c);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz());
				defaultInterpolatedStringHandler2.AppendFormatted(mb.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), estInv));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUd());
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			})));
			posted = true;
			PostImpEstimate(plan, array5, prevSeq, ct);
			Stopwatch swPrev = Stopwatch.StartNew();
			(object[], Dictionary<int, string[]>)? frames = await ImpPreviewFromProbeAsync(exe, src, dur, plan, files, array4, prevSeq).ConfigureAwait(continueOnCapturedContext: false);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guy());
			defaultInterpolatedStringHandler.AppendFormatted((!frames.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frB());
			defaultInterpolatedStringHandler.AppendFormatted(swPrev.Elapsed.TotalSeconds.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), estInv));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			framesPosted = true;
			if (!ct.IsCancellationRequested)
			{
				PostImpPreviewFrames(prevSeq, frames);
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuZ() + ex.GetType().Name);
		}
		finally
		{
			if (probeFiles != null)
			{
				string[,] array6 = probeFiles;
				foreach (string text2 in array6)
				{
					try
					{
						if (text2 != null)
						{
							File.Delete(text2);
						}
					}
					catch
					{
					}
				}
			}
			if (!ct.IsCancellationRequested)
			{
				if (!posted)
				{
					PostImpEstimate(plan, null, prevSeq, ct);
				}
				else if (!framesPosted)
				{
					PostImpPreviewFrames(prevSeq, null);
				}
			}
		}
	}

	private void AutoFinalizeRawLeftovers()
	{
		if (_rawAutoDone)
		{
			return;
		}
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
		if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
		{
			return;
		}
		_rawAutoDone = true;
		HashSet<string> tried = new HashSet<string>(RecP.RawAutoTried);
		Task.Run(delegate
		{
			List<(string Name, string Tag)> todo = new List<(string, string)>();
			try
			{
				FileInfo[] array = (Directory.Exists(RecorderService.RecordDir) ? new DirectoryInfo(RecorderService.RecordDir).GetFiles(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gum()) : Array.Empty<FileInfo>());
				foreach (FileInfo fileInfo in array)
				{
					if (fileInfo.Length >= 1000000 && !(DateTime.UtcNow - fileInfo.LastWriteTimeUtc < TimeSpan.FromMinutes(10.0)))
					{
						string text = fileInfo.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + fileInfo.Length;
						if (!tried.Contains(text))
						{
							string fullName = fileInfo.FullName;
							string path = fullName.Substring(0, fullName.Length - 8) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV();
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
							if (File.Exists(path))
							{
								double item = ProbeMedia(fileInfo.FullName).Dur;
								double item2 = ProbeMedia(path).Dur;
								if (item2 > 0.0 && (item <= 0.0 || item2 >= item * 0.95))
								{
									todo.Add((null, text));
									continue;
								}
								try
								{
									File.Delete(path);
									defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 3);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuN());
									defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(path));
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gun());
									defaultInterpolatedStringHandler.AppendFormatted(item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHs());
									defaultInterpolatedStringHandler.AppendFormatted(item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHF());
									LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
								}
								catch
								{
									todo.Add((null, text));
									continue;
								}
							}
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuO());
							defaultInterpolatedStringHandler.AppendFormatted(fileInfo.Name);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
							defaultInterpolatedStringHandler.AppendFormatted(fileInfo.Length / 1048576);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQA());
							LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
							todo.Add((fileInfo.Name, text));
						}
					}
				}
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guo() + ex.GetType().Name);
			}
			if (todo.Count == 0)
			{
				return;
			}
			try
			{
				if (!base.IsDisposed)
				{
					BeginInvoke(delegate
					{
						if (_recorder == null || _recorder.State == RecorderService.RecState.Idle)
						{
							RecPrefs recP = RecP;
							foreach (var (text2, item3) in todo)
							{
								if (!recP.RawAutoTried.Contains(item3))
								{
									recP.RawAutoTried.Add(item3);
								}
								if (text2 != null)
								{
									RecFinalizeRaw(Path.Combine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sr(), text2));
								}
							}
							if (recP.RawAutoTried.Count > 200)
							{
								recP.RawAutoTried.RemoveRange(0, recP.RawAutoTried.Count - 200);
							}
							SaveRecPrefs();
						}
					});
				}
			}
			catch
			{
			}
		});
	}

	private void RecFinalizeRaw(string? key)
	{
		string src = SafeClipPath(key);
		if (src != null && src.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeJ(), StringComparison.OrdinalIgnoreCase) && !EncQueue.Jobs.Any((EncodeQueueService.Job job) => (uint)job.State <= 2u && string.Equals(job.DeleteOnDone, src, StringComparison.OrdinalIgnoreCase)))
		{
			string text = src;
			string outPath = text.Substring(0, text.Length - 8) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV();
			int num = 2;
			while (RecorderOutputPathTaken(outPath))
			{
				text = src;
				outPath = text.Substring(0, text.Length - 8) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb() + num + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV();
				num++;
			}
			long rawBytes;
			try
			{
				rawBytes = new FileInfo(src).Length;
			}
			catch
			{
				return;
			}
			double item = ProbeMedia(src).Dur;
			string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vf();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VH());
			defaultInterpolatedStringHandler.AppendFormatted(src);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHE());
			defaultInterpolatedStringHandler.AppendFormatted(outPath);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			string args = text2 + defaultInterpolatedStringHandler.ToStringAndClear();
			EncQueue.Enqueue(Path.GetFileName(outPath), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ded(), args, outPath, item, src, holdWhileGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), src, null, null, () => RecorderService.FinalizedCopyComplete(new string[1] { src }, outPath, rawBytes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuP()));
			PushAppState();
		}
	}

	private bool RecorderOutputPathTaken(string path)
	{
		if (!File.Exists(path))
		{
			return EncQueue.Jobs.Any((EncodeQueueService.Job job) => (uint)job.State <= 2u && string.Equals(job.OutPath, path, StringComparison.OrdinalIgnoreCase));
		}
		return true;
	}

	private bool TryTrimSelection(GamingWebAction m, out string src, out CompressionExportRange range)
	{
		src = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		range = CompressionExportRange.Full(0.0);
		string text = SafeClipPath(m.Key);
		if (text == null || m.Value.ValueKind != JsonValueKind.Object || !m.Value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeC(), out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetDouble(out var value2) || !m.Value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddz(), out var value3) || value3.ValueKind != JsonValueKind.Number || !value3.TryGetDouble(out var value4))
		{
			return false;
		}
		if (!CompressionExportRange.TrySelection(ClipDuration(text), value2, value4, out range))
		{
			_recStartErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elA();
			PushAppState();
			return false;
		}
		src = text;
		return true;
	}

	private void RecTrimCompress(GamingWebAction m)
	{
		if (TryTrimSelection(m, out var src, out var range))
		{
			SetImportSource(src, range);
		}
	}

	private void RecTrimSave(GamingWebAction m)
	{
		if (TryTrimSelection(m, out var src, out var range))
		{
			double start = range.Start;
			double num = range.Start + range.Duration;
			string path = Path.GetDirectoryName(src) ?? RecorderService.RecordDir;
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(src);
			string text = Path.Combine(path, fileNameWithoutExtension + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eln());
			int num2 = 2;
			while (RecorderOutputPathTaken(text))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
				defaultInterpolatedStringHandler.AppendFormatted(fileNameWithoutExtension);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elO());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
				text = Path.Combine(path, defaultInterpolatedStringHandler.ToStringAndClear());
				num2++;
			}
			var (list, temps, detail) = TrimPlanner.Plan(_ffmpegStatus?.Path ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), src, start, num, text, RecorderService.RecordDir);
			EncQueue.Enqueue(Path.GetFileName(src) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ded(), list[list.Count - 1].Args, text, num - start, null, holdWhileGame: false, srcPath: src, detail: detail, estMb: 0.0, estKind: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), steps: (list.Count > 1) ? list : null, temps: temps);
			_trimInfo = null;
			PushAppState();
		}
	}

	private void RearmRecHookIfDue()
	{
		if (_recHook == null)
		{
			return;
		}
		bool flag = _recHook.Rearm();
		if (Environment.TickCount64 - _recHookRearmAt >= 30000)
		{
			_recHookRearmAt = Environment.TickCount64;
			_recHotkeys?.Sync();
			if (flag)
			{
				_recRearmFailLogged = false;
			}
			else if (!_recRearmFailLogged)
			{
				_recRearmFailLogged = true;
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elP());
			}
		}
	}

	private void EnsureRecHook()
	{
		if (_recHook != null)
		{
			return;
		}
		(string, Func<(uint, uint)>, Action<uint>)[] array = new(string, Func<(uint, uint)>, Action<uint>)[3]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLE(), () => (RecP.HkMod, RecP.HkVk), RecordHotkey),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elp(), () => ((uint, uint))HotkeyRules.Effective(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA(), true, RecP.BufHkMod, RecP.BufHkVk), delegate
			{
				ReplaySave();
			}),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLs(), () => (_settings.Settings.ScreenshotHotkeyMod, _settings.Settings.ScreenshotHotkeyVk), delegate
			{
				TakeScreenshot();
			})
		};
		_recHook = new RecHotkeyHook(this, Array.ConvertAll(array, ((string Name, Func<(uint Mod, uint Vk)> Get, Action<uint> Act) x) => new RecHotkeyHook.Binding(x.Get, delegate(uint keyMs)
		{
			Fire(x.Name, keyMs, x.Act);
		})));
		_recHotkeys = new HotkeyRegistrar(Array.ConvertAll(array, ((string Name, Func<(uint Mod, uint Vk)> Get, Action<uint> Act) x) => new HotkeyRegistrar.Slot(x.Name, x.Get, delegate
		{
			Fire(x.Name, HotkeyRegistrar.MessageTime(), x.Act);
		})));
		void Fire(string what, uint keyMs, Action<uint> a)
		{
			try
			{
				if (!base.IsDisposed && !HotkeyRules.IsTwin(keyMs, _recHkLastKey.TryGetValue(what, out var value) ? new uint?(value) : null))
				{
					_recHkLastKey[what] = keyMs;
					BeginInvoke(delegate
					{
						if (_hkCaptureActive)
						{
							LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gup() + what + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuQ());
						}
						else
						{
							int num = HotkeyRules.Since(keyMs, (uint)Environment.TickCount);
							string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gup();
							string text2 = what;
							string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guq();
							string text4;
							if (num < 250)
							{
								text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
							}
							else
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
								defaultInterpolatedStringHandler.AppendFormatted(num);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuR());
								text4 = defaultInterpolatedStringHandler.ToStringAndClear();
							}
							LogService.Info(text + text2 + text3 + text4);
							a(keyMs);
						}
					});
				}
			}
			catch
			{
			}
		}
	}

	internal static (uint Mod, uint Vk) RecordHotkeyOf(string? prefsJson)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(prefsJson))
			{
				RecPrefs recPrefs = JsonSerializer.Deserialize<RecPrefs>(prefsJson);
				if (recPrefs != null)
				{
					return (Mod: recPrefs.HkMod, Vk: recPrefs.HkVk);
				}
			}
		}
		catch
		{
		}
		RecPrefs recPrefs2 = new RecPrefs();
		return (Mod: recPrefs2.HkMod, Vk: recPrefs2.HkVk);
	}

	internal static string? RecorderOutDirOf(string? prefsJson)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(prefsJson))
			{
				RecPrefs recPrefs = JsonSerializer.Deserialize<RecPrefs>(prefsJson);
				if (recPrefs != null && !string.IsNullOrWhiteSpace(recPrefs.OutDir))
				{
					return recPrefs.OutDir;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	internal TrayRecResult ToggleRecordingFromTray()
	{
		RecorderService.RecState? recState = _recorder?.State;
		if (recState.GetValueOrDefault() == RecorderService.RecState.Recording)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elQ());
			RecStop();
			return TrayRecResult.Stopped;
		}
		if (_recorder != null && recState != RecorderService.RecState.Idle)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elq());
			defaultInterpolatedStringHandler.AppendFormatted(recState);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return TrayRecResult.Busy;
		}
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
		if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elR());
			_recStartAfterProbeUtc = DateTime.UtcNow;
			EnsureFfmpegProbe();
			return TrayRecResult.Pending;
		}
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elr());
		RecStart();
		_recHkStartKey = null;
		string recStartErr = _recStartErr;
		if (recStartErr != null)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elS() + recStartErr);
			return TrayRecResult.Refused;
		}
		return TrayRecResult.Started;
	}

	private void RecordHotkey(uint keyMs)
	{
		RecorderService.RecState? recState = _recorder?.State;
		if (recState.GetValueOrDefault() == RecorderService.RecState.Recording)
		{
			if (HotkeyRules.StopTooSoon(keyMs, _recHkStartKey))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(141, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.els());
				defaultInterpolatedStringHandler.AppendFormatted(HotkeyRules.Since(_recHkStartKey.Value, keyMs));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elT());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elt());
				defaultInterpolatedStringHandler.AppendFormatted(2000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elU());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			else
			{
				RecStop();
			}
			return;
		}
		if (_recorder != null && recState != RecorderService.RecState.Idle)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(49, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elu());
			defaultInterpolatedStringHandler2.AppendFormatted(recState);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
			return;
		}
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
		if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
		{
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elV();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(34, 2);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elv());
			defaultInterpolatedStringHandler3.AppendFormatted(_ffmpegProbing);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elW());
			defaultInterpolatedStringHandler3.AppendFormatted(_ffmpegStatus?.Found);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elw());
			LogService.Warn(text + defaultInterpolatedStringHandler3.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elX());
			_recStartAfterProbeUtc = DateTime.UtcNow;
			EnsureFfmpegProbe();
		}
		else
		{
			RecStart();
			string recStartErr = _recStartErr;
			if (recStartErr != null)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elx() + recStartErr);
			}
			RecorderService recorder = _recorder;
			_recHkStartKey = ((recorder != null && recorder.State == RecorderService.RecState.Recording) ? new uint?(keyMs) : null);
		}
	}

	private static string RangeSinceUtc(string range)
	{
		return PerfHistoryService.RangeSinceUtc(range);
	}

	private Task LoadReportAsync(bool force = false)
	{
		if (_repLoading || (_repLoaded && !force))
		{
			return Task.CompletedTask;
		}
		_repLoading = true;
		_repLoaded = true;
		string since = RangeSinceUtc(_repRange);
		PushReportLocal(since);
		_ = FetchReportListAsync(since);
		_repLoading = false;
		return Task.CompletedTask;
	}

	private void PushReportLocal(string since)
	{
		List<PerfSessionDto> list = (from x in _perfHistory.GetSessionsSince(since)
			where x.AvgFps > 0.0
			select x).ToList();
		list.Reverse();
		_repScope = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE();
		_repLocalOnly = true;
		SetAppSessions(list.Select((PerfSessionDto x) => SessionCard(x.GameName, x.StartedAt, x.DurationSeconds, x.AvgFps, x.Low1Fps, x.Low01Fps, x.AvgFrameMs, x.P99FrameMs, x.StutterCount, string.Empty)).ToArray(), _repDevicesKnown, localOnly: true);
	}

	private async Task FetchReportListAsync(string since)
	{
		SessionListResponse list = await _sessionUpload.ListAsync(since).ConfigureAwait(continueOnCapturedContext: false);
		if (base.IsDisposed || !base.IsHandleCreated)
		{
			return;
		}
		try
		{
			BeginInvoke(delegate
			{
				if (string.Equals(since, RangeSinceUtc(_repRange), StringComparison.Ordinal))
				{
					List<SessionRowDto> list2 = list?.Sessions;
					if (list2 == null || list2.Count <= 0)
					{
						PushReportLocal(since);
					}
					else
					{
						object[] array = ((IEnumerable<SessionDeviceDto>)(list.Devices ?? new List<SessionDeviceDto>())).Select((Func<SessionDeviceDto, object>)((SessionDeviceDto d) => new
						{
							id = d.DeviceId.ToString(CultureInfo.InvariantCulture),
							name = d.Name,
							self = d.IsSelf,
							reports = d.Reports
						})).ToArray();
						if (_repScope != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE())
						{
							List<SessionDeviceDto> devices = list.Devices;
							if (devices == null || !devices.Any((SessionDeviceDto d) => d.DeviceId.ToString(CultureInfo.InvariantCulture) == _repScope))
							{
								_repScope = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE();
							}
						}
						_repLocalOnly = false;
						_repDevicesKnown = array;
						SetAppSessions(list2.Select((SessionRowDto r) => SessionCard(r.GameName, r.StartedAt, r.DurationSeconds, r.AvgFps, r.Low1Fps, r.Low01Fps, r.AvgFrameMs, r.P99FrameMs, r.StutterCount, r.DeviceId.ToString(CultureInfo.InvariantCulture))).ToArray(), array, localOnly: false);
					}
				}
			});
		}
		catch (InvalidOperationException)
		{
		}
	}

	private object SessionCard(string game, string startedAt, int durationSeconds, double avg, double low1, double low01, double avgMs, double p99, int stutter, string deviceId)
	{
		return new
		{
			game = game,
			dateFa = FaDate(startedAt),
			dur = FaDur(durationSeconds),
			durSec = durationSeconds,
			daysAgo = 0,
			avg = (int)Math.Round(avg),
			low1 = (int)Math.Round(low1),
			low01 = (int)Math.Round(low01),
			avgMs = avgMs.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo()),
			p99 = p99.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo()),
			stutter = stutter,
			dev = deviceId
		};
	}

	private async void OnClearReports()
	{
		if (await WebConfirmAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gvn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))
		{
			_perfHistory.Clear();
			_repLoaded = false;
			_ = LoadReportAsync(force: true);
			_tpLoaded = false;
			_ = LoadTimeplayAsync(force: true);
		}
	}

	internal void PushRgbAudio(RgbAudio a)
	{
		if (!base.IsDisposed && _appWeb != null && base.Visible && base.WindowState != FormWindowState.Minimized)
		{
			_appWeb.PostAudio(a.Level, a.Bass, a.Mid, a.Treble, a.Beat);
		}
	}

	internal void OnRgbStateChanged()
	{
		if (!base.IsDisposed && _appWeb != null)
		{
			PushAppState();
		}
	}

	private RgbWebStateDto BuildRgbWebState()
	{
		try
		{
			RgbCoordinator rgbHub = RgbHub;
			if (rgbHub != null)
			{
				RgbWebStateDto rgbWebStateDto = rgbHub.BuildWebState();
				rgbWebStateDto.Lcd = Lcd.View();
				rgbWebStateDto.Lcd.Sys = LcdSysView();
				rgbWebStateDto.TlLcd = TlLcdBridge.Shared?.View();
				return rgbWebStateDto;
			}
		}
		catch (Exception ex)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMb() + ex.GetType().Name);
		}
		return RgbWebState.Build(new RgbWebInputs(RgbSceneBuilder.SceneOf(_settings.Settings.Rgb), 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp(), null, Array.Empty<RgbAmdDeviceView>(), AmdScanning: false, AmdScanned: true, InGame: false, _settings.Settings.Rgb?.RamConsent ?? false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExK(), FirstContactPending: false, 0, ConflictBlock: false, BlockUnsupported: false, PauseInGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl()));
	}

	private void FanWebAction(GamingWebAction m)
	{
		try
		{
			if (_fanHub == null)
			{
				return;
			}
			_fanHub.SetSmartProfile(BuildSmartFanProfile());
			string text = "";
			try
			{
				text = ((m.Action != "fanCmd") ? "" : m.Value.GetRawText());
			}
			catch
			{
				text = "";
			}
			if (m.Action == "fanCmd")
			{
				string text2 = m.Key ?? "";
				if (text2 == "scan")
				{
					_fanHub.Load();
					_fanHub.Open();
				}
				_appWeb?.PushFan(_fanHub.Cmd(text2, text));
			}
			else if (m.Action == "fanLive")
			{
				_fanHub.RefreshLive();
				PushFanStateFromWorker(m.Action);
			}
			else
			{
				PushFanStateFromWorker(m.Action);
			}
		}
		catch (Exception ex)
		{
			LogService.Warn("fanhub: web action '" + m.Action + "' failed: " + ex.GetType().Name + " " + ex.Message);
		}
	}

	// The first Open() performs the full fan scan (~3 s of LibreHardwareMonitor
	// hardware open/update on this machine). Web actions arrive on the UI thread
	// (WebView2 WebMessageReceived), so the lazy scan must not run there: run it
	// on a worker thread and marshal the state push back onto the form's UI
	// thread. The tab keeps its placeholder until the push lands; its 4 s fanOpen
	// retry and 2.5 s fanLive cycle drive delivery. The in-flight flag keeps
	// overlapping fanOpen/fanLive calls from piling up duplicate work while the
	// first scan runs — scan serialization itself stays inside FanControlHub
	// (_gate + _scanned), and fanCmd (state mutation) keeps its synchronous
	// behavior untouched.
	private void PushFanStateFromWorker(string origin)
	{
		if (Interlocked.CompareExchange(ref _fanPushInFlight, 1, 0) != 0)
		{
			return;
		}
		FanControlHub hub = _fanHub;
		hub.SetSmartProfile(BuildSmartFanProfile());
		Task.Run(delegate
		{
			string json;
			try
			{
				json = hub.Open();
			}
			catch (Exception ex)
			{
				Interlocked.Exchange(ref _fanPushInFlight, 0);
				LogService.Warn("fanhub: background open failed (" + origin + "): " + ex.GetType().Name + " " + ex.Message);
				return;
			}
			try
			{
				if (IsHandleCreated && !IsDisposed)
				{
					BeginInvoke(delegate
					{
						try
						{
							_appWeb?.PushFan(json);
						}
						catch
						{
						}
						finally
						{
							Interlocked.Exchange(ref _fanPushInFlight, 0);
						}
					});
					return;
				}
			}
			catch (Exception)
			{
			}
			// marshal not available (shutting down): drop the push; the next
			// fanOpen retry or fanLive tick re-requests state on the UI thread
			Interlocked.Exchange(ref _fanPushInFlight, 0);
		});
	}

	private void FlWebAction(GamingWebAction m)
	{
		try
		{
			if (_flHub == null)
			{
				return;
			}
			string raw = "";
			try
			{
				raw = ((m.Action != "flCmd") ? "" : m.Value.GetRawText());
			}
			catch
			{
				raw = "";
			}
			if (m.Action == "flCmd" && (m.Key ?? "") == "pick")
			{
				using OpenFileDialog dlg = new OpenFileDialog
				{
					Title = "انتخاب فایل اجرایی بازی",
					Filter = "برنامه‌های اجرایی (*.exe)|*.exe|همه فایل‌ها (*.*)|*.*",
					CheckFileExists = true
				};
				if (dlg.ShowDialog(this) == DialogResult.OK)
				{
					string fp = dlg.FileName.Replace("\\", "\\\\");
					_appWeb?.PushFrameLock(_flHub.Cmd("addPath", "{\"path\":\"" + fp + "\"}"));
					return;
				}
				_appWeb?.PushFrameLock(_flHub.Open());
				return;
			}
			if (m.Action == "flCmd")
			{
				_appWeb?.PushFrameLock(_flHub.Cmd(m.Key ?? "", raw));
			}
			else
			{
				_appWeb?.PushFrameLock(_flHub.Open());
			}
		}
		catch (Exception ex)
		{
			LogService.Warn("flhub: web action '" + m.Action + "' failed: " + ex.GetType().Name + " " + ex.Message);
		}
	}

	private void OnRgbWebAction(GamingWebAction m)
	{
		RgbCoordinator rgbHub = RgbHub;
		if (rgbHub == null)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMc() + m.Action + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMD());
			return;
		}
		string action = m.Action;
		if (action == null)
		{
			return;
		}
		switch (action.Length)
		{
		case 8:
			switch (action[3])
			{
			case 'T':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecz())
				{
					OnTlLcdAction(m, media: false);
				}
				break;
			case 'B':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecX())
				{
					rgbHub.SetConflictBlock(m.ValueBool);
				}
				break;
			}
			break;
		case 12:
			switch (action[3])
			{
			case 'T':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDA())
				{
					OnTlLcdAction(m, media: true);
				}
				break;
			case 'P':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecx())
				{
					rgbHub.SetPauseInGame(m.ValueBool);
				}
				break;
			}
			break;
		case 6:
			switch (action[3])
			{
			case 'S':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ect())
				{
					string reason;
					switch (RgbEditFlow.Apply(rgbHub, m.Value, out reason))
					{
					case RgbEditOutcome.Denied:
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMd());
						break;
					case RgbEditOutcome.Rejected:
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eME() + reason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						break;
					}
				}
				break;
			case 'L':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHk())
				{
					OnRgbLcd(m);
				}
				break;
			}
			break;
		case 9:
			switch (action[3])
			{
			case 'R':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecU())
				{
					rgbHub.RequestRescan();
				}
				break;
			case 'L':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecZ())
				{
					OnRgbLcdSys(m);
				}
				break;
			}
			break;
		case 10:
			switch (action[3])
			{
			case 'O':
				if (action == "rgbOffExit")
				{
					rgbHub.SetOffOnExit(m.ValueBool);
				}
				break;
			case 'R':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecV())
				{
					rgbHub.RequestRecovery();
				}
				break;
			case 'L':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecy())
				{
					OnRgbLcdSend(m);
				}
				break;
			}
			break;
		case 11:
			switch (action[6])
			{
			case 'f':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecv())
				{
					int? valueInt = m.ValueInt;
					if (valueInt.HasValue)
					{
						int valueOrDefault = valueInt.GetValueOrDefault();
						rgbHub.CloseConflict(valueOrDefault);
					}
				}
				break;
			case 'R':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecW())
				{
					rgbHub.SetRamRoute(m.ValueString);
				}
				break;
			case 'O':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecw())
				{
					if (m.ValueBool)
					{
						_ = RgbRamOptInAsync(rgbHub);
					}
					else
					{
						rgbHub.SetRamConsent(on: false);
					}
				}
				break;
			}
			break;
		case 13:
			if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecu())
			{
				rgbHub.RequestUsbRecovery();
			}
			break;
		case 17:
			if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ecY())
			{
				rgbHub.SetSapphireSource(m.ValueString);
			}
			break;
		case 7:
		case 14:
		case 15:
		case 16:
			break;
		}
	}

	private void OnRgbLcd(GamingWebAction m)
	{
		if (m.Value.ValueKind != JsonValueKind.Object)
		{
			return;
		}
		string text = LcdStr(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMe());
		bool flag = Lcd.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE();
		if (flag)
		{
			flag = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mh()) ? true : false);
		}
		if (flag)
		{
			_ = Lcd.ActAsync(text, null, 0, 0);
		}
		else if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp())
		{
			_ = Lcd.InfoAsync();
		}
		else if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS())
		{
			int num = LcdInt(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lk());
			if (num == 0 || num == 1)
			{
				_ = Lcd.StandbyAsync(num == 1);
			}
		}
		else if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())
		{
			int num2 = LcdInt(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lk());
			if (num2 == 0 || num2 == 1)
			{
				if (num2 == 0)
				{
					RgbLcdSysFeeder.Shared?.Silence();
				}
				_ = SetLcdPowerAsync(num2 == 1);
			}
		}
		else if ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg()) ? true : false)) && !Lcd.PowerSuspended)
		{
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()) ? true : false))
			{
				LcdSysOff();
			}
			_ = Lcd.ActAsync(text, LcdStr(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMF()), LcdInt(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ng()), LcdInt(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lk()));
		}
	}

	private void OnRgbLcdSend(GamingWebAction m)
	{
		if (m.Value.ValueKind == JsonValueKind.Object && !Lcd.PowerSuspended)
		{
			byte[] data;
			try
			{
				data = Convert.FromBase64String(LcdStr(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ot()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			catch (FormatException)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMf());
				return;
			}
			bool flag = Lcd.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE();
			bool flag2 = flag;
			if (flag2)
			{
				string text = LcdStr(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMF());
				flag2 = (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK()) && (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()) || 1 == 0)) || !ConfirmHydroShift2Upload(LcdStr(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMF()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk());
			}
			if (!flag2)
			{
				LcdSysOff();
				_ = Lcd.SendAsync(LcdStr(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMF()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), LcdStr(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw()), data, LcdStr(m.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DfE()), flag);
			}
		}
	}

	private void OnRgbLcdSys(GamingWebAction m)
	{
		if (m.Value.ValueKind != JsonValueKind.Object)
		{
			return;
		}
		JsonElement value = m.Value;
		JsonElement value2;
		bool flag = value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv(), out value2) && value2.ValueKind == JsonValueKind.True;
		if (flag && Lcd.PowerSuspended)
		{
			return;
		}
		JsonElement value3;
		List<string> items = ((value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMG(), out value3) && value3.ValueKind == JsonValueKind.Array) ? value3.EnumerateArray().Select(delegate(JsonElement x)
		{
			JsonElement jsonElement = x;
			string text;
			if (jsonElement.ValueKind == JsonValueKind.String)
			{
				jsonElement = x;
				text = jsonElement.GetString();
				if (text == null)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
			}
			else
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			return text;
		}).Take(8)
			.ToList() : null);
		RgbLcdSysSettings s = new RgbLcdSysSettings
		{
			On = flag,
			Theme = LcdInt(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCy()),
			Count = LcdInt(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kc()),
			Items = items
		};
		RgbLcdSysSettings lcdSys = ((Lcd.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm()) ? RgbLcdSysCatalog.CleanLc3(s) : RgbLcdSysCatalog.Clean(s));
		AgentSettings settings = _settings.Settings;
		(settings.Rgb ?? (settings.Rgb = new RgbSettings())).LcdSys = lcdSys;
		_settings.Save();
		RgbLcdSysFeeder.Shared?.Poke();
	}

	private void LcdSysOff()
	{
		RgbLcdSysFeeder.Shared?.Silence();
		RgbLcdSysSettings rgbLcdSysSettings = _settings.Settings.Rgb?.LcdSys;
		if (rgbLcdSysSettings != null && rgbLcdSysSettings.On)
		{
			rgbLcdSysSettings.On = false;
			_settings.Save();
		}
	}

	private async Task SetLcdPowerAsync(bool on)
	{
		bool flag = Lcd.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE();
		if (!flag || ConfirmHydroShift2Power(on))
		{
			RgbLcdBridge lcd = Lcd;
			bool on2 = on;
			RgbSettings rgb = _settings.Settings.Rgb;
			await lcd.PowerAsync(on2, rgb != null && (rgb.LcdSys?.On ?? false), flag).ConfigureAwait(continueOnCapturedContext: false);
			RgbLcdSysFeeder.Shared?.Poke();
		}
	}

	private string? LcdFramePreview(RgbLcdSysSettings cfg)
	{
		if (!(Lcd.Family != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb()))
		{
			LcdSensors lcdSensors = RgbLcdSysFeeder.Shared?.LastSensors;
			if ((object)lcdSensors != null)
			{
				string text = cfg.Theme + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + cfg.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), cfg.Items);
				long tickCount = Environment.TickCount64;
				if (_lcdFrame == null || text != _lcdFrameKey || tickCount - _lcdFrameAt > 1500)
				{
					try
					{
						_lcdFrame = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewy() + Convert.ToBase64String(LcdFrameRenderer.Render(RgbLcdSysCatalog.BuildShown(cfg, lcdSensors), cfg.Theme));
						_lcdFrameKey = text;
						_lcdFrameAt = tickCount;
					}
					catch (Exception ex)
					{
						RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMg() + ex.GetType().Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMH() + ex.GetType().Name);
						return null;
					}
				}
				return _lcdFrame;
			}
		}
		return null;
	}

	private RgbLcdSysWebDto LcdSysView()
	{
		RgbLcdSysSettings rgbLcdSysSettings = ((Lcd.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm()) ? RgbLcdSysCatalog.CleanLc3(_settings.Settings.Rgb?.LcdSys) : RgbLcdSysCatalog.Clean(_settings.Settings.Rgb?.LcdSys));
		RgbLcdSysFeeder shared = RgbLcdSysFeeder.Shared;
		return new RgbLcdSysWebDto
		{
			On = rgbLcdSysSettings.On,
			Theme = rgbLcdSysSettings.Theme,
			Count = rgbLcdSysSettings.Count,
			Items = rgbLcdSysSettings.Items,
			Active = (!Lcd.PowerSuspended && (shared?.Active ?? false)),
			Err = shared?.LastError,
			Frame = (Lcd.PowerSuspended ? null : LcdFramePreview(rgbLcdSysSettings)),
			Live = (shared?.Live ?? Array.Empty<RgbLcdSysItemDto>()).Select((RgbLcdSysItemDto x) => new RgbLcdSysLiveDto
			{
				Label = (x.Label ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
				Value = (x.Value ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
			}).ToList()
		};
	}

	private static string? LcdStr(JsonElement o, string k)
	{
		if (!o.TryGetProperty(k, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static int LcdInt(JsonElement o, string k)
	{
		if (!o.TryGetProperty(k, out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var value2))
		{
			return -1;
		}
		return value2;
	}

	private async Task RgbRamOptInAsync(RgbCoordinator hub)
	{
		_ = 2;
		try
		{
			RgbWebRamDto ram = hub.BuildWebState().Ram;
			bool flag;
			if (ram.Route != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA() && RgbRamClass.DiagnosticOnly(ram.Smbios))
			{
				flag = await WebConfirmAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			else
			{
				bool flag2 = ((ram.Route == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA()) ? (await WebConfirmAsync(UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXw() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXW(), UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXX(), UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se(), UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXZ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())) : (await WebConfirmAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GXv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())));
				flag = flag2;
			}
			if (flag && !base.IsDisposed)
			{
				hub.SetRamConsent(on: true, ram.Route);
				PushAppState();
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxA() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		double dpiScale = DpiScale;
		ApplyMinimumSize();
		Rectangle workingArea = Screen.FromControl(this).WorkingArea;
		AgentSettings settings = _settings.Settings;
		int value = ((settings.UiWidth > 0) ? settings.UiWidth : ((int)Math.Round(1280.0 * dpiScale)));
		int value2 = ((settings.UiHeight > 0) ? settings.UiHeight : ((int)Math.Round(994.0 * dpiScale)));
		value = Math.Clamp(value, MinimumSize.Width, workingArea.Width);
		value2 = Math.Clamp(value2, MinimumSize.Height, workingArea.Height);
		base.Size = new Size(value, value2);
		int? uiLeft = settings.UiLeft;
		Rectangle rectangle;
		if (uiLeft.HasValue)
		{
			int valueOrDefault = uiLeft.GetValueOrDefault();
			uiLeft = settings.UiTop;
			if (uiLeft.HasValue)
			{
				int valueOrDefault2 = uiLeft.GetValueOrDefault();
				rectangle = new Rectangle(valueOrDefault, valueOrDefault2, base.Width, base.Height);
				goto IL_011b;
			}
		}
		rectangle = Rectangle.Empty;
		goto IL_011b;
		IL_011b:
		Rectangle rectangle2 = rectangle;
		if (rectangle2 != Rectangle.Empty && IsReachable(rectangle2))
		{
			base.Location = rectangle2.Location;
		}
		else
		{
			CenterOnWorkArea();
		}
		ApplyUiZoom();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMh());
		defaultInterpolatedStringHandler.AppendFormatted(base.DeviceDpi);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMI());
		defaultInterpolatedStringHandler.AppendFormatted(_settings.Settings.UiZoomPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMi());
		defaultInterpolatedStringHandler.AppendFormatted(MinimumSize.Width);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		defaultInterpolatedStringHandler.AppendFormatted(MinimumSize.Height);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKM());
		defaultInterpolatedStringHandler.AppendFormatted(base.Width);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		defaultInterpolatedStringHandler.AppendFormatted(base.Height);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMJ());
		defaultInterpolatedStringHandler.AppendFormatted(base.Left);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(base.Top);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	protected override void OnDpiChanged(DpiChangedEventArgs e)
	{
		ApplyMinimumSize((double)e.DeviceDpiNew / 96.0);
		base.OnDpiChanged(e);
	}

	private void ApplyMinimumSize(double? dpiScale = null)
	{
		double num = dpiScale ?? DpiScale;
		double uiZoom = UiZoom;
		Rectangle workingArea = Screen.FromControl(this).WorkingArea;
		MinimumSize = new Size(Math.Min((int)Math.Ceiling(1240.0 * uiZoom * num), workingArea.Width), Math.Min((int)Math.Ceiling(840.0 * uiZoom * num), workingArea.Height));
	}

	private int MaxZoomPctForScreen()
	{
		double dpiScale = DpiScale;
		Rectangle workingArea = Screen.FromControl(this).WorkingArea;
		int result = ZoomLadder[0];
		int[] zoomLadder = ZoomLadder;
		foreach (int num in zoomLadder)
		{
			double num2 = (double)num / 100.0;
			if (1240.0 * num2 * dpiScale <= (double)workingArea.Width && 840.0 * num2 * dpiScale <= (double)workingArea.Height)
			{
				result = num;
			}
		}
		return result;
	}

	private void CenterOnWorkArea()
	{
		Rectangle workingArea = Screen.FromControl(this).WorkingArea;
		base.Location = new Point(workingArea.X + (workingArea.Width - base.Width) / 2, workingArea.Y + (workingArea.Height - base.Height) / 2);
	}

	private void ClampIntoWorkArea()
	{
		if (base.WindowState == FormWindowState.Normal)
		{
			Rectangle workingArea = Screen.FromControl(this).WorkingArea;
			int num = Math.Min(base.Width, workingArea.Width);
			int num2 = Math.Min(base.Height, workingArea.Height);
			if (num != base.Width || num2 != base.Height)
			{
				base.Size = new Size(num, num2);
			}
			base.Location = new Point(Math.Clamp(base.Left, workingArea.X, Math.Max(workingArea.X, workingArea.Right - base.Width)), Math.Clamp(base.Top, workingArea.Y, Math.Max(workingArea.Y, workingArea.Bottom - base.Height)));
		}
	}

	private static bool IsReachable(Rectangle r)
	{
		Screen[] allScreens = Screen.AllScreens;
		for (int i = 0; i < allScreens.Length; i++)
		{
			Rectangle rectangle = Rectangle.Intersect(allScreens[i].WorkingArea, r);
			if (rectangle.Width >= 160 && rectangle.Height >= 80 && rectangle.Y <= r.Y + 40)
			{
				return true;
			}
		}
		return false;
	}

	private void ApplyUiZoom()
	{
		ApplyMinimumSize();
		ClampIntoWorkArea();
		int num = _settings.Settings.UiZoomPct;
		if (num < 50 || num > 200)
		{
			num = 100;
		}
		try
		{
			_appWeb?.SetZoom((double)num / 100.0);
		}
		catch
		{
		}
	}

	protected override void OnResizeEnd(EventArgs e)
	{
		base.OnResizeEnd(e);
		try
		{
			AgentSettings settings = _settings.Settings;
			if (base.WindowState == FormWindowState.Normal && (settings.UiWidth != base.Width || settings.UiHeight != base.Height || settings.UiLeft != base.Left || settings.UiTop != base.Top))
			{
				settings.UiWidth = base.Width;
				settings.UiHeight = base.Height;
				settings.UiLeft = base.Left;
				settings.UiTop = base.Top;
				_settings.Save();
			}
		}
		catch
		{
		}
	}

	[DllImport("user32.dll", EntryPoint = "MonitorFromWindow")]
	private static extern nint ShotMonitorFromWindow(nint hwnd, uint flags);

	private void TakeScreenshot()
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - _shotLastTick < 600)
		{
			return;
		}
		_shotLastTick = tickCount;
		if (Interlocked.CompareExchange(ref _shotBusy, 1, 0) != 0)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMj());
			return;
		}
		nint hmon = ShotMonitorFromWindow(GetForegroundWindow(), 1u);
		Rectangle mon = GameMonitorBounds();
		string dir = RecorderService.ScreenshotDir;
		string fallback = Path.Combine(RecorderService.FallbackOutputDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGB());
		Thread thread = new Thread((ThreadStart)delegate
		{
			ScreenshotService.Result r;
			try
			{
				r = ScreenshotService.Capture(hmon, dir, fallback);
			}
			catch (Exception ex)
			{
				r = new ScreenshotService.Result(Ok: false, null, ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message, 0, 0, Float16: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0L, 0L, 0f, 0f);
			}
			finally
			{
				Interlocked.Exchange(ref _shotBusy, 0);
			}
			if (r.Ok)
			{
				_recShotsCache = null;
				string[] array = new string[5];
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuS());
				defaultInterpolatedStringHandler.AppendFormatted(r.Width);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				defaultInterpolatedStringHandler.AppendFormatted(r.Height);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gus());
				defaultInterpolatedStringHandler.AppendFormatted(r.Backend);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuT());
				defaultInterpolatedStringHandler.AppendFormatted(r.GrabMs);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gut());
				defaultInterpolatedStringHandler.AppendFormatted(r.SaveMs);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uM());
				array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
				string text;
				if (!r.Float16)
				{
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GuU());
					defaultInterpolatedStringHandler.AppendFormatted(r.SdrWhiteNits, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.um());
					defaultInterpolatedStringHandler.AppendFormatted(r.WhiteL, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
					text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				array[1] = text;
				array[2] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxV();
				array[3] = Path.GetFileName(r.Path);
				array[4] = ((r.Error == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa() + r.Error));
				LogService.Info(string.Concat(array));
			}
			else
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Guu() + (r.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()));
			}
			try
			{
				if (!base.IsDisposed)
				{
					BeginInvoke(delegate
					{
						ShowShotToast(r.Ok, mon);
					});
				}
			}
			catch
			{
			}
		});
		thread.IsBackground = true;
		thread.Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGB();
		thread.Priority = ThreadPriority.AboveNormal;
		thread.Start();
	}

	private void ShowShotToast(bool ok, Rectangle mon)
	{
		ReplayBufferService replay = _replay;
		SaveToastWindow saveToastWindow = ((replay != null && replay.Saving) ? null : EnsureToast());
		if (saveToastWindow == null)
		{
			try
			{
				(ok ? SystemSounds.Asterisk : SystemSounds.Hand).Play();
				return;
			}
			catch
			{
				return;
			}
		}
		saveToastWindow.Show(mon, ok ? SaveToastWindow.ToastState.Done : SaveToastWindow.ToastState.Failed, ok ? 1 : 0, ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMK());
		saveToastWindow.DismissAfter(ok ? 1600 : 2800);
	}

	private void InitThresholdSteppers()
	{
		_stGpu = new GcStepper
		{
			Minimum = 60,
			Maximum = 100,
			Step = 1,
			Unit = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl()
		};
		_stCpu = new GcStepper
		{
			Minimum = 60,
			Maximum = 100,
			Step = 1,
			Unit = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl()
		};
		_stRam = new GcStepper
		{
			Minimum = 50,
			Maximum = 99,
			Step = 1,
			Unit = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR()
		};
		_stDisk = new GcStepper
		{
			Minimum = 50,
			Maximum = 99,
			Step = 1,
			Unit = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR()
		};
		GcStepper[] array = new GcStepper[4] { _stGpu, _stCpu, _stRam, _stDisk };
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ValueChanged += delegate
			{
				OnThresholdChanged();
			};
		}
		_thrTimer.Tick += async delegate
		{
			_thrTimer.Stop();
			await PushThresholdsAsync();
		};
	}

	private void SyncThresholdsFromServer()
	{
		if (!_thrDirty && !_thrSyncing)
		{
			AlertSettingsDto settings = _health.Settings;
			_stGpu?.SetValueSilently(settings.GpuWarnC);
			_stCpu?.SetValueSilently(settings.CpuWarnC);
			_stRam?.SetValueSilently(settings.RamWarnPct);
			_stDisk?.SetValueSilently(100 - settings.DiskFreePct);
		}
	}

	private bool SafeStartupEnabled()
	{
		try
		{
			return _startup.IsStartupEnabled();
		}
		catch
		{
			return false;
		}
	}

	private async void OnFpsSwitchChanged(bool on)
	{
		if (_fpsBusy)
		{
			return;
		}
		_fpsBusy = true;
		try
		{
			await PushAlertSettingsAsync(includeThresholds: false, on ? 1 : 0);
		}
		finally
		{
			_fpsBusy = false;
		}
	}

	private void OnThresholdChanged()
	{
		if (!_thrSyncing)
		{
			_thrDirty = true;
			_thrTimer.Stop();
			_thrTimer.Start();
		}
	}

	private async Task PushThresholdsAsync()
	{
		if (await PushAlertSettingsAsync(includeThresholds: true))
		{
			_thrDirty = false;
			return;
		}
		_thrTimer.Stop();
		_thrTimer.Start();
	}

	private Task<bool> PushAlertSettingsAsync(bool includeThresholds = false, int? fpsEnabled = null, int? cooldownMinutes = null)
	{
		AgentSettings settings = _settings.Settings;
		if (includeThresholds)
		{
			if (_stGpu != null)
			{
				settings.AlertGpuWarnC = _stGpu.Value;
				settings.AlertGpuCritC = _stGpu.Value + 5;
			}
			if (_stCpu != null)
			{
				settings.AlertCpuWarnC = _stCpu.Value;
				settings.AlertCpuCritC = _stCpu.Value + 5;
			}
			if (_stRam != null)
			{
				settings.AlertRamWarnPct = _stRam.Value;
			}
			if (_stDisk != null)
			{
				settings.AlertDiskFreePct = 100 - _stDisk.Value;
			}
		}
		if (fpsEnabled.HasValue)
		{
			int valueOrDefault = fpsEnabled.GetValueOrDefault();
			settings.FpsEnabled = valueOrDefault == 1;
		}
		if (cooldownMinutes.HasValue)
		{
			int valueOrDefault2 = cooldownMinutes.GetValueOrDefault();
			settings.AlertCooldownMin = valueOrDefault2;
		}
		_settings.Save();
		_health.ReloadAlertConfig();
		_gameTracker.SetFpsEnabled(settings.FpsEnabled);
		_thrSyncing = true;
		try
		{
			_stGpu?.SetValueSilently(settings.AlertGpuWarnC);
			_stCpu?.SetValueSilently(settings.AlertCpuWarnC);
			_stRam?.SetValueSilently(settings.AlertRamWarnPct);
			_stDisk?.SetValueSilently(100 - settings.AlertDiskFreePct);
		}
		finally
		{
			_thrSyncing = false;
		}
		return Task.FromResult(result: true);
	}

	private static int ReadInt(JsonElement v, string name)
	{
		if (v.ValueKind != JsonValueKind.Object || !v.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.Number)
		{
			return 0;
		}
		return value.GetInt32();
	}

	private static string ReadString(JsonElement v, string name)
	{
		if (v.ValueKind != JsonValueKind.Object || !v.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return value.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	private void OnUi(Action a)
	{
		try
		{
			if (!base.IsDisposed)
			{
				BeginInvoke(a);
			}
		}
		catch
		{
		}
	}

	private void InitSystemTab()
	{
		_condTimer = new System.Windows.Forms.Timer
		{
			Interval = 3000
		};
		_condTimer.Tick += delegate
		{
			if (_appWeb != null && !(_curWebTab != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu()) && base.Visible && base.WindowState != FormWindowState.Minimized)
			{
				PushAppState();
			}
		};
		_condTimer.Start();
	}

	internal void EnqueueRuleAction(PowerRule r)
	{
		if (!base.IsDisposed)
		{
			_pwQueue.Insert(0, new LocalPowerItem
			{
				Op = r.Op,
				DueUtc = DateTime.UtcNow.AddSeconds(30.0),
				Immediate = true
			});
			_pwTimer.Start();
			_pwStore.Save();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMx());
			defaultInterpolatedStringHandler.AppendFormatted(r.Kind);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMY());
			defaultInterpolatedStringHandler.AppendFormatted(r.Op);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			PushAppState();
		}
	}

	private void OnCondSave(JsonElement v)
	{
		if (_cond == null || v.ValueKind != JsonValueKind.Object)
		{
			return;
		}
		string text = Str(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efh();
		if (!PowerConditionEngine.IsValidKind(text))
		{
			GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			return;
		}
		string text2 = Str(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMe()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efc();
		int op = ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ()) ? 1 : ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu()) ? 2 : 0));
		PowerRule r = new PowerRule
		{
			Kind = text,
			Op = op,
			Threshold = (Num(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMz()) ?? ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXS()) ? 15.0 : ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny()) ? 60.0 : ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efl()) ? 0.2 : 1.0)))),
			HoldSec = (int)Num(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kz()).GetValueOrDefault(300.0),
			ExRecording = Bool(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emA()).GetValueOrDefault(true),
			ExDownload = Bool(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ema()).GetValueOrDefault(true),
			ExGame = Bool(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emB()).GetValueOrDefault(),
			Enabled = true
		};
		if (!_cond.Add(r))
		{
			string title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMy();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emb());
			defaultInterpolatedStringHandler.AppendFormatted(5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emC());
			GfxAlert(title, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
		}
		else
		{
			PushAppState();
		}
	}

	private static string? Str(JsonElement o, string name)
	{
		if (!o.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static double? Num(JsonElement o, string name)
	{
		if (!o.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetDouble(out var value2))
		{
			return null;
		}
		return value2;
	}

	private static bool? Bool(JsonElement o, string name)
	{
		JsonElement value;
		bool flag = o.TryGetProperty(name, out value);
		if (flag)
		{
			flag = (int)(value.ValueKind - 5) <= 1;
		}
		if (!flag)
		{
			return null;
		}
		return value.GetBoolean();
	}

	private void OnTariffSave(JsonElement v)
	{
		double value;
		double num = ((v.ValueKind == JsonValueKind.Number && v.TryGetDouble(out value)) ? value : (-1.0));
		if (num >= 0.0 && num <= 100000.0)
		{
			_settings.Settings.PowerTariffRate = num;
			_settings.Settings.PowerTariffToman = ((num == Math.Floor(num)) ? ((int)num) : 0);
			_settings.Save();
			PushAppState();
		}
	}

	private void LoadDiag(bool force = false)
	{
		if (_diagLoading || (!force && (DateTime.UtcNow - _diagLoadedUtc).TotalSeconds < 30.0 && _diagLoadedUtc != DateTime.MinValue))
		{
			return;
		}
		_diagLoading = true;
		_wakeDiag.RefreshAsync(delegate
		{
			try
			{
				if (!base.IsDisposed)
				{
					BeginInvoke(PushAppState);
				}
			}
			catch
			{
			}
		}, (!force) ? 60 : 0);
		Task.Run(async delegate
		{
			_ = 4;
			try
			{
				await _netHelper.EnsureServiceRunningAsync().ConfigureAwait(continueOnCapturedContext: false);
				bool ok = await _netHelper.IsAvailableAsync().ConfigureAwait(continueOnCapturedContext: false);
				List<NetworkHelperClient.PowerInfo> list = (ok ? (await _netHelper.SleepBlockersAsync().ConfigureAwait(continueOnCapturedContext: false)) : new List<NetworkHelperClient.PowerInfo>());
				List<NetworkHelperClient.PowerInfo> list2 = list;
				List<NetworkHelperClient.PowerInfo> blockers = list2;
				list = (ok ? (await _netHelper.WakeDevicesAsync().ConfigureAwait(continueOnCapturedContext: false)) : new List<NetworkHelperClient.PowerInfo>());
				list2 = list;
				List<NetworkHelperClient.PowerInfo> devs = list2;
				list = (ok ? (await _netHelper.WakeTimersAsync().ConfigureAwait(continueOnCapturedContext: false)) : new List<NetworkHelperClient.PowerInfo>());
				list2 = list;
				List<NetworkHelperClient.PowerInfo> timers = list2;
				if (!base.IsDisposed)
				{
					BeginInvoke(delegate
					{
						_helperOkForSys = ok;
						_helperProbed = true;
						_sleepBlockers = blockers;
						_wakeDevices = devs;
						_wakeTimers = timers;
						_diagLoadedUtc = DateTime.UtcNow;
						_diagLoading = false;
						PushAppState();
					});
				}
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUd(), ex);
				if (!base.IsDisposed)
				{
					BeginInvoke(delegate
					{
						_diagLoading = false;
						_helperProbed = true;
						PushAppState();
					});
				}
			}
		});
	}

	private void OnDevWake(string name, bool enable)
	{
		Task.Run(async delegate
		{
			var (ok, error) = await _netHelper.SetDeviceWakeAsync(name, enable).ConfigureAwait(continueOnCapturedContext: false);
			if (!base.IsDisposed)
			{
				BeginInvoke(delegate
				{
					if (!ok)
					{
						string text = error switch
						{
							"device_not_wake_capable" => "این دستگاه اجازه بیدارکردن سیستم را ندارد.", 
							"access_denied" => "دسترسی برای تغییر این دستگاه کافی نیست. ONYX را به‌عنوان مدیر اجرا کن.", 
							"not_armed" => "ویندوز اجازه بیدارکردن این دستگاه را نداد.", 
							"still_armed" => "ویندوز هنوز این دستگاه را بیدارکننده می‌داند.", 
							"powercfg_failed" or "invalid_device" => "تغییر اجازه بیدارکردن این دستگاه انجام نشد.", 
							_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUi(), 
						};
						GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMy(), text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
					}
					LoadDiag(force: true);
				});
			}
		});
	}

	private void OnWakeSave(JsonElement v)
	{
		if (v.ValueKind != JsonValueKind.Object)
		{
			return;
		}
		string id = (Str(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kd()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
		string text = (Str(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emc()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaz()).Trim();
		string text2 = (Str(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emD()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
		int num = Math.Clamp((int)Num(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERw()).GetValueOrDefault(), 0, 127);
		if (!Regex.IsMatch(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emd()))
		{
			GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eme(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			return;
		}
		List<WakeSchedule> wakeSchedules = _settings.Settings.WakeSchedules;
		WakeSchedule wakeSchedule = wakeSchedules.FirstOrDefault((WakeSchedule x) => x.Id == id);
		bool flag = wakeSchedule == null;
		if (wakeSchedule == null)
		{
			if (wakeSchedules.Count >= 6)
			{
				GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
				return;
			}
			wakeSchedule = new WakeSchedule();
			wakeSchedules.Add(wakeSchedule);
		}
		wakeSchedule.Title = ((text2.Length > 0) ? text2 : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emE());
		wakeSchedule.Time = text;
		wakeSchedule.Days = num;
		wakeSchedule.Enabled = true;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emf());
		defaultInterpolatedStringHandler.AppendFormatted(wakeSchedule.Id);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emG());
		defaultInterpolatedStringHandler.AppendFormatted(text);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emg());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emH());
		defaultInterpolatedStringHandler.AppendFormatted(flag);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JL());
		defaultInterpolatedStringHandler.AppendFormatted(wakeSchedules.Count);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!_settings.Save())
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emh());
			defaultInterpolatedStringHandler.AppendFormatted(wakeSchedule.Id);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YS());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emI());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			if (flag)
			{
				wakeSchedules.Remove(wakeSchedule);
			}
			GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			PushAppState();
		}
		else
		{
			ApplyWakeSchedule(wakeSchedule);
			PushAppState();
		}
	}

	private void OnWakeReject(string reason)
	{
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emJ() + reason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
	}

	private void OnWakeToggle(string id, bool on)
	{
		WakeSchedule wakeSchedule = _settings.Settings.WakeSchedules.FirstOrDefault((WakeSchedule x) => x.Id == id);
		if (wakeSchedule == null)
		{
			return;
		}
		wakeSchedule.Enabled = on;
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emj() + id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DYH() + (on ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()));
		if (!_settings.Save())
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emK() + id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			wakeSchedule.Enabled = !on;
			GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			PushAppState();
		}
		else
		{
			if (on)
			{
				ApplyWakeSchedule(wakeSchedule);
			}
			else
			{
				DeleteWakeTask(wakeSchedule.Id);
			}
			PushAppState();
		}
	}

	private void OnWakeDelete(string id)
	{
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emL() + id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
		DeleteWakeTask(id);
		_settings.Settings.WakeSchedules.RemoveAll((WakeSchedule x) => x.Id == id);
		if (!_settings.Save())
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eml() + id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
		}
		PushAppState();
	}

	private static string WakeErrText(string? code)
	{
		if (code != null)
		{
			switch (code.Length)
			{
			case 12:
				switch (code[0])
				{
				case 'u':
					if (code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emo();
					}
					break;
				case 'w':
					if (code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pg())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emR();
					}
					break;
				}
				break;
			case 11:
				if (code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eby())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emO();
				}
				break;
			case 8:
				if (code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emM())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emP();
				}
				break;
			case 6:
				if (code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emm())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emp();
				}
				break;
			case 15:
				if (code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emN())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emQ();
				}
				break;
			case 13:
				if (code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emn())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emq();
				}
				break;
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emr();
	}

	private void ApplyWakeSchedule(WakeSchedule sch)
	{
		string id = sch.Id;
		string time = sch.Time;
		int days = sch.Days;
		_wakeTaskIds = null;
		_wakeTasksLoadedUtc = DateTime.MinValue;
		Interlocked.Increment(ref _wakeWritesInFlight);
		Task.Run(async delegate
		{
			bool allow = false;
			string allowErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eby();
			string taskErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eby();
			bool ok = false;
			try
			{
				await _netHelper.EnsureServiceRunningAsync().ConfigureAwait(continueOnCapturedContext: false);
				(allow, allowErr) = await _netHelper.SetAllowWakeTimersAsync(enable: true).ConfigureAwait(continueOnCapturedContext: false);
				(ok, taskErr) = await _netHelper.WakeTaskSetAsync(id, time, days).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjc() + id, ex);
			}
			finally
			{
				Interlocked.Decrement(ref _wakeWritesInFlight);
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjD());
			defaultInterpolatedStringHandler.AppendFormatted(id);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKC());
			defaultInterpolatedStringHandler.AppendFormatted(time);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YS());
			defaultInterpolatedStringHandler.AppendFormatted(days);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjd());
			defaultInterpolatedStringHandler.AppendFormatted(allow);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjE());
			defaultInterpolatedStringHandler.AppendFormatted(ok);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiC());
			defaultInterpolatedStringHandler.AppendFormatted(taskErr ?? allowErr);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			if (!base.IsDisposed)
			{
				BeginInvoke(delegate
				{
					_wakeTasksLoadedUtc = DateTime.MinValue;
					LoadWakeTasks(force: true);
					if (!ok)
					{
						GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUJ() + WakeErrText(taskErr), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
					}
					else if (!allow)
					{
						GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUj() + WakeErrText(allowErr), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
					}
				});
			}
		});
	}

	private void DeleteWakeTask(string id)
	{
		_wakeTaskIds = null;
		_wakeTasksLoadedUtc = DateTime.MinValue;
		Interlocked.Increment(ref _wakeWritesInFlight);
		Task.Run(async delegate
		{
			bool ok = false;
			string err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eby();
			try
			{
				await _netHelper.EnsureServiceRunningAsync().ConfigureAwait(continueOnCapturedContext: false);
				(ok, err) = await _netHelper.WakeTaskDeleteAsync(id).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gje() + id, ex);
			}
			finally
			{
				Interlocked.Decrement(ref _wakeWritesInFlight);
			}
			if (!ok)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjF());
				defaultInterpolatedStringHandler.AppendFormatted(id);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjf());
				defaultInterpolatedStringHandler.AppendFormatted(err);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjG());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (!base.IsDisposed)
			{
				BeginInvoke(delegate
				{
					LoadWakeTasks(force: true);
				});
			}
		});
	}

	private void OnWakeTest()
	{
		DateTime when = DateTime.Now.AddMinutes(2.0);
		Task.Run(async delegate
		{
			bool allow = false;
			string allowErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eby();
			string taskErr = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eby();
			bool ok = false;
			try
			{
				await _netHelper.EnsureServiceRunningAsync().ConfigureAwait(continueOnCapturedContext: false);
				(allow, allowErr) = await _netHelper.SetAllowWakeTimersAsync(enable: true).ConfigureAwait(continueOnCapturedContext: false);
				(ok, taskErr) = await _netHelper.WakeTaskSetAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gmz(), when.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sg()), -1).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjg(), ex);
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjH());
			defaultInterpolatedStringHandler.AppendFormatted(when, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sg());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjd());
			defaultInterpolatedStringHandler.AppendFormatted(allow);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjE());
			defaultInterpolatedStringHandler.AppendFormatted(ok);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiC());
			defaultInterpolatedStringHandler.AppendFormatted(taskErr ?? allowErr);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			if (ok)
			{
				_settings.Settings.WakeTestAtUtc = when.ToUniversalTime();
				_settings.Save();
			}
			if (!base.IsDisposed)
			{
				BeginInvoke(delegate
				{
					LoadWakeTasks(force: true);
					if (!ok)
					{
						GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUk() + WakeErrText(taskErr), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
					}
					else if (!allow)
					{
						GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUL() + WakeErrText(allowErr), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
					}
					else
					{
						GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUl() + Fa(when.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sg())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebH());
					}
				});
			}
		});
	}

	private void LoadWakeTasks(bool force = false)
	{
		if (_wakeTasksLoading || WakeWriteBusy || (!force && (DateTime.UtcNow - _wakeTasksLoadedUtc).TotalSeconds < 20.0 && _wakeTasksLoadedUtc != DateTime.MinValue))
		{
			return;
		}
		_wakeTasksLoading = true;
		Task.Run(async delegate
		{
			List<string> ids = null;
			try
			{
				await _netHelper.EnsureServiceRunningAsync().ConfigureAwait(continueOnCapturedContext: false);
				ids = await _netHelper.WakeTaskListAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUE(), ex);
			}
			if (!base.IsDisposed)
			{
				BeginInvoke(delegate
				{
					_wakeTaskIds = ids;
					_wakeTasksLoadedUtc = DateTime.UtcNow;
					_wakeTasksLoading = false;
					PushAppState();
				});
			}
		});
	}

	private void OnWakeRepair(string id)
	{
		WakeSchedule wakeSchedule = _settings.Settings.WakeSchedules.FirstOrDefault((WakeSchedule x) => x.Id == id);
		if (wakeSchedule != null)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emS() + id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			ApplyWakeSchedule(wakeSchedule);
		}
	}

	private static string NormalizeRebootTarget(string? target)
	{
		return PowerQueueStore.NormalizeTarget(2, target);
	}

	private Task<bool> ConfirmSafeModeRebootAsync()
	{
		return WebConfirmAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ems(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private async void OnTargetedReboot(string target, bool askConfirm = true)
	{
		bool flag = askConfirm && target == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ();
		if (flag)
		{
			flag = !(await ConfirmSafeModeRebootAsync());
		}
		if (flag)
		{
			return;
		}
		_ = Task.Run(async delegate
		{
			await _netHelper.EnsureServiceRunningAsync().ConfigureAwait(continueOnCapturedContext: false);
			string safeErr = null;
			bool ok;
			if (target == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ())
			{
				(ok, safeErr) = await _netHelper.RebootSafeModeAsync(0).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				bool flag2;
				if (target == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cac())
				{
					flag2 = await _netHelper.RebootToFirmwareAsync(0).ConfigureAwait(continueOnCapturedContext: false);
				}
				else if (target.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfY()))
				{
					NetworkHelperClient netHelper = _netHelper;
					string text = target;
					flag2 = await netHelper.BootOnceAsync(text.Substring(3, text.Length - 3), 0).ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					flag2 = false;
				}
				ok = flag2;
			}
			if (!base.IsDisposed)
			{
				BeginInvoke(delegate
				{
					if (ok)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUm());
						defaultInterpolatedStringHandler.AppendFormatted(target);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUN());
						defaultInterpolatedStringHandler.AppendFormatted(0);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHF());
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					}
					else if (safeErr != null && safeErr.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUn()))
					{
						GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ehn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
					}
					else
					{
						GfxAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
					}
				});
			}
		});
	}

	private object BuildSysc()
	{
		object[] array = Array.Empty<object>();
		if (_cond != null)
		{
			array = ((IEnumerable<PowerRule>)_cond.Rules).Select((Func<PowerRule, object>)delegate(PowerRule r)
			{
				RuleStatus ruleStatus = _cond.StatusOf(r.Id);
				string id = r.Id;
				string kind = r.Kind;
				string act = ((r.Op == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efc() : ((r.Op == 2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ()));
				return new
				{
					id = id,
					kind = kind,
					act = act,
					threshold = r.Threshold,
					hold = r.HoldSec,
					exRec = r.ExRecording,
					exDl = r.ExDownload,
					exGame = r.ExGame,
					enabled = r.Enabled,
					fired = (r.FiredAtUtc.Length > 0),
					state = ruleStatus.State,
					pct = ruleStatus.ProgressPct,
					text = ruleStatus.Text,
					blockedBy = ruleStatus.BlockedBy
				};
			}).ToArray();
		}
		double? num = _netSampler?.DownMbps;
		double? num2 = _netSampler?.UpMbps;
		int? idleSec = IdleMonitor.IdleSeconds();
		object obj = null;
		float? lastGpuPowerW;
		if (_sysSec == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ry())
		{
			EnergyReport rep = _energy.BuildReport(_settings.Settings.PowerTariffEffective);
			lastGpuPowerW = _health.LastGpuPowerW;
			int? gpuW;
			if (lastGpuPowerW.HasValue)
			{
				float valueOrDefault = lastGpuPowerW.GetValueOrDefault();
				gpuW = (int)Math.Round(valueOrDefault);
			}
			else
			{
				gpuW = null;
			}
			lastGpuPowerW = _health.LastCpuPowerW;
			int? cpuW;
			if (lastGpuPowerW.HasValue)
			{
				float valueOrDefault2 = lastGpuPowerW.GetValueOrDefault();
				cpuW = (int)Math.Round(valueOrDefault2);
			}
			else
			{
				cpuW = null;
			}
			obj = EnergyWire.Build(rep, gpuW, cpuW);
		}
		object obj2 = null;
		if (!(_sysSec == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edt()))
		{
			goto IL_01bd;
		}
		LoadDiag();
		DiagTimeline timeline = _wakeDiag.Timeline;
		bool diagLoading = _diagLoading;
		bool helperOkForSys = _helperOkForSys;
		bool helperProbed = _helperProbed;
		bool ready = timeline != null;
		int crashes = timeline?.Crashes ?? 0;
		object lastCrash;
		if (timeline != null)
		{
			string lastCrashDate = timeline.LastCrashDate;
			if (lastCrashDate != null && lastCrashDate.Length > 0)
			{
				lastCrash = new
				{
					date = timeline.LastCrashDate,
					t = timeline.LastCrashTime,
					cause = timeline.LastCrashCause
				};
				goto IL_0401;
			}
		}
		lastCrash = null;
		goto IL_0401;
		IL_01bd:
		object obj3 = null;
		if (_sysSec == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bys())
		{
			LoadWakeTasks();
			List<string> known = (WakeWriteBusy ? null : _wakeTaskIds);
			obj3 = new
			{
				helperOk = (_helperProbed ? new bool?(_helperOkForSys) : null),
				tasksKnown = (known != null),
				schedules = _settings.Settings.WakeSchedules.Select((WakeSchedule s) => new
				{
					id = s.Id,
					title = s.Title,
					time = s.Time,
					days = s.Days,
					enabled = s.Enabled,
					armed = ((known == null) ? null : new bool?(!s.Enabled || known.Contains(s.Id)))
				}).ToArray(),
				connected = (BuildTgState().Tg == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH()),
				telegramId = ((_settings.Settings.TelegramId > 0) ? _settings.Settings.TelegramId.ToString() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
			};
			if (!_helperProbed)
			{
				LoadDiag();
			}
		}
		object bootEntries = ((_sysSec == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()) ? _bootEntries.Select((NetworkHelperClient.PowerInfo b) => new
		{
			id = b.Id,
			title = b.Title
		}).ToArray() : null);
		string sysSec = _sysSec;
		object[] rules = array;
		object energy = obj;
		object diag = obj2;
		object wake = obj3;
		double? down = ((!num.HasValue) ? null : new double?(Math.Round(num.Value, 1)));
		double? up = ((!num2.HasValue) ? null : new double?(Math.Round(num2.Value, 2)));
		lastGpuPowerW = _health.LastCpuLoadPct;
		int? cpu;
		if (lastGpuPowerW.HasValue)
		{
			float valueOrDefault3 = lastGpuPowerW.GetValueOrDefault();
			cpu = (int)Math.Round(valueOrDefault3);
		}
		else
		{
			cpu = null;
		}
		lastGpuPowerW = _health.LastGpuLoadPct;
		int? gpu;
		if (lastGpuPowerW.HasValue)
		{
			float valueOrDefault4 = lastGpuPowerW.GetValueOrDefault();
			gpu = (int)Math.Round(valueOrDefault4);
		}
		else
		{
			gpu = null;
		}
		return new
		{
			sec = sysSec,
			max = 5,
			rules = rules,
			energy = energy,
			diag = diag,
			wake = wake,
			bootEntries = bootEntries,
			live = new
			{
				down = down,
				up = up,
				cpu = cpu,
				gpu = gpu,
				idleSec = idleSec,
				rec = (_recorder != null && _recorder.State != RecorderService.RecState.Idle)
			}
		};
		IL_0401:
		obj2 = new
		{
			loading = diagLoading,
			helperOk = helperOkForSys,
			helperProbed = helperProbed,
			ready = ready,
			crashes = crashes,
			lastCrash = lastCrash,
			unwanted7 = (timeline?.Unwanted ?? 0),
			blockerCount = _sleepBlockers.Count,
			readFailed = _wakeDiag.ReadFailed,
			days = (timeline?.Days ?? new List<DiagDay>()).Select((DiagDay d) => new
			{
				date = d.Date,
				crashes = d.Crashes,
				onMin = d.OnMinutes,
				nodata = d.NoData,
				items = d.Items.Select((DiagItem x) => new
				{
					t = x.Time,
					k = x.Kind,
					text = x.Text,
					small = x.Small,
					badge = x.Badge,
					from = x.From,
					until = x.Until,
					untilDate = x.UntilDate
				}).ToArray()
			}).ToArray(),
			blockers = _sleepBlockers.Select((NetworkHelperClient.PowerInfo b) => new
			{
				id = b.Id,
				title = b.Title,
				detail = b.Detail,
				kind = b.Kind
			}).ToArray(),
			devices = _wakeDevices.Select((NetworkHelperClient.PowerInfo d) => new
			{
				id = d.Id,
				title = d.Title,
				on = d.On
			}).ToArray(),
			timers = _wakeTimers.Select((NetworkHelperClient.PowerInfo t) => new
			{
				title = t.Title,
				detail = t.Detail
			}).ToArray()
		};
		goto IL_01bd;
	}

	private void DisposeSystemTab()
	{
		try
		{
			_condTimer?.Stop();
			_condTimer?.Dispose();
		}
		catch
		{
		}
	}

	private void EnsureTelegramUiWired()
	{
		if (_tgUiWired)
		{
			return;
		}
		_tgUiWired = true;
		TelegramCommandRouter.RgbPanelSink = RgbPanelAsync;
		try
		{
			TelegramBotService.Changed += OnTelegramBotChanged;
		}
		catch
		{
		}
	}

	private void OnTelegramBotChanged()
	{
		try
		{
			if (!base.IsDisposed && base.IsHandleCreated)
			{
				BeginInvoke(PushAppState);
			}
		}
		catch
		{
		}
	}

	private static string TgFa(string fa, string en)
	{
		if (!UiLang.IsEn)
		{
			return fa;
		}
		return en;
	}

	private Task<(string Text, string Keyboard)> RgbPanelAsync(string action)
	{
		RgbCoordinator shared = RgbCoordinator.Shared;
		if (shared == null)
		{
			return Task.FromResult((TgFa("ماژول RGB در دسترس نیست.", "The RGB module is not available."), string.Empty));
		}
		try
		{
			switch (action.ToLowerInvariant())
			{
				case "on":
				{
					if (!shared.Scene.On)
					{
						shared.Commit(shared.Scene.WithOn(true), shared.WebRev + 1);
					}
					break;
				}
				case "off":
				{
					if (shared.Scene.On)
					{
						shared.Commit(shared.Scene.WithOn(false), shared.WebRev + 1);
					}
					break;
				}
			}
			bool on = shared.Scene.On;
			string text = "💡 " + TgFa("نورپردازی", "RGB") + " · " + TgFa("وضعیت", "status") + ": " + (on ? ("🟢 " + TgFa("روشن", "ON")) : ("⚫ " + TgFa("خاموش", "OFF")));
			string keyboard = "{\"inline_keyboard\":[[{\"text\":\"" + (on ? ("⏻ " + TgFa("خاموش کردن", "Turn off")) : ("⏻ " + TgFa("روشن کردن", "Turn on"))) + "\",\"callback_data\":\"rgbm:" + (on ? "off" : "on") + "\"}],[{\"text\":\"🏠 " + TgFa("منوی اصلی", "Main menu") + "\",\"callback_data\":\"m:main\"}]]}";
			return Task.FromResult((text, keyboard));
		}
		catch (Exception ex)
		{
			return Task.FromResult((TgFa("نورپردازی: ", "RGB: ") + ex.Message, string.Empty));
		}
	}

	private string TgActiveBotName()
	{
		if (TelegramBotService.OfficialMode(_settings.Settings))
		{
			string botUsername = TelegramBotService.BotUsername;
			if (botUsername.Length <= 0)
			{
				return "ONYX Official Bot";
			}
			return "ONYX · @" + botUsername;
		}
		string text = _settings.Settings.TelegramBotUsername ?? string.Empty;
		if (text.Length <= 0)
		{
			return "custom bot";
		}
		return "@" + text;
	}

	private object BuildTgPingState()
	{
		TelegramPingResult lastPing = TelegramBotService.LastPing;
		if (lastPing == null)
		{
			return null;
		}
		return new
		{
			ok = lastPing.Ok,
			ms = lastPing.LatencyMs,
			error = lastPing.Error,
			detail = lastPing.Detail,
			via = lastPing.Via,
			proxy = lastPing.Proxy,
			seq = lastPing.Seq
		};
	}

	private string BuildTgQrState()
	{
		try
		{
			string text = TelegramBotService.PairingLinkOf(_settings.Settings);
			if (text.Length == 0)
			{
				return string.Empty;
			}
			if (string.Equals(text, _tgQrLink, StringComparison.Ordinal) && _tgQrData.Length > 0)
			{
				return _tgQrData;
			}
			using QRCodeGenerator qRCodeGenerator = new QRCodeGenerator();
			using QRCodeData data = qRCodeGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.M);
			using PngByteQRCode pngByteQRCode = new PngByteQRCode(data);
			_tgQrData = "data:image/png;base64," + Convert.ToBase64String(pngByteQRCode.GetGraphic(6));
			_tgQrLink = text;
			return _tgQrData;
		}
		catch (Exception ex)
		{
			LogService.Warn("tg qr state: " + ex.Message);
			return string.Empty;
		}
	}

	private void ShowTgLinkIntro()
	{
		AgentSettings settings = _settings.Settings;
		bool flag = TelegramBotService.OfficialMode(settings);
		TelegramPairingInfo telegramPairingInfo = (flag ? null : TelegramBotService.BeginPairing(settings));
		string plainText = TelegramBotService.PairingLinkOf(settings);
		DateTimeOffset? expiresUtc = telegramPairingInfo?.ExpiresUtc;
		Form form = new Form();
		try
		{
			form.Text = TgFa("اتصال تلگرام", "Connect Telegram");
			form.FormBorderStyle = FormBorderStyle.FixedDialog;
			form.MaximizeBox = false;
			form.MinimizeBox = false;
			form.StartPosition = FormStartPosition.CenterParent;
			form.ClientSize = new Size(420, 560);
			form.BackColor = Color.FromArgb(18, 20, 24);
			form.RightToLeft = RightToLeft.No;
			form.Font = new Font("Segoe UI", 9f);
			Label value = new Label
			{
				AutoSize = false,
				Location = new Point(20, 14),
				Size = new Size(380, 26),
				Text = TgFa("اتصال حساب تلگرام", "Link your Telegram account"),
				ForeColor = Color.White,
				Font = new Font("Segoe UI", 13f, FontStyle.Bold)
			};
			form.Controls.Add(value);
			Label value2 = new Label
			{
				AutoSize = false,
				Location = new Point(20, 44),
				Size = new Size(380, 58),
				Text = (flag ? TgFa("این کد را با تلفن همراه اسکن کنید یا دکمه «ربات را باز کن» را بزنید تا ربات رسمی ONYX به این رایانه وصل شود.", "Scan this code with your phone, or press \"Open bot\" so the official ONYX bot pairs with this PC.") : TgFa("این کد را با تلفن همراه اسکن کنید یا دکمه «ربات را باز کن» را بزنید، سپس دستور /start را بفرستید. کد فقط یک\u200cبار و تا ۱۰ دقیقه معتبر است.", "Scan this code with your phone, or press \"Open bot\" and send /start. The code is single-use and valid for 10 minutes.")),
				ForeColor = Color.FromArgb(190, 196, 205)
			};
			form.Controls.Add(value2);
			PictureBox pictureBox = new PictureBox
			{
				Location = new Point(50, 108),
				Size = new Size(320, 320),
				SizeMode = PictureBoxSizeMode.Zoom,
				BackColor = Color.White
			};
			try
			{
				using QRCodeGenerator qRCodeGenerator = new QRCodeGenerator();
				using QRCodeData data = qRCodeGenerator.CreateQrCode(plainText, QRCodeGenerator.ECCLevel.M);
				using PngByteQRCode pngByteQRCode = new PngByteQRCode(data);
				using MemoryStream stream = new MemoryStream(pngByteQRCode.GetGraphic(10));
				using Image original = Image.FromStream(stream);
				pictureBox.Image = new Bitmap(original);
			}
			catch (Exception ex)
			{
				LogService.Warn("tg qr: " + ex.Message);
			}
			form.Controls.Add(pictureBox);
			Label status = new Label
			{
				AutoSize = false,
				Location = new Point(20, 436),
				Size = new Size(380, 44),
				Text = TgFa("در انتظار /start …", "Waiting for /start …"),
				ForeColor = Color.FromArgb(120, 220, 150)
			};
			form.Controls.Add(status);
			Button button = new Button
			{
				Location = new Point(20, 486),
				Size = new Size(190, 36),
				Text = TgFa("ربات را باز کن", "Open bot"),
				FlatStyle = FlatStyle.Flat,
				BackColor = Color.FromArgb(36, 41, 48),
				ForeColor = Color.White
			};
			button.Click += delegate
			{
				TgOpenBot();
			};
			form.Controls.Add(button);
			Button button2 = new Button
			{
				Location = new Point(220, 486),
				Size = new Size(180, 36),
				Text = TgFa("بستن", "Close"),
				FlatStyle = FlatStyle.Flat,
				BackColor = Color.FromArgb(36, 41, 48),
				ForeColor = Color.White
			};
			button2.Click += delegate
			{
				form.DialogResult = DialogResult.Cancel;
				form.Close();
			};
			form.Controls.Add(button2);
			System.Windows.Forms.Timer poll = new System.Windows.Forms.Timer
			{
				Interval = 700
			};
			poll.Tick += delegate
			{
				try
				{
					if (TelegramBotService.IsConfigured(_settings.Settings))
					{
						status.Text = TgFa("اتصال برقرار شد", "Connected");
						poll.Stop();
						form.DialogResult = DialogResult.OK;
						form.Close();
					}
					else if (expiresUtc.HasValue && DateTimeOffset.UtcNow > expiresUtc.Value)
					{
						status.Text = TgFa("کد منقضی شد؛ پنجره را دوباره باز کنید.", "The code expired; reopen this window.");
						poll.Stop();
					}
				}
				catch
				{
				}
			};
			form.Load += delegate
			{
				poll.Start();
			};
			form.FormClosed += delegate
			{
				poll.Stop();
				poll.Dispose();
			};
			form.ShowDialog(this);
			PushAppState();
		}
		finally
		{
			if (form != null)
			{
				((IDisposable)form).Dispose();
			}
		}
	}

	private void TgOpenBot()
	{
		string text = TelegramBotService.PairingLinkOf(_settings.Settings);
		if (string.IsNullOrEmpty(text))
		{
			string botUsername = TelegramBotService.BotUsername;
			text = ((botUsername.Length > 0) ? ("https://t.me/" + botUsername) : string.Empty);
		}
		if (text.Length == 0)
		{
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			LogService.Warn("tg open bot: " + ex.Message);
		}
	}

	private void TgRetryConnections()
	{
		try
		{
			TelegramBotService.Stop();
			TelegramBotService.Start(_settings);
		}
		catch (Exception ex)
		{
			LogService.Warn("tg restart: " + ex.Message);
		}
	}

	private TimeplayDailySummary.Snapshot GetTimeplayDaily()
	{
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		DayOfWeek dayOfWeek = (UiLang.IsEn ? DayOfWeek.Monday : DayOfWeek.Saturday);
		if ((object)_tpDaily != null && utcNow >= _tpDailyAt && utcNow - _tpDailyAt < TimeSpan.FromSeconds(15.0) && _tpDaily.WeekStartsOn == (int)dayOfWeek && _tpDaily.TimeZone == TimeZoneInfo.Local.Id)
		{
			return _tpDaily;
		}
		PerfSessionDto active = _gameTracker.ActiveTimeplaySnapshot(utcNow);
		_tpDaily = TimeplayDailySummary.Build(_perfHistory.GetSessions(), active, utcNow, TimeZoneInfo.Local, dayOfWeek);
		_tpDailyAt = utcNow;
		return _tpDaily;
	}

	private Task LoadTimeplayAsync(bool force = false)
	{
		if (_tpLoading || (_tpLoaded && !force))
		{
			return Task.CompletedTask;
		}
		_tpLoading = true;
		_tpLoaded = true;
		_tpDaily = null;
		string text = PerfHistoryService.RangeSinceUtc(_tpRange);
		PushTimeplay(_perfHistory.GetTimeplay(text), null);
		_ = FetchTimeplaySummaryAsync(text);
		_tpLoading = false;
		return Task.CompletedTask;
	}

	private async Task FetchTimeplaySummaryAsync(string since)
	{
		SessionSummaryResponse summary = await _sessionUpload.SummaryAsync(since).ConfigureAwait(continueOnCapturedContext: false);
		if (base.IsDisposed || !base.IsHandleCreated)
		{
			return;
		}
		try
		{
			BeginInvoke(delegate
			{
				if (string.Equals(since, PerfHistoryService.RangeSinceUtc(_tpRange), StringComparison.Ordinal))
				{
					PushTimeplay(_perfHistory.GetTimeplay(since), summary);
				}
			});
		}
		catch (InvalidOperationException)
		{
		}
	}

	private void PushTimeplay(List<TimeplayGameDto> local, SessionSummaryResponse? server)
	{
		_tpSummary = server;
		List<SessionGameDto> list = server?.Games;
		bool flag = list != null && list.Count > 0;
		_tpLocalOnly = !flag;
		if (!flag)
		{
			_tpScope = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE();
			SetAppTimeplay(((IEnumerable<TimeplayGameDto>)local).Select((Func<TimeplayGameDto, object>)((TimeplayGameDto g) => new
			{
				name = g.GameName,
				min = (int)(g.TotalSeconds / 60),
				per = Array.Empty<object>()
			})).ToArray(), _tpDevicesKnown, localOnly: true);
			return;
		}
		object[] array = ((IEnumerable<SessionDeviceDto>)(server.Devices ?? new List<SessionDeviceDto>())).Select((Func<SessionDeviceDto, object>)((SessionDeviceDto d) => new
		{
			id = d.DeviceId.ToString(CultureInfo.InvariantCulture),
			name = d.Name,
			self = d.IsSelf,
			reports = d.Reports
		})).ToArray();
		if (_tpScope != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE())
		{
			List<SessionDeviceDto> devices = server.Devices;
			if (devices == null || !devices.Any((SessionDeviceDto d) => d.DeviceId.ToString(CultureInfo.InvariantCulture) == _tpScope))
			{
				_tpScope = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE();
			}
		}
		object[] games = ((IEnumerable<SessionGameDto>)list).Select((Func<SessionGameDto, object>)((SessionGameDto g) => new
		{
			name = g.GameName,
			min = (int)(g.TotalSeconds / 60),
			per = ((IEnumerable<SessionGameSplitDto>)(g.PerDevice ?? new List<SessionGameSplitDto>())).Select((Func<SessionGameSplitDto, object>)((SessionGameSplitDto p) => new
			{
				id = p.DeviceId.ToString(CultureInfo.InvariantCulture),
				min = (int)(p.Seconds / 60)
			})).ToArray()
		})).ToArray();
		_tpDevicesKnown = array;
		SetAppTimeplay(games, array, localOnly: false);
	}

	private void OnTlLcdAction(GamingWebAction message, bool media)
	{
		TlLcdBridge shared = TlLcdBridge.Shared;
		JsonElement value = message.Value;
		if (shared == null || value.ValueKind != JsonValueKind.Object)
		{
			return;
		}
		string text = (media ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYH() : LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMe()));
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pB()) ? true : false))
		{
			shared.InfoAsync(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pB());
			return;
		}
		JsonElement value2;
		string[] array = ((value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNg(), out value2) && value2.ValueKind == JsonValueKind.Array) ? value2.EnumerateArray().Where(delegate(JsonElement v)
		{
			JsonElement jsonElement5 = v;
			return jsonElement5.ValueKind == JsonValueKind.String;
		}).Select(delegate(JsonElement v)
		{
			JsonElement jsonElement4 = v;
			return jsonElement4.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		})
			.Where(delegate(string id)
			{
				int length2 = id.Length;
				return length2 > 0 && length2 <= 160;
			})
			.Distinct<string>(StringComparer.Ordinal)
			.Take(36)
			.ToArray() : Array.Empty<string>());
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYG())
		{
			JsonElement value3;
			string[] ids = ((value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dW(), out value3) && value3.ValueKind == JsonValueKind.Array) ? value3.EnumerateArray().Where(delegate(JsonElement v)
			{
				JsonElement jsonElement3 = v;
				return jsonElement3.ValueKind == JsonValueKind.String;
			}).Select(delegate(JsonElement v)
			{
				JsonElement jsonElement2 = v;
				return jsonElement2.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			})
				.Take(36)
				.ToArray() : Array.Empty<string>());
			shared.ReorderAsync(ids);
			return;
		}
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq())
		{
			shared.StopAsync(array);
			return;
		}
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYc())
		{
			shared.IdentifyAsync(array, LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kG()));
			return;
		}
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYm())
		{
			using (OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Title = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNh() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNH()),
				Filter = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNi() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNI()),
				CheckFileExists = true,
				CheckPathExists = true,
				Multiselect = true,
				RestoreDirectory = true
			})
			{
				shared.ImportLibrariesAsync((openFileDialog.ShowDialog(this) == DialogResult.OK) ? ((IReadOnlyList<string>)openFileDialog.FileNames) : ((IReadOnlyList<string>)Array.Empty<string>()));
				return;
			}
		}
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNJ() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNj() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNK()) ? true : false))
		{
			shared.LibraryActionAsync(text, LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kd()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw()));
			return;
		}
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYD())
		{
			shared.RenameAsync(LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kd()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw()));
			return;
		}
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrY())
		{
			string text2 = LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq());
			if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc() || ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtN()) ? true : false))
			{
				OnTlLcdCapture(text2);
			}
			return;
		}
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYd())
		{
			try
			{
				JsonElement value4;
				List<TlLcdCalibration> assignments = ((value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNk(), out value4) && value4.ValueKind == JsonValueKind.Array) ? (from v in value4.EnumerateArray().Take(36).Where(delegate(JsonElement v)
					{
						JsonElement jsonElement = v;
						return jsonElement.ValueKind == JsonValueKind.Object;
					})
					select v.Deserialize<TlLcdCalibration>() into v
					where v != null
					select (v)).ToList() : new List<TlLcdCalibration>());
				shared.CalibrateAsync(assignments);
				return;
			}
			catch (JsonException)
			{
				return;
			}
		}
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYE())
		{
			JsonElement value5;
			bool flag = value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNL(), out value5) && value5.ValueKind == JsonValueKind.True;
			shared.CalibrationPreviewAsync(array, flag);
			return;
		}
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pt() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pU() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pV() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kp() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pv()) ? true : false))
		{
			JsonElement value6;
				long value7;
				long? positionMs = ((value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNl(), out value6) && value6.ValueKind == JsonValueKind.Number && value6.TryGetInt64(out value7)) ? new long?(value7) : null);
				JsonElement value8;
				double value9;
				double? speed = ((value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kp(), out value8) && value8.ValueKind == JsonValueKind.Number && value8.TryGetDouble(out value9) && double.IsFinite(value9)) ? new double?(value9) : null);
				JsonElement value10;
				bool flag2 = value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pv(), out value10);
				if (flag2)
				{
					flag2 = (int)(value10.ValueKind - 5) <= 1;
				}
				bool? loop = (flag2 ? new bool?(value10.GetBoolean()) : null);
			shared.PlaybackAsync(text, array, LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNM()), positionMs, speed, loop);
			return;
		}
		TlLcdSettings tlLcdSettings;
		try
		{
			tlLcdSettings = ((value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pF(), out var value11) && value11.ValueKind == JsonValueKind.Object) ? TlLcdSettings.Clean(value11.Deserialize<TlLcdSettings>()) : new TlLcdSettings());
		}
		catch (JsonException)
		{
			return;
		}
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNm() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nP() || false || (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYH() && (LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNN()) != null || LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNn()) != null)) || (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNO() && tlLcdSettings.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nP()))
		{
			try
			{
				TlLcdNativeMediaRequest tlLcdNativeMediaRequest = value.Deserialize<TlLcdNativeMediaRequest>() ?? new TlLcdNativeMediaRequest();
				tlLcdNativeMediaRequest.Settings = tlLcdSettings;
				tlLcdNativeMediaRequest.Ids = ((array.Length != 0) ? ((IEnumerable<string>)array) : ((IEnumerable<string>)(tlLcdNativeMediaRequest.Composition?.Ids?.Where(delegate(string id)
				{
					if (id != null)
					{
						int length = id.Length;
						if (length > 0)
						{
							return length <= 160;
						}
					}
					return false;
				}).Distinct<string>(StringComparer.Ordinal).Take(36)
					.ToArray() ?? Array.Empty<string>()))).ToList();
				tlLcdNativeMediaRequest.Composition = TlLcdComposition.Clean(tlLcdNativeMediaRequest.Composition, tlLcdNativeMediaRequest.Ids);
				tlLcdNativeMediaRequest.Framing = TlLcdFraming.Clean(tlLcdNativeMediaRequest.Framing);
				if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNm())
				{
					shared.MediaPreviewAsync(tlLcdNativeMediaRequest);
				}
				else if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNO())
				{
					shared.PreviewAnimationAsync(tlLcdNativeMediaRequest);
				}
				else if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nP())
				{
					shared.SendAnimationAsync(tlLcdNativeMediaRequest);
				}
				else
				{
					shared.SendSourceAsync(tlLcdNativeMediaRequest);
				}
				return;
			}
			catch (JsonException)
			{
				return;
			}
			catch (InvalidOperationException)
			{
				return;
			}
		}
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNO())
		{
			shared.PreviewAsync(LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kd()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), tlLcdSettings);
		}
		else
		{
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pF())
			{
				shared.SettingsAsync(array, tlLcdSettings, LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNN()));
				return;
			}
			string text3 = LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ot());
			if (text3 != null && (long)text3.Length <= 11184812L)
			{
				try
				{
					shared.SendAsync(array, tlLcdSettings, LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eMF()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw()), Convert.FromBase64String(text3), LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DfE()), LcdStr(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq()));
				}
				catch (FormatException)
				{
				}
			}
		}
	}

	private async void OnTlLcdCapture(string kind)
	{
		bool flag = _tlCaptureBusy;
		if (!flag)
		{
			flag = (!(kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc()) && !(kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtN())) || 1 == 0;
		}
		if (flag)
		{
			return;
		}
		TlLcdBridge bridge = TlLcdBridge.Shared;
		if (bridge == null)
		{
			return;
		}
		_tlCaptureBusy = true;
		bool wasVisible = base.Visible;
		string error = null;
		try
		{
			Screen screen = ChooseTlCaptureScreen();
			if (screen == null)
			{
				return;
			}
			Hide();
			await Task.Delay(180);
			Rectangle? captureBounds = screen.Bounds;
			flag = UiLang.IsEn;
			RegionSelectorForm selector = new RegionSelectorForm(null, captureBounds, selectionOnly: true, flag);
			try
			{
				if (selector.ShowDialog() != DialogResult.OK || selector.Selection.IsEmpty)
				{
					return;
				}
				await Task.Delay(180);
				if (kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc())
				{
					using TlLcdCaptureFile image = await Task.Run(() => TlLcdCaptureService.CaptureImage(selector.Selection));
					await bridge.ImportLibraryAsync(image.Path);
				}
				else
				{
					using TlLcdRecordingDialog recording = new TlLcdRecordingDialog(selector.Selection, screen.WorkingArea);
					if (recording.ShowDialog() != DialogResult.OK)
					{
						goto IL_03d7;
					}
					string outputPath = recording.OutputPath;
					if (outputPath == null)
					{
						goto IL_03d7;
					}
					await bridge.ImportLibraryAsync(outputPath);
					goto end_IL_0350;
					IL_03d7:
					if (recording.Failure != null)
					{
						error = recording.Failure;
					}
					end_IL_0350:;
				}
			}
			finally
			{
				if (selector != null)
				{
					((IDisposable)selector).Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			error = ex.Message;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwr() + ex.GetType().Name);
		}
		finally
		{
			_tlCaptureBusy = false;
			if (!base.IsDisposed && wasVisible)
			{
				Show();
				Activate();
			}
		}
		if (!base.IsDisposed && error != null)
		{
			MessageBox.Show(this, UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gws() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwS(), UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwT(), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private Screen? ChooseTlCaptureScreen()
	{
		Screen[] allScreens = Screen.AllScreens;
		if (allScreens.Length == 1)
		{
			return allScreens[0];
		}
		using Form form = new Form
		{
			Text = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNo()),
			Width = 430,
			Height = 170,
			FormBorderStyle = FormBorderStyle.FixedDialog,
			StartPosition = FormStartPosition.CenterParent,
			MaximizeBox = false,
			MinimizeBox = false,
			BackColor = Color.FromArgb(17, 17, 20),
			ForeColor = Color.White,
			RightToLeft = ((!UiLang.IsEn) ? RightToLeft.Yes : RightToLeft.No),
			RightToLeftLayout = !UiLang.IsEn
		};
		ComboBox comboBox = new ComboBox
		{
			Left = 18,
			Top = 18,
			Width = 375,
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		foreach (var item3 in allScreens.Select((Screen s, int i) => (s: s, i: i)))
		{
			Screen item = item3.s;
			int item2 = item3.i;
			ComboBox.ObjectCollection items = comboBox.Items;
			string text = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNp());
			string text2 = (item2 + 1).ToString();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler.AppendFormatted(item.Bounds.Width);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKz());
			defaultInterpolatedStringHandler.AppendFormatted(item.Bounds.Height);
			items.Add(text + text2 + defaultInterpolatedStringHandler.ToStringAndClear());
		}
		comboBox.SelectedIndex = Math.Max(0, Array.FindIndex(allScreens, (Screen s) => s.DeviceName == Screen.FromControl(this).DeviceName));
		Button button = new Button
		{
			Text = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNq()),
			Left = 220,
			Top = 65,
			Width = 173,
			Height = 34,
			DialogResult = DialogResult.OK
		};
		Button button2 = new Button
		{
			Text = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNr()),
			Left = 18,
			Top = 65,
			Width = 173,
			Height = 34,
			DialogResult = DialogResult.Cancel
		};
		form.Controls.AddRange(new Control[3] { comboBox, button, button2 });
		form.AcceptButton = button;
		form.CancelButton = button2;
		return (form.ShowDialog(this) == DialogResult.OK) ? allScreens[comboBox.SelectedIndex] : null;
	}

	private void DropLiveIfStale()
	{
		if (_trLive != null && !((DateTime.UtcNow - _trLiveAtUtc).TotalMilliseconds < 6000.0))
		{
			_trLive = null;
			PushAppState();
		}
	}

	private static double? Round1(double? v)
	{
		if (v.HasValue)
		{
			return Math.Round(v.GetValueOrDefault(), 2);
		}
		return null;
	}

	private void SetTrafficLive(bool on)
	{
		_trLiveWanted = on;
		if (on && !_trLiveUnsupported)
		{
			if (_trLiveTimer == null)
			{
				_trLiveTimer = new System.Windows.Forms.Timer
				{
					Interval = 2000
				};
				_trLiveTimer.Tick += delegate
				{
					_ = LoadTrafficLiveAsync();
				};
				_trLiveTimer.Start();
				_ = LoadTrafficLiveAsync();
				_trRangeTimer = new System.Windows.Forms.Timer
				{
					Interval = 5000
				};
				_trRangeTimer.Tick += delegate
				{
					_ = LoadTrafficAsync(force: true);
				};
				_trRangeTimer.Start();
			}
		}
		else
		{
			_trLiveTimer?.Stop();
			_trLiveTimer?.Dispose();
			_trLiveTimer = null;
			_trRangeTimer?.Stop();
			_trRangeTimer?.Dispose();
			_trRangeTimer = null;
			DropLiveIfStale();
		}
	}

	private bool TrafficRangeHasNow()
	{
		return RangeHasNow(_trRange, _trTo, DateTime.Today);
	}

	internal static bool RangeHasNow(string range, DateTime to, DateTime today)
	{
		if (!(range != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa()))
		{
			if (to > DateTime.MinValue)
			{
				return to.Date >= today.Date;
			}
			return false;
		}
		return true;
	}

	private async Task LoadTrafficLiveAsync()
	{
		if (_trLiveBusy || !_trLiveWanted || _trLiveUnsupported)
		{
			return;
		}
		_trLiveBusy = true;
		try
		{
			NetworkHelperClient.HelperResponse helperResponse = await _netHelper.NetUsageLiveAsync();
			if (helperResponse == null || !helperResponse.Ok)
			{
				bool flag = helperResponse != null;
				if (flag)
				{
					string error = helperResponse.Error;
					flag = ((error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akA() || error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu()) ? true : false);
				}
				if (flag)
				{
					_trLiveUnsupported = true;
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVz());
					SetTrafficLive(on: false);
				}
				DropLiveIfStale();
				return;
			}
			List<NetworkHelperClient.NetUsageLiveRow> source = helperResponse.Live ?? new List<NetworkHelperClient.NetUsageLiveRow>();
			if (helperResponse.LiveSlotSec > 0)
			{
				_trLiveSlotSec = helperResponse.LiveSlotSec;
			}
			if (helperResponse.LiveRateSec > 0)
			{
				_trLiveRateSec = helperResponse.LiveRateSec;
			}
			HashSet<string> known = new HashSet<string>(StringComparer.Ordinal);
			object[] array = _trApps ?? Array.Empty<object>();
			for (int i = 0; i < array.Length; i++)
			{
				string text = (array[i] as TrafficApp)?.Key;
				if (text != null && text.Length > 0)
				{
					known.Add(text);
				}
			}
			_trLive = ((IEnumerable<NetworkHelperClient.NetUsageLiveRow>)source).Select((Func<NetworkHelperClient.NetUsageLiveRow, object>)((NetworkHelperClient.NetUsageLiveRow r) => new TrafficLive(r.Key, (r.Name.Length > 0) ? r.Name : ShortExe(r.Exe), r.Exe, r.Via, CategoryFor(r.Key), r.Down10, r.Up10, r.Down60, r.Up60, r.Spark ?? Array.Empty<long>(), !known.Contains(r.Key)))).ToArray();
			_trLiveAtUtc = DateTime.UtcNow;
			PushAppState();
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GvA() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			DropLiveIfStale();
		}
		finally
		{
			_trLiveBusy = false;
		}
	}

	private async Task LoadTrafficAsync(bool force = false)
	{
		{
			if (_trBusy || (!force && _trApps != null && (DateTime.UtcNow - _trLoadedUtc).TotalSeconds < 10.0))
			{
				return;
			}
			_trBusy = true;
			_trLoading = _trApps == null;
			PushAppState();
			try
			{
				string queriedRange;
				DateTime queriedFrom;
				DateTime queriedTo;
				do
				{
					queriedRange = _trRange;
					queriedFrom = _trFrom;
					queriedTo = _trTo;
					await LoadNetAppsAsync();
					long? fromUnix = null;
					long? toUnix = null;
					if (queriedRange == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa() && queriedTo >= queriedFrom && queriedFrom > DateTime.MinValue)
					{
						fromUnix = new DateTimeOffset(queriedFrom).ToUnixTimeSeconds();
						toUnix = new DateTimeOffset(queriedTo.AddDays(1.0)).ToUnixTimeSeconds();
					}
					NetworkHelperClient.HelperResponse res = await _netHelper.NetUsageQueryAsync(queriedRange, fromUnix, toUnix);
					if (res == null || !res.Ok)
					{
						_trError = res?.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVY();
						_trTracking = false;
						if (_trApps == null)
						{
							_trApps = Array.Empty<object>();
						}
						if (_trSeries == null)
						{
							_trSeries = Array.Empty<object>();
						}
						break;
					}
					_trError = (res.Tracking ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (res.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVy()));
					_trTracking = res.Tracking;
					MainWindow mainWindow = this;
					long? first = res.First;
					long trFirstUnix;
					if (first.HasValue)
					{
						long valueOrDefault = first.GetValueOrDefault();
						if (valueOrDefault > 0)
						{
							trFirstUnix = valueOrDefault;
							goto IL_031c;
						}
					}
					trFirstUnix = 0L;
					goto IL_031c;
					IL_031c:
					mainWindow._trFirstUnix = trFirstUnix;
					List<NetworkHelperClient.NetUsageApp> usage = res.Usage ?? new List<NetworkHelperClient.NetUsageApp>();
					IReadOnlyCollection<string> have = await Task.Run(delegate
					{
						foreach (NetworkHelperClient.NetUsageApp item in usage)
						{
							if (item.Exe.Length > 0)
							{
								try
								{
									AppIconCacheService.Instance.EnsureIcon(IconKeyFor(item), item.Exe);
								}
								catch
								{
								}
							}
						}
						return AppIconCacheService.Instance.AvailableKeys();
					});
					_trApps = ((IEnumerable<NetworkHelperClient.NetUsageApp>)usage).Select((Func<NetworkHelperClient.NetUsageApp, object>)delegate(NetworkHelperClient.NetUsageApp u)
					{
						GamingAppDto gamingAppDto = FindNetApp(u.Exe);
						return new TrafficApp(u.Key, CategoryFor(u.Key), (u.Name.Length > 0) ? u.Name : ShortExe(u.Exe), u.Exe, u.Publisher, u.Up, u.Down, u.Via, have.Contains(AppIconCacheService.FileKey(IconKeyFor(u))) ? AppIconCacheService.FileKey(IconKeyFor(u)) : null, (gamingAppDto == null) ? null : new bool?(gamingAppDto.Blocked == 1));
					}).ToArray();
					_trSeries = ((IEnumerable<NetworkHelperClient.NetUsagePoint>)(res.Series ?? new List<NetworkHelperClient.NetUsagePoint>())).Select((Func<NetworkHelperClient.NetUsagePoint, object>)((NetworkHelperClient.NetUsagePoint p) => new TrafficPoint(p.Bucket, p.Up, p.Down))).ToArray();
					_trLoadedUtc = DateTime.UtcNow;
				}
				while (_trRange != queriedRange || _trFrom != queriedFrom || _trTo != queriedTo);
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVZ() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				_trError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GVY();
			}
			finally
			{
				_trBusy = false;
				_trLoading = false;
				PushAppState();
			}
		}
	}

	private static string? CategoryFor(string usageKey)
	{
		if (!usageKey.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNs(), StringComparison.Ordinal))
		{
			return null;
		}
		return WindowsBlockService.CardForService(usageKey.Substring(4, usageKey.Length - 4));
	}

	private static string IconKeyFor(NetworkHelperClient.NetUsageApp u)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNT() + SafeIconExe(Path.GetFileName(u.Exe));
	}

	private static string ShortExe(string exe)
	{
		try
		{
			return (exe.Length > 0) ? Path.GetFileNameWithoutExtension(exe) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGM();
		}
		catch
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGM();
		}
	}

	private object BuildTrafficState()
	{
		return new
		{
			unlocked = true,
			range = _trRange,
			from = ((_trFrom > DateTime.MinValue) ? IsoDay(_trFrom) : null),
			to = ((_trTo > DateTime.MinValue) ? IsoDay(_trTo) : null),
			first = ((_trFirstUnix > 0) ? IsoDay(DateTimeOffset.FromUnixTimeSeconds(_trFirstUnix).ToLocalTime().Date) : null),
			loading = _trLoading,
			tracking = _trTracking,
			error = ((_trError.Length > 0) ? _trError : null),
			apps = _trApps,
			series = _trSeries,
			live = (TrafficRangeHasNow() ? _trLive : null),
			liveSlotSec = _trLiveSlotSec,
			liveRateSec = _trLiveRateSec,
			liveDownMbps = (TrafficRangeHasNow() ? Round1(_netSampler?.DownMbps) : null),
			liveUpMbps = (TrafficRangeHasNow() ? Round1(_netSampler?.UpMbps) : null)
		};
	}

	private static string IsoDay(DateTime d)
	{
		return d.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUL(), CultureInfo.InvariantCulture);
	}

	private static DateTime? ParseIsoDay(string? s)
	{
		if (!DateTime.TryParseExact(s, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUL(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return null;
		}
		return result.Date;
	}

	private void OnTrafficRange(string? range, string? span)
	{
		string text = ((range == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akn() || range == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akO() || range == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE() || ((range == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa()) ? true : false)) ? range : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akn());
		DateTime dateTime = DateTime.MinValue;
		DateTime dateTime2 = DateTime.MinValue;
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa())
		{
			string[] array = (span ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Split('|');
			DateTime? dateTime3 = ((array.Length == 2) ? ParseIsoDay(array[0]) : null);
			DateTime? dateTime4 = ((array.Length == 2) ? ParseIsoDay(array[1]) : null);
			if (!dateTime3.HasValue)
			{
				return;
			}
			DateTime valueOrDefault = dateTime3.GetValueOrDefault();
			if (!dateTime4.HasValue)
			{
				return;
			}
			DateTime valueOrDefault2 = dateTime4.GetValueOrDefault();
			if (valueOrDefault2 < valueOrDefault || valueOrDefault > DateTime.Today)
			{
				return;
			}
			dateTime = valueOrDefault;
			dateTime2 = ((valueOrDefault2 > DateTime.Today) ? DateTime.Today : valueOrDefault2);
		}
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa())
		{
			if (_trRange == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa() && dateTime == _trFrom && dateTime2 == _trTo)
			{
				return;
			}
			_trFrom = dateTime;
			_trTo = dateTime2;
		}
		else if (text == _trRange)
		{
			return;
		}
		_trRange = text;
		_ = LoadTrafficAsync(force: true);
	}

	private async void OnTrafficPurge()
	{
		bool flag = await _netHelper.NetUsagePurgeAsync();
		_trApps = null;
		_trSeries = null;
		ShowWebAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwV(), flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwW() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwv(), flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebg());
		await LoadTrafficAsync(force: true);
	}

	private GamingAppDto? FindNetApp(string? exePath)
	{
		if (string.IsNullOrWhiteSpace(exePath))
		{
			return null;
		}
		string file;
		try
		{
			file = Path.GetFileName(exePath);
		}
		catch
		{
			file = exePath;
		}
		if (file.Length == 0)
		{
			return null;
		}
		return _netApps.FirstOrDefault((GamingAppDto a) => string.Equals(a.Exe, file, StringComparison.OrdinalIgnoreCase));
	}

	private async void OnTrafficBlock(string? exePath, bool wantBlock)
	{
		if (!string.IsNullOrWhiteSpace(exePath))
		{
			GamingAppDto gamingAppDto = FindNetApp(exePath);
			if (gamingAppDto == null)
			{
				await LoadNetAppsAsync(force: true);
				gamingAppDto = FindNetApp(exePath);
			}
			if (gamingAppDto == null)
			{
				ShowWebAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GwU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gwu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
				PushAppState();
			}
			else if (gamingAppDto.Blocked == 1 == wantBlock)
			{
				await LoadTrafficAsync(force: true);
			}
			else
			{
				await OnWebAppToggleAsync(gamingAppDto.AppKey, wantBlock);
				await LoadTrafficAsync(force: true);
			}
		}
	}

	private void HookUpdateService()
	{
		if (_updHooked)
		{
			return;
		}
		_updHooked = true;
		// GitHubUpdates is the live update state source; every phase change
		// (checking/available/downloading progress/failed) re-pushes app state
		GitHubUpdates.Changed += delegate
		{
			try
			{
				if (!base.IsDisposed && base.IsHandleCreated)
				{
					BeginInvoke(PushAppState);
				}
			}
			catch
			{
			}
		};
	}

	private void MarkUpdateSeen()
	{
		// GitHub update flow: the seen marker applies to the release version
		// pushed by GitHubUpdates, not the dormant manifest service
		string? newVersionRaw = GitHubUpdates.Current.NewVersion;
		Version? newVersion = Version.TryParse(newVersionRaw, out Version? parsed) ? parsed : null;
		if ((object)newVersion != null)
		{
			string text = newVersion.ToString();
			if (!string.Equals(_settings.Settings.UpdateSeenVersion, text, StringComparison.Ordinal))
			{
				_settings.Settings.UpdateSeenVersion = text;
				_settings.Save();
			}
		}
	}

	private async void OnUpdCheck()
	{
		if (_cb.CheckForUpdate != null)
		{
			try
			{
				await _cb.CheckForUpdate(arg: false);
			}
			catch
			{
			}
			PushAppState();
		}
	}

	private object BuildUpdateState()
	{
		// GitHub update flow: state comes from GitHubUpdates (feed check,
		// download progress, verification). Phase tokens are plain ASCII on
		// purpose - the web maps them to localized text (EN/FA).
		GitHubUpdates.Snapshot current = GitHubUpdates.Current;
		string text = current.NewVersion;
		string phase = current.Phase switch
		{
			GitHubUpdates.Phase.Checking => "checking",
			GitHubUpdates.Phase.UpToDate => "uptodate",
			GitHubUpdates.Phase.Available => "available",
			GitHubUpdates.Phase.Downloading => "downloading",
			GitHubUpdates.Phase.Verifying => "verifying",
			GitHubUpdates.Phase.Ready => "ready",
			GitHubUpdates.Phase.Applying => "applying",
			GitHubUpdates.Phase.Failed => "failed",
			GitHubUpdates.Phase.NetError => "neterror",
			_ => "idle",
		};
		bool live = text != null && (current.Phase == GitHubUpdates.Phase.Available || current.Phase == GitHubUpdates.Phase.Ready || current.Phase == GitHubUpdates.Phase.Applying);
		bool attention = live && !string.Equals(_settings.Settings.UpdateSeenVersion, text, StringComparison.Ordinal);
		string version = AppInfo.Version;
		double totalMb = Math.Round((double)current.TotalBytes / 1048576.0, 1);
		double doneMb = Math.Round((double)Math.Min(current.DoneBytes, (current.TotalBytes == 0L) ? current.DoneBytes : current.TotalBytes) / 1048576.0, 1);
		int pct = ((current.TotalBytes > 0) ? ((int)Math.Clamp((double)current.DoneBytes * 100.0 / (double)current.TotalBytes, 0.0, 100.0)) : 0);
		string error = current.Error;
		DateTime? lastCheckUtc = current.LastCheckUtc;
		object obj = ((!lastCheckUtc.HasValue) ? null : RelTimeFa(lastCheckUtc.GetValueOrDefault()));
		return new
		{
			phase = phase,
			verCur = version,
			verNew = text,
			notes = Array.Empty<string>(),
			isDelta = false,
			totalMb = totalMb,
			doneMb = doneMb,
			pct = pct,
			speedMbps = 0.0,
			error = error,
			lastCheck = (string)obj,
			attention = attention
		};
	}

		private static string RelTimeFa(DateTime utc)
	{
		int num = (int)Math.Max(0.0, (DateTime.UtcNow - utc).TotalMinutes);
		if (num < 1)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEQ();
		}
		if (num < 60)
		{
			return Fa(num.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEq();
		}
		int num2 = num / 60;
		if (num2 < 24)
		{
			return Fa(num2.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtJ();
		}
		return Fa((num2 / 24).ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtK();
	}

	internal static string CamPath(string prefix, string kind, string? mediaDir = null)
	{
		bool flag = string.IsNullOrWhiteSpace(prefix);
		if (!flag)
		{
			flag = ((prefix == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() || prefix == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH()) ? true : false);
		}
		bool flag2 = flag || Path.GetFileName(prefix) != prefix || prefix.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || string.IsNullOrWhiteSpace(kind);
		if (!flag2)
		{
			flag2 = ((kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() || kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH()) ? true : false);
		}
		if (flag2 || Path.GetFileName(kind) != kind || kind.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNv());
		}
		return Path.Combine(CamManagedDir(Path.Combine(mediaDir ?? RecorderService.RecordDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNW())) ?? throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVF(), prefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() + kind);
	}

	internal static string? CamManagedDir(string clipPath)
	{
		try
		{
			string a = Path.GetDirectoryName(Path.GetFullPath(clipPath))?.TrimEnd('\\', '/');
			string[] array = new string[2]
			{
				RecorderService.RecordDir,
				RecorderService.HighlightDir
			};
			foreach (string text in array)
			{
				if (string.Equals(a, Path.GetFullPath(text).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase))
				{
					return text;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	internal static string CamPathForClip(string clipPath, string kind)
	{
		return CamPath(CamPrefixOf(clipPath), kind, CamManagedDir(clipPath) ?? throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNY()));
	}

	private static string CamSidePath(string clipPath)
	{
		return Path.Combine(Path.GetDirectoryName(clipPath) ?? RecorderService.RecordDir, Path.GetFileNameWithoutExtension(clipPath) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIz());
	}

	private static string CamKey(WebcamDevices.Device d)
	{
		if (d.Path.Length <= 0)
		{
			return d.Name;
		}
		return d.Path;
	}

	internal static bool IsCamSideName(string name)
	{
		return name.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIz(), StringComparison.OrdinalIgnoreCase);
	}

	private static string CamPrefixOf(string path)
	{
		string fileName = Path.GetFileName(path);
		if (!fileName.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGT(), StringComparison.OrdinalIgnoreCase))
		{
			return Path.GetFileNameWithoutExtension(fileName);
		}
		string text = fileName;
		return text.Substring(0, text.Length - 8);
	}

	private static bool InRecordDir(string path)
	{
		try
		{
			return string.Equals(Path.GetDirectoryName(Path.GetFullPath(path))?.TrimEnd('\\', '/'), Path.GetFullPath(RecorderService.RecordDir).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	private static bool ClipHasCam(string clipPath)
	{
		if (CamManagedDir(clipPath) != null)
		{
			return File.Exists(CamSidePath(clipPath));
		}
		return false;
	}

	private static bool ClipCamAttached(string clipPath)
	{
		if (CamManagedDir(clipPath) != null)
		{
			return File.Exists(CamPathForClip(clipPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNZ()));
		}
		return false;
	}

	private static void CamTryDelete(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNz() + Path.GetFileName(path) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + ex.GetType().Name);
		}
	}

	private WebcamDevices.Layout CamLayoutPref()
	{
		RecPrefs recP = RecP;
		string camCorner = recP.CamCorner;
		return new WebcamDevices.Layout((camCorner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwa() || camCorner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtX() || camCorner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etx() || ((camCorner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwC()) ? true : false)) ? recP.CamCorner : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), recP.CamX, recP.CamY, Math.Clamp(recP.CamSize, 12.0, 45.0), (recP.CamShape == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHX(), recP.CamMirror, WebcamDevices.NormalizeRotate(recP.CamRotate));
	}

	private static object CamLayoutJs(WebcamDevices.Layout l)
	{
		return new
		{
			corner = l.Corner,
			x = Math.Round(l.X, 2),
			y = Math.Round(l.Y, 2),
			size = Math.Round(l.Size, 2),
			shape = l.Shape,
			mirror = l.Mirror,
			rotate = l.Rotate
		};
	}

	private static WebcamDevices.Layout? CamLayoutFrom(JsonElement v)
	{
		if (v.ValueKind != JsonValueKind.Object)
		{
			return null;
		}
		string text = S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return new WebcamDevices.Layout((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwa() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtX() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etx() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwC()) ? true : false)) ? text : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Math.Clamp(D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), 0.0), 0.0, 100.0), Math.Clamp(D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byL(), 0.0), 0.0, 100.0), Math.Clamp(D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJa(), 27.0), 12.0, 45.0), (S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHX()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHX(), B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enA()), WebcamDevices.NormalizeRotate(D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ena(), 0.0)));
		bool B(string k)
		{
			if (v.TryGetProperty(k, out var value))
			{
				return value.ValueKind == JsonValueKind.True;
			}
			return false;
		}
		double D(string k, double d)
		{
			if (!v.TryGetProperty(k, out var value2) || value2.ValueKind != JsonValueKind.Number || !value2.TryGetDouble(out var value3) || !double.IsFinite(value3))
			{
				return d;
			}
			return value3;
		}
		string S(string k, string d)
		{
			if (!v.TryGetProperty(k, out var value4) || value4.ValueKind != JsonValueKind.String)
			{
				return d;
			}
			return value4.GetString() ?? d;
		}
	}

	private static CamMeta? CamMetaLoad(string prefix, string? mediaDir = null)
	{
		string path = CamPath(prefix, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKz(), mediaDir);
		try
		{
			return File.Exists(path) ? JsonSerializer.Deserialize<CamMeta>(File.ReadAllText(path)) : null;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enB() + prefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enb() + ex.GetType().Name);
			return null;
		}
	}

	private CamMeta CamMetaFor(string prefix, string? mediaDir = null)
	{
		CamMeta camMeta = CamMetaLoad(prefix, mediaDir);
		if (camMeta != null)
		{
			return camMeta;
		}
		CamMeta camMeta2 = new CamMeta();
		camMeta2.SetLayout(CamLayoutPref());
		return camMeta2;
	}

	private static void CamMetaSave(string prefix, CamMeta meta, string? mediaDir = null)
	{
		string text = CamPath(prefix, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKz(), mediaDir);
		Directory.CreateDirectory(Path.GetDirectoryName(text));
		File.WriteAllText(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), JsonSerializer.Serialize(meta));
		File.Move(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), text, overwrite: true);
	}

	private WebcamDevices.Device? CamSelected()
	{
		return WebcamDevices.Resolve(_camDevs, RecP.CamDevPath, RecP.CamDevName);
	}

	private IReadOnlyList<WebcamDevices.Choice> CamModesOf(WebcamDevices.Device? d)
	{
		if ((object)d == null || WebcamDevices.UsesDeviceDefaults(d) || !_camModes.TryGetValue(CamKey(d), out var value))
		{
			return Array.Empty<WebcamDevices.Choice>();
		}
		return value;
	}

	private void WebcamRefresh(bool force = false)
	{
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
		if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
		{
			return;
		}
		string exe = ffmpegStatus.Path;
		if (exe == null)
		{
			return;
		}
		if (_camRefreshing)
		{
			_camRefreshAgain |= force;
		}
		else
		{
			if (!force && _camRefreshedUtc != default(DateTime) && (DateTime.UtcNow - _camRefreshedUtc).TotalSeconds < 15.0)
			{
				return;
			}
			_camRefreshing = true;
			RecPrefs recP = RecP;
			string wantPath = recP.CamDevPath;
			string wantName = recP.CamDevName;
			string bufPath = recP.BufCamDevPath;
			string bufName = recP.BufCamDevName;
			Task.Run(async delegate
			{
				IReadOnlyList<WebcamDevices.Device> devs = Array.Empty<WebcamDevices.Device>();
				WebcamDevices.Device sel = null;
				IReadOnlyList<WebcamDevices.Choice> modes = null;
				WebcamDevices.Device bufSel = null;
				IReadOnlyList<WebcamDevices.Choice> bufModes = null;
				bool privacy = false;
				await _camAccess.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
				try
				{
					await JoinCameraStopsAsync().ConfigureAwait(continueOnCapturedContext: false);
					devs = WebcamDevices.ParseDeviceList(await WebcamCapture.RunCaptureAsync(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRo()).ConfigureAwait(continueOnCapturedContext: false));
					sel = WebcamDevices.Resolve(devs, wantPath, wantName) ?? ((wantPath.Length == 0 && wantName.Length == 0) ? devs.FirstOrDefault() : null);
					if ((object)sel != null && !CamOwnerBusy && !WebcamDevices.UsesDeviceDefaults(sel))
					{
						modes = WebcamDevices.Choices(WebcamDevices.ParseOptions(await WebcamCapture.RunCaptureAsync(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRQ() + CamKey(sel).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk()).ConfigureAwait(continueOnCapturedContext: false)));
					}
					bufSel = WebcamDevices.Resolve(devs, bufPath, bufName) ?? ((bufPath.Length == 0 && bufName.Length == 0) ? devs.FirstOrDefault() : null);
					if ((object)bufSel != null && !CamOwnerBusy && !WebcamDevices.UsesDeviceDefaults(bufSel))
					{
						IReadOnlyList<WebcamDevices.Choice> readOnlyList = ((sel == bufSel) ? modes : WebcamDevices.Choices(WebcamDevices.ParseOptions(await WebcamCapture.RunCaptureAsync(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRQ() + CamKey(bufSel).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk()).ConfigureAwait(continueOnCapturedContext: false))));
						IReadOnlyList<WebcamDevices.Choice> readOnlyList2 = readOnlyList;
						bufModes = readOnlyList2;
					}
					privacy = WebcamDevices.PrivacyBlocksNow();
				}
				catch (Exception ex)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjh() + ex.GetType().Name);
				}
				finally
				{
					_camAccess.Release();
				}
				try
				{
					if (!base.IsDisposed)
					{
						BeginInvoke(delegate
						{
							_camRefreshing = false;
							_camRefreshedUtc = DateTime.UtcNow;
							bool num = !_camDevs.SequenceEqual(devs) || _camPrivacy != privacy;
							_camDevs = devs;
							_camPrivacy = privacy;
							if ((object)sel != null && modes != null && modes.Count > 0)
							{
								_camModes[CamKey(sel)] = modes;
							}
							if ((object)bufSel != null && bufModes != null && bufModes.Count > 0)
							{
								_camModes[CamKey(bufSel)] = bufModes;
							}
							RecPrefs recP2 = RecP;
							if ((object)sel != null && recP2.CamDevPath == wantPath && recP2.CamDevName == wantName && (recP2.CamDevPath != sel.Path || recP2.CamDevName != sel.Name))
							{
								if (recP2.CamDevPath.Length > 0)
								{
									LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUp() + sel.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUQ());
								}
								recP2.CamDevPath = sel.Path;
								recP2.CamDevName = sel.Name;
								SaveRecPrefs();
							}
							if ((object)bufSel != null && recP2.BufCamDevPath == bufPath && recP2.BufCamDevName == bufName && (recP2.BufCamDevPath != bufSel.Path || recP2.BufCamDevName != bufSel.Name))
							{
								recP2.BufCamDevPath = bufSel.Path;
								recP2.BufCamDevName = bufSel.Name;
								SaveRecPrefs();
							}
							WebcamSyncReplay();
							WebcamSyncPreview();
							if (num)
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enB());
								defaultInterpolatedStringHandler.AppendFormatted(devs.Count);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUq());
								defaultInterpolatedStringHandler.AppendFormatted(privacy ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
								LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + ((devs.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), devs.Select((WebcamDevices.Device d) => d.Name))) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
							}
							PushAppState();
							if (_camRefreshAgain)
							{
								_camRefreshAgain = false;
								WebcamRefresh(force: true);
							}
						});
					}
				}
				catch
				{
				}
			});
		}
	}

	private string CamStateNow(WebcamDevices.Device? sel)
	{
		RecPrefs recP = RecP;
		if (_camPrivacy)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHY();
		}
		WebcamCapture camRec = _camRec;
		if (camRec != null && camRec.State == WebcamCapture.Phase.Lost)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHy();
		}
		if (_camOpenFail == WebcamDevices.OpenFailure.Busy)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt();
		}
		if ((object)sel == null)
		{
			if (_camRefreshedUtc == default(DateTime))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
			}
			if (recP.CamDevPath.Length != 0 || recP.CamDevName.Length != 0)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEU();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
		}
		WebcamCapture webcamCapture = CamLive();
		if (webcamCapture != null && webcamCapture.Seconds > 4.0 && !webcamCapture.Mode.DeviceDefaults && webcamCapture.Fps > 0.0 && webcamCapture.Fps < (double)webcamCapture.Mode.Fps * 0.8)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enC();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
	}

	private WebcamCapture? CamLive()
	{
		WebcamCapture camRec = _camRec;
		if (camRec == null || camRec.State != WebcamCapture.Phase.Running)
		{
			camRec = _camPrev;
			if (camRec == null || camRec.State != WebcamCapture.Phase.Running)
			{
				return null;
			}
			return _camPrev;
		}
		return _camRec;
	}

	private bool ReplayCameraMatches(WebcamDevices.Device? selected)
	{
		if ((object)selected != null)
		{
			HighlightWebcamBuffer bufCam = _bufCam;
			if (bufCam != null && bufCam.Running)
			{
				WebcamDevices.Device activeDevice = bufCam.ActiveDevice;
				if ((object)activeDevice != null)
				{
					return string.Equals(CamKey(selected), CamKey(activeDevice), StringComparison.OrdinalIgnoreCase);
				}
			}
		}
		return false;
	}

	private bool ReplayCameraPreviewVisible()
	{
		if (_camPrevModal && _camInspectScope != null && !_camInspectLoading && !_camPrivacy && _curWebTab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq() && base.Visible)
		{
			return base.WindowState != FormWindowState.Minimized;
		}
		return false;
	}

	private WebcamDevices.Device? InspectedCamera()
	{
		WebcamDevices.Device device = _camDevs.FirstOrDefault((WebcamDevices.Device d) => CamKey(d) == _camInspectDev);
		if ((object)device == null)
		{
			string camInspectDev = _camInspectDev;
			if (camInspectDev == null || camInspectDev.Length != 0)
			{
				return null;
			}
			device = _camDevs.FirstOrDefault();
		}
		return device;
	}

	private byte[]? ReadReplayCameraPreview(string requestUri)
	{
		if (WebcamDevices.PrivacyBlocksNow())
		{
			_camPrivacy = true;
			_bufCam?.SetPreviewEnabled(enabled: false);
			return null;
		}
		if (!ReplayCameraPreviewVisible() || !Uri.TryCreate(requestUri, UriKind.Absolute, out Uri result) || result.AbsolutePath != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + _bufCamGeneration + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eha())
		{
			return null;
		}
		if (!ReplayCameraMatches(InspectedCamera()))
		{
			return null;
		}
		return _bufCam?.GetPreviewFrame()?.Jpeg;
	}

	private object BuildCamState()
	{
		RecPrefs recP = RecP;
		if ((recP.Cam || recP.BufCam) && _curWebTab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq())
		{
			WebcamRefresh();
		}
		if (_camPrev != null && !WebcamPreviewWanted())
		{
			WebcamSyncPreview();
		}
		if (_camSwapRetry.Count > 0)
		{
			WebcamRetrySwaps();
		}
		return BuildCameraInfo(CamSelected(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sm(), (recP.CamDevPath.Length > 0) ? recP.CamDevPath : recP.CamDevName, recP.CamDevName);
	}

	private bool WebcamPreviewWanted()
	{
		if ((_camPrevModal ? (_camInspectScope != null) : RecP.Cam) && (_camPrevCard || _camPrevModal) && _curWebTab == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq() && base.Visible && base.WindowState != FormWindowState.Minimized)
		{
			RecorderService recorder = _recorder;
			if ((recorder == null || recorder.State == RecorderService.RecState.Idle) && _camRec == null && !_camStarting)
			{
				HighlightWebcamBuffer bufCam = _bufCam;
				if ((bufCam == null || !bufCam.Running) && !_bufCamStarting && !_camPrivacy)
				{
					return !_camInspectLoading;
				}
			}
		}
		return false;
	}

	private async void WebcamSyncPreview()
	{
		_bufCam?.SetPreviewEnabled(ReplayCameraPreviewVisible() && ReplayCameraMatches(InspectedCamera()));
		if (!WebcamPreviewWanted())
		{
			_ = StopCamPreviewAsync();
		}
		else
		{
			if (_camPrev != null || _camPreviewOpening)
			{
				return;
			}
			FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
			if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
			{
				return;
			}
			string exe = ffmpegStatus.Path;
			if (exe == null)
			{
				return;
			}
			_camPreviewOpening = true;
			await _camAccess.WaitAsync();
			try
			{
				await _camPreviewStop;
				await _bufCamStop;
				await JoinCameraStopsAsync();
				if (!WebcamPreviewWanted())
				{
					return;
				}
				object obj;
				if (!_camPrevModal)
				{
					obj = CamSelected();
				}
				else
				{
					obj = _camDevs.FirstOrDefault((WebcamDevices.Device d) => CamKey(d) == _camInspectDev);
					if (obj == null)
					{
						string camInspectDev = _camInspectDev;
						obj = ((camInspectDev != null && camInspectDev.Length == 0) ? _camDevs.FirstOrDefault() : null);
					}
				}
				WebcamDevices.Device device = (WebcamDevices.Device)obj;
				string id = (_camPrevModal ? _camInspectQ : RecP.CamQ);
				WebcamDevices.Choice choice = WebcamDevices.ResolveCaptureMode(device, CamModesOf(device), id);
				if ((object)device == null || (object)choice == null)
				{
					WebcamRefresh(force: true);
					return;
				}
				Directory.CreateDirectory(CamPreviewDir);
				WebcamCapture cap = new WebcamCapture(preview: true, Path.Combine(CamPreviewDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxw()), choice, device.Name);
				cap.Changed += delegate
				{
					CamCaptureChanged(cap);
				};
				if (!cap.Start(exe, device, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))
				{
					_camOpenFail = cap.Failure;
					cap.Dispose();
				}
				else
				{
					_camPrev = cap;
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxX() + device.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz() + choice.Label);
				}
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxx() + ex.GetType().Name);
			}
			finally
			{
				_camAccess.Release();
				_camPreviewOpening = false;
				if (!base.IsDisposed)
				{
					PushAppState();
				}
			}
		}
	}

	private async void WebcamRestartPreview()
	{
		await StopCamPreviewAsync();
		if (!base.IsDisposed)
		{
			WebcamSyncPreview();
			PushAppState();
		}
	}

	private static async Task CamStopAndDispose(WebcamCapture cap)
	{
		try
		{
			await cap.StopAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
		}
		cap.Dispose();
	}

	private void WebcamPreviewOff()
	{
		if (_camPrevCard || _camPrevModal || _camPrev != null)
		{
			_camPrevCard = false;
			_camPrevModal = false;
			WebcamSyncPreview();
		}
	}

	private void WebcamPreviewAction(GamingWebAction m)
	{
		bool valueBool = m.ValueBool;
		string key = m.Key;
		if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enc() || ((key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enD()) ? true : false))
		{
			_camPrevModal = valueBool;
		}
		else
		{
			_camPrevCard = valueBool;
		}
		if (valueBool)
		{
			_camOpenFail = WebcamDevices.OpenFailure.None;
		}
		WebcamSyncPreview();
		PushAppState();
	}

	private void CamCaptureChanged(WebcamCapture cap)
	{
		try
		{
			if (base.IsDisposed)
			{
				return;
			}
			BeginInvoke(delegate
			{
				string value = (cap.Preview ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeG());
				if (cap.State == WebcamCapture.Phase.Failed)
				{
					_camOpenFail = cap.Failure;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 5);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enB());
					defaultInterpolatedStringHandler.AppendFormatted(value);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUr());
					defaultInterpolatedStringHandler.AppendFormatted(cap.DeviceName);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz());
					defaultInterpolatedStringHandler.AppendFormatted(cap.Mode.Label);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
					defaultInterpolatedStringHandler.AppendFormatted(cap.Failure);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
					defaultInterpolatedStringHandler.AppendFormatted(CamLastLine(cap.ErrTail));
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
					if (cap == _camPrev)
					{
						_camPrev = null;
						cap.Dispose();
						_camPrevCard = false;
						_camPrevModal = false;
					}
				}
				else if (cap.State == WebcamCapture.Phase.Lost)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(52, 4);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUp());
					defaultInterpolatedStringHandler2.AppendFormatted(cap.DeviceName);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUS());
					defaultInterpolatedStringHandler2.AppendFormatted(value);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVV());
					defaultInterpolatedStringHandler2.AppendFormatted(cap.Seconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUs());
					defaultInterpolatedStringHandler2.AppendFormatted(CamLastLine(cap.ErrTail));
					LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
					if (cap == _camPrev)
					{
						_camPrev = null;
						cap.Dispose();
						_camPrevCard = false;
						_camPrevModal = false;
					}
				}
				else if (cap.State == WebcamCapture.Phase.Running)
				{
					_camOpenFail = WebcamDevices.OpenFailure.None;
				}
				PushAppState();
			});
		}
		catch
		{
		}
	}

	private static string CamLastLine(string tail)
	{
		string[] array = tail.Split('\n', StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.end();
		}
		return array[^1];
	}

	private async void WebcamStartWithRecording()
	{
		RecPrefs p = RecP;
		_camRecPrefix = null;
		_camPrevCard = false;
		_camPrevModal = false;
		if (!p.Cam)
		{
			return;
		}
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
		if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
		{
			return;
		}
		string exe = ffmpegStatus.Path;
		if (exe == null)
		{
			return;
		}
		string prefix = Recorder.NamePrefix;
		_camStarting = true;
		_camRecLayout = CamLayoutPref();
		_camOpenFail = WebcamDevices.OpenFailure.None;
		await _camAccess.WaitAsync();
		try
		{
			await StopBufCamAsync();
			await StopCamPreviewAsync();
			await JoinCameraStopsAsync();
			WebcamCapture camPrev = _camPrev;
			if (camPrev != null)
			{
				_camPrev = null;
				await CamStopAndDispose(camPrev);
			}
			if (!StillRecording())
			{
				return;
			}
			if (WebcamDevices.PrivacyBlocksNow())
			{
				_camPrivacy = true;
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxt());
				PushAppState();
				return;
			}
			WebcamDevices.Device sel = CamSelected();
			IReadOnlyList<WebcamDevices.Choice> modes = CamModesOf(sel);
			if ((object)sel == null || (!WebcamDevices.UsesDeviceDefaults(sel) && modes.Count == 0))
			{
				IReadOnlyList<WebcamDevices.Device> devs = WebcamDevices.ParseDeviceList(await WebcamCapture.RunCaptureAsync(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRo()));
				sel = WebcamDevices.Resolve(devs, p.CamDevPath, p.CamDevName);
				if ((object)sel != null && !WebcamDevices.UsesDeviceDefaults(sel))
				{
					modes = WebcamDevices.Choices(WebcamDevices.ParseOptions(await WebcamCapture.RunCaptureAsync(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRQ() + CamKey(sel).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk())));
					if (modes.Count > 0)
					{
						_camModes[CamKey(sel)] = modes;
					}
				}
				_camDevs = devs;
				_camRefreshedUtc = DateTime.UtcNow;
			}
			WebcamDevices.Choice choice = WebcamDevices.ResolveCaptureMode(sel, modes, p.CamQ);
			if ((object)sel == null || (object)choice == null)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUp() + p.CamDevName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxU());
				PushAppState();
			}
			else if (StillRecording())
			{
				Directory.CreateDirectory(CamDir);
				try
				{
					File.SetAttributes(CamDir, File.GetAttributes(CamDir) | FileAttributes.Hidden);
				}
				catch
				{
				}
				string text = ResolveEnc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve());
				string videoArgs = WebcamDevices.CaptureVideoArgs(text);
				WebcamCapture cap = new WebcamCapture(preview: false, CamPath(prefix, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enr()), choice, sel.Name);
				cap.Changed += delegate
				{
					CamCaptureChanged(cap);
				};
				if (!cap.Start(exe, sel, videoArgs))
				{
					_camOpenFail = cap.Failure;
					cap.Dispose();
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxu());
					PushAppState();
					return;
				}
				_camRec = cap;
				_camRecPrefix = prefix;
				_camRecStop = null;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxV());
				defaultInterpolatedStringHandler.AppendFormatted(sel.Name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz());
				defaultInterpolatedStringHandler.AppendFormatted(choice.Label);
				defaultInterpolatedStringHandler.AppendFormatted(choice.Mjpeg ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egr());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				PushAppState();
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxW() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
		}
		finally
		{
			_camAccess.Release();
			_camStarting = false;
		}
		bool StillRecording()
		{
			RecorderService recorder = _recorder;
			if (recorder != null && recorder.State == RecorderService.RecState.Recording)
			{
				return _recorder.NamePrefix == prefix;
			}
			return false;
		}
	}

	private void WebcamSyncWithRecorder()
	{
		RecorderService recorder = _recorder;
		if (recorder == null || recorder.State == RecorderService.RecState.Idle)
		{
			_bufCamForRecording = false;
		}
		RecorderService recorder2 = _recorder;
		RecorderService.RecState recState = recorder2?.State ?? RecorderService.RecState.Idle;
		WebcamCapture camRec = _camRec;
		if (camRec != null && recState != RecorderService.RecState.Recording && _camRecStop == null)
		{
			_camRecStop = camRec.StopAsync();
		}
		if (recState == RecorderService.RecState.Idle)
		{
			string camRecPrefix = _camRecPrefix;
			if (camRecPrefix != null)
			{
				string text = recorder2?.LastFile;
				if (text == null || !string.Equals(CamPrefixOf(text), camRecPrefix, StringComparison.OrdinalIgnoreCase))
				{
					_camRecPrefix = null;
					_ = WebcamFinishOrphanAsync(camRecPrefix, text != null);
				}
			}
		}
		if (_camPrev != null && !WebcamPreviewWanted())
		{
			WebcamSyncPreview();
		}
	}

	private async Task WebcamFinishOrphanAsync(string prefix, bool keep)
	{
		WebcamCapture cap = _camRec;
		_camRec = null;
		try
		{
			if (cap != null)
			{
				await (_camRecStop ?? (_camRecStop = cap.StopAsync()));
			}
			_camRecStop = null;
			cap?.Dispose();
			string text = CamPath(prefix, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enr());
			if (keep && WebcamDevices.FileHasMediaData(text))
			{
				string text2 = Path.Combine(RecorderService.RecordDir, prefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIz());
				if (!File.Exists(text2))
				{
					File.Move(text, text2);
				}
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxN() + Path.GetFileName(text2));
			}
			else
			{
				CamTryDelete(text);
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxn() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
		}
		_recClipsCache = null;
		PushAppState();
	}

	private async void WebcamOnRecordingCompleted(string path)
	{
		string prefix = _camRecPrefix;
		if (prefix == null || !string.Equals(CamPrefixOf(path), prefix, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		_camRecPrefix = null;
		WebcamCapture cap = _camRec;
		_camRec = null;
		WebcamDevices.Layout savedLayout = _camRecLayout;
		(DateTime T0Utc, double Sec)[] savedTimeline = (_recorder?.LastTimeline ?? Array.Empty<(DateTime, double)>()).ToArray();
		try
		{
			if (cap != null)
			{
				await (_camRecStop ?? (_camRecStop = cap.StopAsync()));
			}
			_camRecStop = null;
			string text = CamPath(prefix, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enr());
			DateTime? dateTime = cap?.T0Utc;
			bool flag = cap != null && cap.State == WebcamCapture.Phase.Lost;
			cap?.Dispose();
			bool flag2 = WebcamDevices.FileHasMediaData(text);
			DefaultInterpolatedStringHandler handler;
			if (!flag2 || !dateTime.HasValue)
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				handler = new DefaultInterpolatedStringHandler(111, 5, invariantCulture);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxo());
				handler.AppendFormatted(prefix);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxP());
				handler.AppendFormatted(File.Exists(text) ? (SafeLen(text) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oE()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxp());
				handler.AppendFormatted(flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxQ());
				handler.AppendFormatted((!dateTime.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxq());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
				handler.AppendFormatted(cap?.Seconds ?? 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHF());
				LogService.Warn(string.Create(invariantCulture, ref handler));
				CamTryDelete(text);
				PushAppState();
				return;
			}
			string text2 = Path.Combine(Path.GetDirectoryName(path) ?? RecorderService.RecordDir, prefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIz());
			File.Move(text, text2, overwrite: false);
			(DateTime, double)[] source = savedTimeline;
			CamMeta camMeta = new CamMeta
			{
				CamT0 = dateTime.Value,
				Segments = source.Select(delegate((DateTime T0Utc, double Sec) s)
				{
					CamSeg camSeg = new CamSeg();
					(camSeg.T0, camSeg.Sec) = s;
					return camSeg;
				}).ToList()
			};
			camMeta.SetLayout(savedLayout);
			CamMetaSave(prefix, camMeta);
			double d = ((camMeta.Segments.Count > 0) ? (dateTime.Value - camMeta.Segments[0].T0).TotalSeconds : double.NaN);
			handler = new DefaultInterpolatedStringHandler(70, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxR());
			handler.AppendFormatted(Path.GetFileName(text2));
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
			handler.AppendFormatted(camMeta.Segments.Count);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxr());
			LogService.Info(handler.ToStringAndClear() + (double.IsNaN(d) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP() : (d.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRY(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxS() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gxs() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GxT() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
		}
		_recClipsCache = null;
		PushAppState();
	}

	private bool WebcamEnqueueComposite(string clipPath)
	{
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
		if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
		{
			return false;
		}
		string text = CamManagedDir(clipPath);
		if (text == null)
		{
			return false;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(clipPath);
		string text2 = CamSidePath(clipPath);
		if (!File.Exists(text2))
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enB() + fileNameWithoutExtension + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enE());
			return false;
		}
		CamMeta camMeta = CamMetaFor(fileNameWithoutExtension, text);
		string text3 = CamPathForClip(clipPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNZ());
		string text4 = (File.Exists(text3) ? text3 : clipPath);
		(int W, int H) tuple = ClipDimensions(text4);
		int item = tuple.W;
		int item2 = tuple.H;
		double num = ClipDuration(text4);
		DefaultInterpolatedStringHandler handler;
		if (item <= 0 || item2 <= 0 || num <= 0.0)
		{
			handler = new DefaultInterpolatedStringHandler(30, 4);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ene());
			handler.AppendFormatted(Path.GetFileName(text4));
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			handler.AppendFormatted(item);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			handler.AppendFormatted(item2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			handler.AppendFormatted(num.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui(), CultureInfo.InvariantCulture));
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHF());
			LogService.Warn(handler.ToStringAndClear());
			return false;
		}
		WebcamDevices.Layout layout = camMeta.Layout();
		string timeline = WebcamDevices.TimelineFilter(camMeta.Segments.Select((CamSeg s) => new WebcamDevices.Segment(s.T0, s.Sec)).ToList(), camMeta.CamT0);
		string filter = WebcamDevices.CompositeFilter(layout, item, item2, timeline);
		string text5 = null;
		if (layout.Circle)
		{
			(int, int, int, int) tuple2 = WebcamDevices.BoxPixels(layout, item, item2);
			text5 = CamPathForClip(clipPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enF());
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(text5));
				WebcamDevices.WriteCircleMask(text5, tuple2.Item3);
			}
			catch (Exception ex)
			{
				handler = new DefaultInterpolatedStringHandler(41, 3);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enf());
				handler.AppendFormatted(fileNameWithoutExtension);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enG());
				handler.AppendFormatted(ex.GetType().Name);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
				handler.AppendFormatted(ex.Message);
				LogService.Warn(handler.ToStringAndClear());
				return false;
			}
		}
		RecPrefs recP = RecP;
		IReadOnlyList<string> available = _ffmpegStatus?.Encoders ?? Array.Empty<string>();
		string text6 = HwEncoder.EnsureWidthSupported(ResolveEnc(recP.Enc, allowCpuFallback: true, realtime: false), item, available);
		bool cpuEnc = text6.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VE());
		int num2 = RecCq(cpuEnc);
		int num3 = (int)((double)(SafeLen(text4) * 8 / 1000) / num) - RecAudioKbps();
		int num4 = Math.Max(1000, Math.Max(RecKbps().GetValueOrDefault(), (int)((double)num3 * 1.15)));
		string videoArgs = HwEncoder.VideoCapped(text6, num2, num4, SpeedEffort(recP.Speed));
		string text7 = CamPathForClip(clipPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eng());
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(text7));
		}
		catch (Exception ex2)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enH() + fileNameWithoutExtension + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enh() + ex2.GetType().Name);
			return false;
		}
		WebcamCancelJobs(clipPath);
		string args = WebcamDevices.CompositeArgs(text4, text2, text5, filter, videoArgs, recP.GpuAccel, text7);
		EncodeQueueService encQueue = EncQueue;
		string title = Path.GetFileName(clipPath) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enI();
		string kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eni();
		double durSec = num;
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		handler = new DefaultInterpolatedStringHandler(29, 11, invariantCulture);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLb());
		handler.AppendFormatted(text6);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLC());
		handler.AppendFormatted(num2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAI());
		handler.AppendFormatted(num4);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRT());
		handler.AppendFormatted(item);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		handler.AppendFormatted(item2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enJ());
		handler.AppendFormatted((layout.Corner.Length > 0) ? layout.Corner : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bew());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		handler.AppendFormatted(layout.Size, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		handler.AppendFormatted(layout.Shape);
		handler.AppendFormatted(layout.Mirror ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enj() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		handler.AppendFormatted((layout.Rotate != 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enK() + layout.Rotate) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enk());
		handler.AppendFormatted(camMeta.Segments.Count);
		EncodeQueueService.Job job = encQueue.Enqueue(title, kind, args, text7, durSec, null, holdWhileGame: false, string.Create(invariantCulture, ref handler), 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), clipPath);
		_camJobs[job.Id] = new CamJob(clipPath, text7, fileNameWithoutExtension);
		return true;
	}

	private void WebcamCancelJobs(string clipPath)
	{
		_camSwapRetry.RemoveAll((CamJob cj) => string.Equals(cj.ClipPath, clipPath, StringComparison.OrdinalIgnoreCase));
		foreach (var (num2, camJob2) in _camJobs.ToList())
		{
			if (string.Equals(camJob2.ClipPath, clipPath, StringComparison.OrdinalIgnoreCase))
			{
				_camJobs.Remove(num2);
				EncQueue.Cancel(num2);
			}
		}
	}

	private void WebcamOnQueueChanged()
	{
		if (_camJobs.Count == 0 || _encQueue == null)
		{
			return;
		}
		foreach (EncodeQueueService.Job job in _encQueue.Jobs)
		{
			if (!_camJobs.TryGetValue(job.Id, out var value))
			{
				continue;
			}
			if (job.State == EncodeQueueService.JobState.Done)
			{
				_camJobs.Remove(job.Id);
				if (!WebcamSwapIn(value))
				{
					_camSwapRetry.Add(value);
				}
			}
			else if ((uint)(job.State - 4) <= 1u)
			{
				_camJobs.Remove(job.Id);
				CamTryDelete(CamPathForClip(value.ClipPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enF()));
				if (job.State == EncodeQueueService.JobState.Failed)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enL() + Path.GetFileName(value.ClipPath) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enl());
				}
			}
		}
	}

	private bool WebcamSwapIn(CamJob cj)
	{
		string text = CamPathForClip(cj.ClipPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNZ());
		bool flag = false;
		try
		{
			if (!File.Exists(cj.OutPath))
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enM() + Path.GetFileName(cj.OutPath));
				return true;
			}
			if (!File.Exists(text))
			{
				File.Move(cj.ClipPath, text);
				flag = true;
			}
			File.Move(cj.OutPath, cj.ClipPath, overwrite: true);
			CamTryDelete(CamPathForClip(cj.ClipPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enF()));
			string text2 = ClipKeyOf(cj.ClipPath);
			CamTryDelete(Path.Combine(RecorderService.ThumbDir, ThumbNameOf(text2)));
			lock (_durBusy)
			{
				_durCache.Remove(text2);
			}
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enm() + Path.GetFileName(cj.ClipPath) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enN());
			_recClipsCache = null;
			return true;
		}
		catch (Exception ex)
		{
			if (flag && !File.Exists(cj.ClipPath))
			{
				try
				{
					File.Move(text, cj.ClipPath);
				}
				catch
				{
				}
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enn());
			defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(cj.ClipPath));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enO());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return false;
		}
	}

	private void WebcamRetrySwaps()
	{
		if ((DateTime.UtcNow - _camSwapRetryAt).TotalSeconds < 5.0)
		{
			return;
		}
		_camSwapRetryAt = DateTime.UtcNow;
		foreach (CamJob item in _camSwapRetry.ToList())
		{
			if (WebcamSwapIn(item))
			{
				_camSwapRetry.Remove(item);
			}
		}
	}

	private void WebcamEditOpen(string? key)
	{
		string clip = SafeClipPath(key);
		if (clip == null || !ClipHasCam(clip))
		{
			return;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(clip);
		CamMeta meta = CamMetaFor(fileNameWithoutExtension, CamManagedDir(clip));
		string text = CamPathForClip(clip, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNZ());
		bool attached = File.Exists(text);
		string src = (attached ? text : clip);
		(int W, int H) tuple = ClipDimensions(src);
		int item = tuple.W;
		int item2 = tuple.H;
		double aspect = ((item > 0 && item2 > 0) ? Math.Round((double)item / (double)item2, 4) : Math.Round(1.7777777777777777, 4));
		int seq = ++_camEditSeq;
		_camEditPath = clip;
		_camEdit = new
		{
			rel = ClipKeyOf(clip),
			layout = CamLayoutJs(meta.Layout()),
			aspect = aspect,
			attached = attached,
			bg = (string)null,
			cam = (string)null
		};
		PushAppState();
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = _ffmpegStatus;
		if ((object)ffmpegStatus == null || !ffmpegStatus.Found)
		{
			return;
		}
		string exe = ffmpegStatus.Path;
		if (exe == null)
		{
			return;
		}
		string bgFile = Path.Combine(CamPreviewDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eno());
		string camFrame = Path.Combine(CamPreviewDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enP());
		string camSrc = CamSidePath(clip);
		Task.Run(async delegate
		{
			_ = 1;
			try
			{
				Directory.CreateDirectory(CamPreviewDir);
				CultureInfo inv = CultureInfo.InvariantCulture;
				double num = Math.Min(3.0, Math.Max(0.0, ClipDuration(src) / 2.0));
				string ffmpegExe = exe;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(74, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWO());
				defaultInterpolatedStringHandler.AppendFormatted(num.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), inv));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTP());
				defaultInterpolatedStringHandler.AppendFormatted(src);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjI());
				defaultInterpolatedStringHandler.AppendFormatted(bgFile);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
				bool bgOk = await FfmpegRunner.RunAsync(ffmpegExe, defaultInterpolatedStringHandler.ToStringAndClear(), 15000).ConfigureAwait(continueOnCapturedContext: false) == 0 && File.Exists(bgFile);
				double num2 = Math.Min(3.0, Math.Max(0.0, ClipDuration(camSrc) / 2.0));
				string ffmpegExe2 = exe;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(74, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWO());
				defaultInterpolatedStringHandler.AppendFormatted(num2.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), inv));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTP());
				defaultInterpolatedStringHandler.AppendFormatted(camSrc);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gji());
				defaultInterpolatedStringHandler.AppendFormatted(camFrame);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
				bool camOk = await FfmpegRunner.RunAsync(ffmpegExe2, defaultInterpolatedStringHandler.ToStringAndClear(), 15000).ConfigureAwait(continueOnCapturedContext: false) == 0 && File.Exists(camFrame);
				if ((bgOk || camOk) && !base.IsDisposed)
				{
					BeginInvoke(delegate
					{
						if (seq == _camEditSeq && !(_camEditPath != clip))
						{
							_camEdit = new
							{
								rel = ClipKeyOf(clip),
								layout = CamLayoutJs(meta.Layout()),
								aspect = aspect,
								attached = attached,
								bg = (bgOk ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUT() + seq) : null),
								cam = (camOk ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GUt() + seq) : null)
							};
							PushAppState();
						}
					});
				}
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjJ() + ex.GetType().Name);
			}
		});
	}

	private void WebcamEditApply(GamingWebAction m)
	{
		string camEditPath = _camEditPath;
		_camEdit = null;
		_camEditPath = null;
		if (camEditPath != null)
		{
			string text = CamManagedDir(camEditPath);
			if (text != null)
			{
				WebcamDevices.Layout layout = CamLayoutFrom(m.Value);
				if ((object)layout != null)
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(camEditPath);
					CamMeta camMeta = CamMetaFor(fileNameWithoutExtension, text);
					camMeta.SetLayout(layout);
					try
					{
						CamMetaSave(fileNameWithoutExtension, camMeta, text);
					}
					catch (Exception ex)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enp() + ex.GetType().Name);
						PushAppState();
						return;
					}
					EncQueue.ClearFinishedFor(camEditPath);
					WebcamEnqueueComposite(camEditPath);
					_recClipsCache = null;
					PushAppState();
					return;
				}
			}
		}
		PushAppState();
	}

	private void WebcamRemove(string? key)
	{
		string text = SafeClipPath(key) ?? _camEditPath;
		_camEdit = null;
		_camEditPath = null;
		if (text == null || CamManagedDir(text) == null)
		{
			PushAppState();
			return;
		}
		WebcamCancelJobs(text);
		string text2 = CamPathForClip(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNZ());
		try
		{
			if (File.Exists(text2))
			{
				File.Move(text2, text, overwrite: true);
			}
			string[] array = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enF(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eng()
			};
			foreach (string kind in array)
			{
				CamTryDelete(CamPathForClip(text, kind));
			}
			string text3 = ClipKeyOf(text);
			CamTryDelete(Path.Combine(RecorderService.ThumbDir, ThumbNameOf(text3)));
			lock (_durBusy)
			{
				_durCache.Remove(text3);
			}
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enQ() + Path.GetFileName(text) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enq());
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enR());
			defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(text));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		_recClipsCache = null;
		PushAppState();
	}

	private void WebcamRetry(string? key)
	{
		string text = SafeClipPath(key);
		if (text != null)
		{
			EncQueue.ClearFinishedFor(text);
			WebcamEnqueueComposite(text);
			_recClipsCache = null;
			PushAppState();
		}
	}

	private void WebcamDeleteCompanions(string clipPath)
	{
		WebcamCancelJobs(clipPath);
		string text = CamManagedDir(clipPath);
		if (text == null)
		{
			return;
		}
		string text2 = CamPrefixOf(clipPath);
		if (string.Equals(text2, Path.GetFileNameWithoutExtension(clipPath), StringComparison.OrdinalIgnoreCase) || !File.Exists(Path.Combine(text, text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV())))
		{
			CamTryDelete(Path.Combine(text, text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIz()));
			string[] array = new string[5]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enr(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNZ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKz(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enF(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eng()
			};
			foreach (string kind in array)
			{
				CamTryDelete(CamPath(text2, kind, text));
			}
		}
	}

	private void WebcamDisposeAll()
	{
		_bufCamGeneration++;
		_camInspectGeneration++;
		try
		{
			_bufCam?.Dispose();
		}
		catch
		{
		}
		_bufCam = null;
		try
		{
			_camPrev?.Dispose();
		}
		catch
		{
		}
		try
		{
			_camRec?.Dispose();
		}
		catch
		{
		}
		_camPrev = null;
		_camRec = null;
	}

	private async Task<bool> WebConfirmAsync(string title, string message, string okLabel, string tone = "warning", string cancelLabel = "انصراف", string goTab = "")
	{
		return await WebConfirmTriAsync(title, message, okLabel, tone, cancelLabel, goTab, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == WebConfirmAnswer.Yes;
	}

	private Task<WebConfirmAnswer> WebConfirmTriAsync(string title, string message, string okLabel, string tone = "warning", string cancelLabel = "انصراف", string goTab = "", string altLabel = "")
	{
		ResolveWebConfirm(yes: false, preempted: true);
		TaskCompletionSource<WebConfirmAnswer>? taskCompletionSource = (_webConfirm = new TaskCompletionSource<WebConfirmAnswer>(TaskCreationOptions.RunContinuationsAsynchronously));
		_webModal = new
		{
			kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKn(),
			tone = tone,
			title = title,
			message = message,
			ok = okLabel,
			cancel = cancelLabel,
			goTab = goTab,
			alt = altLabel
		};
		_webConfirmModal = _webModal;
		PushAppState();
		return taskCompletionSource.Task;
	}

	private void ResolveWebConfirm(bool yes, bool preempted = false)
	{
		TaskCompletionSource<WebConfirmAnswer>? webConfirm = _webConfirm;
		object webConfirmModal = _webConfirmModal;
		_webConfirm = null;
		_webConfirmModal = null;
		webConfirm?.TrySetResult(yes ? WebConfirmAnswer.Yes : ((preempted || _webModal != webConfirmModal) ? WebConfirmAnswer.Preempted : WebConfirmAnswer.No));
	}

	private void ResolveWebConfirmAlt()
	{
		TaskCompletionSource<WebConfirmAnswer>? webConfirm = _webConfirm;
		_webConfirm = null;
		_webConfirmModal = null;
		webConfirm?.TrySetResult(WebConfirmAnswer.Alt);
	}

	public void HostAlert(string title, string message, string tone = "warning")
	{
		GfxAlert(title, message, tone);
	}

	public void HostRunTest(bool network)
	{
		ShowWebTestAsync(network ? _cb.NetworkSelfTestReport : _cb.FpsSelfTestReport);
	}

	public Task<bool> HostConfirmAsync(string title, string message, string okLabel, string tone = "warning")
	{
		return WebConfirmAsync(title, message, okLabel, tone, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}
}
