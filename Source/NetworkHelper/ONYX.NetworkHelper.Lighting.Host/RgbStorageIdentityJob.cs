using System;
using System.Collections.Generic;
using System.Threading;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class RgbStorageIdentityJob
{
	private readonly RgbHost _host;

	private int _attempted;

	private int _queued;

	internal bool Pending => Volatile.Read(in _attempted) == 0;

	internal RgbStorageIdentityJob(RgbHost host)
	{
		_host = host;
		if (!host.Threaded && host.Deps.StorageIdentityRunner == null && host.Deps.StorageControlSource == null)
		{
			_attempted = 1;
		}
	}

	internal void Queue()
	{
		if (Pending && _host.Engine.StorageIdentityAllowed && Interlocked.CompareExchange(ref _queued, 1, 0) == 0)
		{
			_host.StorageLane.Post(Run);
		}
	}

	private void Run()
	{
		try
		{
			long checkedAt = long.MinValue;
			bool ownersClear = false;
			string ownerReason = "ownership_unknown";
			if (!Allowed() || Interlocked.CompareExchange(ref _attempted, 1, 0) != 0)
			{
				return;
			}
			Func<Func<bool>, IRgbClock, Action<string>, string> storageIdentityRunner = _host.Deps.StorageIdentityRunner;
			long outputOwnersAt;
			bool outputOwnersClear;
			if (storageIdentityRunner != null)
			{
				Note("diagnostic s40g_identity summary " + storageIdentityRunner(Allowed, _host.Clock, Note));
			}
			else
			{
				if (RgbHardwareGuard.SelftestRunning && _host.Deps.StorageControlSource == null)
				{
					return;
				}
				Func<IS40GIdentitySource> storageControlSource = _host.Deps.StorageControlSource;
				IS40GIdentitySource iS40GIdentitySource2;
				if (storageControlSource == null)
				{
					IS40GIdentitySource iS40GIdentitySource = (RgbHardwareGuard.SelftestRunning ? null : new S40GControlSourceWin32());
					iS40GIdentitySource2 = iS40GIdentitySource;
				}
				else
				{
					iS40GIdentitySource2 = storageControlSource();
				}
				IS40GIdentitySource iS40GIdentitySource3 = iS40GIdentitySource2;
				if (iS40GIdentitySource3 != null)
				{
					outputOwnersAt = long.MinValue;
					outputOwnersClear = false;
					string text = S40GControlDiscovery.Run(iS40GIdentitySource3, Allowed, OutputAllowed, _host.Clock, _host.Hold, (S40GDevice device) =>
					{
						_host.Engine.EnqueueRegister(new RgbHostDevice(device, _host.StorageLane, _host.Clock), null, null);
					}, Note);
					Note("diagnostic s40g_control summary " + text);
				}
			}
			bool Allowed()
			{
				if (!_host.Engine.StorageIdentityAllowed)
				{
					Deferred("state_hold");
					return false;
				}
				long nowMs = _host.Clock.NowMs;
				if (checkedAt == long.MinValue || nowMs - checkedAt >= 1000)
				{
					checkedAt = nowMs;
					try
					{
						RgbConflictSnapshot rgbConflictSnapshot = _host.ConflictSource?.Snapshot();
						IReadOnlyList<string> readOnlyList = (((object)rgbConflictSnapshot != null && rgbConflictSnapshot.Complete) ? RgbConflictTable.PresentFrom(rgbConflictSnapshot.Processes, rgbConflictSnapshot.RunningServices, rgbConflictSnapshot.OpenRgbPort) : null);
						ownersClear = readOnlyList != null && readOnlyList.Count == 0;
						ownerReason = ((readOnlyList == null) ? "ownership_unknown" : ("owners_" + string.Join("_", readOnlyList)));
					}
					catch
					{
						ownersClear = false;
						ownerReason = "ownership_unknown";
					}
				}
				if (!ownersClear)
				{
					Deferred(ownerReason);
				}
				if (ownersClear)
				{
					return _host.Engine.StorageIdentityAllowed;
				}
				return false;
			}
			bool OutputAllowed(bool fresh)
			{
				if (!_host.Engine.StorageOutputAllowed)
				{
					return false;
				}
				long nowMs = _host.Clock.NowMs;
				if (fresh || outputOwnersAt == long.MinValue || nowMs - outputOwnersAt >= 1000)
				{
					outputOwnersAt = nowMs;
					outputOwnersClear = false;
					try
					{
						RgbConflictSnapshot rgbConflictSnapshot = _host.ConflictSource?.Snapshot();
						if ((object)rgbConflictSnapshot != null && rgbConflictSnapshot.Complete)
						{
							IReadOnlyList<string> collection = RgbConflictTable.PresentFrom(rgbConflictSnapshot.Processes, rgbConflictSnapshot.RunningServices, rgbConflictSnapshot.OpenRgbPort);
							outputOwnersClear = !RgbConflictTable.Yields("xpg", RgbFamily.S40G, new HashSet<string>(collection, StringComparer.Ordinal));
						}
					}
					catch
					{
					}
				}
				if (outputOwnersClear)
				{
					return _host.Engine.StorageOutputAllowed;
				}
				return false;
			}
		}
		catch (Exception ex)
		{
			RgbLog.Once("storage-identity-exception", "diagnostic s40g_identity result=exception_" + ex.GetType().Name + " data_writes=0 control_supported=false");
		}
		finally
		{
			Volatile.Write(ref _queued, 0);
		}
		static void Deferred(string reason)
		{
			RgbLog.Once("storage-identity-wait:" + reason, "diagnostic s40g_identity result=deferred reason=" + reason + " data_writes=0 control_supported=false");
		}
		static void Note(string line)
		{
			RgbLog.Once(line, line);
		}
	}
}
