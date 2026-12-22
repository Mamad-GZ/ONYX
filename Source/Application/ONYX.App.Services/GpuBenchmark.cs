using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using ONYX.App.Engine;
using SharpGen.Runtime;
using Vortice.DXGI;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class GpuBenchmark
{
	private const int Size = 2048;

	private const int SrcSize = 4096;

	private const int Batch = 40;

	internal const string LightCoveredWorkload = "continuous-light-chain-64x8192-v1";

	private const int LightTargetSize = 64;

	private const string LightShaderSource = "\nfloat4 PSMain(float4 pos : SV_Position) : SV_Target\n{\n    float a = frac(pos.x * 0.0137 + pos.y * 0.0071);\n    float b = frac(pos.y * 0.0173 + pos.x * 0.0031);\n    // Dependent arithmetic keeps each wave working without texture streaming.\n    // Neither chain can be folded to a constant; both reach the final readback.\n    [loop] for (int i = 0; i < 8192; i++)\n    {\n        a = frac(a * 1.6180339 + b);\n        b = frac(b * 1.3247179 + a * 0.061 + 0.007);\n    }\n    return float4(a, b, frac(a * 0.37 + b * 0.11), 1);\n}";

	private const string ShaderSource = "\nTexture2D srcTex : register(t0);\nSamplerState smp : register(s0); // point/wrap — خوانش بیت\u200cبه\u200cبیت قطعی\n\nstruct VSOut { float4 pos : SV_Position; };\n\nVSOut VSMain(uint id : SV_VertexID)\n{\n    // مثلث تمام\u200cصفحه بدون vertex buffer.\n    float2 uv = float2((id << 1) & 2, id & 2);\n    VSOut o;\n    o.pos = float4(uv * float2(2, -2) + float2(-1, 1), 0, 1);\n    return o;\n}\n\n// پاس\u0650 یک\u200cباره\u0654 پر کردن بافت منبع — الگوی ALU قطعی (بدون ورودی خارجی).\nfloat4 PSFill(float4 pos : SV_Position) : SV_Target\n{\n    float2 uv = pos.xy / 4096.0;\n    float a = uv.x * 3.1 + uv.y;\n    [loop] for (int i = 0; i < 24; i++)\n    {\n        a = sin(a * 1.37 + 0.31) + cos(a * 0.71 - uv.y);\n        a = frac(a * 0.5 + uv.x) + a * 0.25;\n    }\n    return float4(frac(a), frac(a * 0.37), frac(a * 0.11), 1);\n}\n\n// حلقه\u0654 اصلی: ۴ تپ\u0650 «مستقل» (موازی — پهنای باند حافظه بدون گلوگاه latency؛ نسخه\u0654 وابسته\n// کل بنچ را latency-bound و کلاک\u200cناحساس می\u200cکرد) + زنجیره\u0654 بلند\u0650 FMA (پایپ FP32 اصلی —\n// پرمصرف و حساس به کلاک هسته؛ sin/cos واحد\u0650 کم\u200cمصرف\u0650 SFU را درگیر می\u200cکرد). قطعی برای CRC.\nfloat4 PSMain(float4 pos : SV_Position) : SV_Target\n{\n    float2 p = pos.xy;\n    float4 acc = 0;\n    // ۴ تپ\u0650 محلی\u0650 coalesced: کل بافت 64MB هر فریم استریم می\u200cشود (ترافیک واقعی DRAM) ولی\n    // بدون تضخیم\u0650 کش\u200cلاین\u0650 دسترسی تصادفی — که بنچ را memory-bound و کلاک\u200cناحساس می\u200cکرد.\n    [unroll] for (int t = 0; t < 4; t++)\n    {\n        float2 uv = frac((p * 2.0 + float2(t * 17.0, t * 29.0)) / 4096.0);\n        acc += srcTex.SampleLevel(smp, uv, 0);\n    }\n    float a = frac(acc.x + p.x * 0.001);\n    float b = frac(acc.y + p.y * 0.0013);\n    // زنجیره\u0654 مسلط\u0650 FMA (ILP=2): زمان\u0650 فریم را ALU تعیین می\u200cکند → امتیاز تابع\u0650 کلاک هسته.\n    [loop] for (int i = 0; i < 384; i++)\n    {\n        a = frac(a * 1.6180339 + b);\n        b = frac(b * 1.3247179 + acc.z * 0.061 + 0.007);\n    }\n    return float4(a, b, frac(a * 0.37 + b * 0.11), 1);\n}";

	public const string StallMarker = "stall";

	internal const int LightBusyMs = 8;

	private static readonly TimeSpan WaitGpuCeiling = TimeSpan.FromSeconds(8.0);

	internal static LightWorkTrace? LastLightWorkTrace { get; private set; }

	internal static string LastLightCoverageUnavailable { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[DllImport("winmm.dll")]
	private static extern uint timeBeginPeriod(uint uPeriod);

	[DllImport("winmm.dll")]
	private static extern uint timeEndPeriod(uint uPeriod);

	public static double ScoreMpxPerSec(TimeSpan duration)
	{
		try
		{
			timeBeginPeriod(1u);
			try
			{
				return RunCore(duration, withHash: false).Mpx;
			}
			finally
			{
				timeEndPeriod(1u);
			}
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEo());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return 0.0;
		}
	}

	public static (double Mpx, string Hash) ScoreAndHash(TimeSpan duration)
	{
		try
		{
			timeBeginPeriod(1u);
			try
			{
				return RunCore(duration, withHash: true);
			}
			finally
			{
				timeEndPeriod(1u);
			}
		}
		catch (TimeoutException ex)
		{
			bool flag = ex.Message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEP(), StringComparison.OrdinalIgnoreCase);
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEp() + ex.Message + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEQ() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dER() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEq()));
			return (Mpx: 0.0, Hash: flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx());
		}
		catch (Exception ex2)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEr());
			defaultInterpolatedStringHandler.AppendFormatted(ex2.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex2.Message);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return (Mpx: 0.0, Hash: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	public static (double Mpx, string Hash) ScoreAndHashBurst(TimeSpan duration)
	{
		try
		{
			timeBeginPeriod(1u);
			try
			{
				return RunCore(duration, withHash: true, burst: true);
			}
			finally
			{
				timeEndPeriod(1u);
			}
		}
		catch (TimeoutException ex)
		{
			bool flag = ex.Message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEP(), StringComparison.OrdinalIgnoreCase);
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dES() + ex.Message + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEQ() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dER() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEq()));
			return (Mpx: 0.0, Hash: flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx());
		}
		catch (Exception ex2)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEs());
			defaultInterpolatedStringHandler.AppendFormatted(ex2.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex2.Message);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return (Mpx: 0.0, Hash: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	public static (double Mpx, string Hash) ScoreAndHashLight(TimeSpan duration)
	{
		try
		{
			timeBeginPeriod(1u);
			try
			{
				return RunCore(duration, withHash: true, burst: false, light: true);
			}
			finally
			{
				timeEndPeriod(1u);
			}
		}
		catch (TimeoutException ex)
		{
			bool flag = ex.Message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEP(), StringComparison.OrdinalIgnoreCase);
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dET() + ex.Message + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEQ() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dER() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEq()));
			return (Mpx: 0.0, Hash: flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx());
		}
		catch (Exception ex2)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEt());
			defaultInterpolatedStringHandler.AppendFormatted(ex2.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex2.Message);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return (Mpx: 0.0, Hash: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	public static (double Mpx, string Hash) ScoreAndHashLightCovered(TimeSpan duration)
	{
		LastLightWorkTrace = null;
		LastLightCoverageUnavailable = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		try
		{
			if (duration <= TimeSpan.Zero || duration > TimeSpan.FromSeconds(120.0))
			{
				throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEU());
			}
			timeBeginPeriod(1u);
			try
			{
				return RunCore(duration, withHash: true, burst: false, light: false, lightCovered: true);
			}
			finally
			{
				timeEndPeriod(1u);
			}
		}
		catch (TimeoutException ex)
		{
			bool flag = ex.Message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEP(), StringComparison.OrdinalIgnoreCase);
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEu() + ex.Message + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEQ() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dER() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEq()));
			return (Mpx: 0.0, Hash: flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx());
		}
		catch (Exception ex2) when (IsDeviceFailureHResult(ex2.HResult))
		{
			TdrWatchService.NoteAppObservedReset(ex2.HResult, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEV());
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEv());
			defaultInterpolatedStringHandler.AppendFormatted(ex2.HResult, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex2.Message);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return (Mpx: 0.0, Hash: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		catch (Exception ex3)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(39, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEW());
			defaultInterpolatedStringHandler2.AppendFormatted(ex3.GetType().Name);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler2.AppendFormatted(ex3.Message);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
			LastLightCoverageUnavailable = ex3.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex3.Message;
			return (Mpx: 0.0, Hash: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	internal static bool IsDeviceFailureHResult(int hr)
	{
		if (hr != -2005270523 && hr != -2005270522)
		{
			return hr == -2005270521;
		}
		return true;
	}

	internal static int LightUnitFrames(double batchMs, int batchFrames)
	{
		if (batchMs <= 0.0 || batchFrames <= 0)
		{
			return 1;
		}
		double num = batchMs / (double)batchFrames;
		return Math.Clamp((int)Math.Round(8.0 / num), 1, batchFrames);
	}

	internal static void ClaimCpuForSubmission()
	{
		try
		{
			using Process process = Process.GetCurrentProcess();
			process.PriorityClass = ProcessPriorityClass.AboveNormal;
			HardwareOptimizationService.DisablePowerThrottling(process);
			Thread.CurrentThread.Priority = ThreadPriority.AboveNormal;
		}
		catch
		{
		}
	}

	private static (double Mpx, string Hash) RunCore(TimeSpan duration, bool withHash, bool burst = false, bool light = false, bool lightCovered = false)
	{
		LastLightWorkTrace = null;
		LastLightCoverageUnavailable = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (!GpuRenderDevice.TryCreate(out ID3D11Device device, out ID3D11DeviceContext context) || (object)device == null || (object)context == null)
		{
			if (lightCovered)
			{
				LastLightCoverageUnavailable = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEw() + GpuRenderDevice.LastError;
			}
			return (Mpx: 0.0, Hash: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (device)
		{
			using (context)
			{
				LightWorkTrace lightWorkTrace = (lightCovered ? IdentifyLightHardware(device, duration.TotalSeconds) : null);
				ReadOnlyMemory<byte> readOnlyMemory = ShaderCompile.Compile(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEY());
				ReadOnlyMemory<byte> readOnlyMemory2 = ShaderCompile.Compile(lightCovered ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEz());
				ReadOnlyMemory<byte> readOnlyMemory3 = ShaderCompile.Compile(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEz());
				using ID3D11VertexShader vertexShader = device.CreateVertexShader(readOnlyMemory.Span);
				using ID3D11PixelShader pixelShader2 = device.CreatePixelShader(readOnlyMemory2.Span);
				using ID3D11PixelShader pixelShader = device.CreatePixelShader(readOnlyMemory3.Span);
				uint num = (lightCovered ? 64u : 2048u);
				uint num2 = (lightCovered ? 1u : 4096u);
				Texture2DDescription texture2DDescription = default(Texture2DDescription);
				texture2DDescription.Width = num;
				texture2DDescription.Height = num;
				texture2DDescription.MipLevels = 1u;
				texture2DDescription.ArraySize = 1u;
				texture2DDescription.Format = Format.R8G8B8A8_UNorm;
				texture2DDescription.SampleDescription = new SampleDescription(1u, 0u);
				texture2DDescription.Usage = ResourceUsage.Default;
				texture2DDescription.BindFlags = BindFlags.RenderTarget;
				Texture2DDescription description = texture2DDescription;
				using ID3D11Texture2D iD3D11Texture2D = device.CreateTexture2D(in description);
				using ID3D11RenderTargetView renderTargetView2 = device.CreateRenderTargetView(iD3D11Texture2D);
				texture2DDescription = default(Texture2DDescription);
				texture2DDescription.Width = num2;
				texture2DDescription.Height = num2;
				texture2DDescription.MipLevels = 1u;
				texture2DDescription.ArraySize = 1u;
				texture2DDescription.Format = Format.R8G8B8A8_UNorm;
				texture2DDescription.SampleDescription = new SampleDescription(1u, 0u);
				texture2DDescription.Usage = ResourceUsage.Default;
				texture2DDescription.BindFlags = BindFlags.ShaderResource | BindFlags.RenderTarget;
				Texture2DDescription description2 = texture2DDescription;
				using ID3D11Texture2D resource = device.CreateTexture2D(in description2);
				using ID3D11RenderTargetView renderTargetView = device.CreateRenderTargetView(resource);
				using ID3D11ShaderResourceView shaderResourceView = device.CreateShaderResourceView(resource);
				using ID3D11SamplerState sampler = device.CreateSamplerState(new SamplerDescription(Filter.MinMagMipPoint, TextureAddressMode.Wrap, TextureAddressMode.Wrap, TextureAddressMode.Wrap));
				using ID3D11Query iD3D11Query = device.CreateQuery(new QueryDescription(QueryType.Event));
				using ID3D11Query iD3D11Query2 = device.CreateQuery(new QueryDescription(QueryType.Event));
				context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
				context.VSSetShader(vertexShader);
				context.OMSetRenderTargets(renderTargetView);
				context.RSSetViewport(0f, 0f, num2, num2);
				context.PSSetShader(pixelShader);
				context.Draw(3u, 0u);
				WaitGpu(context, iD3D11Query);
				context.OMSetRenderTargets(renderTargetView2);
				context.RSSetViewport(0f, 0f, num, num);
				context.PSSetShader(pixelShader2);
				context.PSSetShaderResource(0u, shaderResourceView);
				context.PSSetSampler(0u, sampler);
				for (int i = 0; i < 80; i++)
				{
					context.Draw(3u, 0u);
				}
				WaitGpu(context, iD3D11Query, 2);
				long num3 = 0L;
				ID3D11Query[] array = new ID3D11Query[2] { iD3D11Query, iD3D11Query2 };
				bool[] array2 = new bool[2];
				int num4 = 0;
				long startedTick = (lightCovered ? Environment.TickCount64 : 0);
				Stopwatch stopwatch = Stopwatch.StartNew();
				Stopwatch stopwatch2 = (burst ? Stopwatch.StartNew() : null);
				bool flag = true;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
				if (light)
				{
					Stopwatch stopwatch3 = Stopwatch.StartNew();
					for (int j = 0; j < 40; j++)
					{
						context.Draw(3u, 0u);
					}
					WaitGpu(context, iD3D11Query);
					num3 += 40;
					int num5 = LightUnitFrames(stopwatch3.Elapsed.TotalMilliseconds, 40);
					TimeSpan zero = TimeSpan.Zero;
					while (stopwatch.Elapsed < duration)
					{
						TimeSpan elapsed = stopwatch.Elapsed;
						for (int k = 0; k < num5; k++)
						{
							context.Draw(3u, 0u);
						}
						WaitGpu(context, iD3D11Query);
						num3 += num5;
						TimeSpan timeSpan = stopwatch.Elapsed - elapsed;
						zero += timeSpan;
						Thread.Sleep(Math.Max(1, (int)Math.Round(timeSpan.TotalMilliseconds)));
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dea());
					defaultInterpolatedStringHandler.AppendFormatted(num5);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deB());
					defaultInterpolatedStringHandler.AppendFormatted(zero.TotalMilliseconds / Math.Max(1.0, stopwatch.Elapsed.TotalMilliseconds) * 100.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deb());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				while (!light && stopwatch.Elapsed < duration)
				{
					if (stopwatch2 != null && stopwatch2.ElapsedMilliseconds >= 250)
					{
						if (flag)
						{
							for (int l = 0; l < 2; l++)
							{
								if (array2[l])
								{
									WaitGpu(context, array[l], 1, lightCovered);
									array2[l] = false;
									num3 += 40;
								}
							}
							Thread.Sleep(250);
						}
						flag = !flag;
						stopwatch2.Restart();
					}
					if (array2[num4])
					{
						WaitGpu(context, array[num4], 1, lightCovered);
						array2[num4] = false;
						num3 += 40;
					}
					for (int m = 0; m < 40; m++)
					{
						context.Draw(3u, 0u);
					}
					context.End(array[num4]);
					context.Flush();
					array2[num4] = true;
					num4 ^= 1;
				}
				for (int n = 0; n < 2; n++)
				{
					int num6 = (num4 + n) & 1;
					if (array2[num6])
					{
						WaitGpu(context, array[num6], 1, lightCovered);
						array2[num6] = false;
						num3 += 40;
					}
				}
				stopwatch.Stop();
				long endedTick = (lightCovered ? Environment.TickCount64 : 0);
				double num7 = (double)num3 * (double)(num * num) / stopwatch.Elapsed.TotalSeconds / 1000000.0;
				string text = (withHash ? HashFrame(device, context, iD3D11Texture2D) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deC());
				defaultInterpolatedStringHandler.AppendFormatted(num3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHQ());
				defaultInterpolatedStringHandler.AppendFormatted(stopwatch.Elapsed.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dec());
				defaultInterpolatedStringHandler.AppendFormatted(num7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deD());
				defaultInterpolatedStringHandler.AppendFormatted(withHash ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ded() + text) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				if ((object)lightWorkTrace != null && double.IsFinite(num7) && num7 > 0.0 && text.Length == 16 && text.All(char.IsAsciiHexDigit))
				{
					LastLightWorkTrace = lightWorkTrace with
					{
						StartedTick = startedTick,
						EndedTick = endedTick
					};
				}
				return (Mpx: num7, Hash: text);
			}
		}
	}

	private static LightWorkTrace IdentifyLightHardware(ID3D11Device device, double seconds)
	{
		using IDXGIDevice iDXGIDevice = device.QueryInterface<IDXGIDevice>();
		using IDXGIAdapter iDXGIAdapter = iDXGIDevice.GetAdapter();
		using IDXGIAdapter1 iDXGIAdapter2 = iDXGIAdapter.QueryInterface<IDXGIAdapter1>();
		AdapterDescription1 description = iDXGIAdapter2.Description1;
		if ((description.Flags & AdapterFlags.Software) != 0 || description.VendorId == 5140)
		{
			throw new NotSupportedException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deE());
		}
		if (GpuInfo.PrimaryAdapterIndex >= 0)
		{
			using IDXGIFactory1 iDXGIFactory = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
			if (iDXGIFactory.EnumAdapters1((uint)GpuInfo.PrimaryAdapterIndex, out var adapterOut).Failure || (object)adapterOut == null)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dee());
			}
			using (adapterOut)
			{
				if (adapterOut.Description1.Luid != description.Luid)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deF());
				}
			}
		}
		string text = description.Description.Trim();
		long num = ((long)description.Luid.HighPart << 32) | description.Luid.LowPart;
		if (string.IsNullOrWhiteSpace(text) || num == 0L)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.def());
		}
		return new LightWorkTrace(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deG(), text, description.VendorId, description.DeviceId, description.SubsystemId, num, 0L, 0L, seconds);
	}

	private static string HashFrame(ID3D11Device device, ID3D11DeviceContext context, ID3D11Texture2D target)
	{
		try
		{
			Texture2DDescription description = target.Description;
			Texture2DDescription texture2DDescription = default(Texture2DDescription);
			texture2DDescription.Width = description.Width;
			texture2DDescription.Height = description.Height;
			texture2DDescription.MipLevels = 1u;
			texture2DDescription.ArraySize = 1u;
			texture2DDescription.Format = Format.R8G8B8A8_UNorm;
			texture2DDescription.SampleDescription = new SampleDescription(1u, 0u);
			texture2DDescription.Usage = ResourceUsage.Staging;
			texture2DDescription.CPUAccessFlags = CpuAccessFlags.Read;
			Texture2DDescription description2 = texture2DDescription;
			using ID3D11Texture2D iD3D11Texture2D = device.CreateTexture2D(in description2);
			context.CopyResource(iD3D11Texture2D, target);
			MappedSubresource mappedSubresource = context.Map(iD3D11Texture2D, 0u);
			try
			{
				using IncrementalHash incrementalHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
				byte[] array = new byte[description.Width * 4];
				for (int i = 0; i < description.Height; i++)
				{
					Marshal.Copy(IntPtr.Add(mappedSubresource.DataPointer, i * (int)mappedSubresource.RowPitch), array, 0, array.Length);
					incrementalHash.AppendData(array);
				}
				return Convert.ToHexString(incrementalHash.GetHashAndReset()).Substring(0, 16);
			}
			finally
			{
				context.Unmap(iD3D11Texture2D, 0u);
			}
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deg());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}

	private static void WaitGpu(ID3D11DeviceContext context, ID3D11Query query, int batchUnits = 1, bool queryAlreadyIssued = false)
	{
		if (!queryAlreadyIssued)
		{
			context.End(query);
			context.Flush();
		}
		TimeSpan timeSpan = WaitGpuCeiling * Math.Max(1, batchUnits);
		SpinWait spinWait = default(SpinWait);
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (true)
		{
			bool flag;
			if (!queryAlreadyIssued)
			{
				if (!context.GetData((ID3D11Asynchronous)query, out int result))
				{
					goto IL_0061;
				}
				flag = result == 0;
			}
			else
			{
				if (!context.GetData<int>(query, AsyncGetDataFlags.DoNotFlush, out var result2))
				{
					goto IL_0061;
				}
				flag = result2 == 0;
			}
			if (!flag)
			{
				break;
			}
			goto IL_0061;
			IL_0061:
			if (stopwatch.Elapsed > timeSpan)
			{
				string value = DeviceRemovedText(context);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deH());
				defaultInterpolatedStringHandler.AppendFormatted(batchUnits);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deh());
				defaultInterpolatedStringHandler.AppendFormatted(timeSpan.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				throw new TimeoutException(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			spinWait.SpinOnce(-1);
		}
	}

	private static string DeviceRemovedText(ID3D11DeviceContext context)
	{
		try
		{
			Result deviceRemovedReason = context.Device.DeviceRemovedReason;
			if (deviceRemovedReason.Failure)
			{
				TdrWatchService.NoteAppObservedReset(deviceRemovedReason.Code, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxr());
			}
			string result;
			if (!deviceRemovedReason.Failure)
			{
				result = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deI());
				defaultInterpolatedStringHandler.AppendFormatted(deviceRemovedReason.Code, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dei());
				result = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			return result;
		}
		catch
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}
}
