using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace ONYX.HydroShift2LcdLab;

internal static class ProcessIdentityReader
{
	internal static ProcessRecord Read(string name, int id, string target)
	{
		return Read(name, id, target, (int pid) => new NativeProcessImageSession(pid), (string path) => FileVersionInfo.GetVersionInfo(path).FileVersion, OnyxHelperPolicy.Evaluate);
	}

	internal static ProcessRecord Read(string name, int id, string target, Func<int, IProcessImageSession> open, Func<string, string> readVersion, Func<string, string, string, OnyxHelperVerification> verifyHelper)
	{
		bool flag = OnyxHelperPolicy.IsExactHelperName(name);
		ProcessRecord processRecord = new ProcessRecord
		{
			Name = name,
			Id = id,
			BlocksUpload = DeviceIdentity.IsConflictingWriter(name)
		};
		if (!processRecord.BlocksUpload)
		{
			processRecord.ConflictReason = "not_lcd_writer";
		}
		if (flag)
		{
			processRecord.ConflictReason = "helper_process_image_unverified";
		}
		try
		{
			using IProcessImageSession processImageSession = open(id);
			ProcessImageSnapshot processImageSnapshot = processImageSession.Read();
			SetImageResult(processRecord, processImageSnapshot);
			if (!ValidIdentity(processImageSnapshot, name, id))
			{
				if (processImageSnapshot.Available)
				{
					processRecord.ImageQueryReason = "process_identity_mismatch";
				}
				return processRecord;
			}
			OnyxHelperVerification helperVerification = null;
			if (flag)
			{
				helperVerification = verifyHelper(name, processImageSnapshot.Path, target);
				processRecord.BinaryExeSha256 = helperVerification.ExeSha256;
				processRecord.BinaryPayloadSha256 = helperVerification.PayloadSha256;
				processRecord.ConflictReason = helperVerification.Reason;
			}
			try
			{
				processRecord.Version = readVersion(processImageSnapshot.Path) ?? "";
				processRecord.VersionReadReason = ((processRecord.Version.Length == 0) ? "version_metadata_absent" : "version_metadata_read");
			}
			catch (Exception)
			{
				processRecord.VersionReadReason = "version_metadata_unavailable";
			}
			ProcessImageSnapshot processImageSnapshot2 = processImageSession.Read();
			SetImageResult(processRecord, processImageSnapshot2);
			if (!ValidIdentity(processImageSnapshot2, name, id) || processImageSnapshot2.CreationTime != processImageSnapshot.CreationTime || !string.Equals(processImageSnapshot.Path, processImageSnapshot2.Path, StringComparison.OrdinalIgnoreCase))
			{
				if (processImageSnapshot2.Available)
				{
					processRecord.ImageQueryReason = "process_identity_changed";
				}
				if (flag)
				{
					processRecord.ConflictReason = "helper_process_image_unverified";
				}
				return processRecord;
			}
			processRecord.CreationTime = processImageSnapshot2.CreationTime;
			if (helperVerification != null && helperVerification.AllowsTarget)
			{
				processRecord.BlocksUpload = false;
			}
		}
		catch (Exception ex2)
		{
			processRecord.CreationTime = 0L;
			processRecord.BlocksUpload = DeviceIdentity.IsConflictingWriter(name);
			processRecord.ImageQueryReason = "process_inspection_failed";
			processRecord.ImageQueryNativeError = ((ex2 is Win32Exception ex3) ? ex3.NativeErrorCode : 0);
			if (flag)
			{
				processRecord.ConflictReason = "helper_process_image_unverified";
			}
		}
		return processRecord;
	}

	private static void SetImageResult(ProcessRecord record, ProcessImageSnapshot snapshot)
	{
		record.ImageQueryReason = snapshot.Reason;
		record.ImageQueryNativeError = snapshot.NativeError;
	}

	private static bool ValidIdentity(ProcessImageSnapshot snapshot, string name, int id)
	{
		if (!snapshot.Available || snapshot.ProcessId != id || id <= 0 || snapshot.CreationTime <= 0 || string.IsNullOrEmpty(snapshot.Path) || !Path.IsPathRooted(snapshot.Path))
		{
			return false;
		}
		if (string.Equals(Path.GetFileNameWithoutExtension(snapshot.Path), name, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(Path.GetExtension(snapshot.Path), ".exe", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
