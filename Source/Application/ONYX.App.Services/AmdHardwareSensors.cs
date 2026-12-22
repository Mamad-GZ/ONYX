using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using LibreHardwareMonitor.Hardware;
using LibreHardwareMonitor.Hardware.Gpu;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class AmdHardwareSensors
{
	internal readonly record struct Reading(SensorType SensorType, string Name, float? Value)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsV());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsv());
			builder.Append(SensorType.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cl());
			builder.Append(Value.ToString());
			return true;
		}
	}

	internal readonly record struct Candidate(string Name, string DeviceId)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsW());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBa());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRy());
			builder.Append((object?)DeviceId);
			return true;
		}
	}

	internal sealed record Sample(string Pci, string Driver, long CapturedMs, Reading[] Values)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frK());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsw());
			builder.Append((object?)Pci);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsX());
			builder.Append((object?)Driver);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsx());
			builder.Append(CapturedMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsY());
			builder.Append(Values);
			return true;
		}
	}

	internal const string Operation = "ReadHardwareSensors";

	internal const int FreshMs = 2000;

	private static Computer? _computer;

	private static bool _identityWarning;

	internal static void Reset()
	{
		if (!AmdIoSession.IsOwner)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOW());
		}
		Computer? computer = _computer;
		_computer = null;
		_identityWarning = false;
		computer?.Close();
	}

	internal static Sample? Read()
	{
		if (!AmdIoSession.IsOwner)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOW());
		}
		if (_computer == null)
		{
			Computer computer = new Computer();
			computer.IsGpuEnabled = true;
			computer.Open();
			_computer = computer;
		}
		IHardware[] array = _computer.Hardware.Where((IHardware h) => h.HardwareType == HardwareType.GpuAmd).ToArray();
		Candidate[] array2 = array.Select((IHardware h) => new Candidate(h.Name, (h as GenericGpu)?.DeviceId ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())).ToArray();
		int num = Pick(array2, GpuInfo.PrimaryPciId, GpuInfo.PrimaryPciMatches);
		if (num < 0)
		{
			if (!_identityWarning)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOw() + array2.Length + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
			_identityWarning = true;
			return null;
		}
		_identityWarning = false;
		IHardware obj = array[num];
		obj.Update();
		return new Sample(Values: obj.Sensors.Select(delegate(ISensor s)
		{
			SensorType sensorType = s.SensorType;
			string name = s.Name;
			float? value = s.Value;
			float? value2;
			if (value.HasValue)
			{
				float valueOrDefault = value.GetValueOrDefault();
				if (float.IsFinite(valueOrDefault))
				{
					value2 = valueOrDefault;
					goto IL_003f;
				}
			}
			value2 = null;
			goto IL_003f;
			IL_003f:
			return new Reading(sensorType, name, value2);
		}).ToArray(), Pci: PciOf((obj as GenericGpu)?.DeviceId ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), Driver: GpuInfo.CurrentIdentity.NameDriver, CapturedMs: Environment.TickCount64);
	}

	internal static string PciOf(string deviceId)
	{
		if (!GpuQuad.TryFromPnp(deviceId, out var q) || q.Ven != 4098)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return q.ToString();
	}

	internal static int Pick(IReadOnlyList<Candidate> providers, string primaryPci, int primaryPciMatches)
	{
		if (primaryPciMatches != 1 || !GpuQuad.TryParse(primaryPci, out var q) || q.Ven != 4098)
		{
			return -1;
		}
		int num = -1;
		for (int i = 0; i < providers.Count; i++)
		{
			if (string.Equals(PciOf(providers[i].DeviceId), primaryPci, StringComparison.OrdinalIgnoreCase))
			{
				if (num >= 0)
				{
					return -1;
				}
				num = i;
			}
		}
		return num;
	}

	internal static bool Accept(Sample? sample, string pci, string driver, long now)
	{
		if ((object)sample != null && pci.Length > 0 && driver.Length > 0 && string.Equals(sample.Pci, pci, StringComparison.OrdinalIgnoreCase) && string.Equals(sample.Driver, driver, StringComparison.Ordinal) && sample.CapturedMs >= 0 && sample.CapturedMs <= now && now - sample.CapturedMs <= 2000)
		{
			Reading[] values = sample.Values;
			if (values != null && values.Length <= 512)
			{
				return sample.Values.All(delegate(Reading v)
				{
					string name = v.Name;
					if (name != null)
					{
						int length = name.Length;
						if (length > 0 && length <= 128 && Enum.IsDefined(v.SensorType))
						{
							if (v.Value.HasValue)
							{
								return float.IsFinite(v.Value.Value);
							}
							return true;
						}
					}
					return false;
				});
			}
		}
		return false;
	}
}
