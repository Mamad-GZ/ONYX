using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class RtssFpsSource
{
	private int _pid;

	private uint _sampleTime;

	private long _progressAt;

	private bool _confirmed;

	private long _probeAt;

	private RtssInfo? _cache;

	[DllImport("user32.dll")]
	private static extern nint GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint window, out uint pid);

	public FpsMonitorService.LiveSample? Read(IReadOnlyCollection<string> gameExes)
	{
		long tickCount = Environment.TickCount64;
		GetWindowThreadProcessId(GetForegroundWindow(), out var pid);
		if (tickCount - _probeAt >= 250 || (object)_cache == null)
		{
			_probeAt = tickCount;
			_cache = RtssOsdClient.Probe(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHx());
		}
		return Evaluate(_cache?.Apps ?? Array.Empty<RtssApp>(), (int)pid, gameExes, tickCount);
	}

	internal FpsMonitorService.LiveSample? Evaluate(IReadOnlyList<RtssApp> apps, int foregroundPid, IReadOnlyCollection<string> gameExes, long now)
	{
		RtssApp[] array = apps.Where(delegate(RtssApp a)
		{
			if (a.Pid == foregroundPid && foregroundPid != 0 && gameExes.Contains<string>(Path.GetFileName(a.Name), StringComparer.OrdinalIgnoreCase) && !GameTrackerService.RejectHeuristicTarget(Path.GetFileName(a.Name)))
			{
				double? fps = a.Fps;
				if (fps.HasValue)
				{
					double valueOrDefault = fps.GetValueOrDefault();
					if (valueOrDefault > 0.0 && valueOrDefault < 10000.0 && double.IsFinite(a.Fps.Value))
					{
						return a.SampleTime != 0;
					}
				}
			}
			return false;
		}).ToArray();
		if (array.Length != 1)
		{
			Reset();
			return null;
		}
		RtssApp rtssApp = array[0];
		if (_pid != rtssApp.Pid)
		{
			_pid = rtssApp.Pid;
			_sampleTime = rtssApp.SampleTime;
			_progressAt = now;
			_confirmed = false;
			return null;
		}
		if (_sampleTime != rtssApp.SampleTime)
		{
			uint num = rtssApp.SampleTime - _sampleTime;
			_sampleTime = rtssApp.SampleTime;
			_progressAt = now;
			_confirmed = num < 60000;
		}
		if (!_confirmed || now - _progressAt > 2500)
		{
			return null;
		}
		return new FpsMonitorService.LiveSample(rtssApp.Fps, 1000.0 / rtssApp.Fps, null, Array.Empty<float>(), Capturing: true)
		{
			Source = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPF(),
			Metric = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPf(),
			Quality = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfK(),
			SourceProcessId = rtssApp.Pid
		};
	}

	public void Reset()
	{
		_pid = 0;
		_sampleTime = 0u;
		_confirmed = false;
		_cache = null;
	}
}
