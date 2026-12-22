namespace ONYX.Rgb;

public readonly record struct LianLiHandshake(int FanRpm, int PumpRpm, bool TempValid, float CoolantC);
