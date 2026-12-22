using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace ONYX.App.Services;

// Start Menu + Desktop shortcuts for this ONYX folder, created by the app
// itself on startup. Keeps existing shortcuts in shape even when ONYX is
// launched directly. Per-user, no elevation. Identity guard: an existing
// ONYX.lnk that points at a different install is never overwritten.
internal static class AppShortcuts
{
	private static long _lastTry;

	public static void Ensure()
	{
		try
		{
			// never at every heartbeat - once an hour is plenty
			long now = Environment.TickCount64;
			if (now - _lastTry < 3600_000L)
			{
				return;
			}
			_lastTry = now;

			string exe = Environment.ProcessPath ?? "";
			if (exe.Length == 0 || !File.Exists(exe))
			{
				return;
			}
			string dir = Path.GetDirectoryName(exe) ?? "";
			string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
			string programs = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
			foreach (string folder in new string[2] { desktop, programs })
			{
				if (folder.Length == 0)
				{
					continue;
				}
				string lnk = Path.Combine(folder, "ONYX.lnk");
				try
				{
					object ws = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
					object shortcut = ws.GetType().InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, ws, new object[1] { lnk });
					string current = shortcut.GetType().InvokeMember("TargetPath", BindingFlags.GetProperty, null, shortcut, null) as string ?? "";
					if (current.Length > 0 && !string.Equals(Path.GetFullPath(current), Path.GetFullPath(exe), StringComparison.OrdinalIgnoreCase))
					{
						// belongs to another ONYX install - leave it alone
						continue;
					}
					shortcut.GetType().InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[1] { exe });
					shortcut.GetType().InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[1] { dir });
					shortcut.GetType().InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[1] { exe + ",0" });
					shortcut.GetType().InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[1] { "ONYX" });
					shortcut.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
					Marshal.FinalReleaseComObject(shortcut);
					Marshal.FinalReleaseComObject(ws);
				}
				catch (Exception ex)
				{
					LogService.Warn("shortcuts: " + lnk + " " + ex.GetType().Name + " " + ex.Message);
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Warn("shortcuts: ensure failed " + ex.GetType().Name + " " + ex.Message);
		}
	}
}
