using ONYX.App.Services;

namespace ONYX.App.Engine;

internal interface IRunEffects
{
	void Say(string text, int stage);

	void RememberFatal(int khz, string evidence);

	void RememberAnchor(int khz, string evidence);

	void RememberCrash(string phase, int uvMv, int fmaxDeltaMhz, string evidence);

	void RememberPrevCap(int pcm);

	void PersistNoise(GpuTuneService.NoiseFloor floor);

	void Gate(string label, bool passed, string why);

	void Close(string axis, int steps, bool degenerate, string why);

	void MemStep(int offKhz, string verdict, double gbps, double bestGbps, long errors, float? memC);
}
