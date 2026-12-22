using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

public sealed class WinHidBackend : IHidBackend, IDisposable, IHidFeatureTimingBackend, IHidIdentityMetadataBackend
{
	private readonly HidTransferCore? _core;

	public HidCandidate Info { get; }

	public bool IsOpen => _core != null;

	public int OpenError { get; }

	public WinHidBackend(HidCandidate candidate)
	{
		RgbHardwareGuard.OnConstruct("hid");
		if (!HidPathParse.OpenAllowed(in candidate, out string reason))
		{
			throw new InvalidOperationException("ProgrammingError: HID candidate not openable (" + reason + ") " + HidPathParse.IdKey(candidate.Vid, candidate.Pid));
		}
		Info = candidate;
		SafeFileHandle safeFileHandle = HidNative.CreateFileW(candidate.Path, 3221225472u, 3u, IntPtr.Zero, 3u, 1073741824u, IntPtr.Zero);
		if (safeFileHandle.IsInvalid)
		{
			OpenError = Marshal.GetLastWin32Error();
			safeFileHandle.Dispose();
			RgbLog.Once("hid:open:" + candidate.Path, "hid open failed " + HidPathParse.IdKey(candidate.Vid, candidate.Pid) + " mi=" + candidate.Interface + " err=" + OpenError);
			return;
		}
		if (!WinHidEnumerator.ReadIdentity(safeFileHandle, out var vid, out var pid, out var caps) || !HidPathParse.SameIdentity(in candidate, vid, pid, caps.UsagePage, caps.Usage, caps.InputReportByteLength, caps.OutputReportByteLength, caps.FeatureReportByteLength))
		{
			safeFileHandle.Dispose();
			OpenError = -2;
			RgbLog.Once("hid:identity:" + candidate.Path, "hid path no longer matches its candidate " + HidPathParse.IdKey(candidate.Vid, candidate.Pid) + " mi=" + candidate.Interface);
			return;
		}
		WinHidOverlappedIo winHidOverlappedIo = null;
		try
		{
			winHidOverlappedIo = new WinHidOverlappedIo(safeFileHandle);
			_core = new HidTransferCore(winHidOverlappedIo, candidate.InputLen, candidate.OutputLen, candidate.FeatureLen, HidPathParse.IdKey(candidate.Vid, candidate.Pid), null, RgbNativeIoState.Shared);
		}
		catch (Exception ex)
		{
			if (winHidOverlappedIo != null)
			{
				winHidOverlappedIo.Close(freeMemory: true);
			}
			else
			{
				safeFileHandle.Dispose();
			}
			OpenError = -3;
			RgbLog.Once("hid:io:" + candidate.Path, "hid io setup failed " + HidPathParse.IdKey(candidate.Vid, candidate.Pid) + " " + ex.GetType().Name);
		}
	}

	public bool Write(ReadOnlySpan<byte> report)
	{
		if (_core != null)
		{
			return _core.Write(report);
		}
		return false;
	}

	public bool SetFeature(ReadOnlySpan<byte> report)
	{
		if (_core != null)
		{
			return _core.SetFeature(report);
		}
		return false;
	}

	public bool SetFeatureWithTiming(ReadOnlySpan<byte> report, out HidFeatureBackendTiming timing)
	{
		timing = HidFeatureBackendTiming.NotCalled;
		if (_core != null)
		{
			return _core.SetFeatureWithTiming(report, out timing);
		}
		return false;
	}

	public int GetFeature(Span<byte> buffer)
	{
		if (_core != null)
		{
			return _core.GetFeature(buffer);
		}
		return -1;
	}

	public int Read(Span<byte> buffer, int timeoutMs)
	{
		if (_core != null)
		{
			return _core.Read(buffer, timeoutMs);
		}
		return -1;
	}

	public int GetInputReport(Span<byte> buffer)
	{
		if (_core != null)
		{
			return _core.GetInputReport(buffer);
		}
		return -1;
	}

	public bool TryGetProductString(out string product)
	{
		product = "";
		if (_core != null)
		{
			return _core.TryGetProductString(out product);
		}
		return false;
	}

	public void Dispose()
	{
		_core?.Dispose();
	}
}
