namespace ONYX.Rgb;

public sealed class UserSaveToken
{
	public string DeviceId { get; }

	internal UserSaveToken(string deviceId)
	{
		DeviceId = deviceId;
	}
}
