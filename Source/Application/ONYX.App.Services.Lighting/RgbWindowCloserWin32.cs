using System;
using System.Collections.Generic;
using System.Diagnostics;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class RgbWindowCloserWin32 : IRgbWindowCloser
{
	private readonly int _session;

	public RgbWindowCloserWin32()
	{
		RgbHardwareGuard.OnConstruct(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQp());
		_session = Process.GetCurrentProcess().SessionId;
	}

	public int RequestClose(IReadOnlyList<string> imageNames)
	{
		int num = 0;
		foreach (Process item in Mine(imageNames))
		{
			using (item)
			{
				num++;
				try
				{
					item.CloseMainWindow();
				}
				catch
				{
				}
			}
		}
		return num;
	}

	public bool AnyAlive(IReadOnlyList<string> imageNames)
	{
		bool result = false;
		foreach (Process item in Mine(imageNames))
		{
			using (item)
			{
				result = true;
			}
		}
		return result;
	}

	public bool AnyRunningAnySession(IReadOnlyList<string> imageNames)
	{
		foreach (string imageName in imageNames)
		{
			try
			{
				Process[] processesByName = Process.GetProcessesByName(imageName);
				bool flag = processesByName.Length != 0;
				Process[] array = processesByName;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Dispose();
				}
				if (flag)
				{
					return true;
				}
			}
			catch
			{
				return true;
			}
		}
		return false;
	}

	private IEnumerable<Process> Mine(IReadOnlyList<string> imageNames)
	{
		foreach (string name in imageNames)
		{
			Process[] processesByName;
			try
			{
				processesByName = Process.GetProcessesByName(name);
			}
			catch
			{
				continue;
			}
			Process[] array = processesByName;
			Process[] array2 = array;
			foreach (Process process in array2)
			{
				bool flag;
				try
				{
					flag = process.SessionId == _session && string.Equals(process.ProcessName, name, StringComparison.OrdinalIgnoreCase);
				}
				catch
				{
					flag = false;
				}
				if (flag)
				{
					yield return process;
				}
				else
				{
					process.Dispose();
				}
			}
		}
	}
}
