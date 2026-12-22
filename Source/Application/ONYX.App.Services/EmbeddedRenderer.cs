using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class EmbeddedRenderer
{
	internal readonly record struct Owner(int Pid, string Exe)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftz());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lz());
			builder.Append(Pid.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUA());
			builder.Append((object?)Exe);
			return true;
		}
	}

	private delegate bool WindowCallback(nint window, nint data);

	internal static string? Choose(IReadOnlyList<Owner> embedded, IReadOnlyList<Owner> running)
	{
		string[] array = (from p in embedded.Where(delegate(Owner p)
			{
				Owner owner4 = p;
				if (owner4.Pid > 4)
				{
					owner4 = p;
					return IsRenderer(owner4.Exe);
				}
				return false;
			})
			where running.Count(delegate(Owner r)
			{
				string exe2 = r.Exe;
				Owner owner3 = p;
				return exe2.Equals(owner3.Exe, StringComparison.OrdinalIgnoreCase);
			}) == 1 && running.Any(delegate(Owner r)
			{
				int pid = r.Pid;
				Owner owner2 = p;
				if (pid == owner2.Pid)
				{
					string exe = r.Exe;
					owner2 = p;
					return exe.Equals(owner2.Exe, StringComparison.OrdinalIgnoreCase);
				}
				return false;
			})
			select p).Select(delegate(Owner p)
		{
			Owner owner = p;
			return owner.Exe;
		}).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToArray();
		if (array.Length != 1)
		{
			return null;
		}
		return array[0];
	}

	private static bool IsRenderer(string exe)
	{
		if (!exe.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDR(), StringComparison.OrdinalIgnoreCase))
		{
			return exe.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtx(), StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static string? Find(IReadOnlySet<int> folderWindowOwners)
	{
		if (folderWindowOwners.Count == 0)
		{
			return null;
		}
		try
		{
			List<Owner> embedded = new List<Owner>();
			EnumWindows(delegate(nint window, nint _)
			{
				GetWindowThreadProcessId(window, out var pid);
				if (!folderWindowOwners.Contains((int)pid))
				{
					return true;
				}
				EnumChildWindows(window, delegate(nint child, nint num2)
				{
					GetWindowThreadProcessId(child, out var pid2);
					if (pid2 > 4 && pid2 != pid)
					{
						string fileName = Path.GetFileName(ProcessPath.Of((int)pid2));
						if (IsRenderer(fileName))
						{
							embedded.Add(new Owner((int)pid2, fileName));
						}
					}
					return true;
				}, IntPtr.Zero);
				return true;
			}, IntPtr.Zero);
			if (embedded.Count == 0)
			{
				return null;
			}
			List<Owner> list = new List<Owner>();
			foreach (string item in embedded.Select((Owner p) => p.Exe).Distinct<string>(StringComparer.OrdinalIgnoreCase))
			{
				Process[] processesByName = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(item));
				foreach (Process process in processesByName)
				{
					using (process)
					{
						list.Add(new Owner(process.Id, item));
					}
				}
			}
			return Choose(embedded, list);
		}
		catch
		{
			return null;
		}
	}

	[DllImport("user32.dll")]
	private static extern bool EnumWindows(WindowCallback callback, nint data);

	[DllImport("user32.dll")]
	private static extern bool EnumChildWindows(nint parent, WindowCallback callback, nint data);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint window, out uint pid);
}
