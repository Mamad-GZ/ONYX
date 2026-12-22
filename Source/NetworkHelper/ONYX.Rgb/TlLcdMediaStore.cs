using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ONYX.Rgb;

internal sealed class TlLcdMediaStore : IDisposable
{
	private readonly string _directory;

	private readonly HashSet<ITlLcdResource> _resources = new HashSet<ITlLcdResource>(ReferenceEqualityComparer.Instance);

	private FileStream? _owner;

	public long DiskBytes => _resources.Sum((ITlLcdResource r) => r.DiskBytes);

	public long MemoryBytes => _resources.Sum((ITlLcdResource r) => r.MemoryBytes);

	public TlLcdMediaStore(string? directory)
	{
		_directory = Path.GetFullPath(directory ?? Path.Combine(Path.GetTempPath(), "ONYX-TlLcd-" + Guid.NewGuid().ToString("N")));
	}

	public bool Fits(long disk = 0L, long memory = 0L)
	{
		if (DiskBytes + disk <= 2147483648u)
		{
			return MemoryBytes + memory <= 50331648;
		}
		return false;
	}

	public T Own<T>(T resource) where T : ITlLcdResource
	{
		_resources.Add(resource);
		return resource;
	}

	public TlLcdStage Create(int size, string type, long now)
	{
		EnsureDirectory();
		return Own(new TlLcdStage(Path.Combine(_directory, "onyx--tl-" + Guid.NewGuid().ToString("N") + ".stage"), size, type, now));
	}

	private void EnsureDirectory()
	{
		if (_owner != null)
		{
			return;
		}
		Directory.CreateDirectory(_directory);
		_owner = new FileStream(Path.Combine(_directory, "owner.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
		try
		{
			foreach (FileInfo item in new DirectoryInfo(_directory).EnumerateFiles("onyx--tl-*.stage"))
			{
				string name = item.Name;
				if (name.Length == 44 && name.AsSpan(6, 32).IndexOfAnyExcept("0123456789abcdef") < 0)
				{
					item.Delete();
				}
			}
		}
		catch
		{
			_owner.Dispose();
			_owner = null;
			throw;
		}
	}

	public void Prune(IEnumerable<ITlLcdResource> keep)
	{
		HashSet<object> retained = keep.ToHashSet(ReferenceEqualityComparer.Instance);
		ITlLcdResource[] array = (from r in _resources
			where !retained.Contains(r)
			orderby (!(r is TlLcdPackCursor)) ? 1 : 0
			select r).ToArray();
		foreach (ITlLcdResource tlLcdResource in array)
		{
			tlLcdResource.Dispose();
			_resources.Remove(tlLcdResource);
		}
	}

	public void Dispose()
	{
		Prune(Array.Empty<ITlLcdResource>());
		_owner?.Dispose();
		_owner = null;
	}
}
