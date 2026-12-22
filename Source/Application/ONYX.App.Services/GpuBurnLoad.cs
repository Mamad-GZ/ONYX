using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Vortice.DXGI;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class GpuBurnLoad
{
	public readonly record struct BurnConfig(int View, int Accum, int Iters, int Taps, bool Sfu)
	{
		public override string ToString()
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsJ());
			defaultInterpolatedStringHandler.AppendFormatted(View);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvo());
			defaultInterpolatedStringHandler.AppendFormatted(Accum);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvP());
			defaultInterpolatedStringHandler.AppendFormatted(Iters);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvp());
			defaultInterpolatedStringHandler.AppendFormatted(Taps);
			defaultInterpolatedStringHandler.AppendFormatted(Sfu ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvq());
			builder.Append(View.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvR());
			builder.Append(Accum.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvr());
			builder.Append(Iters.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvS());
			builder.Append(Taps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvs());
			builder.Append(Sfu.ToString());
			return true;
		}
	}

	private const int SrcSize = 4096;

	private const int MaxRt = 4096;

	public const int LevelSeconds = 6;

	private const double TargetBatchMs = 120.0;

	private static readonly BurnConfig[] Levels = new BurnConfig[4]
	{
		new BurnConfig(2048, 4, 256, 2, Sfu: false),
		new BurnConfig(2048, 8, 384, 2, Sfu: false),
		new BurnConfig(3072, 12, 512, 2, Sfu: false),
		new BurnConfig(3072, 16, 512, 4, Sfu: false)
	};

	private const string CommonHlsl = "\nTexture2D srcTex : register(t0);\nSamplerState smp : register(s0);\n\nstruct VSOut { float4 pos : SV_Position; };\n\nVSOut VSMain(uint id : SV_VertexID)\n{\n    float2 uv = float2((id << 1) & 2, id & 2);\n    VSOut o;\n    o.pos = float4(uv * float2(2, -2) + float2(-1, 1), 0, 1);\n    return o;\n}\n\n// پرکردن\u0650 یک\u200cباره\u0654 بافت\u0650 منبع (محتوایش مهم نیست، فقط باید غیرصفر و پرتنوع باشد).\nfloat4 PSFill(float4 pos : SV_Position) : SV_Target\n{\n    float2 uv = pos.xy / 4096.0;\n    float a = uv.x * 3.1 + uv.y;\n    [loop] for (int i = 0; i < 24; i++)\n    {\n        a = sin(a * 1.37 + 0.31) + cos(a * 0.71 - uv.y);\n        a = frac(a * 0.5 + uv.x) + a * 0.25;\n    }\n    return float4(frac(a), frac(a * 0.37), frac(a * 0.11), 1);\n}\n";

	[DllImport("winmm.dll")]
	private static extern uint timeBeginPeriod(uint uPeriod);

	[DllImport("winmm.dll")]
	private static extern uint timeEndPeriod(uint uPeriod);

	private static string BurnPs(BurnConfig c)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		for (int i = 0; i < c.Accum; i++)
		{
			StringBuilder stringBuilder4 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder4;
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(28, 4, stringBuilder4, invariantCulture);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dek());
			handler.AppendFormatted(i);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deL());
			handler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.del()[i % 4]);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deM());
			handler.AppendFormatted((i % 2 == 0) ? 'x' : 'y');
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dem());
			handler.AppendFormatted(0.0011 + (double)i * 0.0003, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deN());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.den());
			stringBuilder5.Append(invariantCulture, ref handler);
			stringBuilder4 = stringBuilder2;
			StringBuilder stringBuilder6 = stringBuilder4;
			handler = new StringBuilder.AppendInterpolatedStringHandler(28, 3, stringBuilder4);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deO());
			handler.AppendFormatted(i);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deo());
			handler.AppendFormatted(i);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deP());
			handler.AppendFormatted(i % 4);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.den());
			stringBuilder6.Append(ref handler);
			if (i > 0)
			{
				stringBuilder3.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dep());
			}
			stringBuilder4 = stringBuilder3;
			StringBuilder stringBuilder7 = stringBuilder4;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 1, stringBuilder4);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsJ());
			handler.AppendFormatted(i);
			stringBuilder7.Append(ref handler);
		}
		string text = (c.Sfu ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deq() + c.Taps + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deR() + stringBuilder?.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.der() + c.Iters + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deS() + stringBuilder2?.ToString() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.des() + stringBuilder3?.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deT();
	}

	public static int Run(TimeSpan duration, CancellationToken ct)
	{
		try
		{
			timeBeginPeriod(1u);
			try
			{
				return RunCore(duration, ct, null);
			}
			finally
			{
				timeEndPeriod(1u);
			}
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.det());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return 0;
		}
	}

	public static void RunOne(BurnConfig cfg, TimeSpan duration, CancellationToken ct)
	{
		try
		{
			timeBeginPeriod(1u);
			try
			{
				RunCore(duration, ct, cfg);
			}
			finally
			{
				timeEndPeriod(1u);
			}
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deU());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private static int RunCore(TimeSpan duration, CancellationToken ct, BurnConfig? single)
	{
		if (!GpuRenderDevice.TryCreate(out ID3D11Device device, out ID3D11DeviceContext context) || (object)device == null || (object)context == null)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deu());
			return 0;
		}
		using (device)
		{
			using (context)
			{
				ReadOnlyMemory<byte> readOnlyMemory = ShaderCompile.Compile(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dev(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEY());
				ReadOnlyMemory<byte> readOnlyMemory2 = ShaderCompile.Compile(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dev(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEz());
				using ID3D11VertexShader vertexShader = device.CreateVertexShader(readOnlyMemory.Span);
				using ID3D11PixelShader pixelShader = device.CreatePixelShader(readOnlyMemory2.Span);
				object obj;
				if (single.HasValue)
				{
					BurnConfig valueOrDefault = single.GetValueOrDefault();
					obj = new BurnConfig[1] { valueOrDefault };
				}
				else
				{
					obj = Levels;
				}
				BurnConfig[] array = (BurnConfig[])obj;
				ID3D11PixelShader[] array2 = new ID3D11PixelShader[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					ReadOnlyMemory<byte> readOnlyMemory3 = ShaderCompile.Compile(BurnPs(array[i]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dev(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dEz());
					array2[i] = device.CreatePixelShader(readOnlyMemory3.Span);
				}
				Texture2DDescription texture2DDescription = default(Texture2DDescription);
				texture2DDescription.Width = 4096u;
				texture2DDescription.Height = 4096u;
				texture2DDescription.MipLevels = 1u;
				texture2DDescription.ArraySize = 1u;
				texture2DDescription.Format = Format.R8G8B8A8_UNorm;
				texture2DDescription.SampleDescription = new SampleDescription(1u, 0u);
				texture2DDescription.Usage = ResourceUsage.Default;
				texture2DDescription.BindFlags = BindFlags.RenderTarget;
				Texture2DDescription description = texture2DDescription;
				using ID3D11Texture2D resource = device.CreateTexture2D(in description);
				using ID3D11RenderTargetView renderTargetView2 = device.CreateRenderTargetView(resource);
				texture2DDescription = default(Texture2DDescription);
				texture2DDescription.Width = 4096u;
				texture2DDescription.Height = 4096u;
				texture2DDescription.MipLevels = 1u;
				texture2DDescription.ArraySize = 1u;
				texture2DDescription.Format = Format.R8G8B8A8_UNorm;
				texture2DDescription.SampleDescription = new SampleDescription(1u, 0u);
				texture2DDescription.Usage = ResourceUsage.Default;
				texture2DDescription.BindFlags = BindFlags.ShaderResource | BindFlags.RenderTarget;
				Texture2DDescription description2 = texture2DDescription;
				using ID3D11Texture2D resource2 = device.CreateTexture2D(in description2);
				using ID3D11RenderTargetView renderTargetView = device.CreateRenderTargetView(resource2);
				using ID3D11ShaderResourceView shaderResourceView = device.CreateShaderResourceView(resource2);
				using ID3D11SamplerState sampler = device.CreateSamplerState(new SamplerDescription(Filter.MinMagMipPoint, TextureAddressMode.Wrap, TextureAddressMode.Wrap, TextureAddressMode.Wrap));
				ID3D11Query[] array3 = new ID3D11Query[4];
				for (int j = 0; j < array3.Length; j++)
				{
					array3[j] = device.CreateQuery(new QueryDescription(QueryType.Event));
				}
				bool[] pending = new bool[array3.Length];
				try
				{
					context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
					context.VSSetShader(vertexShader);
					context.OMSetRenderTargets(renderTargetView);
					context.RSSetViewport(0f, 0f, 4096f, 4096f);
					context.PSSetShader(pixelShader);
					context.Draw(3u, 0u);
					WaitGpu(context, array3[0]);
					context.OMSetRenderTargets(renderTargetView2);
					context.PSSetShaderResource(0u, shaderResourceView);
					context.PSSetSampler(0u, sampler);
					Stopwatch stopwatch = Stopwatch.StartNew();
					int qi = 0;
					int num = 0;
					long frames = 0L;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
					for (int k = 0; k < array.Length; k++)
					{
						if (ct.IsCancellationRequested)
						{
							break;
						}
						if (stopwatch.Elapsed >= duration)
						{
							break;
						}
						Drain(context, array3, pending);
						context.PSSetShader(array2[k]);
						context.RSSetViewport(0f, 0f, array[k].View, array[k].View);
						Stopwatch stopwatch2 = Stopwatch.StartNew();
						context.Draw(3u, 0u);
						WaitGpu(context, array3[qi]);
						stopwatch2.Stop();
						double num2 = Math.Max(stopwatch2.Elapsed.TotalMilliseconds, 0.05);
						if (num2 > 400.0 && k > 0)
						{
							int num3 = k - 1;
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 3);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deW());
							defaultInterpolatedStringHandler.AppendFormatted(k + 1);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azo());
							defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dew());
							defaultInterpolatedStringHandler.AppendFormatted(num3 + 1);
							LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deX());
							defaultInterpolatedStringHandler.AppendFormatted(num3 + 1);
							Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
							context.PSSetShader(array2[num3]);
							context.RSSetViewport(0f, 0f, array[num3].View, array[num3].View);
							int batch = (int)Math.Clamp(Math.Round(120.0 / Math.Max(num2 / 2.0, 0.05)), 1.0, 64.0);
							RunWindow(context, array3, pending, ref qi, ref frames, batch, duration - stopwatch.Elapsed, stopwatch, ct);
							num = num3 + 1;
							break;
						}
						int num4 = (int)Math.Clamp(Math.Round(120.0 / num2), 1.0, 64.0);
						num = k + 1;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 4);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJC());
						defaultInterpolatedStringHandler.AppendFormatted(k + 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzO());
						defaultInterpolatedStringHandler.AppendFormatted(array[k]);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dex());
						defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deY());
						defaultInterpolatedStringHandler.AppendFormatted(num4);
						Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
						TimeSpan timeSpan = ((k == array.Length - 1) ? (duration - stopwatch.Elapsed) : TimeSpan.FromSeconds(6.0));
						if (timeSpan > duration - stopwatch.Elapsed)
						{
							timeSpan = duration - stopwatch.Elapsed;
						}
						if (timeSpan <= TimeSpan.Zero)
						{
							break;
						}
						RunWindow(context, array3, pending, ref qi, ref frames, num4, timeSpan, stopwatch, ct);
					}
					Drain(context, array3, pending);
					stopwatch.Stop();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dey());
					defaultInterpolatedStringHandler.AppendFormatted(frames);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHQ());
					defaultInterpolatedStringHandler.AppendFormatted(stopwatch.Elapsed.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deZ());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dez());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.np());
					defaultInterpolatedStringHandler.AppendFormatted(frames);
					Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
					return num;
				}
				finally
				{
					ID3D11Query[] array4 = array3;
					for (int l = 0; l < array4.Length; l++)
					{
						array4[l].Dispose();
					}
				}
			}
		}
	}

	private static void RunWindow(ID3D11DeviceContext context, ID3D11Query[] queries, bool[] pending, ref int qi, ref long frames, int batch, TimeSpan window, Stopwatch sw, CancellationToken ct)
	{
		TimeSpan timeSpan = sw.Elapsed + window;
		while (sw.Elapsed < timeSpan && !ct.IsCancellationRequested)
		{
			if (pending[qi])
			{
				WaitGpu(context, queries[qi]);
				pending[qi] = false;
				frames += batch;
			}
			for (int i = 0; i < batch; i++)
			{
				context.Draw(3u, 0u);
			}
			context.End(queries[qi]);
			context.Flush();
			pending[qi] = true;
			qi = (qi + 1) % queries.Length;
		}
	}

	private static void Drain(ID3D11DeviceContext context, ID3D11Query[] queries, bool[] pending)
	{
		for (int i = 0; i < queries.Length; i++)
		{
			if (pending[i])
			{
				WaitGpu(context, queries[i]);
				pending[i] = false;
			}
		}
	}

	private static void WaitGpu(ID3D11DeviceContext context, ID3D11Query query)
	{
		context.End(query);
		context.Flush();
		SpinWait spinWait = default(SpinWait);
		int result;
		while (!context.GetData((ID3D11Asynchronous)query, out result) || result == 0)
		{
			spinWait.SpinOnce(-1);
		}
	}
}
