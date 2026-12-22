using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class TlLcdDiscovery : IReadOnlyList<TlLcdEndpoint>, IEnumerable<TlLcdEndpoint>, IEnumerable, IReadOnlyCollection<TlLcdEndpoint>
{
	public const int MaxTargets = 36;

	private readonly TlLcdEndpoint[] _items;

	public string? Error { get; }

	public int Count => _items.Length;

	public TlLcdEndpoint this[int index] => _items[index];

	private TlLcdDiscovery(IEnumerable<TlLcdEndpoint> items, string? error)
	{
		_items = items.ToArray();
		Error = error;
	}

	public IEnumerator<TlLcdEndpoint> GetEnumerator()
	{
		return ((IEnumerable<TlLcdEndpoint>)_items).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public static TlLcdDiscovery Combine(Func<IReadOnlyList<TlLcdEndpoint>> wired, Func<IReadOnlyList<TlLcdEndpoint>> wireless, Action<string, string>? report = null)
	{
		List<TlLcdEndpoint> list = new List<TlLcdEndpoint>();
		List<string> list2 = new List<string>();
		(Func<IReadOnlyList<TlLcdEndpoint>>, string)[] array = new(Func<IReadOnlyList<TlLcdEndpoint>>, string)[2]
		{
			(wired, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PY()),
			(wireless, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Py())
		};
		for (int i = 0; i < array.Length; i++)
		{
			(Func<IReadOnlyList<TlLcdEndpoint>>, string) tuple = array[i];
			try
			{
				TlLcdEndpoint[] collection = tuple.Item1().Take(37).ToArray();
				list.AddRange(collection);
			}
			catch (Exception ex)
			{
				list2.Add(tuple.Item2);
				try
				{
					report?.Invoke(tuple.Item2, ex.GetType().Name);
				}
				catch
				{
				}
			}
		}
		return new TlLcdDiscovery(list, (list2.Count == 0) ? null : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ(), list2));
	}
}
