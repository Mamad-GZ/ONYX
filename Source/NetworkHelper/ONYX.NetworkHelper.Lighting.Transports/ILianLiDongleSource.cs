namespace ONYX.NetworkHelper.Lighting.Transports;

public interface ILianLiDongleSource
{
	bool IsPresent();

	bool TryOpen(out IUsbPipe? tx, out IUsbPipe? rx, out string why);
}
