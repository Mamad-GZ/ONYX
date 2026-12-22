using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public static class RgbRamDemoCli
{
	private sealed class ConsoleSink : IRgbLogSink
	{
		private readonly TextWriter _con;

		public ConsoleSink(TextWriter con)
		{
			_con = con;
		}

		public void Line(string text)
		{
			_con.WriteLine("  log: " + text);
		}
	}

	public static int Run(TextWriter con)
	{
		con.WriteLine("onyx rgb ram demo " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
		using (WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent())
		{
			if (!new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator))
			{
				con.WriteLine("refused: run from an administrator terminal");
				return 2;
			}
		}
		RgbLog.Sink = new ConsoleSink(con);
		SmbiosInfo smbios = SmbiosReader.Read();
		RgbConflictSnapshot rgbConflictSnapshot = new RgbConflictSourceWin32().Snapshot();
		IReadOnlyList<string> present = RgbConflictTable.PresentFrom(rgbConflictSnapshot.Processes, rgbConflictSnapshot.RunningServices, rgbConflictSnapshot.OpenRgbPort);
		if (present.Count > 0)
		{
			con.WriteLine("refused: close these RGB programs first: " + string.Join(", ", from s in RgbConflictTable.Sources
				where present.Contains(s.Id)
				select s.BannerName));
			return 3;
		}
		RgbPlatformFacts facts = new RgbPlatformFacts(smbios);
		SmbusDimmGen gen = SmbusDimm.FromSmbios(smbios);
		List<ISmbusFamily> list = RgbFamilyRegistry.Smbus.Where((ISmbusFamily f) => f.PreGate(facts, out string _)).ToList();
		con.WriteLine("gen=" + gen.ToString() + " families=" + string.Join(",", list.Select((ISmbusFamily f) => f.Family)));
		if (list.Count == 0)
		{
			con.WriteLine("refused: no supported RGB RAM on this system");
			return 6;
		}
		using PawnIoSmbusBackend pawnIoSmbusBackend = new PawnIoSmbusBackend(new PawnIoDeviceWin32(), PawnIoSmbusBackend.EmbeddedModule, gen);
		SmbusOpenResult smbusOpenResult = pawnIoSmbusBackend.Open();
		con.WriteLine("smbus: " + smbusOpenResult.Status.ToString() + " " + smbusOpenResult.Detail);
		if (smbusOpenResult.Status != SmbusOpenStatus.Ok)
		{
			return 4;
		}
		if (pawnIoSmbusBackend.IsPiix4)
		{
			con.WriteLine("refused: AMD (PIIX4) is not supported by the demo yet");
			return 5;
		}
		using SmbusMutexWin32 mutex = new SmbusMutexWin32();
		using SmbusTimerScopeWin32 smbusTimerScopeWin = new SmbusTimerScopeWin32();
		smbusTimerScopeWin.Want(on: true);
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(RgbPolicy.Animate);
		SystemRgbClock instance = SystemRgbClock.Instance;
		GuardedSmbus bus = new GuardedSmbus(pawnIoSmbusBackend, mutex, holdGate, instance, gen);
		RgbDriverContext ctx = new RgbDriverContext
		{
			Clock = instance,
			Host = RgbHostKind.Helper,
			Hold = holdGate
		};
		List<IRgbDevice> list2 = new List<IRgbDevice>();
		foreach (ISmbusFamily item3 in list)
		{
			list2.AddRange(item3.Detect(bus, facts, ctx));
		}
		foreach (IRgbDevice item4 in list2)
		{
			con.WriteLine("device: " + item4.FieldLine);
		}
		if (list2.Count == 0)
		{
			con.WriteLine("no drivable module found");
			return 7;
		}
		Rgb8[] array = new Rgb8[3]
		{
			new Rgb8(124, 77, byte.MaxValue),
			new Rgb8(0, 229, byte.MaxValue),
			new Rgb8(byte.MaxValue, 60, 172)
		};
		long num = 1L;
		Rgb8[] array2 = array;
		for (int num2 = 0; num2 < array2.Length; num2++)
		{
			Rgb8 element = array2[num2];
			con.WriteLine("colour #" + element.R.ToString("x2") + element.G.ToString("x2") + element.B.ToString("x2"));
			foreach (IRgbDevice item5 in list2)
			{
				int count = item5.Zones.Sum((RgbZone z) => z.LedCount);
				item5.Apply(new RgbOutput
				{
					Kind = RgbOutputKind.Frame,
					Frame = Enumerable.Repeat(element, count).ToArray(),
					Revision = num
				});
			}
			num++;
			Thread.Sleep(3000);
		}
		(string, Rgb8)[] array3 = new (string, Rgb8)[4]
		{
			("red", new Rgb8(byte.MaxValue, 0, 0)),
			("green", new Rgb8(0, byte.MaxValue, 0)),
			("blue", new Rgb8(0, 0, byte.MaxValue)),
			("yellow", new Rgb8(byte.MaxValue, 200, 0))
		};
		List<IRgbDevice> list3 = list2.OrderBy((IRgbDevice d) => d.Id, StringComparer.Ordinal).ToList();
		for (int num3 = 0; num3 < list3.Count; num3++)
		{
			(string, Rgb8) tuple = array3[num3 % array3.Length];
			string item = tuple.Item1;
			Rgb8 item2 = tuple.Item2;
			int count2 = list3[num3].Zones.Sum((RgbZone z) => z.LedCount);
			con.WriteLine("mark " + list3[num3].Id + " = " + item);
			list3[num3].Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = Enumerable.Repeat(item2, count2).ToArray(),
				Revision = num
			});
		}
		Thread.Sleep(30000);
		foreach (IRgbDevice item6 in list2)
		{
			con.WriteLine("health " + item6.Id + ": " + ((SmbusDeviceHandle)item6.Port).Health);
			item6.Close();
		}
		smbusTimerScopeWin.Want(on: false);
		con.WriteLine("done");
		return 0;
	}
}
