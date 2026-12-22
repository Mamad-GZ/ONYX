using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting.AuraDram;

internal sealed class AuraComApi : IAuraApi, IDisposable
{
	private sealed class Device : IAuraDevice
	{
		[CompilerGenerated]
		private AuraComApi _003Cowner_003EP;

		[CompilerGenerated]
		private IAuraSyncDevice _003Cdevice_003EP;

		private IAuraRgbLightCollection? _collection;

		private IReadOnlyList<IAuraLight>? _lights;

		public long Identity => Id(_003Cdevice_003EP);

		public string Name => _003Cdevice_003EP.Name;

		public uint Type => _003Cdevice_003EP.Type;

		public uint Width => _003Cdevice_003EP.Width;

		public uint Height => _003Cdevice_003EP.Height;

		public IReadOnlyList<IAuraLight> Lights
		{
			get
			{
				IAuraRgbLightCollection auraRgbLightCollection = _collection ?? (_collection = _003Cowner_003EP.Keep(_003Cdevice_003EP.Lights));
				int count = auraRgbLightCollection.Count;
				if (count < 0 || count > 1024)
				{
					throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJY());
				}
				if (_lights != null)
				{
					if (_lights.Count != count)
					{
						throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJy());
					}
					return _lights;
				}
				List<IAuraLight> list = new List<IAuraLight>();
				for (int i = 0; i < count; i++)
				{
					list.Add(new Light(_003Cowner_003EP.Keep(auraRgbLightCollection[i])));
				}
				return _lights = list;
			}
		}

		public Device(AuraComApi owner, IAuraSyncDevice device)
		{
			_003Cowner_003EP = owner;
			_003Cdevice_003EP = device;
		}

		public void Apply()
		{
			_003Cdevice_003EP.Apply();
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int GetClassObject(ref Guid clsid, ref Guid iid, out nint result);

	[ComImport]
	[Guid("00000001-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IClassFactory
	{
		void CreateInstance(nint outer, ref Guid iid, [MarshalAs(UnmanagedType.Interface)] out object result);

		void LockServer([MarshalAs(UnmanagedType.Bool)] bool locked);
	}

	private sealed class Light : IAuraLight
	{
		[CompilerGenerated]
		private IAuraRgbLight _003Clight_003EP;

		public long Identity => Id(_003Clight_003EP);

		public Light(IAuraRgbLight light)
		{
			_003Clight_003EP = light;
		}

		public void SetChannel(int channel, byte value)
		{
			switch (channel)
			{
			case 0:
				_003Clight_003EP.Red = value;
				break;
			case 1:
				_003Clight_003EP.Green = value;
				break;
			case 2:
				_003Clight_003EP.Blue = value;
				break;
			default:
				throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGx());
			}
		}
	}

	[ComImport]
	[Guid("EE69DBAE-33FF-4E45-B378-01797A59852D")]
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	internal interface IAuraSdk2
	{
		[DispId(1)]
		IAuraSyncDeviceCollection Enumerate(uint type);

		[DispId(2)]
		void SwitchMode();

		[DispId(3)]
		void ReleaseControl(uint reserved);
	}

	[ComImport]
	[Guid("87FC56AB-99CA-4FD3-B561-2EEDD719DA57")]
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	internal interface IAuraSyncDeviceCollection
	{
		[DispId(2)]
		int Count { get; }

		[DispId(0)]
		IAuraSyncDevice this[int index] { get; }
	}

	[ComImport]
	[Guid("6A30D789-F5DA-4F26-BF09-6DFB9DEDF91E")]
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	internal interface IAuraSyncDevice
	{
		[DispId(7)]
		IAuraRgbLightCollection Lights { get; }

		[DispId(8)]
		uint Type { get; }

		[DispId(9)]
		string Name
		{
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		[DispId(13)]
		uint Width { get; }

		[DispId(14)]
		uint Height { get; }

		[DispId(1)]
		void Apply();
	}

	[ComImport]
	[Guid("003065BC-B562-454E-ADCB-A9B70042D486")]
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	internal interface IAuraRgbLightCollection
	{
		[DispId(2)]
		int Count { get; }

		[DispId(0)]
		IAuraRgbLight this[int index] { get; }
	}

	[ComImport]
	[Guid("9AF6260E-4311-417D-B3EF-B85A34CF3244")]
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	internal interface IAuraRgbLight
	{
		[DispId(1)]
		byte Red { get; set; }

		[DispId(2)]
		byte Green { get; set; }

		[DispId(3)]
		byte Blue { get; set; }
	}

	internal static readonly Guid ClassId = new Guid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrN());

	private IAuraSdk2? _sdk;

	private nint _module;

	private FileStream? _pin;

	private readonly List<object> _references = new List<object>();

	private readonly HashSet<object> _seen = new HashSet<object>(ReferenceEqualityComparer.Instance);

	internal static bool TestGuard;

	internal AuraComApi()
		: this(AuraSdkImage.Resolve())
	{
	}

	internal AuraComApi(object nativeFixture)
	{
		if (!Marshal.IsComObject(nativeFixture))
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrI());
		}
		Keep(nativeFixture);
		_sdk = (IAuraSdk2)nativeFixture;
	}

	internal AuraComApi(string path)
	{
		RgbHardwareGuard.OnConstruct(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gri());
		if (TestGuard)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrJ());
		}
		if (Thread.CurrentThread.GetApartmentState() != ApartmentState.MTA)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grj());
		}
		try
		{
			_pin = AuraSdkImage.Pin(path);
			_module = LoadLibraryEx(path, IntPtr.Zero, 4352u);
			if (_module == IntPtr.Zero)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrK());
			}
			nint procAddress = GetProcAddress(_module, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grk());
			if (procAddress == IntPtr.Zero)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrL());
			}
			GetClassObject delegateForFunctionPointer = Marshal.GetDelegateForFunctionPointer<GetClassObject>(procAddress);
			Guid clsid = ClassId;
			Guid iid = typeof(IClassFactory).GUID;
			Marshal.ThrowExceptionForHR(delegateForFunctionPointer(ref clsid, ref iid, out var result));
			object objectForIUnknown;
			try
			{
				objectForIUnknown = Marshal.GetObjectForIUnknown(result);
			}
			finally
			{
				Marshal.Release(result);
			}
			try
			{
				Guid iid2 = typeof(IAuraSdk2).GUID;
				((IClassFactory)objectForIUnknown).CreateInstance(IntPtr.Zero, ref iid2, out var result2);
				Keep(result2);
				_sdk = (IAuraSdk2)result2;
			}
			finally
			{
				Marshal.FinalReleaseComObject(objectForIUnknown);
			}
		}
		catch (Exception ex)
		{
			try
			{
				Dispose();
			}
			catch (Exception ex2)
			{
				throw new AggregateException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grl(), ex, ex2);
			}
			throw;
		}
	}

	private T Keep<T>(T value) where T : class
	{
		if (_seen.Add(value))
		{
			_references.Add(value);
		}
		return value;
	}

	private static long Id(object value)
	{
		nint iUnknownForObject = Marshal.GetIUnknownForObject(value);
		try
		{
			nint num = iUnknownForObject;
			return ((IntPtr)num).ToInt64();
		}
		finally
		{
			Marshal.Release(iUnknownForObject);
		}
	}

	public void Acquire()
	{
		_sdk.SwitchMode();
	}

	public IReadOnlyList<IAuraDevice> EnumerateDram()
	{
		return Enumerate(458752u);
	}

	public IReadOnlyList<IAuraDevice> EnumerateAll()
	{
		return Enumerate(0u);
	}

	private IReadOnlyList<IAuraDevice> Enumerate(uint type)
	{
		IAuraSyncDeviceCollection auraSyncDeviceCollection = Keep(_sdk.Enumerate(type));
		int count = auraSyncDeviceCollection.Count;
		if (count < 0 || count > 32)
		{
			throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrM());
		}
		List<IAuraDevice> list = new List<IAuraDevice>();
		for (int i = 0; i < count; i++)
		{
			list.Add(new Device(this, Keep(auraSyncDeviceCollection[i])));
		}
		return list;
	}

	public void Release()
	{
		_sdk.ReleaseControl(0u);
	}

	public void Dispose()
	{
		List<Exception> list = new List<Exception>();
		for (int num = _references.Count - 1; num >= 0; num--)
		{
			try
			{
				if (Marshal.IsComObject(_references[num]))
				{
					Marshal.FinalReleaseComObject(_references[num]);
				}
			}
			catch (Exception item)
			{
				list.Add(item);
			}
		}
		_references.Clear();
		_seen.Clear();
		_sdk = null;
		_module = IntPtr.Zero;
		_pin?.Dispose();
		_pin = null;
		if (list.Count != 0)
		{
			throw new AggregateException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grm(), list);
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint LoadLibraryEx(string path, nint reserved, uint flags);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern nint GetProcAddress(nint module, string name);
}
