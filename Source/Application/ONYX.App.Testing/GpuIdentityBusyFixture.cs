using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal sealed class GpuIdentityBusyFixture : IDisposable
{
	internal sealed class Progress : IProgress<string>
	{
		internal List<string> Lines { get; } = new List<string>();


		public void Report(string value)
		{
			Lines.Add(value);
		}
	}

	private static int _active;

	private readonly Lazy<GpuInfo.Identity> _cache;

	private readonly FieldInfo _value;

	private readonly FieldInfo _warnStamp;

	private readonly GpuInfo.Identity _saved;

	private readonly long _savedWarn;

	private bool _disposed;

	internal static GpuInfo.Identity Known => new GpuInfo.Identity(GpuVendor.Nvidia, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsy(), 1, GpuInfo.IdentityState.Known, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsZ(), VendorDriverListed: true);

	internal static GpuInfo.Identity Pending => Known with
	{
		State = GpuInfo.IdentityState.Pending
	};

	internal GpuIdentityBusyFixture(GpuInfo.Identity identity)
	{
		if (!Environment.GetCommandLineArgs().Contains<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDY(), StringComparer.Ordinal))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsz());
		}
		if (Interlocked.CompareExchange(ref _active, 1, 0) != 0)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTA());
		}
		try
		{
			FieldInfo fieldInfo = typeof(GpuInfo).GetFields(BindingFlags.Static | BindingFlags.NonPublic).Single((FieldInfo f) => f.FieldType == typeof(Lazy<GpuInfo.Identity>));
			_cache = (Lazy<GpuInfo.Identity>)fieldInfo.GetValue(null);
			_saved = _cache.Value;
			_value = typeof(Lazy<GpuInfo.Identity>).GetFields(BindingFlags.Instance | BindingFlags.NonPublic).Single((FieldInfo f) => f.FieldType == typeof(GpuInfo.Identity));
			FieldInfo[] fields = typeof(GpuIdentityWatch).GetFields(BindingFlags.Static | BindingFlags.NonPublic);
			if (fields.Single((FieldInfo f) => f.FieldType == typeof(Action<long>)).GetValue(null) != null || (object)GpuIdentityWatch.View != null)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTa());
			}
			_warnStamp = fields.Single((FieldInfo f) => f.FieldType == typeof(long) && !f.IsInitOnly && !f.IsLiteral);
			_savedWarn = (long)_warnStamp.GetValue(null);
			_value.SetValue(_cache, identity);
			if (GpuInfo.CurrentIdentity != identity)
			{
				_value.SetValue(_cache, _saved);
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTB());
			}
		}
		catch
		{
			Interlocked.Exchange(ref _active, 0);
			throw;
		}
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		try
		{
			_value.SetValue(_cache, _saved);
			_warnStamp.SetValue(null, _savedWarn);
			if (GpuInfo.CurrentIdentity != _saved || (long)_warnStamp.GetValue(null) != _savedWarn)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTb());
			}
		}
		finally
		{
			Interlocked.Exchange(ref _active, 0);
		}
	}
}
