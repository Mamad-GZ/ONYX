using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class VramDebtStore
{
	private static readonly object _gate = new object();

	private static bool _saveFailSaid;

	private static bool _readFailSaid;

	internal static string? PathOverride;

	internal const string FileName = "vram-debt.json";

	private const uint MoveFileReplaceExisting = 1u;

	private const uint MoveFileWriteThrough = 8u;

	internal const int NvReadTolKhz = 2000;

	internal static string FilePath => PathOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZX());

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool MoveFileEx(string existingFileName, string newFileName, uint flags);

	internal static VramDebtRecord? Read()
	{
		lock (_gate)
		{
			try
			{
				if (!File.Exists(FilePath))
				{
					return null;
				}
				VramDebtRecord vramDebtRecord = JsonSerializer.Deserialize<VramDebtRecord>(File.ReadAllText(FilePath));
				if (vramDebtRecord == null || vramDebtRecord.V != 1)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETC());
					defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZX());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETc());
					defaultInterpolatedStringHandler.AppendFormatted(vramDebtRecord?.V.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETD());
					Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETd());
					return null;
				}
				return vramDebtRecord;
			}
			catch (Exception ex)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(57, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETE());
				defaultInterpolatedStringHandler2.AppendFormatted(FilePath);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler2.AppendFormatted(ex.GetType().Name);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETe());
				Warn(defaultInterpolatedStringHandler2.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETF());
				return null;
			}
		}
	}

	internal static bool Write(VramDebtRecord rec)
	{
		lock (_gate)
		{
			try
			{
				string directoryName = Path.GetDirectoryName(FilePath);
				if (!string.IsNullOrEmpty(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				string text = FilePath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU();
				using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None))
				{
					byte[] bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(rec));
					fileStream.Write(bytes, 0, bytes.Length);
					fileStream.Flush(flushToDisk: true);
				}
				if (!MoveFileEx(text, FilePath, 9u))
				{
					File.Move(text, FilePath, overwrite: true);
				}
				return true;
			}
			catch (Exception ex)
			{
				if (!_saveFailSaid)
				{
					_saveFailSaid = true;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETf());
					defaultInterpolatedStringHandler.AppendFormatted(FilePath);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
					defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETG());
				}
				return false;
			}
		}
	}

	internal static bool Clear()
	{
		lock (_gate)
		{
			try
			{
				if (File.Exists(FilePath))
				{
					File.Delete(FilePath);
				}
				return true;
			}
			catch (Exception ex)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETg());
				defaultInterpolatedStringHandler.AppendFormatted(FilePath);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETH());
				return false;
			}
		}
	}

	internal static int? TargetRaw(bool isAmd, int desiredKhz)
	{
		if (!isAmd)
		{
			return desiredKhz;
		}
		AmdGpuService.Range range = AmdGpuService.RangeOf(8);
		if ((object)range == null)
		{
			return null;
		}
		return AmdGpuService.RawFromDelta(range, desiredKhz / 1000);
	}

	internal static int? ReadLeverRaw(bool isAmd, NetworkHelperClient? helper)
	{
		try
		{
			if (isAmd)
			{
				return AmdGpuService.CurrentOf(8);
			}
			if (helper == null)
			{
				return null;
			}
			var (flag, value, _, _, _, _) = helper.GpuMemClockGetAsync().GetAwaiter().GetResult();
			return flag ? new int?(value) : null;
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETh() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETI());
			return null;
		}
	}

	private static VramDebtRecord Fresh(bool isAmd, VramDebtRecord? prev, string how)
	{
		return new VramDebtRecord
		{
			Card = GpuInfo.PrimaryDescription,
			Unit = (isAmd ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atA()),
			PriorRaw = prev?.PriorRaw,
			How = how,
			AtUtc = DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy())
		};
	}

	internal static bool NoteAttempt(bool isAmd, int targetRaw, int? priorRaw)
	{
		VramDebtRecord vramDebtRecord = Read();
		VramDebtRecord vramDebtRecord2 = Fresh(isAmd, vramDebtRecord, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CAj());
		vramDebtRecord2.ConfirmedRaw = vramDebtRecord?.ConfirmedRaw;
		vramDebtRecord2.AttemptRaw = targetRaw;
		vramDebtRecord2.PriorRaw = priorRaw ?? vramDebtRecord?.PriorRaw;
		return Write(vramDebtRecord2);
	}

	internal static bool NoteConfirmed(bool isAmd, int confirmedRaw)
	{
		VramDebtRecord vramDebtRecord = Fresh(isAmd, Read(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CAj());
		vramDebtRecord.ConfirmedRaw = confirmedRaw;
		vramDebtRecord.AttemptRaw = null;
		return Write(vramDebtRecord);
	}

	internal static bool NoteSettled(bool isAmd)
	{
		return Write(Fresh(isAmd, Read(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsJ()));
	}

	internal static bool SettleIfBackAtFactory(bool isAmd, NetworkHelperClient? helper, string where)
	{
		int? num = ReadLeverRaw(isAmd, helper);
		int? num2 = TargetRaw(isAmd, 0);
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (num2.HasValue)
			{
				int valueOrDefault2 = num2.GetValueOrDefault();
				int num3 = (isAmd ? AmdGpuService.DriftToleranceOf(8) : 2000);
				if (Math.Abs(valueOrDefault - valueOrDefault2) > num3)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(114, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETC());
					defaultInterpolatedStringHandler.AppendFormatted(where);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETJ());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETj());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpz());
					defaultInterpolatedStringHandler.AppendFormatted(num3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETK());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
					return false;
				}
				NoteSettled(isAmd);
				return true;
			}
		}
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETC() + where + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETi());
		return false;
	}

	internal static void ResetSaidFlags()
	{
		lock (_gate)
		{
			_saveFailSaid = false;
			_readFailSaid = false;
		}
	}

	private static void Warn(string msg)
	{
		if (!_readFailSaid)
		{
			_readFailSaid = true;
			LogService.Warn(msg);
		}
	}
}
