using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class RtssOsdSelftest
{
	private static class Sdk
	{
		public const int Signature = 0;

		public const int Version = 4;

		public const int AppEntrySize = 8;

		public const int AppArrOffset = 12;

		public const int AppArrSize = 16;

		public const int OsdEntrySize = 20;

		public const int OsdArrOffset = 24;

		public const int OsdArrSize = 28;

		public const int OsdFrame = 32;

		public const int Busy = 36;

		public const int Osd = 0;

		public const int Owner = 256;

		public const int OsdEx = 512;

		public const int OsdEx2 = 266752;

		public const int FullEntry = 299520;

		public const int AppPid = 0;

		public const int AppName = 4;

		public const int AppFlags = 264;

		public const int AppTime0 = 268;

		public const int AppTime1 = 272;

		public const int AppFrames = 276;

		public const int AppOsdPixel = 324;

		public const int AppCaptureFlags = 336;

		public const int AppCapturePath = 340;

		public const int AppResX = 9224;

		public const int AppResY = 9228;
	}

	private sealed class FakeRtss : IDisposable
	{
		public readonly string Name;

		private readonly MemoryMappedFile _mmf;

		private readonly MemoryMappedViewAccessor _view;

		private unsafe readonly byte* _p;

		public readonly long OsdOff;

		public readonly long AppOff;

		public readonly int EntrySize;

		public readonly int AppStride;

		public uint Frame => R32(32L);

		public uint Busy => R32(36L);

		public unsafe ref int BusyRef => ref *(int*)(_p + 36);

		public unsafe FakeRtss(string tag, uint version, int entrySize = 299520, int osdCount = 8, int appEntry = 1024)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjx());
			defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessId);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb());
			defaultInterpolatedStringHandler.AppendFormatted(tag);
			Name = defaultInterpolatedStringHandler.ToStringAndClear();
			EntrySize = entrySize;
			AppStride = appEntry;
			AppOff = 256L;
			OsdOff = 256 + 4L * (long)appEntry;
			long num = OsdOff + (long)osdCount * (long)entrySize;
			_mmf = MemoryMappedFile.CreateNew(Name, num);
			_view = _mmf.CreateViewAccessor(0L, num);
			byte* pointer = null;
			_view.SafeMemoryMappedViewHandle.AcquirePointer(ref pointer);
			_p = pointer + _view.PointerOffset;
			W32(0L, 1381258067u);
			W32(4L, version);
			W32(8L, (uint)appEntry);
			W32(12L, (uint)AppOff);
			W32(16L, 4u);
			W32(20L, (uint)entrySize);
			W32(24L, (uint)OsdOff);
			W32(28L, (uint)osdCount);
		}

		public unsafe uint R32(long off)
		{
			return *(uint*)(_p + off);
		}

		public unsafe void W32(long off, uint v)
		{
			*(uint*)(_p + off) = v;
		}

		public unsafe byte* Entry(int slot)
		{
			return _p + OsdOff + (long)slot * (long)EntrySize;
		}

		public unsafe byte* App(int i)
		{
			return _p + AppOff + (long)i * (long)AppStride;
		}

		public unsafe string Str(byte* at, int cap)
		{
			int i;
			for (i = 0; i < cap && at[i] != 0; i++)
			{
			}
			return Encoding.ASCII.GetString(at, i);
		}

		public unsafe void PutStr(byte* at, string s)
		{
			for (int i = 0; i < s.Length; i++)
			{
				at[i] = (byte)s[i];
			}
			at[s.Length] = 0;
		}

		public unsafe string Owner(int slot)
		{
			return Str(Entry(slot) + 256, 256);
		}

		public unsafe string Ex2(int slot)
		{
			return Str(Entry(slot) + 266752, 32768);
		}

		public unsafe string Ex(int slot)
		{
			return Str(Entry(slot) + 512, 4096);
		}

		public unsafe string Osd(int slot)
		{
			return Str(Entry(slot), 256);
		}

		public unsafe string Hash()
		{
			int length = (int)(OsdOff + 8L * (long)EntrySize);
			return Convert.ToHexString(SHA256.HashData(new ReadOnlySpan<byte>(_p, length))).Substring(0, 16);
		}

		public void Dispose()
		{
			_view.SafeMemoryMappedViewHandle.ReleasePointer();
			_view.Dispose();
			_mmf.Dispose();
		}
	}

	private static int _fails;

	private const int FullEntry = 299520;

	private const int AppEntry = 1024;

	private const int Header = 256;

	private const int OsdCount = 8;

	private const int AppCount = 4;

	private static void C(string name, string got, string want, string why = "")
	{
		bool flag = got == want;
		if (!flag)
		{
			_fails++;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 5);
		defaultInterpolatedStringHandler.AppendFormatted<string>(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -44);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPQ());
		defaultInterpolatedStringHandler.AppendFormatted(got);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPq());
		defaultInterpolatedStringHandler.AppendFormatted(want);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPR());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public unsafe static int Run()
	{
		RtssTestHud.NoWinFormsSyncContext();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjW());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjw();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 8);
		defaultInterpolatedStringHandler.AppendFormatted(36);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(256);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(512);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(266752);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(264);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(324);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(336);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(340);
		string got = defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 8);
		defaultInterpolatedStringHandler.AppendFormatted(36);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(256);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(512);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(266752);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(264);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(324);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(336);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(340);
		C(name, got, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjX());
		string owner = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjx());
		defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessId);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjY());
		RtssOsdClient rtssOsdClient = new RtssOsdClient(owner, defaultInterpolatedStringHandler.ToStringAndClear());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjy(), rtssOsdClient.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjz());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKA(), rtssOsdClient.Release().ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		using (FakeRtss fakeRtss = new FakeRtss(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKa(), 131093u))
		{
			fakeRtss.PutStr(fakeRtss.Entry(0) + 256, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKB());
			fakeRtss.PutStr(fakeRtss.Entry(0) + 266752, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKb());
			string text = Convert.ToHexString(new ReadOnlySpan<byte>(fakeRtss.Entry(0), 299520).ToArray()[..600]);
			RtssOsdClient rtssOsdClient2 = new RtssOsdClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), fakeRtss.Name);
			uint frame = fakeRtss.Frame;
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKC(), rtssOsdClient2.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKc()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKD(), rtssOsdClient2.LastSlot.ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKd());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKE(), fakeRtss.Owner(1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKe(), fakeRtss.Ex2(1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKF(), fakeRtss.Ex(1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKf());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKG(), (fakeRtss.Frame - frame).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKg(), fakeRtss.Busy.ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKH());
			string text2 = Convert.ToHexString(new ReadOnlySpan<byte>(fakeRtss.Entry(0), 299520).ToArray()[..600]);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKh(), (text == text2).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKI();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(rtssOsdClient2.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKi()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(rtssOsdClient2.LastSlot);
			C(name2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKj());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKK(), fakeRtss.Ex2(1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RtssOsdClient rtssOsdClient3 = new RtssOsdClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKk(), fakeRtss.Name);
			string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKL();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(rtssOsdClient3.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(rtssOsdClient3.LastSlot);
			C(name3, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			uint frame2 = fakeRtss.Frame;
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKM(), rtssOsdClient2.Release().ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			bool flag = true;
			for (int i = 0; i < 299520; i++)
			{
				if (fakeRtss.Entry(1)[i] != 0)
				{
					flag = false;
					break;
				}
			}
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKm(), flag.ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKN());
			string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKn();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(fakeRtss.Owner(0));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler.AppendFormatted(fakeRtss.Owner(2));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler.AppendFormatted(fakeRtss.Ex2(2));
			C(name4, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKo(), (fakeRtss.Frame - frame2).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKP();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(rtssOsdClient2.Release());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(fakeRtss.Frame - frame2);
			C(name5, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKp());
			string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKQ();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(rtssOsdClient2.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKq()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(rtssOsdClient2.LastSlot);
			C(name6, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (FakeRtss fakeRtss2 = new FakeRtss(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKR(), 131093u))
		{
			RtssOsdClient rtssOsdClient4 = new RtssOsdClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), fakeRtss2.Name);
			string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKr();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(rtssOsdClient4.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(rtssOsdClient4.LastSlot);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(fakeRtss2.Owner(0));
			C(name7, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKs());
		}
		using (FakeRtss fakeRtss3 = new FakeRtss(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq(), 131093u))
		{
			for (int j = 0; j < 8; j++)
			{
				byte* at = fakeRtss3.Entry(j) + 256;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKT());
				defaultInterpolatedStringHandler.AppendFormatted(j);
				fakeRtss3.PutStr(at, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			string text3 = fakeRtss3.Hash();
			RtssOsdClient rtssOsdClient5 = new RtssOsdClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), fakeRtss3.Name);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKt(), rtssOsdClient5.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKu(), (fakeRtss3.Hash() == text3).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKV());
		}
		FakeRtss f = new FakeRtss(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKv(), 131093u);
		try
		{
			RtssOsdClient rtssOsdClient6 = new RtssOsdClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), f.Name);
			f.W32(36L, 1u);
			Stopwatch stopwatch = Stopwatch.StartNew();
			RtssWrite value = rtssOsdClient6.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKW());
			long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
			string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKw();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(rtssOsdClient6.ForcedLocks);
			C(name8, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKX(), (elapsedMilliseconds >= 95).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKx());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKY(), f.Busy.ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			f.W32(36L, 1u);
			Thread thread = new Thread((ThreadStart)delegate
			{
				Thread.Sleep(30);
				Interlocked.Exchange(ref f.BusyRef, 0);
			});
			thread.Start();
			stopwatch.Restart();
			value = rtssOsdClient6.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKy());
			elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
			thread.Join();
			string name9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKZ();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(rtssOsdClient6.ForcedLocks);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted((rtssOsdClient6.LastSlot >= 0) ? f.Ex2(rtssOsdClient6.LastSlot) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			C(name9, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckA());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cka(), (elapsedMilliseconds >= 25).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			if (f != null)
			{
				((IDisposable)f).Dispose();
			}
		}
		using (FakeRtss fakeRtss4 = new FakeRtss(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckB(), 131091u))
		{
			fakeRtss4.PutStr(fakeRtss4.Entry(1) + 266752, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckb());
			RtssOsdClient rtssOsdClient7 = new RtssOsdClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), fakeRtss4.Name);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckC(), rtssOsdClient7.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kx()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckc(), fakeRtss4.Ex(1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckD(), fakeRtss4.Ex2(1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckd());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckE(), rtssOsdClient7.Update(new string('a', 4096)).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cke(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckF(), rtssOsdClient7.Update(new string('a', 4095)).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (FakeRtss fakeRtss5 = new FakeRtss(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckf(), 131078u, 512))
		{
			RtssOsdClient rtssOsdClient8 = new RtssOsdClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), fakeRtss5.Name);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckG(), rtssOsdClient8.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckg(), fakeRtss5.Osd(1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckH(), fakeRtss5.Busy.ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckh(), rtssOsdClient8.Update(new string('b', 256)).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cke(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (FakeRtss fakeRtss6 = new FakeRtss(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cEs(), 131093u))
		{
			RtssOsdClient rtssOsdClient9 = new RtssOsdClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), fakeRtss6.Name);
			string text4 = fakeRtss6.Hash();
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckI(), rtssOsdClient9.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cki()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckj());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckK(), rtssOsdClient9.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckk()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckL());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckl(), rtssOsdClient9.Update(new string('x', 32768)).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cke(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckM());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckm(), (fakeRtss6.Hash() == text4).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckN(), rtssOsdClient9.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckn()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckO());
		}
		using (FakeRtss fakeRtss7 = new FakeRtss(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dV(), 131093u))
		{
			RtssOsdClient rtssOsdClient10 = new RtssOsdClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), fakeRtss7.Name);
			fakeRtss7.W32(28L, 1000u);
			string text5 = fakeRtss7.Hash();
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cko(), rtssOsdClient10.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			fakeRtss7.W32(28L, 8u);
			fakeRtss7.W32(20L, 4096u);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckp(), rtssOsdClient10.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckQ());
			fakeRtss7.W32(20L, 299520u);
			fakeRtss7.W32(0L, 57005u);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckq(), rtssOsdClient10.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckr());
			fakeRtss7.W32(0L, 1381258067u);
			fakeRtss7.W32(4L, 65539u);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckS(), rtssOsdClient10.Update(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cks(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			fakeRtss7.W32(4L, 131093u);
			fakeRtss7.W32(28L, 1000u);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckT(), (fakeRtss7.Hash() == text5).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (FakeRtss fakeRtss8 = new FakeRtss(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHl(), 131093u))
		{
			byte* ptr = fakeRtss8.App(1);
			*(int*)ptr = 4242;
			fakeRtss8.PutStr(ptr + 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckt());
			*(int*)(ptr + (nint)66 * (nint)4) = 65543;
			*(int*)(ptr + (nint)67 * (nint)4) = 10000;
			*(int*)(ptr + (nint)68 * (nint)4) = 11000;
			*(int*)(ptr + (nint)69 * (nint)4) = 144;
			*(int*)(ptr + (nint)81 * (nint)4) = 2;
			fakeRtss8.PutStr(fakeRtss8.Entry(0) + 256, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKB());
			RtssInfo rtssInfo = RtssOsdClient.Probe(fakeRtss8.Name);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckU(), rtssInfo?.VersionText ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cku(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string name10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckV();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(rtssInfo?.OsdSlots);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(((object)rtssInfo != null) ? rtssInfo.Owners[0] : null);
			C(name10, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RtssApp? rtssApp = rtssInfo?.Apps.SingleOrDefault();
			string name11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckW();
			string got2;
			if (rtssApp.HasValue)
			{
				RtssApp valueOrDefault = rtssApp.GetValueOrDefault();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 5);
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Pid);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.ApiName);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Fps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckw());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.OsdZoom);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(valueOrDefault.Name));
				got2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				got2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
			}
			C(name11, got2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckx());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckY(), RtssOsdClient.RequestScreenCapture(999, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cky(), fakeRtss8.Name).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckZ(), RtssOsdClient.RequestScreenCapture(4242, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ckz(), fakeRtss8.Name).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string name12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLA();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dY());
			defaultInterpolatedStringHandler.AppendFormatted(*(uint*)(ptr + (nint)84 * (nint)4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(fakeRtss8.Str(ptr + 340, 260));
			C(name12, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLB());
		}
		FakeRtss f2 = new FakeRtss(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSa(), 131093u);
		byte* a;
		try
		{
			string tempPath = Path.GetTempPath();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjx());
			defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessId);
			string text6 = Path.Combine(tempPath, defaultInterpolatedStringHandler.ToStringAndClear());
			Directory.CreateDirectory(text6);
			bool? osd = true;
			try
			{
				using OverlayWindow overlayWindow = RtssTestHud.Make(2, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU());
				RtssTestHud.Feed(overlayWindow, 0);
				using OverlayWindow overlayWindow2 = RtssTestHud.Make(2, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), graphLine: true, clock: true, session: true, 50);
				RtssTestHud.Feed(overlayWindow2, 0);
				int osdTurns = 0;
				List<string> statsOff = new List<string>();
				using RtssHudBridge rtssHudBridge = new RtssHudBridge(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLb(), f2.Name, text6, () => osd, (uint _) => new Rectangle(0, 0, 1920, 1080), delegate
				{
					osdTurns++;
					osd = true;
					return true;
				}, delegate(string e)
				{
					statsOff.Add(e);
				});
				a = f2.App(0);
				string name13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLC();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 3);
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.Tick(In(), overlayWindow));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.State);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLc());
				defaultInterpolatedStringHandler.AppendFormatted(f2.Owner(1));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
				C(name13, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLd());
				Hook(4242u);
				string name14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLE();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 4);
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.Tick(In(), overlayWindow));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.State);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLc());
				defaultInterpolatedStringHandler.AppendFormatted(f2.Owner(1));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLe());
				defaultInterpolatedStringHandler.AppendFormatted(f2.Ex2(1).StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLF()));
				C(name14, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				int atlasBuilds = rtssHudBridge.AtlasBuilds;
				RtssTestHud.Feed(overlayWindow, 1);
				rtssHudBridge.Tick(In(), overlayWindow);
				string name15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLG();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.AtlasBuilds - atlasBuilds);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(f2.Ex2(1) != rtssHudBridge.LastText || rtssHudBridge.LastText == null);
				C(name15, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLH());
				osd = false;
				string name16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLh();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.Tick(In(), overlayWindow));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.State);
				C(name16, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLi());
				osd = true;
				*(int*)a = 0;
				string name17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLJ();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 3);
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.Tick(In(), overlayWindow));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.State);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLc());
				defaultInterpolatedStringHandler.AppendFormatted(f2.Owner(1));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
				C(name17, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLj());
				Hook(4242u);
				rtssHudBridge.Tick(In(), overlayWindow);
				string name18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLK();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 3);
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.Tick(In(enabled: false), overlayWindow));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.State);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLc());
				defaultInterpolatedStringHandler.AppendFormatted(f2.Owner(1));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
				C(name18, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				f2.PutStr(f2.Entry(2) + 256, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLL());
				f2.PutStr(f2.Entry(2) + 266752, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLl());
				string name19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLM();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 3);
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.Tick(In(), overlayWindow));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.State);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLc());
				defaultInterpolatedStringHandler.AppendFormatted(f2.Owner(1));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
				C(name19, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLN());
				f2.PutStr(f2.Entry(2) + 266752, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLn());
				string name20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLO();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.Tick(In(), overlayWindow));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.State);
				C(name20, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLP());
				string name21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLp();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(osdTurns);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), statsOff));
				C(name21, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLq());
				osd = false;
				Hook(5150u);
				string name22 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLR();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.Tick(In(), overlayWindow));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.State);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(osdTurns);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), statsOff));
				C(name22, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLS());
				osd = false;
				string name23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLs();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.Tick(In(), overlayWindow));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.State);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(osdTurns);
				C(name23, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLt());
				osd = true;
				string path = Path.Combine(text6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLU());
				File.WriteAllText(path, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				string path2 = Directory.GetFiles(text6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLu()).Single();
				rtssHudBridge.Tick(In(), overlayWindow2);
				string[] files = Directory.GetFiles(text6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLu());
				string name24 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLV();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(files.Length);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(File.Exists(path2));
				C(name24, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLW(), File.Exists(path).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLw());
				using OverlayWindow overlayWindow3 = RtssTestHud.Make(0, 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), graphLine: false);
				RtssTestHud.Feed(overlayWindow3, 0);
				rtssHudBridge.Tick(In(), overlayWindow3);
				int atlasBuilds2 = rtssHudBridge.AtlasBuilds;
				RtssTestHud.Feed(overlayWindow3, 1);
				rtssHudBridge.Tick(In(), overlayWindow3);
				string name25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLX();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.AtlasBuilds - atlasBuilds2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.State);
				C(name25, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLY());
				using OverlayWindow overlayWindow4 = RtssTestHud.Make(1, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), graphLine: true, clock: true, session: true, 18, 100, shadow: true, 1.787f);
				RtssTestHud.Feed(overlayWindow4, 0);
				rtssHudBridge.Tick(In(), overlayWindow4);
				int atlasBuilds3 = rtssHudBridge.AtlasBuilds;
				RtssTestHud.Feed(overlayWindow4, 1);
				rtssHudBridge.Tick(In(), overlayWindow4);
				RtssTestHud.Feed(overlayWindow4, 0);
				rtssHudBridge.Tick(In(), overlayWindow4);
				string name26 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLy();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.AtlasBuilds - atlasBuilds3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.State);
				C(name26, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLZ());
				using OverlayWindow overlayWindow5 = RtssTestHud.Make(0, 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), graphLine: true, clock: true, session: true, 18, 100, shadow: true, 3f);
				RtssTestHud.FeedVarying(overlayWindow5, 0.0);
				rtssHudBridge.Tick(In(), overlayWindow5);
				int atlasBuilds4 = rtssHudBridge.AtlasBuilds;
				for (int k = 1; k <= 12; k++)
				{
					RtssTestHud.FeedVarying(overlayWindow5, (double)k * 0.5);
					rtssHudBridge.Tick(In(), overlayWindow5);
				}
				string name27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLz();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.AtlasBuilds - atlasBuilds4 <= 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.State);
				C(name27, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clA());
			}
			finally
			{
				try
				{
					Directory.Delete(text6, recursive: true);
				}
				catch
				{
				}
			}
		}
		finally
		{
			if (f2 != null)
			{
				((IDisposable)f2).Dispose();
			}
		}
		FakeRtss f3 = new FakeRtss(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cla(), 131093u, 299520, 8, 9236);
		try
		{
			string tempPath2 = Path.GetTempPath();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjx());
			defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessId);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clB());
			string text7 = Path.Combine(tempPath2, defaultInterpolatedStringHandler.ToStringAndClear());
			Directory.CreateDirectory(text7);
			try
			{
				RtssHudBridge br;
				byte* a2;
				using (OverlayWindow overlayWindow6 = RtssTestHud.Make(2, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU()))
				{
					RtssTestHud.Feed(overlayWindow6, 0);
					Rectangle win = new Rectangle(100, 40, 1920, 1080);
					br = new RtssHudBridge(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLb(), f3.Name, text7, () => true, (uint _) => win, () => false, delegate
					{
					});
					try
					{
						a2 = f3.App(0);
						Size size;
						using (RtssCapture sink = new RtssCapture(2, overlayWindow6.RtssShadowOn))
						{
							using Bitmap bitmap = overlayWindow6.RenderRtss(sink);
							size = bitmap.Size;
						}
						Point point = RtssHudComposer.Place(0, custom: false, Point.Empty, Rectangle.Empty, new Size(1920, 1080), size, 2);
						Hook2(4242u);
						br.Tick(Custom(), overlayWindow6);
						C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clb(), At(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clc());
						win = Rectangle.Empty;
						br.Tick(Custom(), overlayWindow6);
						C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clD(), At(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cld());
						Hook2(5151u);
						br.Tick(Custom(), overlayWindow6);
						string name28 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clE();
						string got3 = At();
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
						defaultInterpolatedStringHandler.AppendFormatted(point.X);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
						defaultInterpolatedStringHandler.AppendFormatted(point.Y);
						C(name28, got3, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cle());
						Hook2(4242u);
						win = new Rectangle(0, 0, 1920, 1080);
						br.Tick(Custom(), overlayWindow6);
						C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clF(), At(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clG());
						int atlasBuilds5 = br.AtlasBuilds;
						string text8 = f3.Ex2(1);
						bool value2 = br.Reposition(new RtssHudBridge.Input(Enabled: true, Show: true, (IReadOnlyCollection<string>)(object)new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJS() }, 0, Custom: true, new Point(500, 400)));
						string name29 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clg();
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
						defaultInterpolatedStringHandler.AppendFormatted(value2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						defaultInterpolatedStringHandler.AppendFormatted(At());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						defaultInterpolatedStringHandler.AppendFormatted(br.AtlasBuilds - atlasBuilds5);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						defaultInterpolatedStringHandler.AppendFormatted(f3.Ex2(1) != text8);
						C(name29, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clh());
						using RtssHudBridge rtssHudBridge2 = new RtssHudBridge(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLb(), f3.Name, text7, () => true, (uint _) => win, () => false, delegate
						{
						});
						C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clI(), rtssHudBridge2.Reposition(Custom()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cli());
						OverlayWindow rh = RtssTestHud.Make(0, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU());
						try
						{
							RtssTestHud.Feed(rh, 0);
							AgentSettings st = new AgentSettings
							{
								OverlayRtss = true,
								OverlayCorner = 0,
								OverlayCustomMode = true,
								OverlayCustomSet = true,
								OverlayCustomX = 900,
								OverlayCustomY = 500
							};
							string[] exes = new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJS() };
							rh.Location = new Point(900, 500);
							br.Tick(OverlayService.RtssInputFor(st, show: true, (IReadOnlyCollection<string>)(object)exes, rh), rh);
							int atlasBuilds6 = br.AtlasBuilds;
							Rectangle rectangle6 = InkBox();
							bool value3 = br.Reposition(OverlayService.RtssInputFor(st, show: true, (IReadOnlyCollection<string>)(object)exes, rh), rh.RtssScale);
							string name30 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clJ();
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
							defaultInterpolatedStringHandler.AppendFormatted(value3);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(NearBox(rectangle6, rh.Bounds));
							C(name30, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clj());
							int follows = 0;
							rh.LiveMoved += delegate
							{
								if (OverlayService.RtssLiveFollow(br, OverlayService.RtssInputFor(st, show: true, (IReadOnlyCollection<string>)(object)exes, rh), rh))
								{
									follows++;
								}
							};
							rh.SetTestResizing(on: true);
							PointF a3 = OverlayWindow.ResizeAnchor(0, rh.Width, rh.Height);
							Point value4 = new Point(rh.Left + (int)a3.X, rh.Top + (int)a3.Y);
							float rtssScale = rh.RtssScale;
							rh.ResizeStep(1.5f, 0, a3);
							Rectangle rectangle7 = InkBox();
							string name31 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clK();
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 6);
							defaultInterpolatedStringHandler.AppendFormatted(follows);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(br.AtlasBuilds - atlasBuilds6);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted((rh.RtssScale / rtssScale).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb(), CultureInfo.InvariantCulture));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(NearBox(rectangle7, rh.Bounds));
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(Near(rectangle7.Right, value4.X));
							defaultInterpolatedStringHandler.AppendFormatted(Near(rectangle7.Bottom, value4.Y));
							C(name31, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clL());
							if (Environment.GetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjv()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk())
							{
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 4);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cll());
								defaultInterpolatedStringHandler.AppendFormatted(rectangle6);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clM());
								defaultInterpolatedStringHandler.AppendFormatted(rectangle7);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clm());
								defaultInterpolatedStringHandler.AppendFormatted(rh.Bounds);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQp());
								defaultInterpolatedStringHandler.AppendFormatted(value4);
								Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
								Stopwatch stopwatch2 = Stopwatch.StartNew();
								for (int l = 0; l < 50; l++)
								{
									rh.ResizeStep((l % 2 == 0) ? 1.51f : 1.49f, 0, OverlayWindow.ResizeAnchor(0, rh.Width, rh.Height));
								}
								double value5 = stopwatch2.Elapsed.TotalMilliseconds / 50.0;
								rh.SetTestResizing(on: false);
								stopwatch2.Restart();
								br.Tick(OverlayService.RtssInputFor(st, show: true, (IReadOnlyCollection<string>)(object)exes, rh), rh);
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clN());
								defaultInterpolatedStringHandler.AppendFormatted(value5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cln());
								defaultInterpolatedStringHandler.AppendFormatted(stopwatch2.Elapsed.TotalMilliseconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
								Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
								rh.SetTestResizing(on: true);
								rh.ResizeStep(1.5f, 0, OverlayWindow.ResizeAnchor(0, rh.Width, rh.Height));
								atlasBuilds6 = br.AtlasBuilds;
							}
							rh.SetTestResizing(on: false);
							OverlayService.ApplyHudScale(st, 1.5f, null);
							OverlayService.ApplyHudDrag(st, rh.Left, rh.Top, null);
							br.Tick(OverlayService.RtssInputFor(st, show: true, (IReadOnlyCollection<string>)(object)exes, rh), rh);
							Rectangle rectangle8 = InkBox();
							string name32 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clO();
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
							defaultInterpolatedStringHandler.AppendFormatted(br.AtlasBuilds - atlasBuilds6);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(NearBox(rectangle8, rh.Bounds));
							C(name32, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clP());
							rh.Location = new Point(1400, 300);
							OverlayService.ApplyHudDrag(st, 1400, 300, null);
							br.Tick(OverlayService.RtssInputFor(st, show: true, (IReadOnlyCollection<string>)(object)exes, rh), rh);
							rh.SetTestResizing(on: true);
							rh.ResizeStep(2f, 3, OverlayWindow.ResizeAnchor(3, rh.Width, rh.Height));
							Rectangle rectangle9 = InkBox();
							rh.SetTestResizing(on: false);
							OverlayService.ApplyHudScale(st, 2f, null);
							OverlayService.ApplyHudDrag(st, rh.Left, rh.Top, null);
							br.Tick(OverlayService.RtssInputFor(st, show: true, (IReadOnlyCollection<string>)(object)exes, rh), rh);
							Rectangle rectangle10 = InkBox();
							if (Environment.GetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjv()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk())
							{
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 3);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clp());
								defaultInterpolatedStringHandler.AppendFormatted(rectangle9);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clQ());
								defaultInterpolatedStringHandler.AppendFormatted(rectangle10);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clm());
								defaultInterpolatedStringHandler.AppendFormatted(rh.Bounds);
								Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
							}
							string name33 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clq();
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
							defaultInterpolatedStringHandler.AppendFormatted(rh.Right > 1920 || rh.Bottom > 1080);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(NearBox(rectangle9, rectangle10));
							C(name33, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cie(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clR());
						}
						finally
						{
							if (rh != null)
							{
								((IDisposable)rh).Dispose();
							}
						}
					}
					finally
					{
						if (br != null)
						{
							((IDisposable)br).Dispose();
						}
					}
				}
				unsafe void Hook2(uint pid)
				{
					*(uint*)a2 = pid;
					f3.PutStr(a2 + 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPl());
					*(int*)(a2 + (nint)66 * (nint)4) = 65543;
					*(int*)(a2 + (nint)67 * (nint)4) = 10000;
					*(int*)(a2 + (nint)68 * (nint)4) = 11000;
					*(int*)(a2 + (nint)69 * (nint)4) = 144;
					*(int*)(a2 + (nint)81 * (nint)4) = 2;
					*(int*)(a2 + (nint)2306 * (nint)4) = 1920;
					*(int*)(a2 + (nint)2307 * (nint)4) = 1080;
				}
				unsafe Rectangle InkBox()
				{
					using Bitmap bitmap2 = RtssEmulator.Render(br.Atlas.Image, f3.Ex2(1), 2, Point.Empty, new Size(1920, 1080));
					BitmapData bitmapData = bitmap2.LockBits(new Rectangle(Point.Empty, bitmap2.Size), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
					try
					{
						int num4 = int.MaxValue;
						int num5 = int.MaxValue;
						int num6 = -1;
						int num7 = -1;
						for (int m = 0; m < bitmapData.Height; m++)
						{
							byte* ptr2 = (byte*)(bitmapData.Scan0 + (nint)((long)m * (long)bitmapData.Stride));
							for (int n = 0; n < bitmapData.Width; n++)
							{
								if (ptr2[n * 4 + 3] > 0)
								{
									num4 = Math.Min(num4, n);
									num6 = Math.Max(num6, n);
									num5 = Math.Min(num5, m);
									num7 = Math.Max(num7, m);
								}
							}
						}
						return (num6 < 0) ? Rectangle.Empty : Rectangle.FromLTRB(num4, num5, num6 + 1, num7 + 1);
					}
					finally
					{
						bitmap2.UnlockBits(bitmapData);
					}
				}
			}
			finally
			{
				try
				{
					Directory.Delete(text7, recursive: true);
				}
				catch
				{
				}
			}
		}
		finally
		{
			if (f3 != null)
			{
				((IDisposable)f3).Dispose();
			}
		}
		Console.WriteLine();
		string value6;
		if (_fails != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clr());
			defaultInterpolatedStringHandler.AppendFormatted(_fails);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value6 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clS();
		}
		Console.WriteLine(value6);
		return (_fails != 0) ? 1 : 0;
		string At()
		{
			string text9 = f3.Ex2(1);
			int num8 = text9.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cls(), StringComparison.Ordinal);
			if (num8 < 0)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
			}
			int num9 = num8 + 3;
			string[] array = text9.Substring(num9, text9.IndexOf('>', num8) - num9).Split(',');
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler2.AppendFormatted(int.Parse(array[0]) * 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
			defaultInterpolatedStringHandler2.AppendFormatted(int.Parse(array[1]) * 2);
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		static RtssHudBridge.Input Custom()
		{
			return new RtssHudBridge.Input(Enabled: true, Show: true, (IReadOnlyCollection<string>)(object)new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJS() }, 0, Custom: true, new Point(300, 340));
		}
		unsafe void Hook(uint pid)
		{
			*(uint*)a = pid;
			f2.PutStr(a + 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fPl());
			*(int*)(a + (nint)66 * (nint)4) = 65543;
			*(int*)(a + (nint)67 * (nint)4) = 10000;
			*(int*)(a + (nint)68 * (nint)4) = 11000;
			*(int*)(a + (nint)69 * (nint)4) = 144;
			*(int*)(a + (nint)81 * (nint)4) = 2;
		}
		static RtssHudBridge.Input In(bool enabled = true)
		{
			return new RtssHudBridge.Input(enabled, Show: true, (IReadOnlyCollection<string>)(object)new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJS() }, 1, Custom: false, Point.Empty);
		}
		static bool Near(int num3, int b)
		{
			return Math.Abs(num3 - b) <= 4;
		}
		static bool NearBox(Rectangle rectangle5, Rectangle b)
		{
			if (Near(rectangle5.Left, b.Left) && Near(rectangle5.Top, b.Top) && Near(rectangle5.Right, b.Right))
			{
				return Near(rectangle5.Bottom, b.Bottom);
			}
			return false;
		}
	}
}
