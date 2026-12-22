using System;
using System.Collections.Generic;
using System.Threading;

namespace ONYX.HydroShift2LcdLab;

internal static class H2Experiment
{
	internal static void Execute(byte[] sample, LabEvidence evidence, string selector, CancellationToken token, Func<InventoryReport> scan = null, Func<CandidateDevice, Action<InventoryReport>, IHardwareTransport> open = null, IServiceWaiter replyClock = null)
	{
		if (evidence == null)
		{
			throw new ArgumentNullException("evidence");
		}
		evidence.TransportNativeError = null;
		try
		{
			ExecuteCore(sample, evidence, selector, token, scan, open, replyClock);
		}
		catch (LabTransportException ex)
		{
			evidence.TransportNativeError = ex.NativeError;
			throw;
		}
	}

	private static void ExecuteCore(byte[] sample, LabEvidence evidence, string selector, CancellationToken token, Func<InventoryReport> scan, Func<CandidateDevice, Action<InventoryReport>, IHardwareTransport> open, IServiceWaiter replyClock, IReadOnlyList<byte[]> frames = null, IReadOnlyList<int> delays = null, Action ready = null, Action guard = null, int brightness = -1)
	{
		if (!evidence.UserConfirmedBaseline || !evidence.UserConfirmedIndependentCooling)
		{
			throw new H2SessionException("preparation_missing", "A working manufacturer baseline and stable cooling after official exit must be confirmed before the image test.");
		}
		if (brightness < 0)
		{
			H2Session.ValidateSample(sample);
			H2Session.ValidateOverlay();
		}
		token.ThrowIfCancellationRequested();
		evidence.Selector = selector;
		InventoryReport inventoryReport = (scan ?? new Func<InventoryReport>(InventoryScanner.Scan))();
		evidence.InventoryAtOpen = inventoryReport;
		token.ThrowIfCancellationRequested();
		DeviceSelector.RequireNoWriters(inventoryReport);
		CandidateDevice arg = DeviceSelector.Select(inventoryReport, selector);
		token.ThrowIfCancellationRequested();
		evidence.InventoryAtOpen = null;
		Action<InventoryReport> arg2 = (InventoryReport report) =>
		{
			evidence.InventoryAtOpen = report;
		};
		using IHardwareTransport hardwareTransport = (open ?? ((Func<CandidateDevice, Action<InventoryReport>, IHardwareTransport>)((CandidateDevice device, Action<InventoryReport> observed) => WinUsbTransport.Open(device, 2000, observed, token))))(arg, arg2);
		token.ThrowIfCancellationRequested();
		evidence.TransportDetail = hardwareTransport.Detail;
		H2Session h2Session = new H2Session(hardwareTransport, evidence, null, replyClock);
		if (brightness >= 0)
		{
			h2Session.SetBrightness(brightness, token);
		}
		else if (frames == null)
		{
			h2Session.SendSample(sample, token);
		}
		else
		{
			h2Session.Play(frames, delays, token, ready, guard);
		}
	}

	internal static void SetBrightness(int value, LabEvidence evidence, string selector, CancellationToken token, Func<InventoryReport> scan = null, Func<CandidateDevice, Action<InventoryReport>, IHardwareTransport> open = null, IServiceWaiter replyClock = null)
	{
		if (value < 0 || value > 100)
		{
			throw new H2SessionException("bad_value", "Brightness must be 0..100.");
		}
		try
		{
			ExecuteCore(null, evidence, selector, token, scan, open, replyClock, null, null, null, null, value);
		}
		catch (LabTransportException ex)
		{
			evidence.TransportNativeError = ex.NativeError;
			throw;
		}
	}

	internal static void Play(IReadOnlyList<byte[]> frames, IReadOnlyList<int> delays, LabEvidence evidence, string selector, CancellationToken token, Action ready, Action guard, Func<InventoryReport> scan = null, Func<CandidateDevice, Action<InventoryReport>, IHardwareTransport> open = null, IServiceWaiter replyClock = null)
	{
		if (frames == null || frames.Count < 1 || frames.Count > 300 || delays == null || frames.Count != delays.Count)
		{
			throw new H2SessionException("bad_frames", "Invalid animation frame count.");
		}
		for (int i = 0; i < frames.Count; i++)
		{
			token.ThrowIfCancellationRequested();
			ValidateFrame(frames[i], delays[i]);
		}
		try
		{
			ExecuteCore(frames[0], evidence, selector, token, scan, open, replyClock, frames, delays, ready, guard);
		}
		catch (LabTransportException ex)
		{
			evidence.TransportNativeError = ex.NativeError;
			throw;
		}
		finally
		{
			evidence.Outcome = (token.IsCancellationRequested ? "cancelled" : "stopped");
		}
	}

	private static void ValidateFrame(byte[] frame, int delay)
	{
		if (delay < 42 || delay > 10000)
		{
			throw new H2SessionException("bad_frames", "Invalid animation timing.");
		}
		H2Session.ValidateSample(frame);
	}
}
