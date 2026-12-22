using System;
using System.Runtime.CompilerServices;
using System.Text;
using SharpGen.Runtime;
using Vortice.D3DCompiler;
using Vortice.Direct3D;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class ShaderCompile
{
	private static bool _gapLogged;

	public unsafe static ReadOnlyMemory<byte> Compile(string hlsl, string entryPoint, string sourceName, string profile)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(hlsl);
		if (!_gapLogged && bytes.Length != hlsl.Length)
		{
			_gapLogged = true;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(96, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMP());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
			defaultInterpolatedStringHandler.AppendFormatted(hlsl.Length);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMp());
			defaultInterpolatedStringHandler.AppendFormatted(bytes.Length);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMQ());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMq());
		}
		fixed (byte* srcData = bytes)
		{
			Blob code;
			Blob errorMsgs;
			Result result = Compiler.Compile(srcData, new PointerUSize((nuint)bytes.Length), sourceName, null, null, entryPoint, profile, ShaderFlags.OptimizationLevel1, EffectFlags.None, out code, out errorMsgs);
			using (errorMsgs)
			{
				if (result.Failure || (object)code == null)
				{
					string text;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2;
					if ((object)errorMsgs == null)
					{
						defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(5, 1);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMR());
						defaultInterpolatedStringHandler2.AppendFormatted(result.Code, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
						text = defaultInterpolatedStringHandler2.ToStringAndClear();
					}
					else
					{
						text = errorMsgs.AsString();
					}
					string value = text;
					defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(30, 4);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMr());
					defaultInterpolatedStringHandler2.AppendFormatted(sourceName);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
					defaultInterpolatedStringHandler2.AppendFormatted(entryPoint);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
					defaultInterpolatedStringHandler2.AppendFormatted(profile);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkZ());
					defaultInterpolatedStringHandler2.AppendFormatted(value);
					throw new InvalidOperationException(defaultInterpolatedStringHandler2.ToStringAndClear());
				}
			}
			using (code)
			{
				return code.AsBytes();
			}
		}
	}
}
