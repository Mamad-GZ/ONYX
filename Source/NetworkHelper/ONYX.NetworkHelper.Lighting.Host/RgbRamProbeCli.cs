using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public static class RgbRamProbeCli
{
	public static int Run(TextWriter con)
	{
		StringBuilder sb = new StringBuilder();
		Say("onyx rgb ram probe (read-only) " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
		if (!IsElevated())
		{
			Say("refused: run from an administrator terminal");
			return 2;
		}
		SmbiosInfo smbiosInfo = SmbiosReader.Read();
		Say("board: " + smbiosInfo.BoardManufacturer + " / " + smbiosInfo.BoardProduct);
		int result;
		foreach (SmbiosMemory item in smbiosInfo.Memory)
		{
			string[] array = new string[10] { "dimm: ", item.Locator, " | ", item.Manufacturer, " | ", item.PartNumber, " | type ", null, null, null };
			result = item.MemoryType;
			array[7] = result.ToString();
			array[8] = " | ff 0x";
			result = item.FormFactor;
			array[9] = result.ToString("X2");
			Say(string.Concat(array));
		}
		RgbConflictSnapshot rgbConflictSnapshot = new RgbConflictSourceWin32().Snapshot();
		IReadOnlyList<string> present = RgbConflictTable.PresentFrom(rgbConflictSnapshot.Processes, rgbConflictSnapshot.RunningServices, rgbConflictSnapshot.OpenRgbPort);
		if (present.Count > 0)
		{
			IEnumerable<string> values = from s in RgbConflictTable.Sources
				where present.Contains(s.Id)
				select s.BannerName;
			Say("refused: close these RGB programs first: " + string.Join(", ", values));
			return 3;
		}
		SmbusProbePlan smbusProbePlan = RgbRamProbePlanner.Plan(smbiosInfo);
		Say("plan: ddr5=" + smbusProbePlan.Ddr5 + " addresses=" + string.Join(",", smbusProbePlan.Targets.Select((SmbusProbeTarget t) => t.Addr.ToString("X2"))));
		foreach (string note in smbusProbePlan.Notes)
		{
			Say("note: " + note);
		}
		using (PawnIoSmbusBackend pawnIoSmbusBackend = PawnIoSmbusBackend.CreateReadOnlyProbe(new PawnIoDeviceWin32(), PawnIoSmbusBackend.EmbeddedModule, smbusProbePlan))
		{
			SmbusOpenResult smbusOpenResult = pawnIoSmbusBackend.Open();
			Say("smbus: " + smbusOpenResult.Status.ToString() + " " + smbusOpenResult.Detail);
			if (smbusOpenResult.Status != SmbusOpenStatus.Ok)
			{
				Save(sb, con);
				result = 4;
			}
			else if (pawnIoSmbusBackend.IsPiix4)
			{
				Say("refused: AMD (PIIX4) is not supported by the probe yet");
				Save(sb, con);
				result = 5;
			}
			else
			{
				using SmbusMutexWin32 mutex = new SmbusMutexWin32();
				using SmbusTimerScopeWin32 smbusTimerScopeWin = new SmbusTimerScopeWin32();
				smbusTimerScopeWin.Want(on: true);
				List<string> list = RgbRamProbeRunner.Run(pawnIoSmbusBackend, mutex, smbusProbePlan, (int ms) =>
				{
					Thread.Sleep(ms);
				}, out var transactions);
				smbusTimerScopeWin.Want(on: false);
				foreach (string item2 in list)
				{
					Say(item2);
				}
				Say("transactions: " + transactions + " reads, 0 writes");
				Save(sb, con);
				result = 0;
			}
		}
		return result;
		void Say(string s)
		{
			con.WriteLine(s);
			sb.AppendLine(s);
		}
	}

	private static bool IsElevated()
	{
		try
		{
			using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
			return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}

	private static void Save(StringBuilder sb, TextWriter con)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "onyx-ram-probe-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + ".txt");
			using FileStream fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.None);
			byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(sb.ToString());
			fileStream.Write(bytes, 0, bytes.Length);
			con.WriteLine("saved: " + text);
		}
		catch (Exception ex)
		{
			con.WriteLine("save failed: " + ex.GetType().Name + " (copy the text above)");
		}
	}
}
