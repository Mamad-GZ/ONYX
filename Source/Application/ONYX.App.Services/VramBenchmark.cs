using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Vortice.DXGI;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.Mathematics;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class VramBenchmark
{
	internal readonly record struct VramResult(double GbPerSec, long Errors, bool Ok, long FlippedBits = 0L, long SingleBit = 0L, long AddrLike = 0L)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GOZ());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GOz());
			builder.Append(GbPerSec.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esN());
			builder.Append(Errors.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgc());
			builder.Append(Ok.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoA());
			builder.Append(FlippedBits.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Goa());
			builder.Append(SingleBit.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoB());
			builder.Append(AddrLike.ToString());
			return true;
		}
	}

	private const long BufferBytes = 536870912L;

	private const int ElemBytes = 16;

	private const int Threads = 256;

	private const int Groups = 4096;

	private const int PassesPerBatch = 16;

	private const int ErrSlots = 4;

	private static readonly long ElemCount = 33554432L;

	private const string ShaderSource = "\nByteAddressBuffer  src : register(t0);\nRWByteAddressBuffer dst : register(u0);\nRWStructuredBuffer<uint> errors : register(u1);\n\ncbuffer Params : register(b0) { uint elemCount; uint seed; uint pad0; uint pad1; };\n\nstatic const uint TotalThreads = 256u * 4096u;\nstatic const uint BlockElems   = 4096u;   // بلوک\u0650 ۶۴KB: به\u200cاندازه\u0654 کافی بزرگ که burst\u0650 DRAM حفظ شود\n\n// الگوی قطعی از روی اندیس: هر عنصر مقدار\u0650 یکتا و قابل\u0650 بازتولید می\u200cگیرد، پس خطای آدرس\n// (چیپ اندیس را اشتباه بفهمد) هم مثل خطای داده دیده می\u200cشود.\nuint4 Pattern(uint i, uint s)\n{\n    uint h = i * 2654435761u + s;\n    h ^= h >> 15; h *= 2246822519u;\n    h ^= h >> 13; h *= 3266489917u;\n    h ^= h >> 16;\n    return uint4(h, h ^ 0xFFFFFFFFu, h * 16777619u, ~(h * 2654435761u));\n}\n\n[numthreads(256,1,1)]\nvoid CSFill(uint3 id : SV_DispatchThreadID)\n{\n    for (uint i = id.x; i < elemCount; i += TotalThreads)\n        dst.Store4(i * 16u, Pattern(i, seed));\n}\n\n// کپی\u0650 استریمی: هر عنصر یک\u200cبار خوانده و یک\u200cبار نوشته می\u200cشود ⇒ ترافیک\u0650 DRAM = 2×BufferBytes.\n// نوشتن خودش sink است، پس کامپایلر نمی\u200cتواند لودها را حذف کند.\n// ۴ لود\u0650 مستقل پیش از استورها (MLP): با یک لود\u0650 در پرواز به\u200cازای هر ترد، کرنل latency-bound\n// می\u200cشود نه bandwidth-bound — طبق قانون لیتل باید بایت\u0650 کافی در پرواز باشد تا DRAM اشباع شود.\n#define MLP 8\n[numthreads(256,1,1)]\nvoid CSCopy(uint3 id : SV_DispatchThreadID)\n{\n    for (uint i = id.x; i + (MLP - 1u) * TotalThreads < elemCount; i += MLP * TotalThreads)\n    {\n        uint4 v[MLP];\n        [unroll] for (uint k = 0; k < MLP; k++)\n            v[k] = src.Load4((i + k * TotalThreads) * 16u);\n        [unroll] for (uint k2 = 0; k2 < MLP; k2++)\n            dst.Store4((i + k2 * TotalThreads) * 16u, v[k2]);\n    }\n}\n\n// تشخیصی: فقط-خواندن با reduction (بدون استریم\u0650 نوشتن). اگر این خیلی سریع\u200cتر از CSCopy باشد،\n// گلوگاه مسیر\u0650 نوشتن\u0650 UAV است نه DRAM. انباشت در acc جلوی حذف\u0650 لودها توسط کامپایلر را می\u200cگیرد.\n[numthreads(256,1,1)]\nvoid CSRead(uint3 id : SV_DispatchThreadID)\n{\n    uint4 acc = 0;\n    for (uint i = id.x; i + (MLP - 1u) * TotalThreads < elemCount; i += MLP * TotalThreads)\n    {\n        [unroll] for (uint k = 0; k < MLP; k++)\n            acc += src.Load4((i + k * TotalThreads) * 16u);\n    }\n    if (acc.x == 0xDEADBEEFu && acc.y == 0xCAFEBABEu) // عملا\u064b هرگز؛ فقط تا acc زنده بماند\n    {\n        uint old; InterlockedAdd(errors[0], acc.z, old);\n    }\n}\n\n// ── آزمون\u0650 خطا به سبک\u0650 memtest_vulkan (zlib، GpuZelenograd/memtest_vulkan) ──\n// دو ایده\u0654 کلیدی که از آن\u200cجا وام گرفته شده:\n//  ۱) «write once at start but reread every time» — داده یک\u200cبار در آغاز نوشته می\u200cشود و بعد فقط\n//     بازخوانی. کپی\u0650 A→B→A هر پاس داده را «تازه» می\u200cکند و دقیقا\u064b خطاهای نگه\u200cداری/refresh را\n//     پنهان می\u200cکند؛ سلول باید مجبور شود داده را نگه دارد.\n//  ۲) «non-sequential series of medium-sized sequential blocks» — داخل\u0650 هر بلوک دسترسی\n//     coalesced می\u200cماند (پس پهنای\u200cباند حفظ می\u200cشود) ولی ترتیب\u0650 بلوک\u200cها جهش می\u200cکند تا باس\u0650 آدرس\n//     درگیر شود. اگر چیپ آدرس را اشتباه بفهمد، مقدار\u0650 خوانده\u200cشده آشغال\u0650 یک سلول\u0650 دیگر است.\n// nBlocks توان\u0650 ۲ است و ضرب\u0650 mod 2^k در یک عدد\u0650 فرد یک\u200cبه\u200cیک است ⇒ هر بلوک دقیقا\u064b یک\u200cبار.\nuint PermuteBlock(uint b, uint nBlocks)\n{\n    return (b * 2654435761u) & (nBlocks - 1u);\n}\n\n// شمارنده\u200cها: [0]=عناصر\u0650 مغایر  [1]=کل\u0650 بیت\u200cهای پریده  [2]=خطای تک\u200cبیتی  [3]=مشکوک به خطای آدرس\n[numthreads(256,1,1)]\nvoid CSVerify(uint3 id : SV_DispatchThreadID)\n{\n    uint nBlocks = elemCount / BlockElems;\n    uint group = id.x / 256u;          // اندیس\u0650 گروه\n    uint lane  = id.x % 256u;          // جایگاه داخل\u0650 گروه\n    uint nGroups = TotalThreads / 256u;\n\n    for (uint g = group; g < nBlocks; g += nGroups)\n    {\n        uint blk = PermuteBlock(g, nBlocks);\n        uint base = blk * BlockElems;\n        // داخل\u0650 بلوک: پیوسته و coalesced.\n        for (uint j = lane; j < BlockElems; j += 256u)\n        {\n            uint i = base + j;\n            uint4 v = src.Load4(i * 16u);\n            uint4 e = Pattern(i, seed);\n            uint4 x = v ^ e;\n            uint bits = countbits(x.x) + countbits(x.y) + countbits(x.z) + countbits(x.w);\n            if (bits > 0)\n            {\n                uint old;\n                InterlockedAdd(errors[0], 1u, old);\n                InterlockedAdd(errors[1], bits, old);\n                if (bits == 1u) InterlockedAdd(errors[2], 1u, old);\n                // آدرس\u0650 اشتباه ⇒ محتوای یک سلول\u0650 دیگر ⇒ بیت\u200cهای پریده تصادفی و پرتعداد.\n                if (bits >= 12u) InterlockedAdd(errors[3], 1u, old);\n            }\n        }\n    }\n}\n\n// تزریق\u0650 خطای مصنوعی: یک بیت از یک عنصر را وارونه می\u200cکند. آشکارساز\u0650 تست\u200cنشده بی\u200cارزش است —\n// این ثابت می\u200cکند CSVerify واقعا\u064b خطا را می\u200cبیند و می\u200cشمارد (همان کاری که خود\u0650 memtest_vulkan\n// با MEMTEST_VULKAN_EMULATE_WRITE_BUG_ITERATION می\u200cکند).\n[numthreads(1,1,1)]\nvoid CSInjectFault(uint3 id : SV_DispatchThreadID)\n{\n    uint i = elemCount / 3u;\n    uint4 v = Pattern(i, seed);\n    v.y ^= 0x00000040u;              // دقیقا\u064b یک بیت\n    dst.Store4(i * 16u, v);\n}\n\n// راستی\u200cآزمایی: هر عنصر با الگوی مورد انتظار مقایسه می\u200cشود؛ هر اختلاف شمارش می\u200cشود.\n[numthreads(256,1,1)]\nvoid CSCheck(uint3 id : SV_DispatchThreadID)\n{\n    for (uint i = id.x; i < elemCount; i += TotalThreads)\n    {\n        uint4 v = src.Load4(i * 16u);\n        uint4 e = Pattern(i, seed);\n        if (any(v != e))\n        {\n            uint old;\n            InterlockedAdd(errors[0], 1u, old);\n        }\n    }\n}";

	public static VramResult Run(TimeSpan duration, uint seed = 2654435769u, bool readOnly = false, bool verify = false, bool injectFault = false)
	{
		try
		{
			return RunCore(duration, seed, readOnly, verify, injectFault);
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsU());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return new VramResult(0.0, 0L, Ok: false, 0L, 0L, 0L);
		}
	}

	private static VramResult RunCore(TimeSpan duration, uint seed, bool readOnly, bool verify, bool injectFault)
	{
		if (!GpuRenderDevice.TryCreate(out ID3D11Device device, out ID3D11DeviceContext context) || (object)device == null || (object)context == null)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esu() + GpuRenderDevice.LastError);
			return new VramResult(0.0, 0L, Ok: false, 0L, 0L, 0L);
		}
		using (device)
		{
			using (context)
			{
				using ID3D11ComputeShader computeShader = device.CreateComputeShader(ShaderCompile.Compile(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsW()).Span);
				using ID3D11ComputeShader iD3D11ComputeShader2 = device.CreateComputeShader(ShaderCompile.Compile(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsW()).Span);
				using ID3D11ComputeShader computeShader3 = device.CreateComputeShader(ShaderCompile.Compile(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsW()).Span);
				using ID3D11ComputeShader iD3D11ComputeShader = device.CreateComputeShader(ShaderCompile.Compile(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsW()).Span);
				using ID3D11ComputeShader iD3D11ComputeShader3 = device.CreateComputeShader(ShaderCompile.Compile(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsW()).Span);
				using ID3D11ComputeShader computeShader2 = device.CreateComputeShader(ShaderCompile.Compile(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsW()).Span);
				ID3D11ComputeShader cs = ((!verify) ? (readOnly ? iD3D11ComputeShader : iD3D11ComputeShader2) : iD3D11ComputeShader3);
				using ID3D11Buffer buf = CreateRawBuffer(device, 536870912L);
				using ID3D11Buffer buf2 = CreateRawBuffer(device, 536870912L);
				using ID3D11ShaderResourceView iD3D11ShaderResourceView = CreateRawSrv(device, buf);
				using ID3D11ShaderResourceView iD3D11ShaderResourceView2 = CreateRawSrv(device, buf2);
				using ID3D11UnorderedAccessView iD3D11UnorderedAccessView = CreateRawUav(device, buf);
				using ID3D11UnorderedAccessView iD3D11UnorderedAccessView3 = CreateRawUav(device, buf2);
				ID3D11Device iD3D11Device = device;
				BufferDescription description = new BufferDescription
				{
					ByteWidth = 16u,
					Usage = ResourceUsage.Default,
					BindFlags = BindFlags.UnorderedAccess,
					MiscFlags = ResourceOptionFlags.BufferStructured,
					StructureByteStride = 4u
				};
				using ID3D11Buffer iD3D11Buffer = iD3D11Device.CreateBuffer(in description);
				using ID3D11UnorderedAccessView iD3D11UnorderedAccessView2 = device.CreateUnorderedAccessView(iD3D11Buffer, new UnorderedAccessViewDescription
				{
					Format = Format.Unknown,
					ViewDimension = UnorderedAccessViewDimension.Buffer,
					Buffer = new BufferUnorderedAccessView
					{
						FirstElement = 0u,
						NumElements = 4u
					}
				});
				ID3D11Device iD3D11Device2 = device;
				description = new BufferDescription
				{
					ByteWidth = 16u,
					Usage = ResourceUsage.Staging,
					CPUAccessFlags = CpuAccessFlags.Read
				};
				using ID3D11Buffer iD3D11Buffer3 = iD3D11Device2.CreateBuffer(in description);
				ID3D11Device iD3D11Device3 = device;
				description = new BufferDescription
				{
					ByteWidth = 16u,
					Usage = ResourceUsage.Default,
					BindFlags = BindFlags.ConstantBuffer
				};
				using ID3D11Buffer iD3D11Buffer2 = iD3D11Device3.CreateBuffer(in description);
				uint[] data = new uint[4]
				{
					(uint)ElemCount,
					seed,
					0u,
					0u
				};
				context.UpdateSubresource(data, iD3D11Buffer2);
				context.CSSetConstantBuffer(0u, iD3D11Buffer2);
				using ID3D11Query iD3D11Query = device.CreateQuery(new QueryDescription(QueryType.Event));
				context.CSSetShader(computeShader);
				context.CSSetUnorderedAccessViews(0u, new ID3D11UnorderedAccessView[2] { iD3D11UnorderedAccessView, iD3D11UnorderedAccessView2 });
				context.Dispatch(4096u, 1u, 1u);
				WaitGpu(context, iD3D11Query);
				context.ClearUnorderedAccessView(iD3D11UnorderedAccessView2, new Int4(0, 0, 0, 0));
				if (injectFault)
				{
					context.CSSetShader(computeShader2);
					context.CSSetUnorderedAccessViews(0u, new ID3D11UnorderedAccessView[2] { iD3D11UnorderedAccessView, iD3D11UnorderedAccessView2 });
					context.Dispatch(1u, 1u, 1u);
					WaitGpu(context, iD3D11Query);
				}
				Stopwatch stopwatch = Stopwatch.StartNew();
				while (stopwatch.Elapsed < TimeSpan.FromSeconds(2.0))
				{
					StreamPass(context, cs, iD3D11ShaderResourceView, iD3D11UnorderedAccessView3, iD3D11UnorderedAccessView2);
					StreamPass(context, cs, verify ? iD3D11ShaderResourceView : iD3D11ShaderResourceView2, verify ? iD3D11UnorderedAccessView3 : iD3D11UnorderedAccessView, iD3D11UnorderedAccessView2);
					WaitGpu(context, iD3D11Query);
				}
				using ID3D11Query iD3D11Query2 = device.CreateQuery(new QueryDescription(QueryType.Event));
				ID3D11Query[] array = new ID3D11Query[2] { iD3D11Query, iD3D11Query2 };
				bool[] array2 = new bool[2];
				int num = 0;
				long num2 = 0L;
				Stopwatch stopwatch2 = Stopwatch.StartNew();
				while (stopwatch2.Elapsed < duration)
				{
					if (array2[num])
					{
						WaitGpu2(context, array[num]);
						array2[num] = false;
						num2 += 16;
					}
					for (int i = 0; i < 8; i++)
					{
						StreamPass(context, cs, iD3D11ShaderResourceView, iD3D11UnorderedAccessView3, iD3D11UnorderedAccessView2);
						StreamPass(context, cs, verify ? iD3D11ShaderResourceView : iD3D11ShaderResourceView2, verify ? iD3D11UnorderedAccessView3 : iD3D11UnorderedAccessView, iD3D11UnorderedAccessView2);
					}
					context.End(array[num]);
					context.Flush();
					array2[num] = true;
					num ^= 1;
				}
				for (int j = 0; j < 2; j++)
				{
					if (array2[j])
					{
						WaitGpu2(context, array[j]);
						num2 += 16;
					}
				}
				stopwatch2.Stop();
				double num3 = (double)(num2 * 536870912) * ((readOnly || verify) ? 1.0 : 2.0) / stopwatch2.Elapsed.TotalSeconds / 1000000000.0;
				if (!verify)
				{
					context.CSSetShader(computeShader3);
					context.CSSetUnorderedAccessViews(0u, new ID3D11UnorderedAccessView[2] { iD3D11UnorderedAccessView3, iD3D11UnorderedAccessView2 });
					context.ClearUnorderedAccessView(iD3D11UnorderedAccessView2, new Int4(0, 0, 0, 0));
					context.CSSetShaderResource(0u, iD3D11ShaderResourceView);
					context.Dispatch(4096u, 1u, 1u);
					WaitGpu(context, iD3D11Query);
				}
				context.CopyResource(iD3D11Buffer3, iD3D11Buffer);
				MappedSubresource mappedSubresource = context.Map(iD3D11Buffer3, 0u, MapMode.Read, Vortice.Direct3D11.MapFlags.None);
				int[] array3 = new int[4];
				Marshal.Copy(mappedSubresource.DataPointer, array3, 0, 4);
				context.Unmap(iD3D11Buffer3, 0u);
				long num4 = (uint)array3[0];
				long num5 = (uint)array3[1];
				long num6 = (uint)array3[2];
				long num7 = (uint)array3[3];
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 7);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsZ());
				defaultInterpolatedStringHandler.AppendFormatted(num3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPU());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esz());
				defaultInterpolatedStringHandler.AppendFormatted(stopwatch2.Elapsed.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIg());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETA());
				defaultInterpolatedStringHandler.AppendFormatted(num4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETa());
				defaultInterpolatedStringHandler.AppendFormatted(num5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETB());
				defaultInterpolatedStringHandler.AppendFormatted(num6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ETb());
				defaultInterpolatedStringHandler.AppendFormatted(num7);
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return new VramResult(num3, num4, Ok: true, num5, num6, num7);
			}
		}
	}

	private static void StreamPass(ID3D11DeviceContext ctx, ID3D11ComputeShader cs, ID3D11ShaderResourceView src, ID3D11UnorderedAccessView dst, ID3D11UnorderedAccessView err)
	{
		ctx.CSSetShader(cs);
		ctx.CSSetUnorderedAccessViews(0u, new ID3D11UnorderedAccessView[2] { dst, err });
		ctx.CSSetShaderResource(0u, src);
		ctx.Dispatch(4096u, 1u, 1u);
	}

	private static ID3D11Buffer CreateRawBuffer(ID3D11Device device, long bytes)
	{
		BufferDescription bufferDescription = default(BufferDescription);
		bufferDescription.ByteWidth = (uint)bytes;
		bufferDescription.Usage = ResourceUsage.Default;
		bufferDescription.BindFlags = BindFlags.ShaderResource | BindFlags.UnorderedAccess;
		bufferDescription.MiscFlags = ResourceOptionFlags.BufferAllowRawViews;
		BufferDescription description = bufferDescription;
		return device.CreateBuffer(in description);
	}

	private static ID3D11ShaderResourceView CreateRawSrv(ID3D11Device device, ID3D11Buffer buf)
	{
		return device.CreateShaderResourceView(buf, new ShaderResourceViewDescription
		{
			Format = Format.R32_Typeless,
			ViewDimension = ShaderResourceViewDimension.BufferExtended,
			BufferEx = new BufferExtendedShaderResourceView
			{
				FirstElement = 0u,
				NumElements = 134217728u,
				Flags = BufferExtendedShaderResourceViewFlags.Raw
			}
		});
	}

	private static ID3D11UnorderedAccessView CreateRawUav(ID3D11Device device, ID3D11Buffer buf)
	{
		return device.CreateUnorderedAccessView(buf, new UnorderedAccessViewDescription
		{
			Format = Format.R32_Typeless,
			ViewDimension = UnorderedAccessViewDimension.Buffer,
			Buffer = new BufferUnorderedAccessView
			{
				FirstElement = 0u,
				NumElements = 134217728u,
				Flags = BufferUnorderedAccessViewFlags.Raw
			}
		});
	}

	private static void WaitGpu(ID3D11DeviceContext ctx, ID3D11Query query)
	{
		ctx.End(query);
		ctx.Flush();
		WaitGpu2(ctx, query);
	}

	private static void WaitGpu2(ID3D11DeviceContext ctx, ID3D11Query query)
	{
		int result;
		while (!ctx.GetData((ID3D11Asynchronous)query, out result) || result == 0)
		{
			Thread.Sleep(0);
		}
	}
}
