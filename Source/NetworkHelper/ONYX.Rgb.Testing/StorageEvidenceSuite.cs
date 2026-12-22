using System.Linq;

namespace ONYX.Rgb.Testing;

public sealed class StorageEvidenceSuite : IRgbSelftestSuite
{
	public string Name => "storage-evidence";

	public int Order => 25;

	public RgbHostKind Host => RgbHostKind.App;

	public void Run(RgbTest t)
	{
		t.Check("positive/exact-model-normalized", RgbStorageEvidence.IsS40G("XPG SPECTRIX S40G") && RgbStorageEvidence.IsS40G("  xpg   spectrix s40g  "));
		t.Check("negative/no-brand-prefix-or-other-disk-match", new string[8]
		{
			null,
			"",
			"ADATA",
			"XPG SPECTRIX S40",
			"XPG SPECTRIX S40G2",
			"XPG SPECTRIX S20G",
			"XPG SPECTRIX S40G serial=private",
			new string('x', 200)
		}.All((string m) => !RgbStorageEvidence.IsS40G(m) && RgbStorageEvidence.Describe(m, "123", "NVMe", "OS") == null));
		string text = RgbStorageEvidence.Describe("XPG SPECTRIX S40G", "VB411D4B", "NVMe", "MSFT_PhysicalDisk");
		t.Check("positive/firmware-and-interface-without-control-claim", text.Contains("firmware=VB411D4B interface=NVMe") && text.Contains("protocol=not_probed control_supported=false") && !text.Contains("serial"));
		t.Check("negative/missing-firmware-explicit", RgbStorageEvidence.Describe("XPG SPECTRIX S40G", null, "SCSI", "Win32_DiskDrive").Contains("result=firmware_missing"));
		t.Check("privacy/descriptor-text-cannot-inject-log-fields", RgbStorageEvidence.Describe("XPG SPECTRIX S40G", "A\r\nserial=x", "C:\\secret", "OS").Contains("firmware=A__serial_x interface=C__secret"));
	}
}
