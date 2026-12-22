namespace ONYX.Rgb;

public readonly record struct AdlAdapterRecord(int AdapterIndex, int BusNumber, int DeviceNumber, int FunctionNumber, int VendorId, int Exist, string Pnp);
