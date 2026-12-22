using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Text;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class RtssOsdClient
{
	private unsafe delegate RtssWrite ViewAction(byte* p, long capacity);

	internal const string DefaultMapName = "RTSSSharedMemoryV2";

	internal const uint Signature = 1381258067u;

	internal const uint DeadSignature = 57005u;

	internal const int OffSignature = 0;

	internal const int OffVersion = 4;

	internal const int OffAppEntrySize = 8;

	internal const int OffAppArrOffset = 12;

	internal const int OffAppArrSize = 16;

	internal const int OffOsdEntrySize = 20;

	internal const int OffOsdArrOffset = 24;

	internal const int OffOsdArrSize = 28;

	internal const int OffOsdFrame = 32;

	internal const int OffBusy = 36;

	internal const int EntOsd = 0;

	internal const int LenOsd = 256;

	internal const int EntOwner = 256;

	internal const int LenOwner = 256;

	internal const int EntOsdEx = 512;

	internal const int LenOsdEx = 4096;

	internal const int EntBuffer = 4608;

	internal const int LenBuffer = 262144;

	internal const int EntOsdEx2 = 266752;

	internal const int LenOsdEx2 = 32768;

	internal const int AppPid = 0;

	internal const int AppName = 4;

	internal const int LenAppName = 260;

	internal const int AppFlags = 264;

	internal const int AppTime0 = 268;

	internal const int AppTime1 = 272;

	internal const int AppFrames = 276;

	internal const int AppOsdX = 316;

	internal const int AppOsdY = 320;

	internal const int AppOsdPixel = 324;

	internal const int AppScreenCaptureFlags = 336;

	internal const int AppScreenCapturePath = 340;

	internal const int AppResX = 9224;

	internal const int AppResY = 9228;

	internal const uint V2_0 = 131072u;

	internal const uint V2_7 = 131079u;

	internal const uint V2_14 = 131086u;

	internal const uint V2_20 = 131092u;

	internal const int LockWaitMs = 100;

	private readonly string _owner;

	private readonly string _mapName;

	public int ForcedLocks { get; private set; }

	public int LastSlot { get; private set; } = -1;


	public RtssOsdClient(string owner, string mapName = "RTSSSharedMemoryV2")
	{
		if (string.IsNullOrEmpty(owner) || owner.Length >= 256 || !IsAscii(owner, allowControl: false))
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKW());
		}
		_owner = owner;
		_mapName = mapName;
	}

	internal static int TextCapacity(uint version)
	{
		if (version < 131092)
		{
			if (version < 131079)
			{
				return 255;
			}
			return 4095;
		}
		return 32767;
	}

	private static int NeededEntrySize(uint version)
	{
		if (version < 131092)
		{
			if (version < 131079)
			{
				return 512;
			}
			return 4608;
		}
		return 299520;
	}

	public unsafe RtssWrite Update(string hypertext)
	{
		if (!IsAscii(hypertext, allowControl: true))
		{
			return RtssWrite.NotAscii;
		}
		return WithView(delegate(byte* p, long capacity)
		{
			uint num = Read32(p, 4L);
			if (hypertext.Length > TextCapacity(num))
			{
				return RtssWrite.TooLong;
			}
			if (!TryGetOsdArray(p, capacity, num, out var arrOff, out var entrySize, out var count))
			{
				return RtssWrite.BadLayout;
			}
			bool flag = Lock(p, num);
			try
			{
				int num2 = FindSlot(p, arrOff, entrySize, count, claim: true);
				if (num2 < 0)
				{
					return RtssWrite.NoSlot;
				}
				byte* ptr = p + arrOff + (long)num2 * (long)entrySize;
				if (num >= 131092)
				{
					WriteZ(ptr + 266752, 32768, hypertext);
					ptr[512] = 0;
					*ptr = 0;
				}
				else if (num >= 131079)
				{
					WriteZ(ptr + 512, 4096, hypertext);
					*ptr = 0;
				}
				else
				{
					WriteZ(ptr, 256, hypertext);
				}
				LastSlot = num2;
			}
			finally
			{
				if (flag)
				{
					Unlock(p);
				}
			}
			Interlocked.Increment(ref *(int*)(p + 32));
			return RtssWrite.Ok;
		});
	}

	public unsafe RtssWrite Release()
	{
		return WithView(delegate(byte* p, long capacity)
		{
			uint version = Read32(p, 4L);
			if (!TryGetOsdArray(p, capacity, version, out var arrOff, out var entrySize, out var count))
			{
				return RtssWrite.BadLayout;
			}
			bool flag = Lock(p, version);
			bool flag2 = false;
			try
			{
				for (int i = 1; i < count; i++)
				{
					byte* ptr = p + arrOff + (long)i * (long)entrySize;
					if (OwnerIs(ptr, _owner))
					{
						new Span<byte>(ptr, entrySize).Clear();
						flag2 = true;
					}
				}
			}
			finally
			{
				if (flag)
				{
					Unlock(p);
				}
			}
			if (flag2)
			{
				Interlocked.Increment(ref *(int*)(p + 32));
			}
			LastSlot = -1;
			return RtssWrite.Ok;
		});
	}

	public unsafe static bool RequestScreenCapture(int pid, string path, string mapName = "RTSSSharedMemoryV2")
	{
		if (!IsAscii(path, allowControl: false) || path.Length >= 260)
		{
			return false;
		}
		bool ok = false;
		WithViewStatic(mapName, delegate(byte* p, long capacity)
		{
			if (!TryGetAppArray(p, capacity, out var arrOff, out var entrySize, out var count))
			{
				return RtssWrite.BadLayout;
			}
			for (int i = 0; i < count; i++)
			{
				byte* ptr = p + arrOff + (long)i * (long)entrySize;
				if (Read32(ptr, 0L) == (uint)pid)
				{
					WriteZ(ptr + 340, 260, path);
					Interlocked.Exchange(ref *(int*)(ptr + 336), 17);
					ok = true;
					break;
				}
			}
			return RtssWrite.Ok;
		});
		return ok;
	}

	public unsafe static string? OthersLoadImage(string owner, string mapName = "RTSSSharedMemoryV2")
	{
		string found = null;
		WithViewStatic(mapName, delegate(byte* p, long capacity)
		{
			uint num = Read32(p, 4L);
			if (!TryGetOsdArray(p, capacity, num, out var arrOff, out var entrySize, out var count))
			{
				return RtssWrite.BadLayout;
			}
			for (int i = 0; i < count; i++)
			{
				if (found != null)
				{
					break;
				}
				byte* ptr = p + arrOff + (long)i * (long)entrySize;
				if (ptr[256] != 0 && !OwnerIs(ptr, owner) && (HasLi(ptr, 256) || (num >= 131079 && HasLi(ptr + 512, 4096)) || (num >= 131092 && HasLi(ptr + 266752, 32768))))
				{
					found = ReadZ(ptr + 256, 256);
				}
			}
			return RtssWrite.Ok;
		});
		return found;
	}

	private unsafe static bool HasLi(byte* s, int cap)
	{
		for (int i = 0; i + 3 < cap && s[i] != 0; i++)
		{
			if (s[i] == 60 && s[i + 1] == 76 && s[i + 2] == 73 && s[i + 3] == 61)
			{
				return true;
			}
		}
		return false;
	}

	public unsafe static RtssInfo? Probe(string mapName = "RTSSSharedMemoryV2")
	{
		RtssInfo info = null;
		WithViewStatic(mapName, delegate(byte* p, long capacity)
		{
			uint num = Read32(p, 4L);
			if (!TryGetOsdArray(p, capacity, num, out var arrOff, out var entrySize, out var count))
			{
				return RtssWrite.BadLayout;
			}
			string[] array = new string[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = ReadZ(p + arrOff + (long)i * (long)entrySize + 256, 256);
			}
			List<RtssApp> list = new List<RtssApp>();
			if (TryGetAppArray(p, capacity, out var arrOff2, out var entrySize2, out var count2))
			{
				for (int j = 0; j < count2; j++)
				{
					byte* ptr = p + arrOff2 + (long)j * (long)entrySize2;
					int num2 = (int)Read32(ptr, 0L);
					if (num2 != 0)
					{
						uint num3 = Read32(ptr, 268L);
						uint num4 = Read32(ptr, 272L);
						uint num5 = Read32(ptr, 276L);
						uint num6 = num4 - num3;
						double? fps = ((num3 != 0 && num6 != 0 && num6 < 60000 && Read32(ptr, 272L) == num4 && Read32(ptr, 268L) == num3) ? new double?(1000.0 * (double)num5 / (double)num6) : null);
						bool flag = num >= 131092 && entrySize2 >= 9232;
						list.Add(new RtssApp(num2, ReadZ(ptr + 4, 260), Read32(ptr, 264L), fps, Read32(ptr, 324L), (int)Read32(ptr, 316L), (int)Read32(ptr, 320L), (int)(flag ? Read32(ptr, 9224L) : 0), (int)(flag ? Read32(ptr, 9228L) : 0), num4));
					}
				}
			}
			info = new RtssInfo(num, count, array, list.ToArray());
			return RtssWrite.Ok;
		});
		return info;
	}

	private RtssWrite WithView(ViewAction act)
	{
		return WithViewStatic(_mapName, act);
	}

	private unsafe static RtssWrite WithViewStatic(string mapName, ViewAction act)
	{
		MemoryMappedFile memoryMappedFile;
		try
		{
			memoryMappedFile = MemoryMappedFile.OpenExisting(mapName, MemoryMappedFileRights.ReadWrite);
		}
		catch (FileNotFoundException)
		{
			return RtssWrite.NotRunning;
		}
		catch (Exception)
		{
			return RtssWrite.Failed;
		}
		using (memoryMappedFile)
		{
			MemoryMappedViewAccessor memoryMappedViewAccessor;
			try
			{
				memoryMappedViewAccessor = memoryMappedFile.CreateViewAccessor(0L, 0L, MemoryMappedFileAccess.ReadWrite);
			}
			catch (Exception)
			{
				return RtssWrite.Failed;
			}
			using (memoryMappedViewAccessor)
			{
				byte* pointer = null;
				SafeMemoryMappedViewHandle safeMemoryMappedViewHandle = memoryMappedViewAccessor.SafeMemoryMappedViewHandle;
				safeMemoryMappedViewHandle.AcquirePointer(ref pointer);
				try
				{
					pointer += memoryMappedViewAccessor.PointerOffset;
					long capacity = memoryMappedViewAccessor.Capacity;
					if (capacity < 40)
					{
						return RtssWrite.BadLayout;
					}
					if (Read32(pointer, 0L) != 1381258067)
					{
						return RtssWrite.NotReady;
					}
					if (Read32(pointer, 4L) < 131072)
					{
						return RtssWrite.TooOld;
					}
					return act(pointer, capacity);
				}
				finally
				{
					safeMemoryMappedViewHandle.ReleasePointer();
				}
			}
		}
	}

	private unsafe static bool TryGetOsdArray(byte* p, long capacity, uint version, out long arrOff, out int entrySize, out int count)
	{
		arrOff = Read32(p, 24L);
		entrySize = (int)Read32(p, 20L);
		count = (int)Read32(p, 28L);
		int num = count;
		if (num > 1 && num <= 64 && entrySize >= NeededEntrySize(version) && arrOff >= 40)
		{
			return arrOff + (long)count * (long)entrySize <= capacity;
		}
		return false;
	}

	private unsafe static bool TryGetAppArray(byte* p, long capacity, out long arrOff, out int entrySize, out int count)
	{
		arrOff = Read32(p, 12L);
		entrySize = (int)Read32(p, 8L);
		count = (int)Read32(p, 16L);
		int num = count;
		if (num > 0 && num <= 4096 && entrySize >= 600 && arrOff >= 40)
		{
			return arrOff + (long)count * (long)entrySize <= capacity;
		}
		return false;
	}

	private unsafe int FindSlot(byte* p, long arrOff, int entrySize, int count, bool claim)
	{
		for (int i = 1; i < count; i++)
		{
			if (OwnerIs(p + arrOff + (long)i * (long)entrySize, _owner))
			{
				return i;
			}
		}
		if (!claim)
		{
			return -1;
		}
		for (int j = 1; j < count; j++)
		{
			byte* ptr = p + arrOff + (long)j * (long)entrySize;
			if (ptr[256] == 0)
			{
				WriteZ(ptr + 256, 256, _owner);
				return j;
			}
		}
		return -1;
	}

	private unsafe bool Lock(byte* p, uint version)
	{
		if (version < 131086)
		{
			return false;
		}
		ref int location = ref *(int*)(p + 36);
		if ((Interlocked.Or(ref location, 1) & 1) == 0)
		{
			return true;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		SpinWait spinWait = default(SpinWait);
		while (stopwatch.ElapsedMilliseconds < 100)
		{
			spinWait.SpinOnce(-1);
			if ((Interlocked.Or(ref location, 1) & 1) == 0)
			{
				return true;
			}
		}
		ForcedLocks++;
		return true;
	}

	private unsafe static void Unlock(byte* p)
	{
		Interlocked.Exchange(ref *(int*)(p + 36), 0);
	}

	private unsafe static bool OwnerIs(byte* entry, string owner)
	{
		byte* ptr = entry + 256;
		for (int i = 0; i < owner.Length; i++)
		{
			if (ptr[i] != (byte)owner[i])
			{
				return false;
			}
		}
		return ptr[owner.Length] == 0;
	}

	internal unsafe static uint Read32(byte* p, long off)
	{
		return *(uint*)(p + off);
	}

	private unsafe static void WriteZ(byte* dst, int cap, string s)
	{
		int num = Math.Min(s.Length, cap - 1);
		for (int i = 0; i < num; i++)
		{
			dst[i] = (byte)s[i];
		}
		dst[num] = 0;
	}

	private unsafe static string ReadZ(byte* src, int cap)
	{
		int i;
		for (i = 0; i < cap && src[i] != 0; i++)
		{
		}
		return Encoding.Latin1.GetString(src, i);
	}

	internal static bool IsAscii(string s, bool allowControl)
	{
		foreach (char c in s)
		{
			if (c == '\0' || c > '~')
			{
				return false;
			}
			if (c < ' ' && !allowControl)
			{
				return false;
			}
		}
		return true;
	}
}
