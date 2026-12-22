using System.Collections.Generic;

namespace ONYX.NetworkHelper;

internal sealed record SysRestoreResult(int PolicyOk, int PolicyFailed, int TaskOk, int TaskFailed, int ServiceOk, int ServiceFailed, IReadOnlyList<string> Failed)
{
	public bool Clean => Failed.Count == 0;

	public override string ToString()
	{
		return $"policies={PolicyOk}/{PolicyOk + PolicyFailed} tasks={TaskOk}/{TaskOk + TaskFailed} services={ServiceOk}/{ServiceOk + ServiceFailed}" + ((Failed.Count > 0) ? (" failed=[" + string.Join(",", Failed) + "]") : "");
	}
}
