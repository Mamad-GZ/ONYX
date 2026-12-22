namespace ONYX.Rgb.Testing;

public sealed record SimAdlCall(int AdapterIndex, AdlI2cRecord Record, byte[] In, byte[] Bytes, int BufferLength, int Rc)
{
	public string Hex => RgbTest.ToHex(Bytes);
}
