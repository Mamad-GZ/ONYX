using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public readonly record struct AdlAdapterRecord(int AdapterIndex, int BusNumber, int DeviceNumber, int FunctionNumber, int VendorId, int Exist, string Pnp)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DW());
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dw());
		builder.Append(AdapterIndex.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DX());
		builder.Append(BusNumber.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dx());
		builder.Append(DeviceNumber.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DY());
		builder.Append(FunctionNumber.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dy());
		builder.Append(VendorId.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DZ());
		builder.Append(Exist.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dz());
		builder.Append((object?)Pnp);
		return true;
	}
}
