using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class RamExpansionHostSuite : IRgbSelftestSuite
{
	private sealed record Row(string Name, string Vendor, string Part, int Type, SmbusDimmGen Generation, string Class, RgbFamily? Family, int Devices, bool Supported = true, bool Diagnostic = false);

	private sealed class Store : IRgbStateStore
	{
		internal RgbStoredState State = new RgbStoredState(null, Configured: false, RamConsent: false);

		public bool Persistent => true;

		public RgbStoredState Load()
		{
			return State;
		}

		public void SaveDebounced(RgbStoredState state)
		{
			State = state;
		}

		public void Flush()
		{
		}
	}

	private sealed class Conflicts : IRgbConflictSource
	{
		internal readonly HashSet<string> Services = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		public RgbConflictSnapshot Snapshot()
		{
			return new RgbConflictSnapshot(new HashSet<string>(), new HashSet<string>(Services, StringComparer.OrdinalIgnoreCase), OpenRgbPort: false);
		}
	}

	private sealed class World
	{
		internal readonly OcpcPacingClock Clock = new OcpcPacingClock();

		internal readonly RgbTrace Trace = new RgbTrace();

		internal readonly Conflicts Conflict = new Conflicts();

		internal readonly RgbHost App;

		internal SimSmbusBackend? Backend;

		internal OcpcRemapSim? Ocpc;

		internal int OpenCalls;

		internal SmbusDimmGen? OpenGeneration;

		internal World(Row row, bool populated = true, bool sharedOcpc = false, bool unknownFirmware = false, bool independentOcpc = false)
		{
			World world = this;
			SmbiosInfo smbios = SimSmbios.Build(sharedOcpc ? "Gigabyte Technology Co., Ltd." : "Fixture", sharedOcpc ? "B660 GAMING X DDR4" : "Fixture", new SmbiosMemory("DIMM_A2", row.Vendor, row.Part, row.Type, 9), new SmbiosMemory("DIMM_B2", row.Vendor, row.Part, row.Type, 9));
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
			App = RgbHost.CreateForTest(new RgbHostDeps
			{
				Clock = Clock,
				Store = new Store(),
				Smbios = () => smbios,
				HidEnumerator = new SimHidEnumerator(),
				Conflicts = Conflict,
				Every = (Action _) => (IDisposable?)null,
				SmbusMutex = () => new FakeSmbusMutex(world.Trace),
				SmbusTimer = () => new FakeTimerScope(world.Trace),
				SmbusBackend = (SmbusDimmGen generation) =>
				{
					world.OpenCalls++;
					world.OpenGeneration = generation;
					world.Backend = new SimSmbusBackend(world.Trace, isPiix4: false, generation);
					if (sharedOcpc)
					{
						if (world.Ocpc == null)
						{
							world.Ocpc = new OcpcRemapSim(world.Backend, unknownFirmware);
							if (independentOcpc)
							{
								world.Ocpc.UseFeedbackIdentity();
								world.Ocpc.PlaceAt(1, 113);
								world.Ocpc.PlaceAt(3, 115);
							}
						}
						else
						{
							world.Ocpc.Attach(world.Backend);
						}
					}
					else if (populated)
					{
						Populate(world.Backend, row);
					}
					return world.Backend;
				}
			});
		}

		internal void Pump(int milliseconds = 1500)
		{
			for (int i = 0; i < milliseconds; i += 250)
			{
				Clock.Advance(250L);
				App.Status(new RgbLeaseDto
				{
					Game = false,
					GpuBusy = false
				});
				App.PumpForTest();
			}
		}
	}

	private static readonly Row[] Rows = new Row[7]
	{
		new Row("ocpc", "OCPC", "MMX3A2K16GD436C18", 26, SmbusDimmGen.Ddr4, "ocpc_x3_ddr4", RgbFamily.EneDram, 2),
		new Row("fury4", "Kingston", "KF432C16BBA/16", 26, SmbusDimmGen.Ddr4, "kingston_fury_ddr4", RgbFamily.KingstonFuryDram, 2),
		new Row("fury5", "Kingston", "KF560C36BBEA-16", 34, SmbusDimmGen.Ddr5Fury, "kingston_fury_ddr5", RgbFamily.KingstonFuryDram, 2),
		new Row("crucial", "Crucial", "BL8G32C16U4BL", 26, SmbusDimmGen.Ddr4Crucial, "crucial_ballistix_ddr4", RgbFamily.CrucialDram, 2),
		new Row("aorus", "GIGABYTE", "GP-ARS16G32", 26, SmbusDimmGen.Ddr4Aorus, "gigabyte_aorus_ddr4", RgbFamily.AorusDram, 1),
		new Row("legacy", "Corsair", "CMR16GX4M2C3200C16", 26, SmbusDimmGen.Ddr4, "corsair_legacy_ddr4", RgbFamily.LegacyCorsairDram, 2, Supported: false, Diagnostic: true),
		new Row("hyperx", "Kingston", "HX432C16PB3A/16", 26, SmbusDimmGen.Ddr4, "hyperx_legacy_ddr4", null, 0, Supported: false)
	};

	public string Name => "ram-expansion-host";

	public int Order => 74;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Row[] rows = Rows;
		foreach (Row row in rows)
		{
			Matrix(t, row);
		}
		Registry(t);
		NoPhantom(t);
		OwnerBeforeDiscovery(t);
		Lifecycle(t);
		NativeBoundary(t);
		OcpcSharedAddress(t);
	}

	private static void OcpcSharedAddress(RgbTest t)
	{
		Row row = Rows.Single((Row r) => r.Name == "ocpc");
		World world = new World(row, populated: true, sharedOcpc: true, unknownFirmware: false, independentOcpc: true);
		RgbHost app = world.App;
		string error;
		RgbStatusDto status;
		try
		{
			app.Status(new RgbLeaseDto());
			app.Rescan(out error);
			world.Pump();
			t.Check("ocpc-shared77/actual-gigabyte-no-consent-no-io", world.OpenCalls == 0 && world.Backend == null);
			t.Check("ocpc-shared77/consent-accepted", app.RamConsent(1, out status, out string error2) && error2 == null);
			world.Pump(6000);
			OcpcRemapSim ocpc = world.Ocpc;
			RgbHostDevice[] array = app.Engine.Devices.Where((RgbHostDevice d) => d.Family == RgbFamily.EneDram).ToArray();
			RgbStatusDto rgbStatusDto = app.Status(null);
			int ok;
			if (array.Length == 2 && array.All((RgbHostDevice device) => device.Zones.Single().LedCount == 8 && device.FieldLine.Contains("firmware=AUDA0-E6K5-0101", StringComparison.Ordinal)))
			{
				List<RgbDeviceDto>? devices = rgbStatusDto.Devices;
				if (devices != null && devices.Count == 2)
				{
					RgbRamDto? ram = rgbStatusDto.Ram;
					if (ram != null && ram.Sticks == 2)
					{
						ok = ((rgbStatusDto.Groups?.Any((RgbGroupDto g) => g.Id == "ram" && g.State != "unsupported") ?? false) ? 1 : 0);
						goto IL_019f;
					}
				}
			}
			ok = 0;
			goto IL_019f;
			IL_0698:
			int ok2;
			t.Check("ocpc-shared77/reenable-revalidates-independent-hardware-without-address-writes", (byte)ok2 != 0);
			app.OnPower(RgbPowerEvent.Suspend);
			t.Check("ocpc-shared77/actual-host-suspend-revokes-live-detection-permission", !app.Ctx.CanDetectRam());
			app.OnPower(RgbPowerEvent.Resume);
			world.Pump(5000);
			int remapWrites;
			t.Check("ocpc-shared77/actual-host-resume-restores-permission-without-remap", app.Ctx.CanDetectRam() && app.Engine.Devices.Count == 2 && ocpc.RemapWrites == remapWrites);
			goto end_IL_0042;
			IL_0575:
			int ok3;
			t.Check("ocpc-shared77/rescan-keeps-two-handles-without-remap-repeat", (byte)ok3 != 0);
			SimSmbusBackend backend = world.Backend;
			app.RamConsent(0, out status, out error);
			world.Pump();
			int callCount = backend.CallCount;
			app.Rescan(out error);
			world.Pump();
			t.Check("ocpc-shared77/revoke-stops-all-io", backend.CallCount == callCount);
			app.RamConsent(1, out status, out error);
			app.Apply(Scene("#00ff00"), out status, out error);
			world.Pump(6000);
			if (world.OpenCalls == 2 && backend != world.Backend && backend.CallCount == callCount && app.Engine.Devices.Count == 2)
			{
				RgbRamDto? ram2 = app.Status(null).Ram;
				if (ram2 != null && ram2.Sticks == 2 && ocpc.RemapWrites == remapWrites && ocpc.UniformColour(1, new Rgb8(0, byte.MaxValue, 0)))
				{
					ok2 = (ocpc.UniformColour(3, new Rgb8(0, byte.MaxValue, 0)) ? 1 : 0);
					goto IL_0698;
				}
			}
			ok2 = 0;
			goto IL_0698;
			IL_019f:
			t.Check("ocpc-shared77/actual-registry-independent-eight-led-handles-and-status", (byte)ok != 0, "engine=" + array.Length + " dto=" + rgbStatusDto.Devices?.Count + " sticks=" + rgbStatusDto.Ram?.Sticks);
			t.Check("ocpc-shared77/actual-registry-keeps-independent-addresses-without-remap", ocpc.Modules.Select((OcpcRemapSim.Module m) => m.Address).SequenceEqual(new byte[2] { 113, 115 }) && ocpc.Moves.Count == 0 && ocpc.SelectorWrites == 0 && ocpc.RemapWrites == 0 && !world.Backend.Devices.ContainsKey(119) && ocpc.InvalidWrites == 0 && !world.Backend.Log.Any(((byte Addr, SmbusOp Op) entry) => entry.Addr == 119 && entry.Op.Write));
			t.Check("ocpc-shared77/independent-identity-does-not-emit-colour-or-save", ocpc.ColourWrites == 0 && ocpc.SaveWrites == 0);
			t.Check("ocpc-shared77/host-scene-accepted", app.Apply(Scene(), out status, out error2) && error2 == null);
			world.Pump(3000);
			t.Check("ocpc-shared77/actual-host-red-reaches-both-addresses", ocpc.ColourWrites > 0 && ocpc.UniformColour(1, new Rgb8(byte.MaxValue, 0, 0)) && ocpc.UniformColour(3, new Rgb8(byte.MaxValue, 0, 0)));
			world.Clock.Advance(1000L);
			RgbHostDevice[] array2 = array;
			foreach (RgbHostDevice rgbHostDevice in array2)
			{
				Rgb8 element = ((rgbHostDevice.Zones.Single().Index == 1) ? new Rgb8(0, byte.MaxValue, 0) : new Rgb8(0, 0, byte.MaxValue));
				rgbHostDevice.Apply(new RgbOutput
				{
					Kind = RgbOutputKind.Frame,
					Revision = 100L,
					Frame = Enumerable.Repeat(element, rgbHostDevice.Zones.Sum((RgbZone zone) => zone.LedCount)).ToArray()
				});
			}
			t.Check("ocpc-shared77/actual-bound-handles-independent-colour", array.Length == 2 && ocpc.UniformColour(1, new Rgb8(0, byte.MaxValue, 0)) && ocpc.UniformColour(3, new Rgb8(0, 0, byte.MaxValue)));
			RgbSceneDto rgbSceneDto = Scene();
			rgbSceneDto.On = false;
			app.Apply(rgbSceneDto, out status, out error);
			world.Pump(3000);
			t.Check("ocpc-shared77/host-off-clears-both-after-positive-colour", ocpc.UniformColour(1, Rgb8.Black) && ocpc.UniformColour(3, Rgb8.Black) && ocpc.SaveWrites == 0);
			remapWrites = ocpc.RemapWrites;
			app.Rescan(out error);
			world.Pump(6000);
			if (app.Engine.Devices.Count == 2)
			{
				RgbRamDto? ram3 = app.Status(null).Ram;
				if (ram3 != null && ram3.Sticks == 2)
				{
					ok3 = ((ocpc.RemapWrites == remapWrites) ? 1 : 0);
					goto IL_0575;
				}
			}
			ok3 = 0;
			goto IL_0575;
			end_IL_0042:;
		}
		finally
		{
			app.Stop();
		}
		bool[] array3 = new bool[2] { false, true };
		foreach (bool flag in array3)
		{
			World world2 = new World(row, populated: true, sharedOcpc: true, flag);
			string text = (flag ? "unknown-firmware" : "known-firmware");
			try
			{
				world2.App.Status(new RgbLeaseDto());
				world2.App.RamConsent(1, out status, out error);
				world2.App.Apply(Scene(), out status, out error);
				world2.Pump(6000);
				RgbStatusDto rgbStatusDto2 = world2.App.Status(null);
				string row2 = "ocpc-shared77/" + text + "-default77-suspended-without-claimed-ram";
				int ok4;
				if (world2.App.Engine.Devices.Count == 0)
				{
					RgbRamDto? ram4 = rgbStatusDto2.Ram;
					if (ram4 != null && ram4.Sticks == 0)
					{
						List<RgbGroupDto>? groups = rgbStatusDto2.Groups;
						if (groups != null && groups.Any((RgbGroupDto g) => g.Id == "ram" && g.State == "unsupported"))
						{
							OcpcRemapSim ocpc2 = world2.Ocpc;
							if (ocpc2 != null && ocpc2.ColourWrites == 0 && ocpc2.RemapWrites == 0 && ocpc2.SelectorWrites == 0 && ocpc2.SaveWrites == 0 && world2.Backend != null && world2.Backend.Log.Any(((byte Addr, SmbusOp Op) entry) => entry.Addr == 119))
							{
								ok4 = ((!world2.Backend.Log.Any(((byte Addr, SmbusOp Op) entry) => entry.Addr == 119 && entry.Op.Write)) ? 1 : 0);
								goto IL_08e3;
							}
						}
					}
				}
				ok4 = 0;
				goto IL_08e3;
				IL_08e3:
				t.Check(row2, (byte)ok4 != 0);
				t.Check("ocpc-shared77/" + text + "-suspension-reason-without-firmware-claim", RgbSelftestRunner.Capture.Lines.Any((string line) => line.Contains("ocpc_initialization", StringComparison.Ordinal) && line.Contains("result=automatic_address_writes_suspended", StringComparison.Ordinal) && line.Contains("reason=restart_regression_under_investigation", StringComparison.Ordinal)) && !RgbSelftestRunner.Capture.Lines.Any((string line) => line.Contains("ocpc_initialization", StringComparison.Ordinal) && (line.Contains("field=name", StringComparison.Ordinal) || line.Contains("result=firmware_not_accepted", StringComparison.Ordinal))));
			}
			finally
			{
				world2.App.Stop();
			}
		}
		World world3 = new World(row, populated: true, sharedOcpc: true, unknownFirmware: false, independentOcpc: true);
		world3.Conflict.Services.Add("OpenRGB");
		try
		{
			world3.App.Status(new RgbLeaseDto());
			world3.App.RamConsent(1, out status, out error);
			world3.App.Rescan(out error);
			world3.Pump(4000);
			t.Check("ocpc-shared77/owner-before-consent-no-bus-or-remap", world3.OpenCalls == 0 && world3.Backend == null && world3.App.Engine.Devices.Count == 0 && (world3.App.Status(null).ConflictSources?.Contains("C8") ?? false));
			world3.App.Discovery.SmbusPass();
			world3.Pump();
			t.Check("ocpc-shared77/queued-pass-rechecks-owner-before-default77", world3.OpenCalls == 0 && world3.Backend == null);
			world3.Conflict.Services.Clear();
			world3.Pump(44000);
			int ok5;
			if (world3.OpenCalls == 1 && world3.App.Engine.Devices.Count == 2)
			{
				OcpcRemapSim? ocpc3 = world3.Ocpc;
				if (ocpc3 != null && ocpc3.Modules.Select((OcpcRemapSim.Module m) => m.Address).SequenceEqual(new byte[2] { 113, 115 }))
				{
					OcpcRemapSim ocpc2 = world3.Ocpc;
					ok5 = ((ocpc2 != null && ocpc2.RemapWrites == 0 && ocpc2.SelectorWrites == 0) ? 1 : 0);
					goto IL_0b54;
				}
			}
			ok5 = 0;
			goto IL_0b54;
			IL_0b54:
			t.Check("ocpc-shared77/owner-leaves-independent-slots-can-acquire-without-remap", (byte)ok5 != 0);
		}
		finally
		{
			world3.App.Stop();
		}
		World cancelled = new World(row, populated: true, sharedOcpc: true, unknownFirmware: false, independentOcpc: true);
		bool revokedInsideIdentity = false;
		bool revokeAccepted = false;
		int callsAtRevoke = -1;
		cancelled.Clock.AfterSleep = () =>
		{
			if (!revokedInsideIdentity && cancelled.Backend != null && cancelled.Ocpc != null)
			{
				(byte, SmbusOp) tuple = cancelled.Backend.Log.LastOrDefault();
				if (tuple.Item1 == 113 && EneDram.IsDataRead(in tuple.Item2))
				{
					revokedInsideIdentity = true;
					revokeAccepted = cancelled.App.RamConsent(0, out RgbStatusDto _, out string error3) && error3 == null;
					callsAtRevoke = cancelled.Backend.CallCount;
				}
			}
		};
		try
		{
			cancelled.App.Status(new RgbLeaseDto());
			cancelled.App.RamConsent(1, out status, out error);
			cancelled.Pump(6000);
			int ok6;
			if (revokedInsideIdentity & revokeAccepted)
			{
				SimSmbusBackend? backend2 = cancelled.Backend;
				if (backend2 != null && backend2.CallCount == callsAtRevoke)
				{
					OcpcRemapSim ocpc2 = cancelled.Ocpc;
					if (ocpc2 != null && ocpc2.SelectorWrites == 0 && ocpc2.RemapWrites == 0 && ocpc2.ColourWrites == 0)
					{
						ok6 = ((cancelled.App.Engine.Devices.Count == 0) ? 1 : 0);
						goto IL_0c71;
					}
				}
			}
			ok6 = 0;
			goto IL_0c71;
			IL_0c71:
			t.Check("ocpc-shared77/live-consent-revoke-stops-at-independent-identity-pacing", (byte)ok6 != 0);
			RgbRamDto? ram5 = cancelled.App.Status(null).Ram;
			t.Check("ocpc-shared77/live-consent-revoke-processes-queued-close", ram5 != null && !ram5.Consent && cancelled.App.Discovery.Smbus == null && cancelled.Trace.Events.Contains("close"));
		}
		finally
		{
			cancelled.Clock.AfterSleep = null;
			cancelled.App.Stop();
		}
	}

	private static void Matrix(RgbTest t, Row row)
	{
		World world = new World(row);
		RgbHost app = world.App;
		string text = row.Name + "/";
		try
		{
			RgbStatusDto rgbStatusDto = app.Status(new RgbLeaseDto
			{
				Game = false,
				GpuBusy = false
			});
			t.Check(text + "actual-host-class-and-generation", rgbStatusDto.Ram?.Smbios == row.Class && app.DimmGen == row.Generation);
			t.Check(text + "ui-classification", RgbRamClass.KnownBrand(row.Class) && RgbRamClass.Supported(row.Class) == row.Supported && RgbRamClass.DiagnosticOnly(row.Class) == row.Diagnostic && RgbRamClass.Display(row.Class).Length > 0);
			t.Check(text + "actual-pregate", app.RamPregate == (row.Family.HasValue ? "ok" : "unsupported"));
			app.Rescan(out string error);
			world.Pump();
			string row2 = text + "no-bus-before-consent";
			int ok;
			if (world.OpenCalls == 0)
			{
				SimSmbusBackend? backend = world.Backend;
				if (backend == null || backend.CallCount == 0)
				{
					RgbRamDto? ram = app.Status(null).Ram;
					ok = ((ram != null && !ram.Consent) ? 1 : 0);
					goto IL_01c0;
				}
			}
			ok = 0;
			goto IL_01c0;
			IL_03cb:
			string row3;
			int ok2;
			RgbStatusDto rgbStatusDto2;
			t.Check(row3, (byte)ok2 != 0, "sticks=" + rgbStatusDto2.Ram?.Sticks + " slots=" + rgbStatusDto2.Ram?.Slots?.Count);
			RgbHostDevice[] array;
			t.Check(text + "conflict-wire-brand-matches-family", array.All((RgbHostDevice d) => d.Brand == RgbWireNames.BrandOf(d.Family)));
			t.Check(text + "no-premature-colour-without-scene", world.Backend.Log.All(((byte Addr, SmbusOp Op) x) => !x.Op.Write || x.Op.Command == 0 || (row.Name.StartsWith("fury", StringComparison.Ordinal) && x.Op.Command == 8) || (row.Name == "aorus" && x.Op.Command == 225)));
			if (row.Supported)
			{
				t.Check(text + "identity-cannot-satisfy-colour-evidence", !ColourSeen(world.Backend, row, Rgb8.Black));
			}
			int callCount = world.Backend.CallCount;
			t.Check(text + "scene-accepted", app.Apply(Scene(), out RgbStatusDto status, out string error2) && error2 == null);
			world.Pump(2000);
			t.Check(text + "actual-lane-output", (!row.Diagnostic) ? (world.Backend.CallCount > callCount && world.Backend.Log.Any(((byte Addr, SmbusOp Op) x) => x.Op.Write && x.Op.Command != 0)) : (world.Backend.CallCount == callCount && array.All((RgbHostDevice d) => d.Caps.ReadOnly)));
			if (row.Name.StartsWith("fury", StringComparison.Ordinal))
			{
				world.Conflict.Services.Add("FuryControllerService");
				world.Pump(31000);
				RgbStatusDto rgbStatusDto3 = app.Status(null);
				string row4 = text + "fury-service-reported";
				List<string>? conflictSources = rgbStatusDto3.ConflictSources;
				t.Check(row4, conflictSources != null && conflictSources.Contains("C14") && array.All((RgbHostDevice d) => d.Yielded && d.YieldSource == "C14"));
				int callCount2 = world.Backend.CallCount;
				app.Apply(Scene("#00ff00"), out status, out error);
				world.Pump();
				t.Eq(text + "fury-service-yields-colour-io", callCount2, world.Backend.CallCount);
			}
			goto IL_0727;
			IL_01c0:
			t.Check(row2, (byte)ok != 0);
			t.Check(text + "consent-accepted", app.RamConsent(1, out status, out error2) && error2 == null);
			world.Pump(4000);
			rgbStatusDto2 = app.Status(null);
			array = app.Engine.Devices.Where((RgbHostDevice d) => d.Bus == RgbBusKind.Smbus).ToArray();
			t.Check(text + "actual-registry-discovery", array.Length == row.Devices && array.All((RgbHostDevice d) => d.Family == row.Family) && (rgbStatusDto2.Devices?.Count ?? 0) == row.Devices, "engine=" + array.Length + " dto=" + rgbStatusDto2.Devices?.Count + " bus=" + rgbStatusDto2.Transports?.Smbus);
			if (row.Devices > 0)
			{
				row3 = text + "typed-backend-and-status-count";
				if (world.OpenGeneration == row.Generation)
				{
					RgbRamDto? ram2 = rgbStatusDto2.Ram;
					if (ram2 != null && ram2.Sticks == 2)
					{
						List<int>? slots = rgbStatusDto2.Ram.Slots;
						if (slots != null && slots.Count > 0)
						{
							ok2 = ((rgbStatusDto2.Groups?.Any((RgbGroupDto g) => g.Id == "ram") ?? false) ? 1 : 0);
							goto IL_03cb;
						}
					}
				}
				ok2 = 0;
				goto IL_03cb;
			}
			t.Check(text + "pending-does-not-open-bus", world.OpenCalls == 0 && (rgbStatusDto2.Groups?.Any((RgbGroupDto g) => g.Id == "ram" && g.State == "unsupported" && g.Fps == 0) ?? false));
			goto IL_0727;
			IL_0727:
			int num = world.Backend?.CallCount ?? 0;
			t.Check(text + "revoke-accepted", app.RamConsent(0, out status, out error2) && error2 == null);
			world.Pump(12000);
			app.Rescan(out error);
			app.Apply(Scene("#0000ff"), out status, out error);
			world.Pump();
			string row5 = text + "revoked-zero-further-io";
			int ok3;
			if ((world.Backend?.CallCount ?? 0) == num)
			{
				RgbRamDto? ram3 = app.Status(null).Ram;
				ok3 = ((ram3 != null && !ram3.Consent) ? 1 : 0);
			}
			else
			{
				ok3 = 0;
			}
			t.Check(row5, (byte)ok3 != 0);
		}
		finally
		{
			app.Stop();
		}
	}

	private static RgbSceneDto Scene(string color = "#ff0000")
	{
		return new RgbSceneDto
		{
			V = 1,
			On = true,
			SleepOff = true,
			Looks = new Dictionary<string, RgbLookDto> { ["all"] = new RgbLookDto
			{
				Fx = "static",
				Color = color,
				Bright = 100,
				Speed = 50
			} },
			Prem = new RgbPremDto
			{
				Bright = 100,
				Cfg = new Dictionary<string, RgbPremCfgDto>()
			}
		};
	}

	private static void Registry(RgbTest t)
	{
		RgbFamily[] array = new RgbFamily[4]
		{
			RgbFamily.KingstonFuryDram,
			RgbFamily.CrucialDram,
			RgbFamily.AorusDram,
			RgbFamily.LegacyCorsairDram
		};
		for (int i = 0; i < array.Length; i++)
		{
			RgbFamily family = array[i];
			t.Check("registry/actual-new-family-" + family, Enumerable.Count(RgbFamilyRegistry.Smbus, (ISmbusFamily f) => f.Family == family) == 1 && RgbFamilyRegistry.Enabled(family));
		}
		t.Check("registry/hyperx-is-not-phantom-family", RgbFamilyRegistry.Smbus.All((ISmbusFamily f) => !f.GetType().Name.StartsWith("HyperX", StringComparison.Ordinal)));
	}

	private static void Lifecycle(RgbTest t)
	{
		foreach (Row item in Rows.Where((Row r) => r.Supported && r.Devices > 0))
		{
			World world = new World(item);
			RgbHost app = world.App;
			string text = "lifecycle/" + item.Name + "/";
			try
			{
				app.Status(new RgbLeaseDto());
				app.RamConsent(1, out RgbStatusDto status, out string error);
				app.Apply(Scene(), out status, out error);
				world.Pump(4000);
				SimSmbusBackend backend = world.Backend;
				t.Check(text + "initial-colour", ColourSeen(backend, item, new Rgb8(byte.MaxValue, 0, 0)) && Enumerable.Count(app.Engine.Devices, (RgbHostDevice d) => d.Bus == RgbBusKind.Smbus) == item.Devices);
				int callCount = backend.CallCount;
				int count = backend.Log.Count;
				app.OnPower(RgbPowerEvent.Suspend);
				t.Check(text + "suspend-off-reaches-device", backend.CallCount > callCount && ColourSeen(backend, item, Rgb8.Black, count));
				int callCount2 = backend.CallCount;
				app.Apply(Scene("#00ff00"), out status, out error);
				world.Pump(2000);
				t.Eq(text + "sleep-zero-io", callCount2, backend.CallCount);
				app.OnPower(RgbPowerEvent.Resume);
				world.Pump(5000);
				t.Check(text + "resume-reapplies-without-reopening-bus", backend.CallCount > callCount2 && ColourSeen(backend, item, new Rgb8(0, byte.MaxValue, 0), count) && world.OpenCalls == 1 && Enumerable.Count(app.Engine.Devices, (RgbHostDevice d) => d.Bus == RgbBusKind.Smbus) == item.Devices);
				world.Conflict.Services.Add("OpenRGB");
				world.Pump(31000);
				t.Check(text + "owner-arrival-yields-all-modules", app.Engine.Devices.All((RgbHostDevice d) => d.Yielded && d.YieldSource == "C8"));
				int callCount3 = backend.CallCount;
				app.Apply(Scene("#0000ff"), out status, out error);
				world.Pump(2000);
				t.Eq(text + "owner-zero-colour-io", callCount3, backend.CallCount);
				int count2 = backend.Log.Count;
				world.Conflict.Services.Clear();
				world.Pump(37000);
				t.Check(text + "owner-return-reapplies-without-duplicates", backend.CallCount > callCount3 && ColourSeen(backend, item, new Rgb8(0, 0, byte.MaxValue), count2) && app.Engine.Devices.Count == item.Devices && app.Engine.Devices.All((RgbHostDevice d) => !d.Yielded));
				app.RamConsent(0, out status, out error);
				world.Pump();
				int callCount4 = backend.CallCount;
				app.RamConsent(1, out status, out error);
				world.Pump(4000);
				string row = text + "reenable-gets-fresh-transport-and-handles";
				int ok;
				if (world.OpenCalls == 2 && backend != world.Backend && backend.CallCount == callCount4 && app.Engine.Devices.Count == item.Devices)
				{
					RgbRamDto? ram = app.Status(null).Ram;
					if (ram != null && ram.Sticks == 2)
					{
						ok = (ColourSeen(world.Backend, item, new Rgb8(0, 0, byte.MaxValue)) ? 1 : 0);
						goto IL_044b;
					}
				}
				ok = 0;
				goto IL_044b;
				IL_044b:
				t.Check(row, (byte)ok != 0);
			}
			finally
			{
				app.Stop();
			}
		}
	}

	private static bool ColourSeen(SimSmbusBackend backend, Row row, Rgb8 colour, int from = 0)
	{
		byte[] array = row.Name switch
		{
			"ocpc" => new byte[2] { 113, 115 }, 
			"fury4" => new byte[2] { 88, 89 }, 
			"fury5" => new byte[2] { 96, 97 }, 
			"crucial" => new byte[2] { 57, 58 }, 
			"aorus" => new byte[1] { 103 }, 
			_ => Array.Empty<byte>(), 
		};
		if (array.Length == 0)
		{
			return false;
		}
		byte[] array2 = array;
		foreach (byte address in array2)
		{
			SmbusOp[] array3 = (from x in backend.Log.Skip(@from)
				where x.Addr == address && x.Op.Write
				select x.Op).ToArray();
			if (row.Name == "ocpc")
			{
				Dictionary<int, byte> dictionary = new Dictionary<int, byte>();
				int num = -1;
				SmbusOp[] array4 = array3;
				for (int num2 = 0; num2 < array4.Length; num2++)
				{
					SmbusOp smbusOp = array4[num2];
					if (smbusOp.Command == 0 && smbusOp.Protocol == SmbusProtocol.WordData)
					{
						byte[] data = smbusOp.Data;
						if (data != null && data.Length == 2)
						{
							num = (data[0] << 8) | data[1];
							continue;
						}
					}
					if (smbusOp.Command != 3 || smbusOp.Protocol != SmbusProtocol.BlockData)
					{
						continue;
					}
					byte[] data2 = smbusOp.Data;
					if (data2 != null)
					{
						for (int num3 = 0; num3 < data2.Length; num3++)
						{
							dictionary[num + num3] = data2[num3];
						}
					}
				}
				for (int num4 = 0; num4 < 15; num4++)
				{
					if (!dictionary.TryGetValue(32768 + num4, out var value) || value != ((num4 % 3 == 0) ? colour.R : ((num4 % 3 == 1) ? colour.B : colour.G)))
					{
						return false;
					}
				}
				continue;
			}
			if (row.Name == "crucial")
			{
				Dictionary<int, byte[]> dictionary2 = new Dictionary<int, byte[]>();
				int key = -1;
				SmbusOp[] array4 = array3;
				for (int num2 = 0; num2 < array4.Length; num2++)
				{
					SmbusOp smbusOp2 = array4[num2];
					if (smbusOp2.Command == 0 && smbusOp2.Protocol == SmbusProtocol.WordData)
					{
						byte[] data3 = smbusOp2.Data;
						if (data3 != null && data3.Length == 2)
						{
							key = (data3[0] << 8) | data3[1];
							continue;
						}
					}
					if (smbusOp2.Command == 3 && smbusOp2.Protocol == SmbusProtocol.BlockData)
					{
						byte[] data4 = smbusOp2.Data;
						if (data4 != null)
						{
							dictionary2[key] = data4;
						}
					}
				}
				byte[] expected = new byte[3] { colour.R, colour.G, colour.B };
				int c;
				for (c = 0; c < 3; c++)
				{
					if (!dictionary2.TryGetValue(33536 + c * 64, out var value2) || value2.Length != 8 || value2.Any((byte b) => b != expected[c]))
					{
						return false;
					}
				}
				continue;
			}
			if (row.Name == "aorus")
			{
				int num5 = Array.FindLastIndex(array3, (SmbusOp x) => x.Command == 32 && x.Protocol == SmbusProtocol.BlockData);
				byte[] array5 = ((num5 >= 0) ? array3[num5].Data : null);
				if (array5 == null || array5.Length != 32 || array5[0] != 63 || (uint)array5[9] != ((!(colour == Rgb8.Black)) ? 1u : 0u) || array5[12] != colour.B || array5[13] != colour.G || array5[14] != colour.R || !array3.Skip(num5 + 1).Any((SmbusOp x) =>
				{
					if (x.Command == 40)
					{
						byte[] data5 = x.Data;
						if (data5 != null && data5.Length == 1)
						{
							return data5[0] == 15;
						}
						return false;
					}
					return false;
				}))
				{
					return false;
				}
				continue;
			}
			int leds = ((row.Type == 34) ? 12 : 10);
			Dictionary<byte, byte[]> dictionary3 = (from x in array3
				where x.Protocol == SmbusProtocol.ByteData && x.Command >= 80 && x.Command < 80 + leds * 3
				group x by x.Command).ToDictionary((IGrouping<byte, SmbusOp> g) => g.Key, (IGrouping<byte, SmbusOp> g) => g.Last().Data);
			for (int num6 = 0; num6 < leds * 3; num6++)
			{
				if (!dictionary3.TryGetValue((byte)(80 + num6), out var value3) || value3 == null || value3.Length != 1 || value3[0] != ((num6 % 3 == 0) ? colour.R : ((num6 % 3 == 1) ? colour.G : colour.B)))
				{
					return false;
				}
			}
			int num7 = Array.FindLastIndex(array3, (SmbusOp x) => x.Protocol == SmbusProtocol.ByteData && x.Command >= 80 && x.Command < 80 + leds * 3);
			if (!array3.Skip(num7 + 1).Any((SmbusOp x) =>
			{
				if (x.Command == 8)
				{
					byte[] data5 = x.Data;
					if (data5 != null && data5.Length == 1)
					{
						return data5[0] == 68;
					}
					return false;
				}
				return false;
			}))
			{
				return false;
			}
		}
		return true;
	}

	private static void NoPhantom(RgbTest t)
	{
		foreach (Row item in Rows.Where((Row r) => r.Devices > 0))
		{
			World world = new World(item, populated: false);
			try
			{
				world.App.RamConsent(1, out RgbStatusDto _, out string error);
				world.App.Rescan(out error);
				world.Pump(4000);
				RgbStatusDto rgbStatusDto = world.App.Status(null);
				bool flag = ((!(item.Name == "aorus")) ? (rgbStatusDto.Groups?.Any((RgbGroupDto g) => g.Id == "ram" && g.State == "unsupported" && g.Fps == 0) ?? false) : (!world.App.Discovery.SmbusPassComplete && (rgbStatusDto.Groups?.All((RgbGroupDto g) => g.Id != "ram") ?? false)));
				string row = "absent/" + item.Name + "-no-phantom-control";
				int num;
				if (world.App.Engine.Devices.Count == 0)
				{
					RgbRamDto? ram = rgbStatusDto.Ram;
					num = ((ram != null && ram.Sticks == 0) ? 1 : 0);
				}
				else
				{
					num = 0;
				}
				t.Check(row, (byte)((uint)num & (flag ? 1u : 0u)) != 0);
			}
			finally
			{
				world.App.Stop();
			}
		}
	}

	private static void NativeBoundary(RgbTest t)
	{
		SmbusDimmGen[] array = new SmbusDimmGen[3]
		{
			SmbusDimmGen.Ddr4,
			SmbusDimmGen.Ddr5,
			SmbusDimmGen.Ddr4Crucial
		};
		for (int i = 0; i < array.Length; i++)
		{
			SmbusDimmGen smbusDimmGen = array[i];
			SimPawnIoDevice sim = new SimPawnIoDevice
			{
				Gen = smbusDimmGen
			};
			Dictionary<string, string> expectedSha256Override = new Dictionary<string, string>
			{
				["SmbusI801.bin"] = Convert.ToHexString(SHA256.HashData(sim.I801Image)).ToLowerInvariant(),
				["SmbusPIIX4.bin"] = Convert.ToHexString(SHA256.HashData(sim.Piix4Image)).ToLowerInvariant()
			};
			using PawnIoSmbusBackend pawnIoSmbusBackend = new PawnIoSmbusBackend(sim, (string name) =>
			{
				byte[] result = ((!(name == "SmbusI801.bin")) ? ((!(name == "SmbusPIIX4.bin")) ? null : sim.Piix4Image) : sim.I801Image);
				return result;
			}, expectedSha256Override, smbusDimmGen);
			t.Check("native/" + smbusDimmGen.ToString() + "-mock-open", pawnIoSmbusBackend.Open().Status == SmbusOpenStatus.Ok);
			byte addr = smbusDimmGen switch
			{
				SmbusDimmGen.Ddr5 => (byte)112, 
				SmbusDimmGen.Ddr4 => (byte)88, 
				_ => (byte)32, 
			};
			sim.AddDevice(addr).Regs[160] = 90;
			byte[] array2 = new byte[1];
			int nativeCalls = sim.NativeCalls;
			t.Check("native/" + smbusDimmGen.ToString() + "-positive-transfer", pawnIoSmbusBackend.Xfer(addr, SmbusOp.ReadByteData(160), array2, out var readLen) == TxResult.Ok && readLen == 1 && array2[0] == 90 && sim.NativeCalls == nativeCalls + 1);
			byte[] array3 = ((smbusDimmGen != SmbusDimmGen.Ddr4Crucial) ? new byte[12]
			{
				32, 39, 96, 97, 98, 99, 100, 101, 102, 103,
				80, 54
			} : new byte[8] { 39, 88, 96, 103, 112, 119, 80, 54 });
			for (int num = 0; num < array3.Length; num++)
			{
				byte addr2 = array3[num];
				sim.AddDevice(addr2);
				nativeCalls = sim.NativeCalls;
				TxResult txResult = pawnIoSmbusBackend.Xfer(addr2, SmbusOp.ReadByteData(160), array2, out var readLen2);
				TxResult txResult2 = pawnIoSmbusBackend.Xfer(addr2, SmbusOp.WriteByteData(1, byte.MaxValue), Span<byte>.Empty, out var _);
				t.Check("native/" + smbusDimmGen.ToString() + "-deny-" + addr2.ToString("x2"), txResult == TxResult.Denied && txResult2 == TxResult.Denied && readLen2 == 0 && sim.NativeCalls == nativeCalls);
			}
			t.Eq("native/" + smbusDimmGen.ToString() + "-nothing-forbidden-reached-module", 0, sim.DeniedReached);
		}
	}

	private static void OwnerBeforeDiscovery(RgbTest t)
	{
		foreach (Row item in Rows.Where((Row r) => r.Name.StartsWith("fury", StringComparison.Ordinal)))
		{
			World world = new World(item);
			world.Conflict.Services.Add("FuryControllerService");
			try
			{
				world.App.Status(new RgbLeaseDto());
				world.App.RamConsent(1, out RgbStatusDto _, out string error);
				world.App.Rescan(out error);
				world.Pump(4000);
				t.Check("owner-first/" + item.Name + "-no-bus-acquisition", world.OpenCalls == 0 && world.App.Engine.Devices.Count == 0 && (world.App.Status(null).ConflictSources?.Contains("C14") ?? false));
				world.App.Discovery.SmbusPass();
				world.Pump();
				string row = "owner-first/" + item.Name + "-queued-pass-rechecks-owner";
				int ok;
				if (world.OpenCalls == 0)
				{
					SimSmbusBackend? backend = world.Backend;
					if (backend == null || backend.CallCount == 0)
					{
						ok = ((world.App.Engine.Devices.Count == 0) ? 1 : 0);
						goto IL_0168;
					}
				}
				ok = 0;
				goto IL_0168;
				IL_0168:
				t.Check(row, (byte)ok != 0);
				world.Conflict.Services.Clear();
				world.Pump(37000);
				string row2 = "owner-first/" + item.Name + "-acquires-after-owner-leaves";
				int ok2;
				if (world.OpenCalls > 0 && Enumerable.Count(world.App.Engine.Devices, (RgbHostDevice d) => d.Family == RgbFamily.KingstonFuryDram) == 2)
				{
					RgbRamDto? ram = world.App.Status(null).Ram;
					ok2 = ((ram != null && ram.Sticks == 2) ? 1 : 0);
				}
				else
				{
					ok2 = 0;
				}
				t.Check(row2, (byte)ok2 != 0);
			}
			finally
			{
				world.App.Stop();
			}
		}
	}

	private static void Populate(SimSmbusBackend backend, Row row)
	{
		if (row.Name == "aorus")
		{
			SimSmbusDevice simSmbusDevice = backend.AddDevice(103);
			simSmbusDevice.Regs[237] = 130;
			simSmbusDevice.Regs[238] = 50;
			simSmbusDevice.Regs[236] = 8;
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (row.Name == "ocpc")
			{
				PointerController(backend, (byte)(113 + i * 2), micron: false);
			}
			else if (row.Name == "crucial")
			{
				PointerController(backend, (byte)(57 + i), micron: true);
			}
			else if (row.Name.StartsWith("fury", StringComparison.Ordinal))
			{
				SimSmbusDevice simSmbusDevice2 = backend.AddDevice((byte)(((row.Type == 34) ? 96 : 88) + i));
				bool transaction = false;
				simSmbusDevice2.OnRead = (SmbusOp op) =>
				{
					if (op.Protocol != SmbusProtocol.ByteData || op.Command != 221)
					{
						if (transaction && op.Protocol == SmbusProtocol.WordData)
						{
							byte[] array = new byte[2] { 165, 0 };
							int num2;
							if (op.Command != 6)
							{
								byte command = op.Command;
								num2 = ((command >= 1 && command <= 4) ? ((byte)"FURY"[op.Command - 1]) : 0);
							}
							else
							{
								num2 = (byte)((row.Type == 34) ? 16 : 35);
							}
							array[1] = (byte)num2;
							return array;
						}
						return (byte[]?)null;
					}
					return new byte[1];
				};
				simSmbusDevice2.OnWrite = (SmbusOp op) =>
				{
					if (op.Command == 8)
					{
						transaction = op.Data[0] == 83;
						return true;
					}
					return transaction;
				};
			}
			else if (row.Name == "legacy")
			{
				SimSmbusDevice simSmbusDevice3 = backend.AddDevice((byte)(88 + i));
				for (int num = 160; num <= 175; num++)
				{
					simSmbusDevice3.Regs[num] = 186;
				}
			}
		}
	}

	private static void PointerController(SimSmbusBackend backend, byte address, bool micron)
	{
		byte[] memory = new byte[65536];
		Encoding.ASCII.GetBytes(micron ? "20200119" : "DIMM_LED-0102").CopyTo(memory, 4096);
		if (micron)
		{
			Encoding.ASCII.GetBytes("Micron").CopyTo(memory, 4133);
		}
		else
		{
			memory[7170] = 5;
			memory[7171] = 5;
			memory[7187] = 5;
		}
		int pointer = 0;
		SimSmbusDevice simSmbusDevice = backend.AddDevice(address);
		simSmbusDevice.OnRead = (SmbusOp op) =>
		{
			byte command = op.Command;
			if (command >= 160 && command <= 175)
			{
				return new byte[1] { (byte)(op.Command - 160) };
			}
			return (op.Command == 129) ? new byte[1] { memory[pointer] } : null;
		};
		simSmbusDevice.OnWrite = (SmbusOp op) =>
		{
			if (op.Command == 0 && op.Protocol == SmbusProtocol.WordData)
			{
				byte[] data = op.Data;
				if (data != null && data.Length == 2)
				{
					pointer = (data[0] << 8) | data[1];
					return true;
				}
			}
			byte command = op.Command;
			if ((command == 1 || command == 3) ? true : false)
			{
				byte[] data2 = op.Data;
				if (data2 != null)
				{
					data2.CopyTo(memory, pointer);
					return true;
				}
			}
			return false;
		};
	}
}
