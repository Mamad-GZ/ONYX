using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ONYX.HydroShift2LcdLab;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal static class HydroShift2Detection
{
	private static int _scanning;

	private static int _present;

	private static long _at = -4611686018427387904L;

	internal static bool Present()
	{
		if (Environment.TickCount64 - Interlocked.Read(in _at) >= 5000 && Interlocked.CompareExchange(ref _scanning, 1, 0) == 0)
		{
			Task.Run(() =>
			{
				try
				{
					InventoryReport inventoryReport = InventoryScanner.ScanDevicesOnly();
					if (inventoryReport.DiscoveryComplete)
					{
						Volatile.Write(ref _present, inventoryReport.Candidates.Any((CandidateDevice c) => c.Identity == "1CBE:A021" && !c.DiagnosticOnly) ? 1 : 0);
					}
				}
				catch
				{
				}
				finally
				{
					Interlocked.Exchange(ref _at, Environment.TickCount64);
					Volatile.Write(ref _scanning, 0);
				}
			});
		}
		return Volatile.Read(in _present) == 1;
	}
}
