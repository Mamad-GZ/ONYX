using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class LocalRouteRecovery
{
	private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);

	private readonly Func<string?> _read;

	private readonly Func<long> _clock;

	private long? _lastCheck;

	private string? _previous;

	internal LocalRouteRecovery(Func<string?> read, Func<long>? clock = null)
	{
		_read = read;
		_clock = clock ?? ((Func<long>)(() => Environment.TickCount64));
	}

	internal async Task<bool> CheckAsync(bool failing)
	{
		bool flag = !failing;
		if (!flag)
		{
			flag = !(await _gate.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false));
		}
		if (flag)
		{
			return false;
		}
		try
		{
			long num = _clock();
			long? lastCheck = _lastCheck;
			if (lastCheck.HasValue)
			{
				long valueOrDefault = lastCheck.GetValueOrDefault();
				if (num - valueOrDefault < 30000)
				{
					return false;
				}
			}
			_lastCheck = num;
			string text;
			try
			{
				text = await Task.Run(_read).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
				return false;
			}
			if (text == null || text == _previous)
			{
				return false;
			}
			_previous = text;
			return true;
		}
		finally
		{
			_gate.Release();
		}
	}

	internal static string? ReadFingerprint()
	{
		try
		{
			string[] collection = ServerRouteService.LocalProxyRoutes(IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners());
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpW());
			using RegistryKey registryKey2 = registryKey?.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epw());
			List<string> list = new List<string>(collection);
			string[] array = new string[5]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epx(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpY(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epy(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpZ()
			};
			foreach (string text in array)
			{
				list.Add(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + registryKey?.GetValue(text));
			}
			foreach (string item in (registryKey2?.GetValueNames() ?? Array.Empty<string>()).OrderBy<string, string>((string n) => n, StringComparer.Ordinal))
			{
				if (registryKey2?.GetValue(item) is byte[] inArray)
				{
					list.Add(item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + Convert.ToBase64String(inArray));
				}
			}
			return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ(), list))));
		}
		catch
		{
			return null;
		}
	}
}
