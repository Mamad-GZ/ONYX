using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Models;
using ONYX.App.Services;
using ONYX.App.Services.Lighting;
using ONYX.Rgb;
using ONYX.Rgb.Testing;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

public sealed class HydroShift2BridgeSuite : IRgbSelftestSuite
{
	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBD();

	public int Order => 83;

	public RgbHostKind Host => RgbHostKind.App;

	public void Run(RgbTest t)
	{
		List<RgbLcdRequestDto> requests = new List<RgbLcdRequestDto>();
		Queue<Action> queue = new Queue<Action>();
		int sent = 0;
		bool changedFamily = false;
		HydroShift2LcdService service = new HydroShift2LcdService(() => new RgbLcdDto
		{
			State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
			TargetKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpJ()
		}, delegate(string _, byte[] image, CancellationToken token)
		{
			token.ThrowIfCancellationRequested();
			sent++;
			return new HydroShift2Result(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBH());
		}, () => new HydroShift2Result(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBH()), queue.Enqueue, () => 0L);
		RgbLcdBridge rgbLcdBridge = new RgbLcdBridge(Send, null, delegate
		{
		});
		rgbLcdBridge.InfoAsync().GetAwaiter().GetResult();
		queue.Dequeue()();
		rgbLcdBridge.InfoAsync().GetAwaiter().GetResult();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBd(), requests.All((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()) && sent == 0 && rgbLcdBridge.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		requests.Clear();
		rgbLcdBridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBE(), new byte[64], null).GetAwaiter().GetResult();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBe(), requests.Count == 0 && rgbLcdBridge.View().Result.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbLcdBridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nP(), new byte[64], null, temporaryServiceConsent: true).GetAwaiter().GetResult();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBF(), requests.Count == 0 && rgbLcdBridge.View().Result.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		requests.Clear();
		rgbLcdBridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBE(), new byte[64], null, temporaryServiceConsent: true).GetAwaiter().GetResult();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBf(), requests.Single((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me()).TemporaryServiceConsent && requests.Where((RgbLcdRequestDto r) => r.Act != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me()).All((RgbLcdRequestDto r) => !r.TemporaryServiceConsent) && sent == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBG(), requests.Where(delegate(RgbLcdRequestDto r)
		{
			string act = r.Act;
			return (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf()) ? true : false;
		}).All((RgbLcdRequestDto r) => r.ExpectedFamily == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		queue.Dequeue()();
		rgbLcdBridge.InfoAsync().GetAwaiter().GetResult();
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBg();
		int num;
		if (sent == 1)
		{
			RgbLcdWebDto rgbLcdWebDto = rgbLcdBridge.View();
			if (rgbLcdWebDto != null && rgbLcdWebDto.ServiceState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBH() && !rgbLcdWebDto.PendingRecovery && rgbLcdWebDto.Fw == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBh())
			{
				List<RgbLcdFileDto> files = rgbLcdWebDto.Files;
				if (files != null && files.Count == 0 && rgbLcdWebDto.Shown == null)
				{
					num = (rgbLcdBridge.View().Result.Ok ? 1 : 0);
					goto IL_0401;
				}
			}
		}
		num = 0;
		goto IL_0401;
		IL_0401:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int count = requests.Count;
		rgbLcdBridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBI(), new byte[64], null).GetAwaiter().GetResult();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBi(), requests.Count == count && rgbLcdBridge.View().Result.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbLcdBridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mh(), null, 0, 0).GetAwaiter().GetResult();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBJ(), requests.Last().Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mh() && !requests.Last().TemporaryServiceConsent, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		queue.Dequeue()();
		rgbLcdBridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq(), null, 0, 0).GetAwaiter().GetResult();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBj(), requests.Last().Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		AgentSettings settings = new AgentSettings
		{
			Rgb = new RgbSettings
			{
				LcdSys = new RgbLcdSysSettings
				{
					On = true
				}
			}
		};
		requests.Clear();
		using (RgbLcdSysFeeder rgbLcdSysFeeder = new RgbLcdSysFeeder(new RgbLcdSysFeeder.Options
		{
			Settings = () => settings,
			Bridge = rgbLcdBridge,
			Allowed = () => true,
			Send = Send
		}))
		{
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBK(), requests.All((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()) && !rgbLcdSysFeeder.Active && rgbLcdSysFeeder.LastError == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbLcdBridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBI(), new byte[64], null, temporaryServiceConsent: true).GetAwaiter().GetResult();
			queue.Dequeue()();
			changedFamily = true;
			rgbLcdBridge.InfoAsync().GetAwaiter().GetResult();
			string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBk();
			RgbLcdResultDto result = rgbLcdBridge.View().Result;
			t.Check(row2, result != null && !result.Ok && result.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg() && rgbLcdBridge.View().Files.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		Task<NetworkHelperClient.RgbLcdReply> Send(RgbLcdRequestDto request)
		{
			RgbLcdRequestDto rgbLcdRequestDto = JsonSerializer.Deserialize<RgbLcdRequestDto>(JsonSerializer.Serialize(request));
			requests.Add(rgbLcdRequestDto);
			RgbLcdDto dto;
			string error;
			bool ok = service.Handle(rgbLcdRequestDto, out dto, out error);
			if (changedFamily)
			{
				dto.Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op();
			}
			return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, ok, OldHelper: false, error, JsonSerializer.Deserialize<RgbLcdDto>(JsonSerializer.Serialize(dto))));
		}
	}
}
