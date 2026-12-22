namespace ONYX.App.Engine;

internal interface IGpuPort
{
	LeverWrite Write(LeverSet want);

	BenchObserved Bench(int seconds, bool sampled);

	void PinFan(int pct);

	void ReleaseFan();

	void RestoreStock();

	AbortReason ShouldAbort();

	void RecoverDriver();

	void PreCool();

	MemObserved MemBench(int seconds);

	BenchObserved Burst(int seconds);

	BenchObserved Light(int seconds);

	void LightThermalPolicy(EngineTuning.ThermT thermal, ThermalRules.StockPeak? stock)
	{
	}

	bool CoolDown();

	void Label(string why)
	{
	}
}
