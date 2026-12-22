namespace ONYX.NetworkHelper.Lighting.Drivers;

internal interface ICorsairCoreJournal
{
	CorsairCoreReceipt? Load(string key);

	void Save(string key, CorsairCoreReceipt receipt);

	bool OtherOwnerAlive(CorsairCoreReceipt receipt);
}
