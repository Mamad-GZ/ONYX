using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading;
using LibreHardwareMonitor.Hardware;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class IntelGpuProviderDiagnostic
{
	internal sealed record Inventory(string Kind, string Provider, string Name)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgD());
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ll());
			builder.Append((object?)Kind);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggd());
			builder.Append((object?)Provider);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
			builder.Append((object?)Name);
			return true;
		}
	}

	internal sealed record Snapshot(int Schema, string SnapshotSource, string CaptureStatus, DateTime? CapturedUtc, string ProviderAssemblyVersion, string ProviderInformationalVersion, bool? CpuEnabled, bool? GpuEnabled, int? CpuProviderCount, int? IntelCpuProviderCount, int? GpuProviderCount, int? IntelGpuProviderCount, int? IntelGroupCount, IReadOnlyList<Inventory> Inventory, bool InventoryTruncated, string? CachedIntelGroupReport, bool ReportTruncated, string LegacyGpuStatusMeaning, IReadOnlyList<string> EvidenceLimits)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgE());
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gge());
			builder.Append(Schema.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgF());
			builder.Append((object?)SnapshotSource);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggf());
			builder.Append((object?)CaptureStatus);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgG());
			builder.Append(CapturedUtc.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggg());
			builder.Append((object?)ProviderAssemblyVersion);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgH());
			builder.Append((object?)ProviderInformationalVersion);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggh());
			builder.Append(CpuEnabled.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgI());
			builder.Append(GpuEnabled.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggi());
			builder.Append(CpuProviderCount.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgJ());
			builder.Append(IntelCpuProviderCount.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggj());
			builder.Append(GpuProviderCount.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgK());
			builder.Append(IntelGpuProviderCount.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggk());
			builder.Append(IntelGroupCount.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgL());
			builder.Append(Inventory);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggl());
			builder.Append(InventoryTruncated.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgM());
			builder.Append((object?)CachedIntelGroupReport);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggm());
			builder.Append(ReportTruncated.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgN());
			builder.Append((object?)LegacyGpuStatusMeaning);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggn());
			builder.Append(EvidenceLimits);
			return true;
		}
	}

	internal const string ExportEntryName = "intel-gpu-provider.json";

	internal const int MaxReportChars = 8192;

	internal const int MaxInventoryEntries = 16;

	internal const int MaxExportBytes = 65536;

	private const int MaxNameChars = 120;

	private const int MaxProviderChars = 160;

	private const int CaptureLockWaitMs = 50;

	private static readonly Assembly ProviderAssembly = typeof(Computer).Assembly;

	private static readonly FieldInfo? GroupsField = typeof(Computer).GetField(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZg(), BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo? LockField = typeof(Computer).GetField(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZH(), BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly Type? IntelGroupType = ProviderAssembly.GetType(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZh());

	private static readonly Type? IntelCpuType = ProviderAssembly.GetType(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZI());

	private static readonly FieldInfo? IntelReportField = IntelGroupType?.GetField(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZi(), BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
		WriteIndented = true,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	private static Snapshot _latest = Empty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZJ(), null);

	private static Snapshot Empty(string status, DateTime? capturedUtc)
	{
		return new Snapshot(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyZ(), status, capturedUtc, ProviderAssembly.GetName().Version?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP(), Clip(ProviderAssembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP(), 160), null, null, null, null, null, null, null, Array.Empty<Inventory>(), InventoryTruncated: false, null, ReportTruncated: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyz(), Array.AsReadOnly(new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZA(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZa(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZB()
		}));
	}

	internal static Snapshot Capture(Computer? computer, DateTime capturedUtc)
	{
		Snapshot snapshot = Empty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZb(), capturedUtc);
		if (computer == null)
		{
			return snapshot;
		}
		object obj = null;
		bool flag = false;
		try
		{
			obj = LockField?.GetValue(computer);
			if (obj == null || !(GroupsField?.GetValue(computer) is IEnumerable enumerable))
			{
				return snapshot with
				{
					CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZC()
				};
			}
			flag = Monitor.TryEnter(obj, 50);
			if (!flag)
			{
				return snapshot with
				{
					CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZc()
				};
			}
			StringBuilder stringBuilder = new StringBuilder(8192);
			int num = 0;
			bool flag2 = false;
			bool flag3 = (object)IntelReportField != null;
			foreach (object item in enumerable)
			{
				if (item == null)
				{
					continue;
				}
				Type intelGroupType = IntelGroupType;
				if ((object)intelGroupType == null || !intelGroupType.IsInstanceOfType(item))
				{
					continue;
				}
				num++;
				if (!(IntelReportField?.GetValue(item) is StringBuilder stringBuilder2))
				{
					flag3 = false;
					continue;
				}
				int val = Math.Max(0, 8192 - stringBuilder.Length);
				int num2 = Math.Min(stringBuilder2.Length, val);
				if (num2 > 0)
				{
					stringBuilder.Append(stringBuilder2.ToString(0, num2));
				}
				flag2 |= num2 < stringBuilder2.Length;
			}
			List<Inventory> list = new List<Inventory>();
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			bool inventoryTruncated = false;
			foreach (IHardware item2 in computer.Hardware)
			{
				HardwareType hardwareType = item2.HardwareType;
				if (hardwareType == HardwareType.Cpu)
				{
					num3++;
					Type intelCpuType = IntelCpuType;
					if ((object)intelCpuType != null && intelCpuType.IsInstanceOfType(item2))
					{
						num4++;
					}
				}
				else
				{
					if ((uint)(hardwareType - 4) > 2u)
					{
						continue;
					}
					num5++;
					if (hardwareType == HardwareType.GpuIntel)
					{
						num6++;
					}
				}
				if (list.Count < 16)
				{
					list.Add(new Inventory(hardwareType.ToString(), Clip(item2.GetType().FullName ?? item2.GetType().Name, 160), Clip(item2.Name, 120)));
				}
				else
				{
					inventoryTruncated = true;
				}
			}
			return snapshot with
			{
				CaptureStatus = ((num == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZE() : (flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZD())),
				CpuEnabled = computer.IsCpuEnabled,
				GpuEnabled = computer.IsGpuEnabled,
				CpuProviderCount = num3,
				IntelCpuProviderCount = num4,
				GpuProviderCount = num5,
				IntelGpuProviderCount = num6,
				IntelGroupCount = num,
				Inventory = list.AsReadOnly(),
				InventoryTruncated = inventoryTruncated,
				CachedIntelGroupReport = ((flag3 && num > 0) ? stringBuilder.ToString() : null),
				ReportTruncated = flag2
			};
		}
		catch (Exception ex)
		{
			return snapshot with
			{
				CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZe() + ex.GetType().Name
			};
		}
		finally
		{
			if (flag && obj != null)
			{
				Monitor.Exit(obj);
			}
		}
	}

	internal static void CaptureAfterOpen(Computer computer)
	{
		Volatile.Write(ref _latest, Capture(computer, DateTime.UtcNow));
	}

	internal static void CaptureInitializationFailure(string exceptionType)
	{
		Volatile.Write(ref _latest, Empty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZF() + Clip(exceptionType, 80), DateTime.UtcNow));
	}

	internal static void Publish(Snapshot snapshot)
	{
		Volatile.Write(ref _latest, snapshot);
	}

	internal static void AddToExport(ZipArchive zip)
	{
		try
		{
			Snapshot snapshot = Volatile.Read(ref _latest);
			DateTime utcNow = DateTime.UtcNow;
			byte[] array = JsonSerializer.SerializeToUtf8Bytes(new
			{
				ExportedUtc = utcNow,
				Snapshot = snapshot
			}, JsonOptions);
			if (array.Length > 65536)
			{
				snapshot = snapshot with
				{
					CaptureStatus = snapshot.CaptureStatus + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZf(),
					CachedIntelGroupReport = null,
					ReportTruncated = true,
					Inventory = Array.Empty<Inventory>(),
					InventoryTruncated = true
				};
				array = JsonSerializer.SerializeToUtf8Bytes(new
				{
					ExportedUtc = utcNow,
					Snapshot = snapshot
				}, JsonOptions);
			}
			using Stream stream = zip.CreateEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZG(), CompressionLevel.Optimal).Open();
			stream.Write(array);
		}
		catch
		{
		}
	}

	private static string Clip(string? value, int limit)
	{
		string text = value ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (text.Length > limit)
		{
			return text.Substring(0, limit);
		}
		return text;
	}
}
