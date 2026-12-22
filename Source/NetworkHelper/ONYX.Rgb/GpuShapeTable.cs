namespace ONYX.Rgb;

public static class GpuShapeTable
{
	private static readonly GpuFamilyShapes Deny = new GpuFamilyShapes(RgbFamily.GigabyteGpu, "", GpuFamilyShapes.ShapeKind.None);

	public static GpuFamilyShapes For(RgbFamily family, string variant)
	{
		GpuFamilyShapes.ShapeKind shapeKind;
		switch (family)
		{
		case RgbFamily.AsusAuraGpu:
			if (!(variant == "aura_legacy"))
			{
				goto IL_0138;
			}
			shapeKind = GpuFamilyShapes.ShapeKind.AuraLegacy;
			break;
		case RgbFamily.AsusEneGpu:
			if (!(variant == "ene"))
			{
				goto IL_0138;
			}
			shapeKind = GpuFamilyShapes.ShapeKind.Ene;
			break;
		case RgbFamily.MsiGpu:
			if (!(variant == "v1"))
			{
				if (!(variant == "v2"))
				{
					goto IL_0138;
				}
				shapeKind = GpuFamilyShapes.ShapeKind.MsiV2;
				break;
			}
			shapeKind = GpuFamilyShapes.ShapeKind.MsiV1;
			break;
		case RgbFamily.GigabyteGpu:
			switch (variant)
			{
			case "fusion1":
				break;
			case "fusion2":
				goto IL_0113;
			case "fusion2_elite":
				goto IL_0117;
			case "fusion2_blackwell":
				goto IL_011c;
			default:
				goto IL_0138;
			}
			shapeKind = GpuFamilyShapes.ShapeKind.Fusion1;
			break;
		case RgbFamily.SapphireGpu:
			if (!(variant == "v3"))
			{
				goto IL_0138;
			}
			shapeKind = GpuFamilyShapes.ShapeKind.SapphireV3;
			break;
		case RgbFamily.ZotacGpu:
			switch (variant)
			{
			case "turing":
				break;
			case "v2":
				goto IL_0129;
			case "rtx50":
				goto IL_012e;
			case "4a":
				goto IL_0133;
			default:
				goto IL_0138;
			}
			shapeKind = GpuFamilyShapes.ShapeKind.ZotacTuring;
			break;
		default:
			goto IL_0138;
			IL_0133:
			shapeKind = GpuFamilyShapes.ShapeKind.Zotac4A;
			break;
			IL_012e:
			shapeKind = GpuFamilyShapes.ShapeKind.ZotacRtx50;
			break;
			IL_0129:
			shapeKind = GpuFamilyShapes.ShapeKind.ZotacV2;
			break;
			IL_011c:
			shapeKind = GpuFamilyShapes.ShapeKind.Blackwell;
			break;
			IL_0117:
			shapeKind = GpuFamilyShapes.ShapeKind.Fusion2Elite;
			break;
			IL_0113:
			shapeKind = GpuFamilyShapes.ShapeKind.Fusion2;
			break;
			IL_0138:
			shapeKind = GpuFamilyShapes.ShapeKind.None;
			break;
		}
		GpuFamilyShapes.ShapeKind shapeKind2 = shapeKind;
		if (shapeKind2 != GpuFamilyShapes.ShapeKind.None)
		{
			return new GpuFamilyShapes(family, variant, shapeKind2);
		}
		return Deny;
	}
}
