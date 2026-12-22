namespace ONYX.Rgb;

public enum GpuOpKind
{
	ReadByte,
	ReadByteData,
	ReadWordData,
	ReadI2cBlock,
	WriteByteData,
	WriteWordData,
	WriteSmbusBlock,
	WriteI2cBlock,
	RawWrite,
	RawRead
}
