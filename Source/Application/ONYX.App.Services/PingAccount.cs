using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class PingAccount
{
	[JsonPropertyName("remaining_bytes")]
	public long RemainingBytes { get; set; }

	[JsonPropertyName("gift_remaining_bytes")]
	public long GiftRemainingBytes { get; set; }

	[JsonPropertyName("paid_remaining_bytes")]
	public long PaidRemainingBytes { get; set; }

	[JsonPropertyName("credited_bytes")]
	public long CreditedBytes { get; set; }

	[JsonPropertyName("available_bytes")]
	public long AvailableBytes { get; set; }

	[JsonPropertyName("policy_revision")]
	public long PolicyRevision { get; set; }

	[JsonPropertyName("policy")]
	public string Policy { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EEc();


	public bool Valid
	{
		get
		{
			bool flag = RemainingBytes >= 0 && RemainingBytes <= CreditedBytes && CreditedBytes <= 9007199254740991L && GiftRemainingBytes >= 0 && PaidRemainingBytes >= 0 && GiftRemainingBytes <= RemainingBytes && PaidRemainingBytes == RemainingBytes - GiftRemainingBytes && AvailableBytes >= 0 && AvailableBytes <= RemainingBytes;
			if (flag)
			{
				string policy = Policy;
				flag = ((policy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EEc() || policy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EED()) ? true : false);
			}
			return flag;
		}
	}
}
