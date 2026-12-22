using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class AudioSnapshotSelftest
{
	[ComImport]
	[Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
	private class CoclassRouteEnumerator
	{
	}

	public static int Run()
	{
		int pass = 0;
		int fail = 0;
		MMDeviceEnumerator mMDeviceEnumerator = null;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		try
		{
			mMDeviceEnumerator = Task.Run(() => new MMDeviceEnumerator()).GetAwaiter().GetResult();
			AudioSnapshot result = Task.Run((Func<AudioSnapshot>)AudioSessionSnapshot.Capture).GetAwaiter().GetResult();
			string value4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqW();
			bool ok = result.Ok;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wu());
			defaultInterpolatedStringHandler.AppendFormatted(result.Ok);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WS());
			defaultInterpolatedStringHandler.AppendFormatted(Err(result));
			S(value4, ok, defaultInterpolatedStringHandler.ToStringAndClear());
			string text;
			try
			{
				Task.Run(delegate
				{
					new CoclassRouteEnumerator();
				}).GetAwaiter().GetResult();
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqw();
			}
			catch (Exception ex)
			{
				text = ex.GetBaseException().GetType().Name;
			}
			S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqX(), text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqY() + text);
		}
		finally
		{
			mMDeviceEnumerator?.Dispose();
		}
		AudioSnapshot result2 = Task.Run((Func<AudioSnapshot>)AudioSessionSnapshot.Capture).GetAwaiter().GetResult();
		AudioSnapshot result3 = Task.Run((Func<AudioSnapshot>)AudioSessionSnapshot.Capture).GetAwaiter().GetResult();
		string value5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqy();
		bool flag4 = result2.Ok && result3.Ok;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BqZ());
		defaultInterpolatedStringHandler.AppendFormatted(result2.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqz());
		defaultInterpolatedStringHandler.AppendFormatted(result3.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRA());
		defaultInterpolatedStringHandler.AppendFormatted(Err(result2));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(Err(result3));
		S(value5, flag4, defaultInterpolatedStringHandler.ToStringAndClear());
		int num = -1;
		string text2;
		try
		{
			num = Task.Run(delegate
			{
				using MMDeviceEnumerator mMDeviceEnumerator3 = new MMDeviceEnumerator();
				return mMDeviceEnumerator3.EnumerateAudioEndPoints(DataFlow.All, DeviceState.Active).Count;
			}).GetAwaiter().GetResult();
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		}
		catch (Exception ex2)
		{
			text2 = ex2.GetBaseException().GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex2.GetBaseException().Message;
		}
		string value6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRa();
		bool flag5 = text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		string value7;
		if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()))
		{
			value7 = text2;
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRB());
			defaultInterpolatedStringHandler.AppendFormatted(num > 0);
			value7 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		S(value6, flag5, value7);
		int stop = 0;
		int snaps = 0;
		int snapFails = 0;
		string snapErr = string.Empty;
		Task task = Task.Run(delegate
		{
			while (Volatile.Read(ref stop) == 0)
			{
				AudioSnapshot audioSnapshot11 = AudioSessionSnapshot.Capture();
				snaps++;
				if (!audioSnapshot11.Ok)
				{
					snapFails++;
					if (snapErr.Length == 0)
					{
						snapErr = audioSnapshot11.Error;
					}
				}
			}
		});
		int recorders = 0;
		int recorderFails = 0;
		int loopbacks = 0;
		string recErr = string.Empty;
		Stopwatch stopwatch = Stopwatch.StartNew();
		Task.Run(delegate
		{
			while (recorders < 60)
			{
				recorders++;
				try
				{
					using MMDeviceEnumerator mMDeviceEnumerator2 = new MMDeviceEnumerator();
					if (mMDeviceEnumerator2.EnumerateAudioEndPoints(DataFlow.All, DeviceState.Active).Count > 0 && mMDeviceEnumerator2.HasDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia))
					{
						using MMDevice captureDevice = mMDeviceEnumerator2.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
						using (new WasapiLoopbackCapture(captureDevice))
						{
							loopbacks++;
						}
					}
				}
				catch (Exception ex3)
				{
					recorderFails++;
					if (recErr.Length == 0)
					{
						recErr = ex3.GetBaseException().GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex3.GetBaseException().Message;
					}
				}
			}
		}).GetAwaiter().GetResult();
		while (stopwatch.ElapsedMilliseconds < 600 && Volatile.Read(ref snaps) < 5)
		{
			Thread.Sleep(10);
		}
		Volatile.Write(ref stop, 1);
		task.GetAwaiter().GetResult();
		string value8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRb();
		bool flag6 = snapFails == 0 && recorderFails == 0 && snaps >= 5 && recorders == 60;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(78, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRC());
		defaultInterpolatedStringHandler.AppendFormatted((snaps >= 5) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRc() : snaps.ToString());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
		defaultInterpolatedStringHandler.AppendFormatted(snapFails);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHz());
		defaultInterpolatedStringHandler.AppendFormatted((snapErr.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + snapErr) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRD());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRd());
		defaultInterpolatedStringHandler.AppendFormatted(recorders);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRE());
		defaultInterpolatedStringHandler.AppendFormatted(loopbacks);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRe());
		defaultInterpolatedStringHandler.AppendFormatted(recorderFails);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHz());
		defaultInterpolatedStringHandler.AppendFormatted((recErr.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + recErr) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		S(value8, flag6, defaultInterpolatedStringHandler.ToStringAndClear());
		AudioSnapshot result4 = Task.Run((Func<AudioSnapshot>)AudioSessionSnapshot.Capture).GetAwaiter().GetResult();
		string value9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRF();
		bool ok2 = result4.Ok;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wu());
		defaultInterpolatedStringHandler.AppendFormatted(result4.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WS());
		defaultInterpolatedStringHandler.AppendFormatted(Err(result4));
		S(value9, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
		AudioSnapshot audioSnapshot = WithHook((string site, int i) => (site == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSA() && i == 0) ? Com(-2004287484) : null);
		string value10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRf();
		bool flag7 = !audioSnapshot.Ok && audioSnapshot.DeadEndpoints == 1 && audioSnapshot.Diag.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRG(), StringComparison.Ordinal) && audioSnapshot.Diag.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRg(), StringComparison.Ordinal) && audioSnapshot.BlockingDevice.Length > 0 && audioSnapshot.BlockingDevice != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj() && !audioSnapshot.BlockingDevice.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRH());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRh());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot.Diag.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRG(), StringComparison.Ordinal) && audioSnapshot.Diag.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRg(), StringComparison.Ordinal));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRI());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot.BlockingDevice.Length > 0);
		S(value10, flag7, defaultInterpolatedStringHandler.ToStringAndClear());
		int once = 0;
		AudioSnapshot audioSnapshot2 = WithHook((string site, int i) => (site == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSA() && i == 0 && Interlocked.Increment(ref once) == 1) ? Com(-2004287484) : null);
		string value11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRi();
		bool flag8 = audioSnapshot2.Ok && audioSnapshot2.DeadEndpoints == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRJ());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot2.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRj());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot2.DeadEndpoints);
		S(value11, flag8, defaultInterpolatedStringHandler.ToStringAndClear());
		int passSeen = 0;
		int sessionHits = 0;
		AudioSnapshot audioSnapshot3 = WithHook(delegate(string site, int i)
		{
			if (site == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrZ())
			{
				passSeen++;
				return (Exception?)null;
			}
			if (passSeen > 2)
			{
				return (Exception?)null;
			}
			if (site == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSA() && i == 0)
			{
				return Com(-2004287484);
			}
			if (site != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF())
			{
				return (Exception?)null;
			}
			Interlocked.Increment(ref sessionHits);
			return Com(-2004287484);
		});
		string value12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRK();
		bool flag9 = ((sessionHits > 0) ? (!audioSnapshot3.Ok) : audioSnapshot3.Ok);
		string value13;
		if (sessionHits <= 0)
		{
			value13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRk();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRL());
			defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot3.Ok);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRl());
			value13 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		S(value12, flag9, value13);
		int enumSeen = 0;
		AudioSnapshot audioSnapshot4 = WithHook(delegate(string site, int i)
		{
			if (site == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSA() && i == 0 && enumSeen < 2)
			{
				return Com(-2004287484);
			}
			if (site != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrZ())
			{
				return (Exception?)null;
			}
			enumSeen++;
			return (enumSeen == 3) ? Com(-2004287484) : null;
		});
		string value14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRM();
		bool flag10 = !audioSnapshot4.Ok && audioSnapshot4.DeadEndpoints == 1 && audioSnapshot4.Error.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRm(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(121, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRN());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot4.DeadEndpoints);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRn());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRO());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot4.Error.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRm(), StringComparison.Ordinal));
		S(value14, flag10, defaultInterpolatedStringHandler.ToStringAndClear());
		int enumSeen2 = 0;
		AudioSnapshot audioSnapshot5 = WithHook(delegate(string site, int i)
		{
			if (site == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrZ())
			{
				enumSeen2++;
				if (enumSeen2 != 1)
				{
					return (Exception?)null;
				}
				return Com(-2004287484);
			}
			return (site == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSA() && i == 0 && enumSeen2 >= 3) ? Com(-2004287484) : null;
		});
		string value15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRo();
		bool flag11 = !audioSnapshot5.Ok && audioSnapshot5.DeadEndpoints >= 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRP());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot5.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRp());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot5.DeadEndpoints);
		S(value15, flag11, defaultInterpolatedStringHandler.ToStringAndClear());
		int lastIdx = Math.Max(0, num - 1);
		int enumSeenSwap = 0;
		AudioSnapshot audioSnapshot6 = WithHook(delegate(string site, int i)
		{
			if (site == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrZ())
			{
				enumSeenSwap++;
				return (Exception?)null;
			}
			if (site != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSA())
			{
				return (Exception?)null;
			}
			bool flag20 = enumSeenSwap <= 2;
			if (flag20 && i == 0)
			{
				return Com(-2004287484);
			}
			return (flag20 || i != lastIdx || lastIdx == 0) ? null : Com(-2004287484);
		});
		string value16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRQ();
		bool flag12 = lastIdx == 0 || (!audioSnapshot6.Ok && audioSnapshot6.DeadEndpoints == 1);
		string value17;
		if (lastIdx != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(85, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRq());
			defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot6.Ok);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRR());
			defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot6.DeadEndpoints);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRr());
			value17 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRS();
		}
		S(value16, flag12, value17);
		int enumSeen3 = 0;
		AudioSnapshot audioSnapshot7 = WithHook(delegate(string site, int _)
		{
			if (site != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrZ())
			{
				return (Exception?)null;
			}
			enumSeen3++;
			return (enumSeen3 == 1) ? Com(-2004287484) : null;
		}, (string flow) => (flow == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dry()) ? new int?(0) : null);
		string value18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRs();
		bool flag13 = !audioSnapshot7.Ok && audioSnapshot7.Error.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRT(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRt());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot7.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRU());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot7.Error.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRT(), StringComparison.Ordinal));
		S(value18, flag13, defaultInterpolatedStringHandler.ToStringAndClear());
		AudioSnapshot audioSnapshot8 = WithHook((string site, int _) => (site == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrZ()) ? Com(-2004287484) : null);
		string value19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRu();
		bool flag14 = !audioSnapshot8.Ok && audioSnapshot8.Error.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRV(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRv());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot8.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRW());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot8.Error.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRV(), StringComparison.Ordinal));
		S(value19, flag14, defaultInterpolatedStringHandler.ToStringAndClear());
		AudioSnapshot audioSnapshot9 = WithHook((string site, int i) => (site == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSb() && i == 0) ? Com(-2004287484) : null);
		string value20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRw();
		bool flag15 = !audioSnapshot9.Ok && audioSnapshot9.Error.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRX(), StringComparison.Ordinal) && audioSnapshot9.Diag.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRx(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(94, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRY());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot9.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRy());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot9.Error.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRX(), StringComparison.Ordinal));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRZ());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot9.Diag.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRx(), StringComparison.Ordinal));
		S(value20, flag15, defaultInterpolatedStringHandler.ToStringAndClear());
		AudioSnapshot audioSnapshot10 = WithHook((string site, int _) => (site == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF()) ? Com(-2004287484) : null);
		string value21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRz();
		bool flag16 = sessionHits == 0 || (!audioSnapshot10.Ok && audioSnapshot10.Diag.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrA(), StringComparison.Ordinal));
		string value22;
		if (sessionHits != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wu());
			defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot10.Ok);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bra());
			defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot10.Diag.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrA(), StringComparison.Ordinal));
			value22 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value22 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrB();
		}
		S(value21, flag16, value22);
		bool flag17 = !audioSnapshot.BlockingDevice.Contains('\'') && !audioSnapshot.BlockingDevice.Any(char.IsControl);
		bool num2 = audioSnapshot.BlockingDevice.Length <= 49 && flag17;
		string value23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brb();
		bool flag18 = num2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrC());
		defaultInterpolatedStringHandler.AppendFormatted(audioSnapshot.BlockingDevice.Length <= 49);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brc());
		defaultInterpolatedStringHandler.AppendFormatted(flag17);
		S(value23, flag18, defaultInterpolatedStringHandler.ToStringAndClear());
		AudioSnapshot result5 = Task.Run((Func<AudioSnapshot>)AudioSessionSnapshot.Capture).GetAwaiter().GetResult();
		string value24 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrD();
		bool flag19 = result5.Ok && result5.DeadEndpoints == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wu());
		defaultInterpolatedStringHandler.AppendFormatted(result5.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brd());
		defaultInterpolatedStringHandler.AppendFormatted(result5.DeadEndpoints);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WS());
		defaultInterpolatedStringHandler.AppendFormatted(Err(result5));
		S(value24, flag19, defaultInterpolatedStringHandler.ToStringAndClear());
		string value25;
		if (fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrE());
			defaultInterpolatedStringHandler.AppendFormatted(fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bre());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrF());
			value25 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brf());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJw());
			value25 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(value25);
		return (fail != 0) ? 1 : 0;
		static Exception Com(int hr)
		{
			return new COMException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrG(), hr);
		}
		static string Err(AudioSnapshot s)
		{
			if (s.Error.Length != 0)
			{
				return s.Error;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw();
		}
		void S(string value2, bool flag3, string value3)
		{
			if (flag3)
			{
				pass++;
			}
			else
			{
				fail++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler2.AppendFormatted(flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler2.AppendFormatted<string>(value2, -42);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler2.AppendFormatted(value3);
			Console.WriteLine(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		static AudioSnapshot WithHook(Func<string, int, Exception?> hook, Func<string, int?>? counts = null)
		{
			AudioSessionSnapshot.FaultHook = hook;
			AudioSessionSnapshot.CountHook = counts;
			try
			{
				return Task.Run((Func<AudioSnapshot>)AudioSessionSnapshot.Capture).GetAwaiter().GetResult();
			}
			finally
			{
				AudioSessionSnapshot.FaultHook = null;
				AudioSessionSnapshot.CountHook = null;
			}
		}
	}
}
