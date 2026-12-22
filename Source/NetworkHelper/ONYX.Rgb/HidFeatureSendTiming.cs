namespace ONYX.Rgb;

internal readonly record struct HidFeatureSendTiming(byte ReportId, int LogicalLength, int HidLength, long PortLockWaitUs, long GatePreparationUs, long TotalUs, long StartedUs, long EndedUs, TxResult Result, bool GateRefused, bool BackendAttempted, bool Exception, HidFeatureBackendTiming Backend, long FrameSequence = 0L, long PublishSequence = 0L, long OperationSequence = 0L, bool SystemStopwatchEpoch = false);
