namespace ONYX.Rgb;

public struct AdlI2cRecord
{
	public int Size;

	public int Line;

	public int Address;

	public int Offset;

	public int Action;

	public int Speed;

	public int DataSize;

	public nint Data;

	public override string ToString()
	{
		return "size=" + Size + " line=" + Line + " addr=" + Address.ToString("X2") + " off=" + Offset.ToString("X2") + " act=" + Action + " speed=" + Speed + " len=" + DataSize;
	}
}
