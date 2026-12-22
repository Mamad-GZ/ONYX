using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed class SimHidBackend : IHidBackend, IDisposable
{
	private readonly RgbTrace _trace;

	public HidCandidate Info { get; }

	public Func<byte[], byte[]?>? FeatureResponder { get; set; }

	public bool FeatureCountPlusOne { get; set; }

	public List<byte[]> OutputLog { get; } = new List<byte[]>();


	public List<byte[]> FeatureSetLog { get; } = new List<byte[]>();


	public List<byte[]> FeatureGetLog { get; } = new List<byte[]>();


	public Queue<byte[]> InputQueue { get; } = new Queue<byte[]>();


	public Action<byte[]>? OnOutput { get; set; }

	public HashSet<int> FailAt { get; } = new HashSet<int>();


	public bool FailAll { get; set; }

	public int CallCount { get; private set; }

	public int SendCount => OutputLog.Count + FeatureSetLog.Count;

	public bool Disposed { get; private set; }

	public Func<byte[], byte[]?>? InputReportResponder { get; set; }

	public List<byte[]> InputGetLog { get; } = new List<byte[]>();


	public SimHidBackend(RgbTrace trace, HidCandidate info)
	{
		_trace = trace;
		Info = info;
	}

	public bool Write(ReadOnlySpan<byte> report)
	{
		if (Fails(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddz()))
		{
			return false;
		}
		byte[] array = report.ToArray();
		OutputLog.Add(array);
		_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUS() + RgbTest.ToHex(report.Slice(0, Math.Min(3, report.Length))) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOo() + report.Length);
		OnOutput?.Invoke(array);
		return true;
	}

	public bool SetFeature(ReadOnlySpan<byte> report)
	{
		if (Fails(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUs()))
		{
			return false;
		}
		FeatureSetLog.Add(report.ToArray());
		_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUT() + RgbTest.ToHex(report.Slice(0, Math.Min(3, report.Length))) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOo() + report.Length);
		return true;
	}

	public int GetFeature(Span<byte> buffer)
	{
		if (Fails(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUt()))
		{
			return -1;
		}
		byte[] array = buffer.ToArray();
		FeatureGetLog.Add(array);
		_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUU() + ((array.Length != 0) ? array[0].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf()));
		byte[] array2 = FeatureResponder?.Invoke(array);
		if (array2 == null)
		{
			return -1;
		}
		int num = Math.Min(array2.Length, buffer.Length);
		array2.AsSpan(0, num).CopyTo(buffer);
		if (!FeatureCountPlusOne)
		{
			return num;
		}
		return num + 1;
	}

	public int Read(Span<byte> buffer, int timeoutMs)
	{
		if (Fails(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeC()))
		{
			return -1;
		}
		if (InputQueue.Count == 0)
		{
			return -1;
		}
		byte[] array = InputQueue.Dequeue();
		int num = Math.Min(array.Length, buffer.Length);
		array.AsSpan(0, num).CopyTo(buffer);
		_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUu() + RgbTest.ToHex(buffer.Slice(0, Math.Min(2, num))));
		return num;
	}

	public int GetInputReport(Span<byte> buffer)
	{
		if (Fails(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUV()))
		{
			return -1;
		}
		byte[] array = buffer.ToArray();
		InputGetLog.Add(array);
		_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUv() + ((array.Length != 0) ? array[0].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf()));
		byte[] array2 = InputReportResponder?.Invoke(array);
		if (array2 == null)
		{
			return -1;
		}
		int num = Math.Min(array2.Length, buffer.Length);
		array2.AsSpan(0, num).CopyTo(buffer);
		return num;
	}

	public void Dispose()
	{
		Disposed = true;
		_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUW());
	}

	private bool Fails(string what)
	{
		CallCount++;
		if (FailAll || FailAt.Contains(CallCount))
		{
			_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUw() + what);
			return true;
		}
		return false;
	}
}
