using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting.AuraDram;

internal sealed class AuraDramNativeSession
{
	[CompilerGenerated]
	private Func<IAuraApi> _003Ccreate_003EP;

	[CompilerGenerated]
	private Func<bool> _003Callowed_003EP;

	[CompilerGenerated]
	private Action<string> _003Cstage_003EP;

	private IAuraApi? _api;

	private IAuraDevice[] _devices;

	private IAuraLight[][] _lights;

	private long[] _ids;

	private long[][] _lightIds;

	private Rgb8[][]? _shadow;

	private bool _attempted;

	private bool _acquireAttempted;

	private bool _closed;

	private bool _failed;

	private bool _opened;

	internal bool Released { get; private set; }

	internal string Stage { get; private set; }

	public AuraDramNativeSession(Func<IAuraApi> create, Func<bool> allowed, Action<string> stage)
	{
		_003Ccreate_003EP = create;
		_003Callowed_003EP = allowed;
		_003Cstage_003EP = stage;
		_devices = Array.Empty<IAuraDevice>();
		_lights = Array.Empty<IAuraLight[]>();
		_ids = Array.Empty<long>();
		_lightIds = Array.Empty<long[]>();
		Stage = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk();
	}

	private T Call<T>(string name, Func<T> action)
	{
		if (!_003Callowed_003EP())
		{
			throw new OperationCanceledException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAS());
		}
		Stage = name;
		_003Cstage_003EP(name);
		T result = action();
		if (!_003Callowed_003EP())
		{
			throw new OperationCanceledException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAs());
		}
		return result;
	}

	internal AuraDramInfo[] Open()
	{
		if (_attempted || _closed)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAT());
		}
		_attempted = true;
		Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMm(), delegate
		{
			_api = _003Ccreate_003EP();
			return true;
		});
		_acquireAttempted = true;
		Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAt(), delegate
		{
			_api.Acquire();
			return true;
		});
		IReadOnlyList<IAuraDevice> readOnlyList = Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAU(), _api.EnumerateAll);
		if (readOnlyList.Count == 0)
		{
			Stage = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAo();
			_003Cstage_003EP(Stage);
		}
		int count = readOnlyList.Count;
		if (count < 1 || count > 32)
		{
			throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAu() + readOnlyList.Count);
		}
		List<IAuraDevice> list = new List<IAuraDevice>();
		foreach (IAuraDevice d in readOnlyList)
		{
			uint num = Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAV(), () => d.Type);
			AuraDramTopology.Group(num);
			if (Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAv(), () => d.Lights).Count != 0 || num == 458752)
			{
				list.Add(d);
			}
		}
		_devices = list.OrderBy<IAuraDevice, string>((IAuraDevice auraDevice) => Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eah(), () => auraDevice.Name), StringComparer.Ordinal).ToArray();
		_lights = new IAuraLight[_devices.Length][];
		_ids = new long[_devices.Length];
		_lightIds = new long[_devices.Length][];
		HashSet<long> hashSet = new HashSet<long>();
		HashSet<long> hashSet2 = new HashSet<long>();
		AuraDramInfo[] array = new AuraDramInfo[_devices.Length];
		Dictionary<RgbGroup, int> dictionary = new Dictionary<RgbGroup, int>();
		for (int i = 0; i < _devices.Length; i++)
		{
			IAuraDevice d2 = _devices[i];
			_ids[i] = Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAW(), () => d2.Identity);
			if (_ids[i] == 0L || !hashSet.Add(_ids[i]))
			{
				throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAw());
			}
			uint type = Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAV(), () => d2.Type);
			string name = Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAX(), () => d2.Name);
			RgbGroup rgbGroup = AuraDramTopology.Group(type);
			_lights[i] = Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAv(), () => d2.Lights).ToArray();
			uint num2 = Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAx(), () => d2.Width);
			uint num3 = Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAY(), () => d2.Height);
			if (num2 > 2048 || num3 > 2048)
			{
				throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAy());
			}
			_lightIds[i] = new long[_lights[i].Length];
			int led;
			for (led = 0; led < _lights[i].Length; led++)
			{
				_lightIds[i][led] = Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAZ(), () => _lights[i][led].Identity);
				if (_lightIds[i][led] == 0L || !hashSet2.Add(_lightIds[i][led]))
				{
					throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAz());
				}
			}
			int valueOrDefault = dictionary.GetValueOrDefault(rgbGroup);
			dictionary[rgbGroup] = valueOrDefault + 1;
			array[i] = new AuraDramInfo(RgbWireNames.Group(rgbGroup) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaA() + valueOrDefault, name, _lights[i].Length, type);
		}
		if (!array.Any((AuraDramInfo auraDramInfo) => auraDramInfo.Type == 458752))
		{
			Stage = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAo();
			_003Cstage_003EP(Stage);
		}
		AuraDramTopology.Validate(array);
		_opened = true;
		return array;
	}

	internal void Write(Rgb8[][] frames, long sequence)
	{
		if (_closed || _failed || !_opened || frames.Length != _devices.Length || frames.Where((Rgb8[] f, int i) => f == null || f.Length != _lights[i].Length).Any())
		{
			throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaa());
		}
		try
		{
			for (int j = 0; j < _devices.Length; j++)
			{
				IAuraDevice d = _devices[j];
				if (Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaB(), () => d.Identity) != _ids[j])
				{
					throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eab());
				}
				IReadOnlyList<IAuraLight> lights = Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaC(), () => d.Lights);
				if (lights.Count != _lights[j].Length)
				{
					throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eac());
				}
				int led;
				for (led = 0; led < _lights[j].Length; led++)
				{
					if (Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaD(), () => lights[led].Identity) != _lightIds[j][led])
					{
						throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ead());
					}
				}
			}
			bool[] array = new bool[_devices.Length];
			for (int k = 0; k < _devices.Length; k++)
			{
				bool flag = false;
				for (int l = 0; l < _lights[k].Length; l++)
				{
					Rgb8 c = frames[k][l];
					Rgb8[][] shadow = _shadow;
					Rgb8? rgb = ((shadow != null) ? new Rgb8?(shadow[k][l]) : null);
					for (int m = 0; m < 3; m++)
					{
						byte value = Channel(c, m);
						if (!rgb.HasValue || Channel(rgb.Value, m) != value)
						{
							int captured = k;
							int pixel = l;
							int component = m;
							Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaE() + sequence + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eae() + k + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaF() + l + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaf() + m, delegate
							{
								_lights[captured][pixel].SetChannel(component, value);
								return true;
							});
							flag = true;
						}
					}
				}
				array[k] = flag;
			}
			for (int n = 0; n < _devices.Length; n++)
			{
				if (array[n])
				{
					int captured2 = n;
					Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaG() + sequence + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eae() + n, delegate
					{
						_devices[captured2].Apply();
						return true;
					});
				}
			}
			_shadow = frames.Select((Rgb8[] f) => f.ToArray()).ToArray();
		}
		catch
		{
			_failed = true;
			throw;
		}
	}

	private static byte Channel(Rgb8 c, int channel)
	{
		return channel switch
		{
			1 => c.G, 
			0 => c.R, 
			_ => c.B, 
		};
	}

	internal Exception? Close()
	{
		if (_closed)
		{
			if (!Released)
			{
				return new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eag());
			}
			return null;
		}
		_closed = true;
		Exception ex = null;
		try
		{
			Stage = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaH();
			try
			{
				_003Cstage_003EP(Stage);
			}
			catch
			{
			}
			if (_acquireAttempted)
			{
				_api.Release();
			}
			Released = true;
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		finally
		{
			try
			{
				_api?.Dispose();
			}
			catch (Exception ex3)
			{
				Released = false;
				if (ex == null)
				{
					ex = ex3;
				}
			}
			_api = null;
			_shadow = null;
		}
		return ex;
	}
}
