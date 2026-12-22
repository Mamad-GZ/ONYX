using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class HidTransferCore : IDisposable
{
	internal const int CancelGraceMs = 1000;

	internal const int MaxReadTimeoutMs = 5000;

	private static readonly List<byte[]> Leaked = new List<byte[]>();

	private readonly IHidOverlappedIo _io;

	private readonly int _inputLen;

	private readonly int _outputLen;

	private readonly int _featureLen;

	private readonly string _logId;

	private readonly byte[] _buf;

	private readonly nint _ptr;

	private readonly object _sync = new object();

	private readonly IHidTimingClock _timingClock;

	private readonly RgbNativeIoState? _nativeState;

	private bool _stuck;

	private bool _disposed;

	internal const int ProductStringBytes = 252;

	public int IoCalls { get; private set; }

	public bool Stuck
	{
		get
		{
			lock (_sync)
			{
				return _stuck;
			}
		}
	}

	public HidTransferCore(IHidOverlappedIo io, int inputLen, int outputLen, int featureLen, string logId, IHidTimingClock? timingClock = null, RgbNativeIoState? nativeState = null)
	{
		_io = io;
		_inputLen = inputLen;
		_outputLen = outputLen;
		_featureLen = featureLen;
		_logId = logId;
		_timingClock = timingClock ?? SystemHidTimingClock.Instance;
		_nativeState = nativeState;
		_buf = GC.AllocateArray<byte>(1024, pinned: true);
		_ptr = Marshal.UnsafeAddrOfPinnedArrayElement(_buf, 0);
	}

	public bool TryGetProductString(out string product)
	{
		return TryGetDescriptorString(HidIoKind.GetProductString, out product);
	}

	internal bool TryGetSerialString(out string serial)
	{
		return TryGetDescriptorString(HidIoKind.GetSerialString, out serial);
	}

	private bool TryGetDescriptorString(HidIoKind kind, out string product)
	{
		product = "";
		lock (_sync)
		{
			if (_stuck || _disposed)
			{
				return false;
			}
			_buf.AsSpan(0, 252).Fill(byte.MaxValue);
			int transferred;
			return Transfer(kind, 252, 500, out transferred) == HidIoOutcome.Ok && TryDecodeProductString(_buf.AsSpan(0, 252), transferred, out product);
		}
	}

	internal static bool TryDecodeProductString(ReadOnlySpan<byte> buffer, int count, out string product)
	{
		product = "";
		bool flag = ((count < 4 || count > 252) ? true : false);
		if (flag || count > buffer.Length || (count & 1) != 0)
		{
			return false;
		}
		int num = -1;
		for (int i = 0; i < count; i += 2)
		{
			if (buffer[i] == 0 && buffer[i + 1] == 0)
			{
				num = i;
				break;
			}
		}
		if (num < 2)
		{
			return false;
		}
		try
		{
			product = new UnicodeEncoding(bigEndian: false, byteOrderMark: false, throwOnInvalidBytes: true).GetString(buffer.Slice(0, num));
		}
		catch (DecoderFallbackException)
		{
			return false;
		}
		int length = product.Length;
		bool flag2 = ((length < 1 || length > 125) ? true : false);
		if (flag2 || product.Any(char.IsControl))
		{
			product = "";
			return false;
		}
		return true;
	}

	public bool Write(ReadOnlySpan<byte> report)
	{
		lock (_sync)
		{
			if (_stuck || _disposed || !HidPathParse.PadReport(report, _outputLen, _buf))
			{
				return false;
			}
			int transferred;
			return Transfer(HidIoKind.Write, _outputLen, 500, out transferred) == HidIoOutcome.Ok && transferred == _outputLen;
		}
	}

	public bool SetFeature(ReadOnlySpan<byte> report)
	{
		lock (_sync)
		{
			if (_stuck || _disposed || !HidPathParse.PadReport(report, _featureLen, _buf))
			{
				return false;
			}
			bool flag;
			int win32Error;
			if (_io is IHidOverlappedFeatureIo hidOverlappedFeatureIo)
			{
				flag = Transfer(HidIoKind.SetFeature, _featureLen, 500, out var _) == HidIoOutcome.Ok;
				win32Error = hidOverlappedFeatureIo.LastWin32Error;
			}
			else
			{
				IoCalls++;
				flag = _io.SetFeature(_ptr, _featureLen, out win32Error);
			}
			if (!flag)
			{
				RgbLog.Once("hid:setfeature:" + _logId, "hid SetFeature failed device=" + _logId + " report=0x" + report[0].ToString("X2") + " logical_len=" + report.Length + " hid_len=" + _featureLen + " win32=" + win32Error);
			}
			return flag;
		}
	}

	public bool SetFeatureWithTiming(ReadOnlySpan<byte> report, out HidFeatureBackendTiming timing)
	{
		long nowUs = _timingClock.NowUs;
		long nativeUs = -1L;
		bool? flag = false;
		int? num = null;
		bool flag2 = false;
		string ioMode = "unknown";
		string completion = "not_called";
		long nowUs2;
		long nowUs3;
		lock (_sync)
		{
			nowUs2 = _timingClock.NowUs;
			if (!_stuck && !_disposed && HidPathParse.PadReport(report, _featureLen, _buf))
			{
				nowUs3 = _timingClock.NowUs;
				if (_io is IHidOverlappedFeatureIo hidOverlappedFeatureIo)
				{
					ioMode = "overlapped_ioctl";
					long nowUs4 = _timingClock.NowUs;
					HidIoOutcome hidIoOutcome = Transfer(HidIoKind.SetFeature, _featureLen, 500, out var _);
					nativeUs = Math.Max(0L, _timingClock.NowUs - nowUs4);
					flag = hidOverlappedFeatureIo.LastNativeCalled;
					if (flag == false)
					{
						nativeUs = -1L;
					}
					num = hidOverlappedFeatureIo.LastWin32Error;
					completion = hidIoOutcome.ToString().ToLowerInvariant();
					flag2 = hidIoOutcome == HidIoOutcome.Ok;
				}
				else if (_io is IHidFeatureTimingIo hidFeatureTimingIo)
				{
					IoCalls++;
					ioMode = "legacy_sync";
					flag2 = hidFeatureTimingIo.SetFeatureWithTiming(_ptr, _featureLen, out var win32Error, out nativeUs, out var nativeCalled);
					num = win32Error;
					flag = nativeCalled;
					completion = (flag2 ? "ok" : "failed");
				}
				else
				{
					IoCalls++;
					ioMode = "legacy_sync";
					flag = null;
					flag2 = _io.SetFeature(_ptr, _featureLen, out var win32Error2);
					num = win32Error2;
					completion = (flag2 ? "ok" : "failed");
				}
			}
			else
			{
				nowUs3 = _timingClock.NowUs;
			}
		}
		timing = new HidFeatureBackendTiming(Math.Max(0L, nowUs2 - nowUs), Math.Max(0L, nowUs3 - nowUs2), nativeUs, Math.Max(0L, _timingClock.NowUs - nowUs), flag, num, ioMode, completion);
		if (!flag2 && flag != false)
		{
			string key = "hid:setfeature:" + _logId;
			string[] array = new string[10]
			{
				"hid SetFeature failed device=",
				_logId,
				" report=0x",
				report[0].ToString("X2"),
				" logical_len=",
				report.Length.ToString(),
				" hid_len=",
				_featureLen.ToString(),
				" win32=",
				null
			};
			int? num2 = num;
			array[9] = num2.ToString();
			RgbLog.Once(key, string.Concat(array));
		}
		return flag2;
	}

	public int GetFeature(Span<byte> buffer)
	{
		lock (_sync)
		{
			if (_stuck || _disposed || !HidPathParse.CapsLenUsable(_featureLen) || !HidPathParse.CapsLenUsable(buffer.Length))
			{
				return -1;
			}
			buffer.CopyTo(_buf);
			if (Transfer(HidIoKind.GetFeature, buffer.Length, 500, out var transferred) != HidIoOutcome.Ok || transferred <= 0)
			{
				return -1;
			}
			_buf.AsSpan(0, Math.Min(transferred, buffer.Length)).CopyTo(buffer);
			return transferred;
		}
	}

	public int GetInputReport(Span<byte> buffer)
	{
		lock (_sync)
		{
			if (_stuck || _disposed || !HidPathParse.CapsLenUsable(_inputLen) || !HidPathParse.CapsLenUsable(buffer.Length))
			{
				return -1;
			}
			buffer.CopyTo(_buf);
			if (Transfer(HidIoKind.GetInputReport, buffer.Length, 500, out var transferred) != HidIoOutcome.Ok || transferred <= 0)
			{
				return -1;
			}
			_buf.AsSpan(0, Math.Min(transferred, buffer.Length)).CopyTo(buffer);
			return transferred;
		}
	}

	public int Read(Span<byte> buffer, int timeoutMs)
	{
		lock (_sync)
		{
			if (_stuck || _disposed || !HidPathParse.CapsLenUsable(_inputLen) || buffer.Length < 1)
			{
				return -1;
			}
			int timeoutMs2 = Math.Clamp(timeoutMs, 0, 5000);
			_buf.AsSpan(0, _inputLen).Clear();
			if (Transfer(HidIoKind.Read, _inputLen, timeoutMs2, out var transferred) != HidIoOutcome.Ok || transferred <= 0)
			{
				return -1;
			}
			int length = Math.Min(Math.Min(transferred, _inputLen), buffer.Length);
			_buf.AsSpan(0, length).CopyTo(buffer);
			return transferred;
		}
	}

	public void Dispose()
	{
		lock (_sync)
		{
			if (!_disposed)
			{
				_disposed = true;
				_io.Close(!_stuck);
			}
		}
	}

	private HidIoOutcome Transfer(HidIoKind kind, int length, int timeoutMs, out int transferred)
	{
		transferred = 0;
		if (_stuck || _disposed)
		{
			return HidIoOutcome.Failed;
		}
		IoCalls++;
		switch (_io.Begin(kind, _ptr, length))
		{
		case HidIoStart.Failed:
			return HidIoOutcome.Failed;
		case HidIoStart.Pending:
			if (_io.Wait(timeoutMs))
			{
				break;
			}
			_io.Cancel();
			if (!_io.Wait(1000))
			{
				_stuck = true;
				_nativeState?.MarkUnsettled();
				lock (Leaked)
				{
					Leaked.Add(_buf);
				}
				RgbLog.Once("hid:stuck:" + _logId, "hid transfer did not complete after cancel " + _logId + " " + kind);
				return HidIoOutcome.Stuck;
			}
			if (!_io.Result(out transferred) || (kind != HidIoKind.SetFeature && transferred <= 0))
			{
				return HidIoOutcome.Timeout;
			}
			return HidIoOutcome.Ok;
		}
		if (!_io.Result(out transferred))
		{
			return HidIoOutcome.Failed;
		}
		return HidIoOutcome.Ok;
	}
}
