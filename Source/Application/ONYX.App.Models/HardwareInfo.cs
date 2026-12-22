using System.Collections.Generic;

namespace ONYX.App.Models;

public sealed class HardwareInfo
{
	public string CpuModel { get; set; } = string.Empty;


	public string GpuModel { get; set; } = string.Empty;


	public string WindowsVersion { get; set; } = string.Empty;


	public string MachineName { get; set; } = string.Empty;


	public string MotherboardManufacturer { get; set; } = string.Empty;


	public string MotherboardProduct { get; set; } = string.Empty;


	public string MotherboardVersion { get; set; } = string.Empty;


	public string BiosVendor { get; set; } = string.Empty;


	public string BiosVersion { get; set; } = string.Empty;


	public string BiosReleaseDate { get; set; } = string.Empty;


	public List<MemoryModuleInfo> MemoryModules { get; set; } = new List<MemoryModuleInfo>();


	public List<StorageDiskInfo> StorageDisks { get; set; } = new List<StorageDiskInfo>();


	public string MotherboardSummary { get; set; } = string.Empty;


	public string BiosSummary { get; set; } = string.Empty;


	public string RamSummary { get; set; } = string.Empty;


	public string StorageSummary { get; set; } = string.Empty;

}
