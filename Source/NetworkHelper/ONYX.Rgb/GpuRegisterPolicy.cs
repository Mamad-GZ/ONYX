namespace ONYX.Rgb;

public abstract class GpuRegisterPolicy
{
	public abstract bool Allows(in GpuOp op);
}
