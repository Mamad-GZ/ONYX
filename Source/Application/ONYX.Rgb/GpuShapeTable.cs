using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class GpuShapeTable
{
	private static readonly GpuFamilyShapes Deny = new GpuFamilyShapes(RgbFamily.GigabyteGpu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), GpuFamilyShapes.ShapeKind.None);

	public static GpuFamilyShapes For(RgbFamily family, string variant)
	{
		GpuFamilyShapes.ShapeKind shapeKind;
		switch (family)
		{
		case RgbFamily.AsusAuraGpu:
			if (variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EA())
			{
				shapeKind = GpuFamilyShapes.ShapeKind.AuraLegacy;
				break;
			}
			goto default;
		case RgbFamily.AsusEneGpu:
			if (variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ea())
			{
				shapeKind = GpuFamilyShapes.ShapeKind.Ene;
				break;
			}
			goto default;
		case RgbFamily.MsiGpu:
			if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB()))
			{
				if (variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb())
				{
					shapeKind = GpuFamilyShapes.ShapeKind.MsiV2;
					break;
				}
				goto default;
			}
			shapeKind = GpuFamilyShapes.ShapeKind.MsiV1;
			break;
		case RgbFamily.GigabyteGpu:
			if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EC()))
			{
				if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ec()))
				{
					if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dy()))
					{
						if (variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ED())
						{
							shapeKind = GpuFamilyShapes.ShapeKind.Blackwell;
							break;
						}
						goto default;
					}
					shapeKind = GpuFamilyShapes.ShapeKind.Fusion2Elite;
					break;
				}
				shapeKind = GpuFamilyShapes.ShapeKind.Fusion2;
				break;
			}
			shapeKind = GpuFamilyShapes.ShapeKind.Fusion1;
			break;
		case RgbFamily.SapphireGpu:
			if (variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ed())
			{
				shapeKind = GpuFamilyShapes.ShapeKind.SapphireV3;
				break;
			}
			goto default;
		case RgbFamily.ZotacGpu:
			if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE()))
			{
				if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb()))
				{
					if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee()))
					{
						if (variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF())
						{
							shapeKind = GpuFamilyShapes.ShapeKind.Zotac4A;
							break;
						}
						goto default;
					}
					shapeKind = GpuFamilyShapes.ShapeKind.ZotacRtx50;
					break;
				}
				shapeKind = GpuFamilyShapes.ShapeKind.ZotacV2;
				break;
			}
			shapeKind = GpuFamilyShapes.ShapeKind.ZotacTuring;
			break;
		default:
			shapeKind = GpuFamilyShapes.ShapeKind.None;
			break;
		}
		GpuFamilyShapes.ShapeKind shapeKind2 = shapeKind;
		if (shapeKind2 != 0)
		{
			return new GpuFamilyShapes(family, variant, shapeKind2);
		}
		return Deny;
	}
}
