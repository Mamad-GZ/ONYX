namespace ONYX.App.Services.Lighting;

public enum RgbAmdWriteReason
{
	None,
	UserChange,
	AppStart,
	Resume,
	ReOwn,
	Permission,
	SourceRefresh
}
