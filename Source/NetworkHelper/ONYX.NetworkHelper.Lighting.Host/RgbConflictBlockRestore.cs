using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public static class RgbConflictBlockRestore
{
	public static int FromDisk()
	{
		try
		{
			RgbFileOpsWin32 files = new RgbFileOpsWin32();
			RgbBlockJournal rgbBlockJournal = RgbConflictBlocker.ReadJournal(files);
			if (!rgbBlockJournal.On && rgbBlockJournal.Services.Count == 0)
			{
				return 0;
			}
			RgbConflictBlocker rgbConflictBlocker = new RgbConflictBlocker(files, new RgbServiceStartControlWin32(), (int _) => (RgbCloseResultDto?)null, () => (RgbConflictSnapshot?)null);
			rgbConflictBlocker.Load();
			return rgbConflictBlocker.Restore("uninstall-direct");
		}
		catch (Exception ex)
		{
			RgbLog.Once("block-restore-disk:" + ex.GetType().Name, "conflict block: restore from disk failed " + ex.GetType().Name);
			return 0;
		}
	}
}
