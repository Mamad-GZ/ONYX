using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using ONYX.App.Models;
using ONYX.App.Services;
using ONYX.App.Services.Lighting;
using ONYX.Rgb;
using ONYX.Rgb.Testing;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

public sealed class RgbLcdBridgeSuite : IRgbSelftestSuite
{
	private sealed class Rig : IDisposable
	{
		public readonly RyujinLcdSuite.Clock Clock = new RyujinLcdSuite.Clock();

		public readonly RyujinLcdSuite.SimRyujin Sim;

		public readonly RgbLcdService Svc;

		public readonly List<Action> Queue = new List<Action>();

		public readonly string Dir = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIt() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()));

		public RgbLcdBridge Bridge;

		public bool Deferred;

		public bool Old;

		public int Calls;

		public int Pushes;

		public readonly List<string> Acts = new List<string>();

		public Rig(int gen = 2)
		{
			Rig rig = this;
			Sim = new RyujinLcdSuite.SimRyujin(Clock)
			{
				Gen = gen
			};
			Svc = new RgbLcdService(() => new RyujinOpen(rig.Sim, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), (gen == 3) ? RyujinModel.ByPid(6818) : RyujinModel.II), () => rig.Clock.Now, delegate(Action a)
			{
				if (rig.Deferred)
				{
					rig.Queue.Add(a);
				}
				else
				{
					a();
				}
			});
			Bridge = New();
		}

		public RgbLcdBridge New()
		{
			return new RgbLcdBridge(Send, Path.Combine(Dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.te()), delegate
			{
				Pushes++;
			});
		}

		public Task<NetworkHelperClient.RgbLcdReply> SendPublic(RgbLcdRequestDto req)
		{
			return Send(req);
		}

		private Task<NetworkHelperClient.RgbLcdReply> Send(RgbLcdRequestDto req)
		{
			Calls++;
			Acts.Add(req.Act ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			if (Old)
			{
				return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, Ok: false, OldHelper: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akA(), null));
			}
			RgbLcdRequestDto req2 = JsonSerializer.Deserialize<RgbLcdRequestDto>(JsonSerializer.Serialize(req));
			RgbLcdDto dto;
			string err;
			bool ok = Svc.Handle(req2, out dto, out err);
			dto.Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op();
			RgbLcdDto lcd = JsonSerializer.Deserialize<RgbLcdDto>(JsonSerializer.Serialize(dto));
			return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, ok, OldHelper: false, err, lcd));
		}

		public void Run()
		{
			List<Action> list = Queue.ToList();
			Queue.Clear();
			foreach (Action item in list)
			{
				item();
			}
		}

		public void Dispose()
		{
			try
			{
				Directory.Delete(Dir, recursive: true);
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
	}

	private sealed class DcSim : IDeepCoolLink, IDisposable
	{
		public readonly List<byte[]> Sent = new List<byte[]>();

		public bool Write(byte[] r)
		{
			Sent.Add((byte[])r.Clone());
			return true;
		}

		public void Dispose()
		{
		}
	}

	private sealed class LRig : IDisposable
	{
		public readonly LianLiLcdSuite.Clock Clock = new LianLiLcdSuite.Clock();

		public readonly LianLiLcdSuite.SimLianLi Sim = new LianLiLcdSuite.SimLianLi();

		public readonly string Dir = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIU() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()));

		public readonly LcdStreamStore Store;

		public readonly RgbLcdBridge Bridge;

		public LianLiLcdService Svc;

		public RgbLcdRouter Router;

		public readonly List<string> Acts = new List<string>();

		public LRig()
		{
			Store = new LcdStreamStore(Path.Combine(Dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWH()));
			Restart();
			Bridge = new RgbLcdBridge(Send, Path.Combine(Dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.te()), delegate
			{
			}, Store);
		}

		public void Restart()
		{
			Svc = new LianLiLcdService(() => new LianLiOpen(Sim, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), LianLiModel.ByPid(29585)), () => Clock.Now, delegate
			{
			});
			Router = new RgbLcdRouter(new RgbLcdService(() => new RyujinOpen(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), () => Clock.Now, delegate(Action a)
			{
				a();
			}), Svc, () => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb(), () => Clock.Now);
		}

		public Task<NetworkHelperClient.RgbLcdReply> Send(RgbLcdRequestDto req)
		{
			Acts.Add(req.Act ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLcdRequestDto req2 = JsonSerializer.Deserialize<RgbLcdRequestDto>(JsonSerializer.Serialize(req));
			RgbLcdDto dto;
			string err;
			bool ok = Router.Handle(req2, out dto, out err);
			RgbLcdDto lcd = JsonSerializer.Deserialize<RgbLcdDto>(JsonSerializer.Serialize(dto));
			return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, ok, OldHelper: false, err, lcd));
		}

		public void Pump(int n = 3)
		{
			for (int i = 0; i < n; i++)
			{
				Clock.Now += Svc.Pump();
			}
		}

		public void Dispose()
		{
			try
			{
				Directory.Delete(Dir, recursive: true);
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
	}

	private const string Thumb = "data:image/jpeg;base64,/9j/4AAQSkZJRg==";

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flq();

	public int Order => 81;

	public RgbHostKind Host => RgbHostKind.App;

	public void Run(RgbTest t)
	{
		Upload(t);
		Deferred(t);
		Failures(t);
		Sanitize(t);
		SysFeeder(t);
		StartupRestore(t);
		Power(t);
		PowerRaces(t);
		Standby(t);
		Lc3(t);
		Lc3Monitoring(t);
		Lc3Progress(t);
		Lc3Normalization(t);
		try
		{
			LianLi(t);
		}
		catch (Exception ex)
		{
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flR(), ok: false, ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex.StackTrace?.Replace(Environment.NewLine, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg()));
		}
		try
		{
			DeepCool(t);
		}
		catch (Exception ex2)
		{
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flr(), ok: false, ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex2.StackTrace?.Replace(Environment.NewLine, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg()));
		}
	}

	private static void Lc3Progress(RgbTest t)
	{
		TaskCompletionSource entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		TaskCompletionSource release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		List<int> pushed = new List<int>();
		RgbLcdBridge bridge = null;
		RgbLcdPctDto sendAtCommit = new RgbLcdPctDto
		{
			Pct = -1
		};
		RgbLcdJobDto job = null;
		int id = 0;
		bridge = new RgbLcdBridge(Send, null, delegate
		{
			RgbLcdPctDto rgbLcdPctDto2 = bridge?.View().Send;
			if (rgbLcdPctDto2 != null)
			{
				pushed.Add(rgbLcdPctDto2.Pct);
			}
		}, null, (byte[] bytes) => Task.FromResult(bytes));
		bridge.InfoAsync().GetAwaiter().GetResult();
		byte[] data = Lc3AviSuite.Fixture(150);
		Task task = bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flS(), data, null);
		entered.Task.GetAwaiter().GetResult();
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fls();
		int num;
		if (pushed.Count > 1 && pushed.Max() == 99 && pushed.All((int p) => p < 100))
		{
			RgbLcdResultDto result = bridge.View().Result;
			if (result != null && result.Seq == 0 && !result.Ok)
			{
				num = ((bridge.View().Files.Count == 0) ? 1 : 0);
				goto IL_05b0;
			}
		}
		num = 0;
		goto IL_05b0;
		IL_018f:
		string row2;
		int num2;
		t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flV(), data, null).GetAwaiter().GetResult();
		job.Running = false;
		job.Ok = true;
		job.Pct = 100;
		bridge.InfoAsync().GetAwaiter().GetResult();
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flv();
		int num3;
		RgbLcdJobWebDto job2;
		if (bridge.View().Send == null)
		{
			job2 = bridge.View().Job;
			if (job2 != null && !job2.Running && job2.Pct == 100)
			{
				RgbLcdResultDto result2 = bridge.View().Result;
				if (result2 != null && result2.Seq == 2 && result2.Ok)
				{
					List<RgbLcdFileDto> files = bridge.View().Files;
					if (files != null && files.Count == 1)
					{
						RgbLcdFileDto rgbLcdFileDto = files[0];
						if (rgbLcdFileDto != null && rgbLcdFileDto.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl())
						{
							num3 = ((rgbLcdFileDto.Slot == 5) ? 1 : 0);
							goto IL_02d2;
						}
					}
					num3 = 0;
					goto IL_02d2;
				}
			}
		}
		num3 = 0;
		goto IL_02d2;
		IL_02d2:
		t.Check(row3, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLcdBridge legacy = null;
		List<int> legacyPcts = new List<int>();
		legacy = new RgbLcdBridge(LegacySend, null, delegate
		{
			RgbLcdPctDto rgbLcdPctDto = legacy?.View().Send;
			if (rgbLcdPctDto != null)
			{
				legacyPcts.Add(rgbLcdPctDto.Pct);
			}
		});
		legacy.InfoAsync().GetAwaiter().GetResult();
		legacy.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flW(), data, null).GetAwaiter().GetResult();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flw(), legacyPcts.Contains(100), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return;
		IL_0389:
		string row4;
		int num4;
		t.Check(row4, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		release.SetResult();
		task.GetAwaiter().GetResult();
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flt();
		int num5;
		if (bridge.View().Send == null)
		{
			job2 = bridge.View().Job;
			if (job2 != null && job2.Running && job2.Pct == 0)
			{
				RgbLcdResultDto result3 = bridge.View().Result;
				if (result3 != null && result3.Seq == 0 && !result3.Ok)
				{
					num5 = ((bridge.View().Shown == null) ? 1 : 0);
					goto IL_0439;
				}
			}
		}
		num5 = 0;
		goto IL_0439;
		IL_0439:
		t.Check(row5, (byte)num5 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		job.Pct = 99;
		bridge.InfoAsync().GetAwaiter().GetResult();
		string row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flU();
		int num6;
		if (bridge.View().Send == null)
		{
			job2 = bridge.View().Job;
			if (job2 != null && job2.Running && job2.Pct == 99)
			{
				num6 = ((bridge.View().Result.Seq == 0) ? 1 : 0);
				goto IL_04d4;
			}
		}
		num6 = 0;
		goto IL_04d4;
		IL_04d4:
		t.Check(row6, (byte)num6 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		job.Running = false;
		job.Err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nT();
		bridge.InfoAsync().GetAwaiter().GetResult();
		row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flu();
		job2 = bridge.View().Job;
		if (job2 != null && !job2.Running && job2.Pct == 99)
		{
			RgbLcdResultDto result4 = bridge.View().Result;
			if (result4 != null && result4.Seq == 1 && !result4.Ok && result4.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nT())
			{
				num2 = ((bridge.View().Files.Count == 0) ? 1 : 0);
				goto IL_018f;
			}
		}
		num2 = 0;
		goto IL_018f;
		IL_05b0:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flT();
		if (sendAtCommit != null && sendAtCommit.Pct == 99)
		{
			RgbLcdPctDto send = bridge.View().Send;
			if (send != null && send.Pct == 99)
			{
				num4 = ((!task.IsCompleted) ? 1 : 0);
				goto IL_0389;
			}
		}
		num4 = 0;
		goto IL_0389;
		static Task<NetworkHelperClient.RgbLcdReply> LegacySend(RgbLcdRequestDto req)
		{
			return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, Ok: true, OldHelper: false, null, new RgbLcdDto
			{
				State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
				Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op(),
				Gen = 3,
				StorageMapKnown = false,
				Job = ((req.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf()) ? new RgbLcdJobDto
				{
					Id = 1,
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(),
					Running = true
				} : null)
			}));
		}
		async Task<NetworkHelperClient.RgbLcdReply> Send(RgbLcdRequestDto req)
		{
			if (req.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf())
			{
				sendAtCommit = bridge.View().Send;
				entered.TrySetResult();
				await release.Task.ConfigureAwait(continueOnCapturedContext: false);
				job = new RgbLcdJobDto
				{
					Id = ++id,
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(),
					Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(),
					Slot = 5,
					Running = true
				};
			}
			RgbLcdDto lcd = new RgbLcdDto
			{
				State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
				Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm(),
				Width = 480,
				Height = 480,
				StorageMapKnown = false,
				TotalKb = 31000,
				FreeKb = 30000,
				Job = ((job == null) ? null : new RgbLcdJobDto
				{
					Id = job.Id,
					Act = job.Act,
					Type = job.Type,
					Slot = job.Slot,
					Running = job.Running,
					Pct = job.Pct,
					Ok = job.Ok,
					Err = job.Err
				})
			};
			return new NetworkHelperClient.RgbLcdReply(Reached: true, Ok: true, OldHelper: false, null, lcd);
		}
	}

	private static void Lc3Normalization(RgbTest t)
	{
		List<RgbLcdRequestDto> requests = new List<RgbLcdRequestDto>();
		int jobId = 0;
		byte[] original = Lc3AviSuite.Fixture();
		byte[] array = Lc3CommentFixture(original);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flX(), Lc3Avi.Validate(original, out Lc3Avi.Info info, out string reason) && Lc3Avi.Validate(array, out Lc3Avi.Info info2, out reason) && info.Frames == info2.Frames && info.Fps == info2.Fps && array.Length > original.Length + 1024, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		TaskCompletionSource entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		TaskCompletionSource<byte[]> release = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
		int calls = 0;
		bool inputMatches = false;
		RgbLcdBridge rgbLcdBridge = New(delegate(byte[] data)
		{
			calls++;
			inputMatches = data.SequenceEqual(original);
			entered.SetResult();
			return release.Task;
		});
		rgbLcdBridge.InfoAsync().GetAwaiter().GetResult();
		requests.Clear();
		RgbLcdBridge.StageLock.Wait();
		Task task;
		try
		{
			task = rgbLcdBridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flx(), original, null);
			entered.Task.GetAwaiter().GetResult();
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flY();
			int num;
			if (calls == 1 && inputMatches && requests.Count == 0)
			{
				RgbLcdPctDto send = rgbLcdBridge.View().Send;
				if (send != null && send.Pct == 0 && !task.IsCompleted)
				{
					num = ((RgbLcdBridge.StageLock.CurrentCount == 0) ? 1 : 0);
					goto IL_018b;
				}
			}
			num = 0;
			goto IL_018b;
			IL_018b:
			t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			release.SetResult(array);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fly(), requests.Count == 0 && !task.IsCompleted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			RgbLcdBridge.StageLock.Release();
		}
		task.GetAwaiter().GetResult();
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flZ();
		RgbLcdRequestDto rgbLcdRequestDto = requests.First();
		int num2;
		if (rgbLcdRequestDto != null && rgbLcdRequestDto.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me() && rgbLcdRequestDto.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && rgbLcdRequestDto.Slot == 5 && rgbLcdRequestDto.Size == array.Length && requests.Where((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF()).SelectMany((RgbLcdRequestDto r) => r.Data).SequenceEqual(array))
		{
			List<RgbLcdFileDto> files = rgbLcdBridge.View().Files;
			if (files != null && files.Count == 1)
			{
				RgbLcdFileDto rgbLcdFileDto = files[0];
				if (rgbLcdFileDto != null && rgbLcdFileDto.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && rgbLcdFileDto.Slot == 5 && rgbLcdFileDto.Kb == (array.Length + 1023) / 1024)
				{
					RgbLcdResultDto result = rgbLcdBridge.View().Result;
					if (result != null && result.Ok)
					{
						num2 = ((RgbLcdBridge.StageLock.CurrentCount == 1) ? 1 : 0);
						goto IL_033c;
					}
				}
			}
		}
		num2 = 0;
		goto IL_033c;
		IL_033c:
		t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(string, string)[] array2 = new(string, string)[4]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flz()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMa()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMb()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMc())
		};
		string row4;
		int num4;
		for (int i = 0; i < array2.Length; t.Check(row4, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), i++)
		{
			(string, string) tuple = array2[i];
			string fault = tuple.Item1;
			string item = tuple.Item2;
			RgbLcdBridge rgbLcdBridge2 = New((byte[] _) => Task.FromException<byte[]>(new InvalidOperationException(fault)));
			rgbLcdBridge2.InfoAsync().GetAwaiter().GetResult();
			requests.Clear();
			rgbLcdBridge2.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMD(), original, null).GetAwaiter().GetResult();
			string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMd() + item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fME();
			int num3;
			if (requests.Count == 0 && rgbLcdBridge2.View().Send == null)
			{
				RgbLcdResultDto result2 = rgbLcdBridge2.View().Result;
				if (result2 != null && !result2.Ok && result2.Err == item && rgbLcdBridge2.View().Files.Count == 0 && rgbLcdBridge2.View().Shown == null)
				{
					num3 = ((RgbLcdBridge.StageLock.CurrentCount == 1) ? 1 : 0);
					goto IL_04ca;
				}
			}
			num3 = 0;
			goto IL_04ca;
			IL_04ca:
			t.Check(row3, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbLcdBridge2.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMe(), RyujinLcdSuite.Jpeg(480, 480, 192), null).GetAwaiter().GetResult();
			row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMd() + item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMF();
			RgbLcdRequestDto rgbLcdRequestDto2 = requests.First();
			if (rgbLcdRequestDto2 != null && rgbLcdRequestDto2.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me() && rgbLcdRequestDto2.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && rgbLcdRequestDto2.Slot == 9)
			{
				RgbLcdResultDto result3 = rgbLcdBridge2.View().Result;
				if (result3 != null && result3.Ok)
				{
					List<RgbLcdFileDto> files2 = rgbLcdBridge2.View().Files;
					if (files2 != null && files2.Count == 1)
					{
						RgbLcdFileDto rgbLcdFileDto2 = files2[0];
						if (rgbLcdFileDto2 != null && rgbLcdFileDto2.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && rgbLcdFileDto2.Slot == 9)
						{
							num4 = ((RgbLcdBridge.StageLock.CurrentCount == 1) ? 1 : 0);
							continue;
						}
					}
				}
			}
			num4 = 0;
		}
		RgbLcdBridge rgbLcdBridge3 = New((byte[] _) => Task.FromResult(new byte[100]));
		rgbLcdBridge3.InfoAsync().GetAwaiter().GetResult();
		requests.Clear();
		rgbLcdBridge3.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMf(), original, null).GetAwaiter().GetResult();
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMG();
		int num5;
		if (requests.Count == 0)
		{
			RgbLcdResultDto result4 = rgbLcdBridge3.View().Result;
			if (result4 != null && !result4.Ok && result4.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMc() && rgbLcdBridge3.View().Files.Count == 0)
			{
				num5 = ((rgbLcdBridge3.View().Shown == null) ? 1 : 0);
				goto IL_06e2;
			}
		}
		num5 = 0;
		goto IL_06e2;
		IL_06e2:
		t.Check(row5, (byte)num5 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLcdBridge New(Func<byte[], Task<byte[]>> normalize)
		{
			return new RgbLcdBridge(Send, null, delegate
			{
			}, null, normalize);
		}
		Task<NetworkHelperClient.RgbLcdReply> Send(RgbLcdRequestDto req)
		{
			requests.Add(req);
			return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, Ok: true, OldHelper: false, null, new RgbLcdDto
			{
				State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
				Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm(),
				StorageMapKnown = false,
				Width = 480,
				Height = 480,
				Job = ((req.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf()) ? new RgbLcdJobDto
				{
					Id = ++jobId,
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(),
					Type = req.Type,
					Slot = req.Slot,
					Ok = true
				} : null)
			}));
		}
	}

	private static byte[] Lc3CommentFixture(byte[] source)
	{
		int num = BinaryPrimitives.ReadInt32LittleEndian(source.AsSpan(48, 4));
		int num2 = BinaryPrimitives.ReadInt32LittleEndian(source.AsSpan(132, 4));
		int num3 = BinaryPrimitives.ReadInt32LittleEndian(source.AsSpan(228, 4));
		int num4 = num3 + 1028;
		int num5 = 8 + num4 + (num4 & 1);
		byte[] header = source[..224];
		Set(4, 224 + num * (num5 + 16));
		Set(36, num4 * num2);
		Set(60, num4);
		Set(144, num4);
		Set(216, 4 + num * num5);
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.ASCII, leaveOpen: true);
			binaryWriter.Write(header);
			for (int i = 0; i < num; i++)
			{
				binaryWriter.Write(Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mZ()));
				binaryWriter.Write(num4);
				binaryWriter.Write(source, 232, 2);
				binaryWriter.Write(new byte[4] { 255, 254, 4, 2 });
				binaryWriter.Write(new byte[1024]);
				binaryWriter.Write(source, 234, num3 - 2);
				if (((uint)num4 & (true ? 1u : 0u)) != 0)
				{
					binaryWriter.Write((byte)0);
				}
			}
			binaryWriter.Write(Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.my()));
			binaryWriter.Write(num * 16);
			for (int j = 0; j < num; j++)
			{
				binaryWriter.Write(Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mZ()));
				binaryWriter.Write(16);
				binaryWriter.Write(4 + j * num5);
				binaryWriter.Write(num4);
			}
			return memoryStream.ToArray();
		}
		void Set(int at, int n)
		{
			BinaryPrimitives.WriteInt32LittleEndian(header.AsSpan(at, 4), n);
		}
	}

	private static void Lc3(RgbTest t)
	{
		Rig legacy = new Rig(3);
		List<RgbLcdRequestDto> requests;
		int jobId;
		bool fail;
		try
		{
			legacy.Bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMg(), RyujinLcdSuite.Jpeg(320, 240, 192), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()).GetAwaiter().GetResult();
			RgbLcdSlotDto shown = legacy.Bridge.View().Shown;
			requests = new List<RgbLcdRequestDto>();
			jobId = 0;
			fail = false;
			RgbLcdBridge rgbLcdBridge = New();
			rgbLcdBridge.InfoAsync().GetAwaiter().GetResult();
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMh();
			int num;
			if (rgbLcdBridge.View().Files.Count == 0 && rgbLcdBridge.View().Shown == null)
			{
				RgbLcdWebDto rgbLcdWebDto = rgbLcdBridge.View();
				num = ((rgbLcdWebDto != null && rgbLcdWebDto.Width == 480 && rgbLcdWebDto.Height == 480 && rgbLcdWebDto.SysMax == 1 && !rgbLcdWebDto.StorageMapKnown) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			requests.Clear();
			rgbLcdBridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMI(), new byte[100], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()).GetAwaiter().GetResult();
			rgbLcdBridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMi(), new byte[60001], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()).GetAwaiter().GetResult();
			rgbLcdBridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), 0, 0).GetAwaiter().GetResult();
			rgbLcdBridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), 9, 0).GetAwaiter().GetResult();
			rgbLcdBridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), 9, 0).GetAwaiter().GetResult();
			rgbLcdBridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), 0, 0).GetAwaiter().GetResult();
			string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMJ();
			int num2;
			RgbLcdResultDto result;
			if (requests.Count == 0)
			{
				result = rgbLcdBridge.View().Result;
				num2 = ((result != null && !result.Ok && result.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM()) ? 1 : 0);
			}
			else
			{
				num2 = 0;
			}
			t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbLcdBridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMj(), RyujinLcdSuite.Jpeg(480, 480, 192), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()).GetAwaiter().GetResult();
			string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMK();
			int num3;
			List<RgbLcdFileDto> files;
			if (requests.Where(delegate(RgbLcdRequestDto r)
			{
				string act3 = r.Act;
				return (act3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me() || act3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf()) ? true : false;
			}).Count() == 2 && requests.Where(delegate(RgbLcdRequestDto r)
			{
				string act2 = r.Act;
				return (act2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me() || act2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf()) ? true : false;
			}).All((RgbLcdRequestDto r) => r.Slot == 9))
			{
				files = rgbLcdBridge.View().Files;
				if (files != null && files.Count == 1)
				{
					RgbLcdFileDto rgbLcdFileDto = files[0];
					if (rgbLcdFileDto != null && rgbLcdFileDto.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && rgbLcdFileDto.Slot == 9)
					{
						num3 = ((rgbLcdFileDto.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMj()) ? 1 : 0);
						goto IL_03a7;
					}
				}
				num3 = 0;
			}
			else
			{
				num3 = 0;
			}
			goto IL_03a7;
			IL_038f:
			string row4;
			int num4;
			t.Check(row4, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			return;
			IL_03a7:
			t.Check(row3, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbLcdBridge.InfoAsync().GetAwaiter().GetResult();
			string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMk();
			int num5;
			RgbLcdSlotDto shown2;
			if (rgbLcdBridge.View().Jpg == 0 && rgbLcdBridge.View().Files.Count == 1)
			{
				shown2 = rgbLcdBridge.View().Shown;
				num5 = ((shown2 != null && shown2.Slot == 9) ? 1 : 0);
			}
			else
			{
				num5 = 0;
			}
			t.Check(row5, (byte)num5 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLcdBridge rgbLcdBridge2 = New();
			rgbLcdBridge2.InfoAsync().GetAwaiter().GetResult();
			string row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fML();
			files = rgbLcdBridge2.View().Files;
			int num6;
			if (files != null && files.Count == 1)
			{
				RgbLcdFileDto rgbLcdFileDto2 = files[0];
				if (rgbLcdFileDto2 != null && rgbLcdFileDto2.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMj() && rgbLcdFileDto2.Slot == 9)
				{
					shown2 = rgbLcdBridge2.View().Shown;
					num6 = ((shown2 != null && shown2.Slot == 9) ? 1 : 0);
					goto IL_0b56;
				}
			}
			num6 = 0;
			goto IL_0b56;
			IL_0978:
			string row7;
			int num7;
			t.Check(row7, (byte)num7 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLcdBridge rgbLcdBridge3 = New();
			rgbLcdBridge3.InfoAsync().GetAwaiter().GetResult();
			string row8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMm();
			files = rgbLcdBridge3.View().Files;
			int num8;
			if (files != null && files.Count == 2)
			{
				RgbLcdFileDto rgbLcdFileDto3 = files[0];
				if (rgbLcdFileDto3 != null && rgbLcdFileDto3.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && rgbLcdFileDto3.Slot == 9 && rgbLcdFileDto3.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMj())
				{
					RgbLcdFileDto rgbLcdFileDto4 = files[1];
					if (rgbLcdFileDto4 != null && rgbLcdFileDto4.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && rgbLcdFileDto4.Slot == 5 && rgbLcdFileDto4.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMl())
					{
						shown2 = rgbLcdBridge3.View().Shown;
						num8 = ((shown2 != null && shown2.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && shown2.Slot == 5) ? 1 : 0);
						goto IL_0a91;
					}
				}
			}
			num8 = 0;
			goto IL_0a91;
			IL_04cb:
			string row9;
			int num9;
			t.Check(row9, (byte)num9 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbLcdBridge3.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), 9, 0).GetAwaiter().GetResult();
			rgbLcdBridge3.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), 5, 0).GetAwaiter().GetResult();
			string row10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMn();
			int num10;
			if (rgbLcdBridge3.View().Files.Count == 0)
			{
				shown2 = rgbLcdBridge3.View().Shown;
				num10 = ((shown2 != null && shown2.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && shown2.Slot == 9) ? 1 : 0);
			}
			else
			{
				num10 = 0;
			}
			t.Check(row10, (byte)num10 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			fail = true;
			byte[] array;
			rgbLcdBridge3.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMO(), array, null).GetAwaiter().GetResult();
			string row11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMo();
			result = rgbLcdBridge3.View().Result;
			int num11;
			if (result != null && !result.Ok && result.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nT() && rgbLcdBridge3.View().Files.Count == 0)
			{
				shown2 = rgbLcdBridge3.View().Shown;
				num11 = ((shown2 != null && shown2.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && shown2.Slot == 9) ? 1 : 0);
			}
			else
			{
				num11 = 0;
			}
			t.Check(row11, (byte)num11 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			fail = false;
			rgbLcdBridge3.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), 5, 0).GetAwaiter().GetResult();
			RgbLcdBridge rgbLcdBridge4 = New();
			rgbLcdBridge4.InfoAsync().GetAwaiter().GetResult();
			string row12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMP();
			int num12;
			if (rgbLcdBridge4.View().Files.Count == 0)
			{
				shown2 = rgbLcdBridge4.View().Shown;
				num12 = ((shown2 != null && shown2.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && shown2.Slot == 5) ? 1 : 0);
			}
			else
			{
				num12 = 0;
			}
			t.Check(row12, (byte)num12 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbLcdBridge4.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL(), null, 0, 0).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMp(), rgbLcdBridge4.View().Shown == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			requests.Clear();
			rgbLcdBridge4.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMQ(), new byte[16777217], null).GetAwaiter().GetResult();
			string row13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMq();
			int num13;
			if (requests.Count == 0)
			{
				result = rgbLcdBridge4.View().Result;
				num13 = ((result != null && !result.Ok && result.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml()) ? 1 : 0);
			}
			else
			{
				num13 = 0;
			}
			t.Check(row13, (byte)num13 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string path = Path.Combine(legacy.Dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.te());
			JsonNode jsonNode = JsonNode.Parse(File.ReadAllText(path));
			jsonNode.AsObject().Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMR());
			jsonNode[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMr()] = true;
			File.WriteAllText(path, jsonNode.ToJsonString());
			RgbLcdBridge rgbLcdBridge5 = New();
			rgbLcdBridge5.InfoAsync().GetAwaiter().GetResult();
			string row14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMS();
			shown2 = rgbLcdBridge5.View().Shown;
			t.Check(row14, shown2 != null && shown2.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && shown2.Slot == 9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLcdBridge rgbLcdBridge6 = legacy.New();
			rgbLcdBridge6.InfoAsync().GetAwaiter().GetResult();
			string row15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMs();
			files = rgbLcdBridge6.View().Files;
			int num14;
			if (files != null && files.Count == 1)
			{
				RgbLcdFileDto rgbLcdFileDto5 = files[0];
				if (rgbLcdFileDto5 != null && rgbLcdFileDto5.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMg())
				{
					num14 = ((rgbLcdBridge6.View().Shown?.Slot == shown?.Slot) ? 1 : 0);
					goto IL_0cff;
				}
			}
			num14 = 0;
			goto IL_0cff;
			IL_0b56:
			t.Check(row6, (byte)num6 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			requests.Clear();
			array = Lc3AviSuite.Fixture(150);
			rgbLcdBridge2.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMl(), array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()).GetAwaiter().GetResult();
			RgbLcdRequestDto rgbLcdRequestDto = requests.Single((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me());
			row7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMM();
			if (rgbLcdRequestDto != null && rgbLcdRequestDto.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && rgbLcdRequestDto.Slot == 5 && rgbLcdRequestDto.Size == array.Length)
			{
				RgbLcdRequestDto rgbLcdRequestDto2 = requests.Single((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf());
				if (rgbLcdRequestDto2 != null && rgbLcdRequestDto2.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && rgbLcdRequestDto2.Slot == 5 && requests.Where((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF()).SelectMany((RgbLcdRequestDto r) => r.Data).SequenceEqual(array))
				{
					num7 = (requests.All((RgbLcdRequestDto r) => r.Act != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk()) ? 1 : 0);
					goto IL_0978;
				}
			}
			num7 = 0;
			goto IL_0978;
			IL_0cff:
			t.Check(row15, (byte)num14 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbLcdBridge5.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), 9, 0).GetAwaiter().GetResult();
			row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMT();
			if (rgbLcdBridge5.View().Files.Count == 0 && rgbLcdBridge5.View().Shown == null)
			{
				files = rgbLcdBridge6.View().Files;
				if (files != null && files.Count == 1)
				{
					RgbLcdFileDto rgbLcdFileDto6 = files[0];
					if (rgbLcdFileDto6 != null)
					{
						num4 = ((rgbLcdFileDto6.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMg()) ? 1 : 0);
						goto IL_038f;
					}
				}
				num4 = 0;
			}
			else
			{
				num4 = 0;
			}
			goto IL_038f;
			IL_0a91:
			t.Check(row8, (byte)num8 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbLcdBridge3.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), 9, 0).GetAwaiter().GetResult();
			row9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMN();
			files = rgbLcdBridge3.View().Files;
			if (files != null && files.Count == 1)
			{
				RgbLcdFileDto rgbLcdFileDto7 = files[0];
				if (rgbLcdFileDto7 != null && rgbLcdFileDto7.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && rgbLcdFileDto7.Slot == 5)
				{
					shown2 = rgbLcdBridge3.View().Shown;
					num9 = ((shown2 != null && shown2.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && shown2.Slot == 5) ? 1 : 0);
					goto IL_04cb;
				}
			}
			num9 = 0;
			goto IL_04cb;
		}
		finally
		{
			if (legacy != null)
			{
				((IDisposable)legacy).Dispose();
			}
		}
		RgbLcdBridge New()
		{
			return new RgbLcdBridge(Send, Path.Combine(legacy.Dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.te()), delegate
			{
			}, null, (byte[] bytes) => Task.FromResult(bytes));
		}
		Task<NetworkHelperClient.RgbLcdReply> Send(RgbLcdRequestDto req)
		{
			requests.Add(req);
			RgbLcdDto rgbLcdDto = new RgbLcdDto
			{
				State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
				Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm(),
				Model = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nN(),
				Width = 480,
				Height = 480,
				StorageMapKnown = false,
				SysMax = 1,
				Jpg = 0,
				TotalKb = 31000,
				FreeKb = 30000
			};
			string act = req.Act;
			if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL() || ((act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg()) ? true : false))
			{
				rgbLcdDto.Job = new RgbLcdJobDto
				{
					Id = ++jobId,
					Act = ((req.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() : req.Act),
					Ok = !fail,
					Err = (fail ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nT() : null),
					Slot = req.Slot
				};
			}
			return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, req.Act != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(), OldHelper: false, (req.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIu() : null, rgbLcdDto));
		}
	}

	private static void Lc3Monitoring(RgbTest t)
	{
		LcdSensors sample = new LcdSensors(44.04f, 12.6f, 5200f, 65f, 45.52f, 58f, 97f, 2715f, 250f, 1073f, 8f, 32f);
		RgbLcdSysSettings rgbLcdSysSettings = RgbLcdSysCatalog.CleanLc3(new RgbLcdSysSettings
		{
			On = true,
			Count = 4,
			Theme = 1,
			Items = new List<string>
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXl()
			}
		});
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMt();
		int num;
		if (rgbLcdSysSettings != null && rgbLcdSysSettings.On && rgbLcdSysSettings.Count == 1 && rgbLcdSysSettings.Theme == 0 && rgbLcdSysSettings.Items[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO())
		{
			RgbLcdSysSettings rgbLcdSysSettings2 = RgbLcdSysCatalog.CleanLc3(null);
			num = ((rgbLcdSysSettings2 != null && !rgbLcdSysSettings2.On && rgbLcdSysSettings2.Count == 1 && rgbLcdSysSettings2.Theme == 0) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Dictionary<string, (string, string)> dictionary = new Dictionary<string, (string, string)>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMU()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRf()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXi()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMu()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXj()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwq()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMV()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Su()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMv()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXl()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMW()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXm()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMw()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXn()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMF()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMX()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIg())
		};
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMx(), dictionary.All<KeyValuePair<string, (string, string)>>(delegate(KeyValuePair<string, (string Label, string Value)> e)
		{
			List<RgbLcdSysItemDto> list6 = Build(e.Key, sample);
			if (list6 != null && list6.Count == 1)
			{
				RgbLcdSysItemDto rgbLcdSysItemDto5 = list6[0];
				if (rgbLcdSysItemDto5 != null)
				{
					string label = rgbLcdSysItemDto5.Label;
					string value = rgbLcdSysItemDto5.Value;
					if (label == e.Value.Label && value == e.Value.Value && label.Length <= 17 && value.Length <= 5)
					{
						return Lc3LcdProtocol.SysTextOk(label, value);
					}
				}
			}
			return false;
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		LcdSensors missing = new LcdSensors(null, null, null, null, null, null, null, null, null, null, null, 0f);
		LcdSensors nonfinite = new LcdSensors(float.NaN, float.PositiveInfinity, float.NegativeInfinity, float.NaN, float.PositiveInfinity, float.NegativeInfinity, float.NaN, float.PositiveInfinity, float.NegativeInfinity, float.NaN, float.PositiveInfinity, float.NaN);
		LcdSensors invalid = new LcdSensors(201f, 101f, 100000f, 100000f, -1f, 201f, -1f, 100000f, -1f, 100000f, 33f, 32f);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMY(), dictionary.Keys.All((string k) => Build(k, missing)[0].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf() && Build(k, nonfinite)[0].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf() && Build(k, invalid)[0].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMy(), Build(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(), sample with
		{
			CpuTemp = 200f
		})[0].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMZ() && Build(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh(), sample with
		{
			CpuLoad = 100f
		})[0].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIB() && Build(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO(), sample with
		{
			GpuFanRpm = 99999f
		})[0].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMZ() && Build(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO(), sample with
		{
			GpuFanRpm = float.MaxValue
		})[0].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf() && Build(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(), sample with
		{
			RamUsedGb = float.MaxValue,
			RamTotalGb = float.MaxValue
		})[0].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIB() && Build(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(), sample with
		{
			CpuTemp = 0f
		})[0].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Lc3ServiceSuite.Probe probe = new Lc3ServiceSuite.Probe
		{
			Firmware = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnR()
		};
		Lc3LcdService service = Lc3ServiceSuite.Service(probe);
		List<RgbLcdRequestDto> requests = new List<RgbLcdRequestDto>();
		AgentSettings settings = new AgentSettings
		{
			Rgb = new RgbSettings
			{
				LcdSys = new RgbLcdSysSettings
				{
					On = true,
					Theme = 1,
					Count = 4,
					Items = new List<string>
					{
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXl()
					}
				}
			}
		};
		bool allowed = true;
		using (RgbLcdSysFeeder rgbLcdSysFeeder = new RgbLcdSysFeeder(new RgbLcdSysFeeder.Options
		{
			Settings = () => settings,
			Allowed = () => allowed,
			Sensors = () => sample,
			Send = Send
		}))
		{
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			RgbLcdRequestDto rgbLcdRequestDto = requests.Single((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo());
			List<byte[]> list = probe.Sent.Where((byte[] r) => !Lc3LcdProtocol.IsReadCommand(r[1])).ToList();
			string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMz();
			int num2;
			if (requests[0].Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp() && rgbLcdRequestDto != null && rgbLcdRequestDto.Value == 0 && rgbLcdRequestDto.Seq == 1)
			{
				List<RgbLcdSysItemDto> items = rgbLcdRequestDto.Items;
				if (items != null && items.Count == 1)
				{
					RgbLcdSysItemDto rgbLcdSysItemDto = items[0];
					if (rgbLcdSysItemDto != null && rgbLcdSysItemDto.Label == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXv() && rgbLcdSysItemDto.Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMU() && rgbLcdSysFeeder.Active && rgbLcdSysFeeder.LastError == null && rgbLcdSysFeeder.Live.Count == 1 && list.Select((byte[] r) => r[1]).SequenceEqual(new byte[4] { 94, 93, 81, 95 }))
					{
						num2 = ((probe.BulkBytes.Count == 0) ? 1 : 0);
						goto IL_0876;
					}
				}
			}
			num2 = 0;
			goto IL_0876;
			IL_0876:
			t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmA();
			List<byte[]> list2 = list;
			int num3;
			if (list2[list2.Count - 1][3] == 0)
			{
				Encoding aSCII = Encoding.ASCII;
				List<byte[]> list3 = list;
				if (aSCII.GetString(list3[list3.Count - 1], 4, 17).TrimEnd('\0') == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXv())
				{
					Encoding aSCII2 = Encoding.ASCII;
					List<byte[]> list4 = list;
					if (aSCII2.GetString(list4[list4.Count - 1], 21, 5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fma())
					{
						List<byte[]> list5 = list;
						num3 = (list5[list5.Count - 1].Skip(26).All((byte b) => b == 0) ? 1 : 0);
						goto IL_094a;
					}
				}
			}
			num3 = 0;
			goto IL_094a;
			IL_094a:
			t.Check(row3, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			requests.Clear();
			probe.Sent.Clear();
			sample = sample with
			{
				CpuTemp = 61.2f
			};
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			list = probe.Sent.Where((byte[] r) => !Lc3LcdProtocol.IsReadCommand(r[1])).ToList();
			string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmB();
			RgbLcdRequestDto rgbLcdRequestDto2 = requests.Single((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo());
			int num4;
			if (rgbLcdRequestDto2 != null && rgbLcdRequestDto2.Seq == 0)
			{
				List<RgbLcdSysItemDto> items2 = rgbLcdRequestDto2.Items;
				if (items2 != null && items2.Count == 1)
				{
					RgbLcdSysItemDto rgbLcdSysItemDto2 = items2[0];
					if (rgbLcdSysItemDto2 != null && rgbLcdSysItemDto2.Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmb() && list.Count == 1 && list[0][1] == 95)
					{
						num4 = (rgbLcdSysFeeder.Active ? 1 : 0);
						goto IL_1239;
					}
				}
			}
			num4 = 0;
			goto IL_1239;
			IL_0a85:
			string row5;
			int num5;
			t.Check(row5, (byte)num5 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			requests.Clear();
			probe.Sent.Clear();
			RgbLcdBridge.StageLock.Wait();
			try
			{
				rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			}
			finally
			{
				RgbLcdBridge.StageLock.Release();
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmc(), requests.Count == 0 && probe.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			service.Handle(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
				Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
				Slot = 9,
				Size = 64
			}, out RgbLcdDto dto, out string err);
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmD(), probe.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			service.Handle(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
				Seq = 0,
				Data = new byte[16]
			}, out dto, out err);
			requests.Clear();
			probe.Sent.Clear();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmd(), requests.All((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()) && probe.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			service.Handle(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
				Seq = 1,
				Data = new byte[48]
			}, out dto, out err);
			service.Handle(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf(),
				Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
				Slot = 9
			}, out dto, out err);
			requests.Clear();
			probe.Sent.Clear();
			allowed = false;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmE(), !rgbLcdSysFeeder.Active && requests.Any((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()) && probe.Sent.Any((byte[] r) => r[1] == 81 && r[2] == 20) && !requests.Any((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			requests.Clear();
			probe.Sent.Clear();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fme(), requests.Count == 0 && probe.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			allowed = true;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			requests.Clear();
			probe.Sent.Clear();
			settings.Rgb.LcdSys.On = false;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmF(), !rgbLcdSysFeeder.Active && requests.Count((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			settings.Rgb.LcdSys.On = true;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			rgbLcdSysFeeder.Silence();
			settings.Rgb.LcdSys.On = false;
			requests.Clear();
			probe.Sent.Clear();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			rgbLcdSysFeeder.StopAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmf(), !rgbLcdSysFeeder.Active && requests.Count == 0 && probe.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			settings.Rgb.LcdSys.On = true;
			using (RgbLcdSysFeeder rgbLcdSysFeeder2 = new RgbLcdSysFeeder(new RgbLcdSysFeeder.Options
			{
				Settings = () => settings,
				Allowed = () => true,
				Sensors = () => sample,
				Send = Send
			}))
			{
				requests.Clear();
				probe.Sent.Clear();
				rgbLcdSysFeeder2.TickAsync().GetAwaiter().GetResult();
				string row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmG();
				rgbLcdRequestDto2 = requests.Single((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo());
				int num6;
				if (rgbLcdRequestDto2 != null && rgbLcdRequestDto2.Seq == 1)
				{
					List<RgbLcdSysItemDto> items3 = rgbLcdRequestDto2.Items;
					if (items3 != null && items3.Count == 1)
					{
						RgbLcdSysItemDto rgbLcdSysItemDto3 = items3[0];
						if (rgbLcdSysItemDto3 != null && rgbLcdSysItemDto3.Label == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExA() && rgbLcdSysItemDto3.Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMX())
						{
							num6 = (rgbLcdSysFeeder2.Active ? 1 : 0);
							goto IL_10a8;
						}
					}
				}
				num6 = 0;
				goto IL_10a8;
				IL_10a8:
				t.Check(row6, (byte)num6 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				service = Lc3ServiceSuite.Service(probe);
				requests.Clear();
				probe.Sent.Clear();
				rgbLcdSysFeeder2.TickAsync().GetAwaiter().GetResult();
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmg(), requests.Single((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo()).Seq == 1 && probe.Sent.Any((byte[] r) => r[1] == 94) && rgbLcdSysFeeder2.Active, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				requests.Clear();
				rgbLcdSysFeeder2.StopAsync().GetAwaiter().GetResult();
				rgbLcdSysFeeder2.TickAsync().GetAwaiter().GetResult();
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmH(), !rgbLcdSysFeeder2.Active && requests.Count((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()) == 1 && requests.All(delegate(RgbLcdRequestDto r)
				{
					string act = r.Act;
					return (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()) ? true : false;
				}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				Lc3MonitoringPendingAndCancellation(t, settings, sample);
				return;
			}
			IL_1239:
			t.Check(row4, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			settings.Rgb.LcdSys.Items[0] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmC();
			IReadOnlyList<RgbLcdSysItemDto> live = rgbLcdSysFeeder.Live;
			if (live != null && live.Count == 1)
			{
				RgbLcdSysItemDto rgbLcdSysItemDto4 = live[0];
				if (rgbLcdSysItemDto4 != null && rgbLcdSysItemDto4.Label == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExA() && rgbLcdSysItemDto4.Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMX())
				{
					num5 = (requests.Where((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo()).All((RgbLcdRequestDto r) => r.Items.Count == 1) ? 1 : 0);
					goto IL_0a85;
				}
			}
			num5 = 0;
			goto IL_0a85;
		}
		static List<RgbLcdSysItemDto> Build(string key, LcdSensors s)
		{
			return RgbLcdSysCatalog.BuildLc3(new RgbLcdSysSettings
			{
				Count = 4,
				Items = new List<string>
				{
					key,
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXl()
				}
			}, s);
		}
		Task<NetworkHelperClient.RgbLcdReply> Send(RgbLcdRequestDto request)
		{
			RgbLcdRequestDto rgbLcdRequestDto3 = JsonSerializer.Deserialize<RgbLcdRequestDto>(JsonSerializer.Serialize(request));
			requests.Add(rgbLcdRequestDto3);
			RgbLcdDto dto2;
			string err2;
			bool ok = service.Handle(rgbLcdRequestDto3, out dto2, out err2);
			RgbLcdDto lcd = JsonSerializer.Deserialize<RgbLcdDto>(JsonSerializer.Serialize(dto2));
			return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, ok, OldHelper: false, err2, lcd));
		}
	}

	private static void Lc3MonitoringPendingAndCancellation(RgbTest t, AgentSettings settings, LcdSensors sample)
	{
		Queue<Action> queue = new Queue<Action>();
		Lc3ServiceSuite.Probe probe = new Lc3ServiceSuite.Probe();
		Lc3LcdService service = Lc3ServiceSuite.Service(probe, queue.Enqueue);
		List<RgbLcdRequestDto> requests = new List<RgbLcdRequestDto>();
		TaskCompletionSource entered;
		TaskCompletionSource release;
		List<RgbLcdRequestDto> raced;
		Lc3LcdService restartedService;
		List<RgbLcdRequestDto> restartRequests;
		List<RgbLcdRequestDto> exitRequests;
		bool exitActive;
		long? exitBegan;
		bool earlyPreset;
		using (RgbLcdSysFeeder rgbLcdSysFeeder = new RgbLcdSysFeeder(new RgbLcdSysFeeder.Options
		{
			Settings = () => settings,
			Allowed = () => true,
			Sensors = () => sample,
			Send = Send
		}))
		{
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmh(), !rgbLcdSysFeeder.Active && requests.All((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()) && probe.Sent.Count == 0 && queue.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			queue.Dequeue()();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmI(), !rgbLcdSysFeeder.Active && rgbLcdSysFeeder.LastError == null && requests.Last().Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo() && queue.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			queue.Dequeue()();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmi();
			int num;
			if (rgbLcdSysFeeder.Active)
			{
				RgbLcdRequestDto rgbLcdRequestDto = requests.Last();
				num = ((rgbLcdRequestDto != null && rgbLcdRequestDto.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo() && rgbLcdRequestDto.Seq == 0) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			queue.Dequeue()();
			probe.RejectCommand = 95;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			queue.Dequeue()();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmJ();
			int num2;
			if (!rgbLcdSysFeeder.Active && rgbLcdSysFeeder.LastError == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOA())
			{
				RgbLcdRequestDto rgbLcdRequestDto2 = requests.Last();
				if (rgbLcdRequestDto2 != null && rgbLcdRequestDto2.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo() && rgbLcdRequestDto2.Seq == 1)
				{
					num2 = ((queue.Count == 1) ? 1 : 0);
					goto IL_029f;
				}
			}
			num2 = 0;
			goto IL_029f;
			IL_029f:
			t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			queue.Dequeue()();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmj(), !rgbLcdSysFeeder.Active && rgbLcdSysFeeder.LastError == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			probe.RejectCommand = 0;
			queue.Dequeue()();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmK(), rgbLcdSysFeeder.Active && rgbLcdSysFeeder.LastError == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			queue.Dequeue()();
			settings.Rgb.LcdSys.On = false;
			probe.RejectCommand = 81;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmk(), !rgbLcdSysFeeder.Active && requests.Last().Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL() && queue.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			queue.Dequeue()();
			int count = requests.Count;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmL(), !rgbLcdSysFeeder.Active && rgbLcdSysFeeder.LastError == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnn() && requests.Skip(count).All((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fml(), rgbLcdSysFeeder.LastError == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnn() && requests.Last().Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			probe.RejectCommand = 0;
			queue.Dequeue()();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			requests.Clear();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmM(), !rgbLcdSysFeeder.Active && rgbLcdSysFeeder.LastError == null && requests.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbLcdSysFeeder.Silence();
			settings.Rgb.LcdSys.On = false;
			entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			raced = new List<RgbLcdRequestDto>();
			settings.Rgb.LcdSys.On = true;
			using RgbLcdSysFeeder rgbLcdSysFeeder2 = new RgbLcdSysFeeder(new RgbLcdSysFeeder.Options
			{
				Settings = () => settings,
				Allowed = () => true,
				Sensors = () => sample,
				Send = Delayed
			});
			Task task = rgbLcdSysFeeder2.TickAsync();
			entered.Task.GetAwaiter().GetResult();
			rgbLcdSysFeeder2.Silence();
			settings.Rgb.LcdSys.On = false;
			release.SetResult();
			task.GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmm(), !rgbLcdSysFeeder2.Active && raced.All((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			settings.Rgb.LcdSys.On = true;
			Queue<Action> queue2 = new Queue<Action>();
			Lc3ServiceSuite.Probe sim = new Lc3ServiceSuite.Probe();
			restartedService = Lc3ServiceSuite.Service(sim);
			restartRequests = new List<RgbLcdRequestDto>();
			using RgbLcdSysFeeder rgbLcdSysFeeder3 = new RgbLcdSysFeeder(new RgbLcdSysFeeder.Options
			{
				Settings = () => settings,
				Allowed = () => true,
				Sensors = () => sample,
				Send = RestartSend
			});
			rgbLcdSysFeeder3.TickAsync().GetAwaiter().GetResult();
			restartedService = Lc3ServiceSuite.Service(sim, queue2.Enqueue);
			settings.Rgb.LcdSys.On = false;
			rgbLcdSysFeeder3.TickAsync().GetAwaiter().GetResult();
			queue2.Dequeue()();
			rgbLcdSysFeeder3.TickAsync().GetAwaiter().GetResult();
			restartedService = Lc3ServiceSuite.Service(sim);
			queue2.Clear();
			settings.Rgb.LcdSys.On = true;
			restartRequests.Clear();
			rgbLcdSysFeeder3.TickAsync().GetAwaiter().GetResult();
			rgbLcdSysFeeder3.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmN(), rgbLcdSysFeeder3.Active && restartRequests.Any(delegate(RgbLcdRequestDto r)
			{
				if (r != null && r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo() && r.Seq == 1)
				{
					List<RgbLcdSysItemDto> items = r.Items;
					if (items != null && items.Count == 1)
					{
						RgbLcdSysItemDto rgbLcdSysItemDto = items[0];
						if (rgbLcdSysItemDto != null)
						{
							return rgbLcdSysItemDto.Label == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExA();
						}
					}
				}
				return false;
			}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbLcdSysFeeder3.Silence();
			settings.Rgb.LcdSys.On = false;
			exitRequests = new List<RgbLcdRequestDto>();
			exitActive = false;
			exitBegan = null;
			earlyPreset = false;
			settings.Rgb.LcdSys.On = true;
			using RgbLcdSysFeeder rgbLcdSysFeeder4 = new RgbLcdSysFeeder(new RgbLcdSysFeeder.Options
			{
				Settings = () => settings,
				Allowed = () => true,
				Sensors = () => sample,
				Send = ExitSend
			});
			rgbLcdSysFeeder4.TickAsync().GetAwaiter().GetResult();
			exitRequests.Clear();
			exitBegan = Environment.TickCount64;
			rgbLcdSysFeeder4.StopAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmn(), !earlyPreset && !rgbLcdSysFeeder4.Active && exitRequests.Count((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()) >= 2 && exitRequests.Count((RgbLcdRequestDto r) => r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		async Task<NetworkHelperClient.RgbLcdReply> Delayed(RgbLcdRequestDto request)
		{
			raced.Add(request);
			if (raced.Count == 1)
			{
				entered.SetResult();
				await release.Task.ConfigureAwait(continueOnCapturedContext: false);
			}
			return new NetworkHelperClient.RgbLcdReply(Reached: true, Ok: true, OldHelper: false, null, new RgbLcdDto
			{
				Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm(),
				State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
				SysMax = 1
			});
		}
		Task<NetworkHelperClient.RgbLcdReply> ExitSend(RgbLcdRequestDto request)
		{
			exitRequests.Add(request);
			int num3;
			if (exitBegan.HasValue)
			{
				long valueOrDefault = exitBegan.GetValueOrDefault();
				num3 = ((Environment.TickCount64 - valueOrDefault < 150) ? 1 : 0);
			}
			else
			{
				num3 = 0;
			}
			bool flag = (byte)num3 != 0;
			if (request.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo())
			{
				exitActive = true;
			}
			if (request.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL())
			{
				earlyPreset |= flag;
				exitActive = false;
			}
			return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, Ok: true, OldHelper: false, null, new RgbLcdDto
			{
				Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm(),
				State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
				SysMax = 1,
				Sys = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY() : (exitActive ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : null)),
				Job = ((request.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()) ? new RgbLcdJobDto
				{
					Id = 42,
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL(),
					Ok = true
				} : null)
			}));
		}
		Task<NetworkHelperClient.RgbLcdReply> RestartSend(RgbLcdRequestDto request)
		{
			restartRequests.Add(request);
			RgbLcdDto dto;
			string err;
			bool ok = restartedService.Handle(request, out dto, out err);
			return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, ok, OldHelper: false, err, dto));
		}
		Task<NetworkHelperClient.RgbLcdReply> Send(RgbLcdRequestDto request)
		{
			requests.Add(request);
			RgbLcdDto dto2;
			string err2;
			bool ok2 = service.Handle(request, out dto2, out err2);
			return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, ok2, OldHelper: false, err2, dto2));
		}
	}

	private static void DeepCool(RgbTest t)
	{
		long now = 5000000L;
		DcSim sim = new DcSim();
		DeepCoolService deepcool = new DeepCoolService(() => new DeepCoolOpen(sim, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), DeepCoolModel.ByPid(1)), () => now, delegate(Action a)
		{
			a();
		});
		RgbLcdRouter router = new RgbLcdRouter(new RgbLcdService(() => new RyujinOpen(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), () => now, delegate(Action a)
		{
			a();
		}), new LianLiLcdService(() => new LianLiOpen(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), () => now, delegate
		{
		}), () => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA(), () => now, deepcool);
		List<string> acts = new List<string>();
		LcdSensors sens = new LcdSensors(61.4f, 37.2f, 5100f, 88f, 55f, 60f, 90f, 2700f, 200f, 1000f, 8f, 32f);
		AgentSettings settings = new AgentSettings
		{
			Rgb = new RgbSettings
			{
				LcdSys = new RgbLcdSysSettings
				{
					On = true,
					Theme = 1,
					Count = 1,
					Items = new List<string>
					{
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXl()
					}
				}
			}
		};
		bool allowed = true;
		RgbLcdSysFeeder rgbLcdSysFeeder = new RgbLcdSysFeeder(new RgbLcdSysFeeder.Options
		{
			Settings = () => settings,
			Allowed = () => allowed,
			Sensors = () => sens,
			Send = Send,
			Now = () => now
		});
		rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmO(), rgbLcdSysFeeder.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA() && rgbLcdSysFeeder.Active && acts.SequenceEqual(new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MQ()
		}) && sim.Sent.Count == 2 && sim.Sent[0][1] == 170 && sim.Sent[1][1] == 19 && sim.Sent[1][3] == 0 && sim.Sent[1][4] == 6 && sim.Sent[1][5] == 1 && sim.Sent[1][2] == 4, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), acts) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ((sim.Sent.Count > 1) ? BitConverter.ToString(sim.Sent[1], 0, 6) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		acts.Clear();
		now += 1000L;
		rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmo(), acts.SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MQ() }) && sim.Sent.Count == 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLcdSysSettings cfg = RgbLcdSysCatalog.Clean(new RgbLcdSysSettings
		{
			Count = 2,
			Items = new List<string>
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh()
			}
		});
		RgbLcdSysSettings cfg2 = RgbLcdSysCatalog.Clean(new RgbLcdSysSettings
		{
			Count = 1,
			Items = new List<string> { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU() }
		});
		RgbLcdSysSettings cfg3 = RgbLcdSysCatalog.Clean(new RgbLcdSysSettings
		{
			Count = 2,
			Items = new List<string>
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXj()
			}
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmP(), RgbLcdSysFeeder.DcMode(cfg, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfV(), 0L) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML() && RgbLcdSysFeeder.DcMode(cfg, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfV(), 5000L) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ml() && RgbLcdSysFeeder.DcMode(cfg, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfV(), 10000L) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML() && RgbLcdSysFeeder.DcMode(cfg2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfV(), 0L) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML() && RgbLcdSysFeeder.DcMode(cfg3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exb(), 0L) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && RgbLcdSysFeeder.DcMode(cfg3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exb(), 5000L) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		allowed = false;
		acts.Clear();
		rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
		rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmp();
		int num;
		if (!rgbLcdSysFeeder.Active && acts.SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq() }))
		{
			List<byte[]> sent = sim.Sent;
			num = ((sent[sent.Count - 1][1] == 170) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		t.Check(row, (byte)num != 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), acts));
		Task<NetworkHelperClient.RgbLcdReply> Send(RgbLcdRequestDto req)
		{
			acts.Add(req.Act ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLcdRequestDto req2 = JsonSerializer.Deserialize<RgbLcdRequestDto>(JsonSerializer.Serialize(req));
			RgbLcdDto dto;
			string err;
			bool ok = router.Handle(req2, out dto, out err);
			return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, ok, OldHelper: false, err, JsonSerializer.Deserialize<RgbLcdDto>(JsonSerializer.Serialize(dto))));
		}
	}

	private static void LianLi(RgbTest t)
	{
		LcdSensors sens = new LcdSensors(44.04f, 12.6f, 5200f, 65f, 81.5f, 58f, 97f, 2715f, 250f, 1073f, 8f, 32f);
		LcdSensors lcdSensors = new LcdSensors(null, null, null, null, null, null, null, null, null, null, null, 0f);
		List<string> list = new List<string>();
		int[] array = new int[4] { 1, 2, 3, 4 };
		for (int i = 0; i < array.Length; i++)
		{
			int count = array[i];
			int[] array2 = new int[2] { 0, 1 };
			for (int j = 0; j < array2.Length; j++)
			{
				int theme = array2[j];
				LcdSensors[] array3 = new LcdSensors[2] { sens, lcdSensors };
				foreach (LcdSensors s in array3)
				{
					if (!LianLiLcdProtocol.ValidateJpeg(LcdFrameRenderer.Render(RgbLcdSysCatalog.BuildShown(RgbLcdSysCatalog.Clean(new RgbLcdSysSettings
					{
						On = true,
						Theme = theme,
						Count = count
					}), s), theme), out var reason))
					{
						list.Add(count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + theme + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + reason);
					}
				}
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmQ(), list.Count == 0 && LianLiLcdProtocol.ValidateJpeg(LcdFrameRenderer.Blank(), out var reason2), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list));
		RgbLcdSysSettings cfg = RgbLcdSysCatalog.Clean(new RgbLcdSysSettings
		{
			Count = 4,
			Items = new List<string>
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXi(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()
			}
		});
		List<RgbLcdSysCatalog.Shown> list2 = RgbLcdSysCatalog.BuildShown(cfg, sens);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmq();
		RgbLcdSysCatalog.Shown shown = list2[0];
		int num;
		if ((object)shown != null && shown.Label == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXp() && shown.Text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmR() && shown.Unit == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl() && (double)Math.Abs(list2[0].Frac.Value - 0.4404f) < 0.001)
		{
			shown = list2[1];
			if ((object)shown != null && shown.Text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmr() && shown.Unit == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXR())
			{
				shown = list2[2];
				if ((object)shown != null && shown.Text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMX() && shown.Unit == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXV())
				{
					shown = list2[3];
					if ((object)shown != null && shown.Text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIg() && shown.Unit == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR() && RgbLcdSysCatalog.BuildShown(cfg, lcdSensors).All((RgbLcdSysCatalog.Shown x) => x.Text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf() && !x.Frac.HasValue))
					{
						num = (RgbLcdSysCatalog.Frames.Select((RgbLcdSysCatalog.FrameSpec f) => f.Key).SequenceEqual(RgbLcdSysCatalog.Items.Select((RgbLcdSysCatalog.Item item) => item.Key)) ? 1 : 0);
						goto IL_0459;
					}
				}
			}
		}
		num = 0;
		goto IL_0459;
		IL_0459:
		t.Check(row, (byte)num != 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list2.Select((RgbLcdSysCatalog.Shown x) => x.Label + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + x.Text + x.Unit)));
		LRig rig = new LRig();
		try
		{
			byte[] array4 = LianLiLcdSuite.Jpeg(6000);
			Task task = rig.Bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmS(), array4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH());
			rig.Pump();
			task.GetAwaiter().GetResult();
			rig.Bridge.InfoAsync().GetAwaiter().GetResult();
			RgbLcdWebDto rgbLcdWebDto = rig.Bridge.View();
			string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fms();
			byte[] screen = rig.Sim.Screen;
			int num2;
			RgbLcdFileDto now;
			if (screen != null && screen.SequenceEqual(array4))
			{
				RgbLcdResultDto result = rgbLcdWebDto.Result;
				if (result != null && result.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && result.Ok && rgbLcdWebDto.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb())
				{
					now = rgbLcdWebDto.Now;
					if (now != null && now.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && now.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmS() && now.Thumb == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH() && rgbLcdWebDto.Files.Count == 0 && rgbLcdWebDto.Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc() && rgbLcdWebDto.Coolant == 325)
					{
						(string, byte[])? tuple = rig.Store.ReadContent();
						if (tuple.HasValue)
						{
							(string, byte[]) valueOrDefault = tuple.GetValueOrDefault();
							if (valueOrDefault.Item1 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK())
							{
								num2 = (valueOrDefault.Item2.SequenceEqual(array4) ? 1 : 0);
								goto IL_0f42;
							}
						}
					}
				}
			}
			num2 = 0;
			goto IL_0f42;
			IL_0671:
			string row3;
			int num3;
			RgbLcdSysFeeder rgbLcdSysFeeder;
			t.Check(row3, (byte)num3 != 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), rig.Acts) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmv() + rgbLcdSysFeeder.LastError);
			rig.Acts.Clear();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmW(), rig.Acts.SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC() }), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), rig.Acts));
			AgentSettings settings;
			settings.Rgb.LcdSys.On = false;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			rig.Pump();
			string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmw();
			int num4;
			if (!rgbLcdSysFeeder.Active)
			{
				byte[] screen2 = rig.Sim.Screen;
				if (screen2 != null)
				{
					num4 = (screen2.SequenceEqual(array4) ? 1 : 0);
					goto IL_0779;
				}
			}
			num4 = 0;
			goto IL_0779;
			IL_0e57:
			string row5;
			int num5;
			RgbLcdDto dto;
			t.Check(row5, (byte)num5 != 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), rig.Acts) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + dto.Content);
			bool allowed = true;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			rgbLcdSysFeeder.Silence();
			settings.Rgb.LcdSys.On = false;
			rig.Acts.Clear();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmz(), !rig.Acts.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC()) && !rig.Acts.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me()), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), rig.Acts));
			return;
			IL_0ba2:
			string row6;
			int num6;
			t.Check(row6, (byte)num6 != 0, rig.Sim.Bright + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + rig.Bridge.View().Result.Err);
			RgbLcdBridge rgbLcdBridge = new RgbLcdBridge(rig.Send, null, delegate
			{
			}, rig.Store);
			string row7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmu();
			now = rgbLcdBridge.View().Now;
			t.Check(row7, now != null && now.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmS() && now.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			settings = new AgentSettings
			{
				Rgb = new RgbSettings
				{
					LcdSys = new RgbLcdSysSettings
					{
						On = true,
						Theme = 1,
						Count = 2,
						Items = new List<string>
						{
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(),
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU()
						}
					}
				}
			};
			allowed = true;
			rgbLcdSysFeeder = new RgbLcdSysFeeder(new RgbLcdSysFeeder.Options
			{
				Settings = () => settings,
				Allowed = () => allowed,
				Sensors = () => sens,
				Send = rig.Send,
				Store = rig.Store,
				Now = () => rig.Clock.Now
			});
			rig.Acts.Clear();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			rig.Pump();
			row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmV();
			if (rgbLcdSysFeeder.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb() && rgbLcdSysFeeder.Active && rgbLcdSysFeeder.LastError == null && rig.Acts.SequenceEqual(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC()
			}))
			{
				byte[] screen3 = rig.Sim.Screen;
				if (screen3 != null && !screen3.SequenceEqual(array4) && LianLiLcdProtocol.ValidateJpeg(screen3, out reason2) && rig.Svc.Handle(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
				}, out RgbLcdDto dto2, out reason2))
				{
					num3 = ((dto2.Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oe()) ? 1 : 0);
					goto IL_0671;
				}
			}
			num3 = 0;
			goto IL_0671;
			IL_0779:
			t.Check(row4, (byte)num4 != 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), rig.Acts));
			rig.Restart();
			rig.Sim.Screen = null;
			rig.Sim.Bright = -1;
			rig.Clock.Now += 120000L;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			rig.Pump();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			rig.Clock.Now += 31000L;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			rig.Pump();
			string row8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmX();
			byte[] screen4 = rig.Sim.Screen;
			t.Check(row8, screen4 != null && screen4.SequenceEqual(array4) && rig.Sim.Bright == 40 && rig.Acts.Count((string a) => a == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf()) == 2, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), rig.Acts.TakeLast(12)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmx() + rig.Sim.Bright);
			byte[] data = LianLiLcdProtocol.Pack(new byte[2][]
			{
				LianLiLcdSuite.Jpeg(100),
				LianLiLcdSuite.Jpeg(200)
			}, new int[2] { 100, 100 });
			Task task2 = rig.Bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmY(), data, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH());
			rig.Pump();
			task2.GetAwaiter().GetResult();
			rig.Bridge.InfoAsync().GetAwaiter().GetResult();
			allowed = false;
			rig.Clock.Now += 31000L;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			rig.Svc.Handle(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
			}, out RgbLcdDto dto3, out reason2);
			string row9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmy();
			int num7;
			if (dto3.Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() && rig.Acts.Last() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq())
			{
				LcdStreamStore.Meta meta = rig.Store.ReadMeta();
				num7 = ((meta != null && meta.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()) ? 1 : 0);
			}
			else
			{
				num7 = 0;
			}
			t.Check(row9, (byte)num7 != 0, dto3.Content ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			allowed = true;
			settings.Rgb.LcdSys.On = true;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			rig.Pump();
			allowed = false;
			rig.Acts.Clear();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			rig.Pump();
			rig.Svc.Handle(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
			}, out dto, out reason2);
			row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmZ();
			if (!rgbLcdSysFeeder.Active && rig.Acts.SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC() }))
			{
				byte[] screen5 = rig.Sim.Screen;
				if (screen5 != null && screen5.SequenceEqual(LcdFrameRenderer.Blank()))
				{
					num5 = ((dto.Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) ? 1 : 0);
					goto IL_0e57;
				}
			}
			num5 = 0;
			goto IL_0e57;
			IL_0f42:
			t.Check(row2, (byte)num2 != 0, rgbLcdWebDto.Result.Err + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmT() + rgbLcdWebDto.Family + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmt() + rgbLcdWebDto.Now?.Name);
			Task task3 = rig.Bridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(), null, 0, 40);
			rig.Pump();
			task3.GetAwaiter().GetResult();
			rig.Bridge.InfoAsync().GetAwaiter().GetResult();
			row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fmU();
			if (rig.Sim.Bright == 40)
			{
				LcdStreamStore.Meta meta2 = rig.Store.ReadMeta();
				if (meta2 != null && meta2.Bright == 40 && meta2.Has)
				{
					RgbLcdResultDto result2 = rig.Bridge.View().Result;
					num6 = ((result2 != null && result2.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg() && result2.Ok) ? 1 : 0);
					goto IL_0ba2;
				}
			}
			num6 = 0;
			goto IL_0ba2;
		}
		finally
		{
			if (rig != null)
			{
				((IDisposable)rig).Dispose();
			}
		}
	}

	private static void SysFeeder(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNA(), RgbLcdSysCatalog.Items.All((RgbLcdSysCatalog.Item i) => RyujinLcdProtocol.SysTextOk(i.Label, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk())) && RgbLcdSysCatalog.Items.Select((RgbLcdSysCatalog.Item i) => i.Key).Distinct().Count() == 11, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		LcdSensors sens = new LcdSensors(44.04f, 12.6f, 5200f, 65f, 45.52f, 58f, 97f, 2715f, 250f, 1073f, 8f, 32f);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNa(), V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrC() && V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXi()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fra() && V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRW() && V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNB() && V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNb() && V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXn()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNC() && V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXm()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNc() && RgbLcdSysCatalog.ByKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St()).Value(new LcdSensors(null, null, null, null, null, null, null, null, null, null, null, 0f)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf() && RgbLcdSysCatalog.Items.All((RgbLcdSysCatalog.Item i) => RyujinLcdProtocol.SysTextOk(i.Label, i.Value(sens))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLcdSysSettings rgbLcdSysSettings = RgbLcdSysCatalog.Clean(new RgbLcdSysSettings
		{
			On = true,
			Theme = 5,
			Count = 9,
			Items = new List<string>
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xa()
			}
		});
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fND();
		int num;
		if (rgbLcdSysSettings.On && rgbLcdSysSettings.Theme == 1 && rgbLcdSysSettings.Count == 4 && rgbLcdSysSettings.Items.SequenceEqual(new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXl()
		}))
		{
			RgbLcdSysSettings rgbLcdSysSettings2 = RgbLcdSysCatalog.Clean(null);
			num = ((rgbLcdSysSettings2 != null && !rgbLcdSysSettings2.On && rgbLcdSysSettings2.Theme == 1 && rgbLcdSysSettings2.Count == 1) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig = new Rig();
		try
		{
			AgentSettings settings = new AgentSettings
			{
				Rgb = new RgbSettings
				{
					LcdSys = new RgbLcdSysSettings
					{
						On = true,
						Theme = 1,
						Count = 2,
						Items = new List<string>
						{
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(),
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO()
						}
					}
				}
			};
			bool allowed = true;
			RgbLcdSysFeeder rgbLcdSysFeeder = new RgbLcdSysFeeder(new RgbLcdSysFeeder.Options
			{
				Settings = () => settings,
				Allowed = () => allowed,
				Sensors = () => sens,
				Send = delegate(RgbLcdRequestDto req)
				{
					rig.Acts.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIV() + req.Act);
					return rig.SendPublic(req);
				}
			});
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNd();
			int num2;
			if (rgbLcdSysFeeder.Active && rgbLcdSysFeeder.LastError == null)
			{
				var (b, b2) = rig.Sim.Shown;
				if (b == 33 && b2 == 0 && rig.Sim.SysCount == 2 && rig.Sim.SysValues[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRW())
				{
					num2 = ((rgbLcdSysFeeder.Live.Count == 2) ? 1 : 0);
					goto IL_04af;
				}
			}
			num2 = 0;
			goto IL_04af;
			IL_04af:
			t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig.Sim.Sent.Clear();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNE(), rig.Sim.Sent.Count > 0 && !rig.Sim.Sent.Any((byte[] r) => r[1] == 81), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			allowed = false;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNe(), !rgbLcdSysFeeder.Active && rig.Sim.Shown.Kind == 20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig.Sim.Sent.Clear();
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			settings.Rgb.LcdSys.On = false;
			allowed = true;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNF(), rig.Sim.Sent.Count == 0 && !rgbLcdSysFeeder.Active && rgbLcdSysFeeder.Live.Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			int busyWaitMs = RgbLcdBridge.BusyWaitMs;
			RgbLcdBridge.BusyWaitMs = 1;
			try
			{
				int calls = 0;
				RgbLcdBridge rgbLcdBridge = new RgbLcdBridge(delegate
				{
					calls++;
					return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, Ok: false, OldHelper: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi(), null));
				}, null, delegate
				{
				});
				rgbLcdBridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL(), null, 0, 0).GetAwaiter().GetResult();
				int inf = 0;
				new RgbLcdBridge(delegate
				{
					inf++;
					return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, Ok: false, OldHelper: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi(), null));
				}, null, delegate
				{
				}).InfoAsync().GetAwaiter().GetResult();
				string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNf();
				int num3;
				if (calls == 12)
				{
					RgbLcdResultDto result = rgbLcdBridge.View().Result;
					if (result != null && !result.Ok && result.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi())
					{
						num3 = ((inf == 1) ? 1 : 0);
						goto IL_074f;
					}
				}
				num3 = 0;
				goto IL_074f;
				IL_074f:
				t.Check(row3, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			finally
			{
				RgbLcdBridge.BusyWaitMs = busyWaitMs;
			}
		}
		finally
		{
			if (rig != null)
			{
				((IDisposable)rig).Dispose();
			}
		}
		string V(string k)
		{
			return RgbLcdSysCatalog.ByKey(k).Value(sens);
		}
	}

	private static void Power(RgbTest t)
	{
		int[] array = new int[2] { 2, 3 };
		for (int i = 0; i < array.Length; i++)
		{
			int gen = array[i];
			using Rig rig = new Rig(gen);
			rig.Bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNG(), RyujinLcdSuite.Gif(320, 240, 3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()).GetAwaiter().GetResult();
			rig.Bridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(), null, 0, 37).GetAwaiter().GetResult();
			(byte, byte) shown = rig.Sim.Shown;
			int count = rig.Sim.Files.Count;
			rig.Acts.Clear();
			rig.Sim.Sent.Clear();
			rig.Bridge.PowerAsync(on: false).GetAwaiter().GetResult();
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNg() + gen + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNH();
			RgbLcdPowerWebDto power = rig.Bridge.View().Power;
			int num;
			if (power != null && power.Supported && power.Off && !power.Pending && power.Suspended && power.Err == null && rig.Sim.Backlight == 0)
			{
				var (b, b2) = rig.Sim.Shown;
				var (b3, b4) = shown;
				if (b == b3 && b2 == b4 && rig.Sim.Files.Count == count)
				{
					RgbLcdSlotDto shown2 = rig.Bridge.View().Shown;
					if (shown2 != null && shown2.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA() && rig.Acts.SequenceEqual(new string[2]
					{
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()
					}))
					{
						num = ((!rig.Sim.Sent.Any((byte[] r) => (uint)(r[1] - 114) <= 2u)) ? 1 : 0);
						goto IL_04bf;
					}
				}
			}
			num = 0;
			goto IL_04bf;
			IL_05fa:
			string row2;
			int num2;
			t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig.Bridge.PowerAsync(on: true).GetAwaiter().GetResult();
			string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNg() + gen + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNJ();
			int num3;
			if (rig.Sim.Backlight == 37)
			{
				var (b5, b6) = rig.Sim.Shown;
				var (b7, b8) = shown;
				if (b5 == b7 && b6 == b8)
				{
					power = rig.Bridge.View().Power;
					if (power != null && !power.Off && !power.Pending && !power.Suspended && power.Err == null)
					{
						RgbLcdResultDto result3 = rig.Bridge.View().Result;
						num3 = ((result3 != null && result3.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && result3.Ok) ? 1 : 0);
						goto IL_0249;
					}
				}
			}
			num3 = 0;
			goto IL_0249;
			IL_04bf:
			t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig.Acts.Clear();
			rig.Bridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL(), null, 0, 0).GetAwaiter().GetResult();
			rig.Bridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(), null, 0, 100).GetAwaiter().GetResult();
			rig.Bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNh(), RyujinLcdSuite.Jpeg(320, 240, 192), null).GetAwaiter().GetResult();
			row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNg() + gen + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNI();
			if (rig.Acts.Count == 0)
			{
				var (b9, b10) = rig.Sim.Shown;
				var (b11, b12) = shown;
				if (b9 == b11 && b10 == b12)
				{
					RgbLcdResultDto result4 = rig.Bridge.View().Result;
					num2 = ((result4 != null && !result4.Ok && result4.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNi()) ? 1 : 0);
					goto IL_05fa;
				}
			}
			num2 = 0;
			goto IL_05fa;
			IL_0249:
			t.Check(row3, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig.Bridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(), null, 0, 0).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNg() + gen + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNj(), rig.Acts.Last() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && rig.Bridge.View().Power.Off, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLcdBridge rgbLcdBridge = rig.New();
			rig.Sim.Backlight = 80;
			rig.Clock.Now += 3001L;
			rig.Acts.Clear();
			rgbLcdBridge.KeepPowerAsync(0L).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNg() + gen + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNK(), rig.Sim.Backlight == 0 && rgbLcdBridge.View().Power.Off && rgbLcdBridge.View().Result.Seq == 0 && rig.Acts.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig.Acts.Clear();
			rgbLcdBridge.KeepSavedAsync(0L, () => true).GetAwaiter().GetResult();
			rgbLcdBridge.KeepSavedAsync(90000L, () => true).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNg() + gen + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNk(), rig.Acts.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbLcdBridge.PowerAsync(on: true).GetAwaiter().GetResult();
			rig.Acts.Clear();
			rgbLcdBridge.KeepPowerAsync(300000L).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNg() + gen + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNL(), rig.Acts.Count == 0 && rig.Sim.Backlight == 37, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (Rig rig2 = new Rig
		{
			Deferred = true
		})
		{
			rig2.Bridge.InfoAsync().GetAwaiter().GetResult();
			rig2.Run();
			rig2.Bridge.InfoAsync().GetAwaiter().GetResult();
			rig2.Bridge.PowerAsync(on: false).GetAwaiter().GetResult();
			string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNl();
			RgbLcdPowerWebDto power2 = rig2.Bridge.View().Power;
			t.Check(row4, power2 != null && power2.Pending && !power2.Off && power2.Suspended && rig2.Sim.Backlight == 64 && rig2.Bridge.View().Result.Seq == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig2.Run();
			rig2.Bridge.KeepPowerAsync(3000L).GetAwaiter().GetResult();
			string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNM();
			power2 = rig2.Bridge.View().Power;
			int num4;
			if (power2 != null && !power2.Pending && power2.Off)
			{
				RgbLcdResultDto result5 = rig2.Bridge.View().Result;
				num4 = ((result5 != null && result5.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && result5.Ok && result5.Seq == 1) ? 1 : 0);
			}
			else
			{
				num4 = 0;
			}
			t.Check(row5, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (Rig rig3 = new Rig())
		{
			rig3.Bridge.InfoAsync().GetAwaiter().GetResult();
			rig3.Sim.IgnoreBacklight = true;
			rig3.Bridge.PowerAsync(on: false).GetAwaiter().GetResult();
			string row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNm();
			int num5;
			if (!rig3.Bridge.View().Power.Off)
			{
				RgbLcdPowerWebDto power3 = rig3.Bridge.View().Power;
				if (power3 != null && !power3.Pending && power3.Suspended && power3.Err != null)
				{
					RgbLcdResultDto result6 = rig3.Bridge.View().Result;
					num5 = ((result6 != null && result6.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && !result6.Ok) ? 1 : 0);
					goto IL_099e;
				}
			}
			num5 = 0;
			goto IL_099e;
			IL_099e:
			t.Check(row6, (byte)num5 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		Lc3LcdService service;
		List<RgbLcdRequestDto> requests;
		bool dropWakeReply;
		string path;
		using (Rig rig4 = new Rig())
		{
			Lc3ServiceSuite.Probe probe = new Lc3ServiceSuite.Probe();
			service = Lc3ServiceSuite.Service(probe);
			requests = new List<RgbLcdRequestDto>();
			dropWakeReply = false;
			path = Path.Combine(rig4.Dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNN());
			RgbLcdBridge rgbLcdBridge2 = NewLc();
			rgbLcdBridge2.InfoAsync().GetAwaiter().GetResult();
			rgbLcdBridge2.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNn(), Lc3AviSuite.Fixture(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()).GetAwaiter().GetResult();
			rgbLcdBridge2.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(), null, 0, 45).GetAwaiter().GetResult();
			requests.Clear();
			probe.Sent.Clear();
			rgbLcdBridge2.PowerAsync(on: false).GetAwaiter().GetResult();
			string row7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNO();
			int num6;
			if (rgbLcdBridge2.View().Power.Off && probe.Sent.Any((byte[] r) => r.SequenceEqual(Lc3LcdProtocol.Blank())))
			{
				RgbLcdSlotDto shown3 = rgbLcdBridge2.View().Shown;
				if (shown3 != null && shown3.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && shown3.Slot == 5)
				{
					List<RgbLcdFileDto> files = rgbLcdBridge2.View().Files;
					if (files != null && files.Count == 1)
					{
						RgbLcdFileDto rgbLcdFileDto = files[0];
						if (rgbLcdFileDto != null && rgbLcdFileDto.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNn())
						{
							num6 = (requests.All(delegate(RgbLcdRequestDto r)
							{
								string act3 = r.Act;
								return (act3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp() || act3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()) ? true : false;
							}) ? 1 : 0);
							goto IL_0c3f;
						}
					}
				}
			}
			num6 = 0;
			goto IL_0c3f;
			IL_0b95:
			string row8;
			int num7;
			t.Check(row8, (byte)num7 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			probe.RejectCommand = 81;
			rgbLcdBridge2.PowerAsync(on: false).GetAwaiter().GetResult();
			string row9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNP();
			int num8;
			RgbLcdPowerWebDto power4;
			if (probe.Config[2] == 0 && !rgbLcdBridge2.View().Power.Off)
			{
				power4 = rgbLcdBridge2.View().Power;
				if (power4 != null && !power4.Pending && power4.Suspended && power4.Err != null)
				{
					num8 = ((!rgbLcdBridge2.View().Result.Ok) ? 1 : 0);
					goto IL_1463;
				}
			}
			num8 = 0;
			goto IL_1463;
			IL_0c3f:
			t.Check(row7, (byte)num6 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			requests.Clear();
			probe.Sent.Clear();
			rgbLcdBridge2.PowerAsync(on: true).GetAwaiter().GetResult();
			row8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNo();
			if (!rgbLcdBridge2.PowerSuspended)
			{
				RgbLcdResultDto result7 = rgbLcdBridge2.View().Result;
				if (result7 != null && result7.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && result7.Ok && rgbLcdBridge2.View().Backlight == 45 && requests.Any((RgbLcdRequestDto r) => r != null && r.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() && r.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && r.Slot == 5) && requests.All(delegate(RgbLcdRequestDto r)
				{
					string act2 = r.Act;
					return (act2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp() || act2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() || act2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK()) ? true : false;
				}))
				{
					num7 = (probe.Sent.Any((byte[] r) => r.SequenceEqual(Lc3LcdProtocol.PlayAnimation(5))) ? 1 : 0);
					goto IL_0b95;
				}
			}
			num7 = 0;
			goto IL_0b95;
			IL_0d74:
			string row10;
			int num9;
			t.Check(row10, (byte)num9 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			probe.RejectJpegPlay = false;
			rgbLcdBridge2.PowerAsync(on: true).GetAwaiter().GetResult();
			string row11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNR();
			int num10;
			if (!rgbLcdBridge2.PowerSuspended)
			{
				RgbLcdSlotDto shown4 = rgbLcdBridge2.View().Shown;
				num10 = ((shown4 != null && shown4.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && shown4.Slot == 9) ? 1 : 0);
			}
			else
			{
				num10 = 0;
			}
			t.Check(row11, (byte)num10 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbLcdBridge2.PowerAsync(on: false).GetAwaiter().GetResult();
			requests.Clear();
			probe.RejectJpegPlay = true;
			rgbLcdBridge2.PowerAsync(on: true, systemInfo: true).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNr(), !rgbLcdBridge2.PowerSuspended && rgbLcdBridge2.View().Result.Ok && requests.All(delegate(RgbLcdRequestDto r)
			{
				string act = r.Act;
				return (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()) ? true : false;
			}) && rgbLcdBridge2.View().Files.Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			probe.RejectJpegPlay = false;
			rgbLcdBridge2.PowerAsync(on: false).GetAwaiter().GetResult();
			dropWakeReply = true;
			rgbLcdBridge2.PowerAsync(on: true, systemInfo: true).GetAwaiter().GetResult();
			string row12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNS();
			int num11;
			if (probe.Config[2] == 45)
			{
				power4 = rgbLcdBridge2.View().Power;
				if (power4 != null && !power4.Off && !power4.Pending && power4.Suspended && power4.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMC())
				{
					num11 = ((!rgbLcdBridge2.View().Result.Ok) ? 1 : 0);
					goto IL_0f6a;
				}
			}
			num11 = 0;
			goto IL_0f6a;
			IL_0f6a:
			t.Check(row12, (byte)num11 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			dropWakeReply = false;
			rgbLcdBridge2.PowerAsync(on: true, systemInfo: true).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNs(), !rgbLcdBridge2.PowerSuspended && rgbLcdBridge2.View().Result.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			using (LRig lRig = new LRig())
			{
				lRig.Bridge.InfoAsync().GetAwaiter().GetResult();
				lRig.Pump();
				lRig.Bridge.InfoAsync().GetAwaiter().GetResult();
				lRig.Bridge.PowerAsync(on: false).GetAwaiter().GetResult();
				string row13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNT();
				power4 = lRig.Bridge.View().Power;
				t.Check(row13, power4 != null && power4.Supported && power4.Pending && !power4.Off, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				lRig.Pump();
				lRig.Bridge.InfoAsync().GetAwaiter().GetResult();
				string row14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNt();
				int num12;
				if (lRig.Sim.Bright == 0)
				{
					power4 = lRig.Bridge.View().Power;
					if (power4 != null && power4.Off && !power4.Pending)
					{
						num12 = (lRig.Sim.Sent.Any((byte[] r) => r[1] == 12 && r[12] == 0) ? 1 : 0);
						goto IL_1116;
					}
				}
				num12 = 0;
				goto IL_1116;
				IL_1116:
				t.Check(row14, (byte)num12 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				lRig.Restart();
				lRig.Clock.Now += 30000L;
				lRig.Bridge.KeepPowerAsync(lRig.Clock.Now).GetAwaiter().GetResult();
				lRig.Pump();
				lRig.Bridge.KeepPowerAsync(lRig.Clock.Now + 15000).GetAwaiter().GetResult();
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNU(), lRig.Bridge.View().Power.Pending && !lRig.Bridge.View().Power.Off, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				lRig.Pump();
				lRig.Bridge.InfoAsync().GetAwaiter().GetResult();
				string row15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNu();
				power4 = lRig.Bridge.View().Power;
				t.Check(row15, power4 != null && power4.Off && !power4.Pending, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				lRig.Bridge.PowerAsync(on: true).GetAwaiter().GetResult();
				lRig.Pump();
				lRig.Bridge.InfoAsync().GetAwaiter().GetResult();
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNV(), lRig.Sim.Bright == 100 && !lRig.Bridge.PowerSuspended, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				lRig.Sim.FailWrites = true;
				lRig.Bridge.PowerAsync(on: false).GetAwaiter().GetResult();
				lRig.Pump();
				lRig.Bridge.InfoAsync().GetAwaiter().GetResult();
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNv(), !lRig.Bridge.View().Power.Off && !lRig.Bridge.View().Result.Ok && lRig.Bridge.View().Power.Err != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				List<string> unsupportedRequests = new List<string>();
				int pushes = 0;
				RgbLcdBridge rgbLcdBridge3 = new RgbLcdBridge(delegate(RgbLcdRequestDto r)
				{
					unsupportedRequests.Add(r.Act);
					return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, Ok: true, OldHelper: false, null, new RgbLcdDto
					{
						State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
						Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA()
					}));
				}, null, delegate
				{
					pushes++;
				});
				rgbLcdBridge3.InfoAsync().GetAwaiter().GetResult();
				unsupportedRequests.Clear();
				rgbLcdBridge3.PowerAsync(on: false).GetAwaiter().GetResult();
				string row16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNW();
				int num13;
				if (!rgbLcdBridge3.View().Power.Supported && unsupportedRequests.Count == 0)
				{
					RgbLcdResultDto result8 = rgbLcdBridge3.View().Result;
					if (result8 != null && !result8.Ok && result8.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mm())
					{
						num13 = ((pushes == 2) ? 1 : 0);
						goto IL_143f;
					}
				}
				num13 = 0;
				goto IL_143f;
				IL_143f:
				t.Check(row16, (byte)num13 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				return;
			}
			IL_1463:
			t.Check(row9, (byte)num8 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			probe.RejectCommand = 0;
			rgbLcdBridge2.KeepPowerAsync(20000L).GetAwaiter().GetResult();
			string row17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNp();
			power4 = rgbLcdBridge2.View().Power;
			t.Check(row17, power4 != null && power4.Off && power4.Err == null && !power4.Pending, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			probe.RejectJpegPlay = true;
			rgbLcdBridge2.PowerAsync(on: true).GetAwaiter().GetResult();
			probe.RejectJpegPlay = false;
			rgbLcdBridge2.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNQ(), Lc3AviSuite.Fixture().AsSpan(232, BinaryPrimitives.ReadInt32LittleEndian(Lc3AviSuite.Fixture().AsSpan(228, 4))).ToArray(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()).GetAwaiter().GetResult();
			rgbLcdBridge2.PowerAsync(on: false).GetAwaiter().GetResult();
			probe.RejectJpegPlay = true;
			rgbLcdBridge2.PowerAsync(on: true).GetAwaiter().GetResult();
			row10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNq();
			power4 = rgbLcdBridge2.View().Power;
			if (power4 != null && !power4.Off && !power4.Pending && power4.Suspended && power4.Err != null)
			{
				RgbLcdResultDto result9 = rgbLcdBridge2.View().Result;
				if (result9 != null && result9.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && !result9.Ok)
				{
					RgbLcdSlotDto shown5 = rgbLcdBridge2.View().Shown;
					if (shown5 != null && shown5.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && shown5.Slot == 9)
					{
						num9 = ((rgbLcdBridge2.View().Files.Count == 2) ? 1 : 0);
						goto IL_0d74;
					}
				}
			}
			num9 = 0;
			goto IL_0d74;
		}
		RgbLcdBridge NewLc()
		{
			return new RgbLcdBridge(Send, path, delegate
			{
			}, null, (byte[] result2) => Task.FromResult(result2));
		}
		Task<NetworkHelperClient.RgbLcdReply> Send(RgbLcdRequestDto request)
		{
			RgbLcdRequestDto rgbLcdRequestDto = JsonSerializer.Deserialize<RgbLcdRequestDto>(JsonSerializer.Serialize(request));
			requests.Add(rgbLcdRequestDto);
			RgbLcdDto dto;
			string err;
			bool ok = service.Handle(rgbLcdRequestDto, out dto, out err);
			RgbLcdDto lcd = JsonSerializer.Deserialize<RgbLcdDto>(JsonSerializer.Serialize(dto));
			if (dropWakeReply && rgbLcdRequestDto != null && rgbLcdRequestDto.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && rgbLcdRequestDto.Value > 0)
			{
				return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: false, Ok: false, OldHelper: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMC(), null));
			}
			return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, ok, OldHelper: false, err, lcd));
		}
	}

	private static void PowerRaces(RgbTest t)
	{
		RgbLcdRouter router;
		List<string> acts;
		Rig interrupted;
		bool throwing;
		Lc3LcdService service;
		List<string> requests;
		using (Rig rig = new Rig())
		{
			rig.Bridge.InfoAsync().GetAwaiter().GetResult();
			rig.Bridge.PowerAsync(on: false).GetAwaiter().GetResult();
			using Rig rig2 = new Rig(3);
			RgbLcdBridge rgbLcdBridge = new RgbLcdBridge(rig2.SendPublic, Path.Combine(rig.Dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.te()), delegate
			{
			});
			rgbLcdBridge.InfoAsync().GetAwaiter().GetResult();
			rig2.Acts.Clear();
			rgbLcdBridge.KeepPowerAsync(0L).GetAwaiter().GetResult();
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNw();
			RgbLcdPowerWebDto power = rgbLcdBridge.View().Power;
			t.Check(row, power != null && power.Supported && !power.Suspended && !power.Off && rig2.Acts.Count == 0 && rig2.Sim.Backlight == 64, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			using Rig rig3 = new Rig();
			rig3.Sim.IgnoreBacklight = true;
			DcSim dcSim = new DcSim();
			long now = 5000000L;
			string family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op();
			DeepCoolService deepcool = new DeepCoolService(() => new DeepCoolOpen(dcSim, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), DeepCoolModel.ByPid(1)), () => now, delegate(Action a)
			{
				a();
			});
			router = new RgbLcdRouter(rig3.Svc, new LianLiLcdService(() => new LianLiOpen(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), () => now, delegate
			{
			}), () => family, () => now, deepcool);
			acts = new List<string>();
			RgbLcdBridge rgbLcdBridge2 = new RgbLcdBridge(Switching, Path.Combine(rig3.Dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.te()), delegate
			{
			});
			rgbLcdBridge2.InfoAsync().GetAwaiter().GetResult();
			rgbLcdBridge2.PowerAsync(on: false).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNX(), rgbLcdBridge2.PowerSuspended && rgbLcdBridge2.View().Power.Err != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA();
			now += 30000L;
			rgbLcdBridge2.InfoAsync().GetAwaiter().GetResult();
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
			using RgbLcdSysFeeder rgbLcdSysFeeder = new RgbLcdSysFeeder(new RgbLcdSysFeeder.Options
			{
				Settings = () => settings,
				Allowed = () => true,
				Sensors = () => new LcdSensors(61.4f, 37.2f, 5100f, 88f, 55f, 60f, 90f, 2700f, 200f, 1000f, 8f, 32f),
				Bridge = rgbLcdBridge2,
				Send = Switching,
				Now = () => now
			});
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNx();
			int num;
			if (!rgbLcdBridge2.PowerSuspended)
			{
				power = rgbLcdBridge2.View().Power;
				if (power != null && !power.Supported && !power.Suspended && !power.Pending && power.Err == null && rgbLcdSysFeeder.Active && acts.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MQ()))
				{
					num = ((dcSim.Sent.Count > 0) ? 1 : 0);
					goto IL_0446;
				}
			}
			num = 0;
			goto IL_0446;
			IL_0446:
			t.Check(row2, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			interrupted = new Rig();
			try
			{
				interrupted.Bridge.InfoAsync().GetAwaiter().GetResult();
				interrupted.Bridge.PowerAsync(on: false).GetAwaiter().GetResult();
				interrupted.Sim.Backlight = 75;
				interrupted.Clock.Now += 3001L;
				throwing = true;
				RgbLcdBridge rgbLcdBridge3 = new RgbLcdBridge(Throwing, Path.Combine(interrupted.Dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.te()), delegate
				{
				});
				rgbLcdBridge3.KeepPowerAsync(0L).GetAwaiter().GetResult();
				int calls = interrupted.Calls;
				rgbLcdBridge3.KeepPowerAsync(1L).GetAwaiter().GetResult();
				string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNY();
				power = rgbLcdBridge3.View().Power;
				t.Check(row3, power != null && !power.Off && !power.Pending && power.Suspended && power.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO() && interrupted.Calls == calls && RgbLcdBridge.StageLock.CurrentCount == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				throwing = false;
				rgbLcdBridge3.PowerAsync(on: false).GetAwaiter().GetResult();
				string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNy();
				power = rgbLcdBridge3.View().Power;
				t.Check(row4, power != null && power.Off && !power.Pending && power.Err == null && rgbLcdBridge3.View().Result.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				using Rig rig4 = new Rig();
				Lc3ServiceSuite.Probe sim = new Lc3ServiceSuite.Probe();
				service = Lc3ServiceSuite.Service(sim);
				requests = new List<string>();
				TaskCompletionSource entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
				TaskCompletionSource<byte[]> release = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
				RgbLcdBridge race = new RgbLcdBridge(Send, Path.Combine(rig4.Dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNZ()), delegate
				{
				}, null, delegate
				{
					entered.SetResult();
					return release.Task;
				});
				race.InfoAsync().GetAwaiter().GetResult();
				requests.Clear();
				byte[] array = Lc3AviSuite.Fixture();
				Task task = race.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNz(), array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH());
				entered.Task.GetAwaiter().GetResult();
				Task task2 = race.PowerAsync(on: false);
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnA(), race.PowerSuspended && race.View().Power.Pending && !task2.IsCompleted && requests.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				release.SetResult(array);
				Task.WhenAll(task, task2).GetAwaiter().GetResult();
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fna(), requests.All((string r) => (r == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp() || r == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()) ? true : false) && race.View().Files.Count == 0 && race.View().Power.Off && RgbLcdBridge.StageLock.CurrentCount == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				race.PowerAsync(on: true).GetAwaiter().GetResult();
				requests.Clear();
				RgbLcdBridge.StageLock.Wait();
				Task<NetworkHelperClient.RgbLcdReply> task3;
				try
				{
					task3 = RgbLcdBridge.PushAsync(Send, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), new byte[64], () => !race.PowerSuspended);
					task2 = race.PowerAsync(on: false);
					t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnB(), !task3.IsCompleted && !task2.IsCompleted && race.PowerSuspended && requests.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				}
				finally
				{
					RgbLcdBridge.StageLock.Release();
				}
				Task.WhenAll(task3, task2).GetAwaiter().GetResult();
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnb(), (object)task3.Result == null && requests.All((string r) => (r == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp() || r == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()) ? true : false) && race.View().Power.Off && RgbLcdBridge.StageLock.CurrentCount == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			finally
			{
				if (interrupted != null)
				{
					((IDisposable)interrupted).Dispose();
				}
			}
		}
		Task<NetworkHelperClient.RgbLcdReply> Send(RgbLcdRequestDto request)
		{
			requests.Add(request.Act);
			RgbLcdDto dto;
			string err;
			bool ok = service.Handle(request, out dto, out err);
			return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, ok, OldHelper: false, err, dto));
		}
		Task<NetworkHelperClient.RgbLcdReply> Switching(RgbLcdRequestDto request)
		{
			acts.Add(request.Act);
			RgbLcdRequestDto req = JsonSerializer.Deserialize<RgbLcdRequestDto>(JsonSerializer.Serialize(request));
			RgbLcdDto dto2;
			string err2;
			bool ok2 = router.Handle(req, out dto2, out err2);
			return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, ok2, OldHelper: false, err2, JsonSerializer.Deserialize<RgbLcdDto>(JsonSerializer.Serialize(dto2))));
		}
		async Task<NetworkHelperClient.RgbLcdReply> Throwing(RgbLcdRequestDto request)
		{
			if (throwing && request.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())
			{
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gLG());
			}
			return await interrupted.SendPublic(request);
		}
	}

	private static void Standby(RgbTest t)
	{
		Rig mismatch;
		bool wrongJob;
		Rig lostReply;
		bool discard;
		Rig interrupted;
		bool throwing;
		using (Rig rig = new Rig())
		{
			rig.Bridge.InfoAsync().GetAwaiter().GetResult();
			RgbLcdWebDto rgbLcdWebDto = rig.Bridge.View();
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnC();
			RgbLcdStandbyWebDto standby = rgbLcdWebDto.Standby;
			t.Check(row, standby != null && standby.Supported && standby.Value == 80 && !standby.Off && rgbLcdWebDto.Backlight == 64 && !rig.Bridge.PowerSuspended, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig.Bridge.StandbyAsync(on: false).GetAwaiter().GetResult();
			string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnc();
			standby = rig.Bridge.View().Standby;
			int num;
			if (standby != null && standby.Off && standby.Value == 0 && !standby.Pending && standby.Err == null && rig.Sim.Backlight == 64 && rig.Sim.StandbyBacklight == 0 && !rig.Bridge.PowerSuspended)
			{
				RgbLcdResultDto result = rig.Bridge.View().Result;
				if (result != null && result.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS() && result.Ok)
				{
					num = (rig.Sim.Sent.Any((byte[] r) => r[1] == 92 && r[7] == 64 && r[12] == 0) ? 1 : 0);
					goto IL_114b;
				}
			}
			num = 0;
			goto IL_114b;
			IL_0191:
			string row3;
			int num2;
			t.Check(row3, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig.Bridge.StandbyAsync(on: true).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnE(), rig.Sim.Backlight == 0 && rig.Sim.StandbyBacklight == 80 && rig.Bridge.PowerSuspended && rig.Bridge.View().Power.Off, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig.Bridge.PowerAsync(on: true).GetAwaiter().GetResult();
			rig.Bridge.StandbyAsync(on: false).GetAwaiter().GetResult();
			RgbLcdBridge rgbLcdBridge = rig.New();
			rig.Sim.StandbyBacklight = 70;
			rig.Clock.Now += 3001L;
			rig.Acts.Clear();
			rgbLcdBridge.KeepPowerAsync(0L).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fne(), rig.Sim.StandbyBacklight == 0 && rig.Sim.Backlight == 64 && rgbLcdBridge.View().Standby.Off && rgbLcdBridge.View().Result.Seq == 0 && rig.Acts.SequenceEqual(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS()
			}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbLcdBridge.StandbyAsync(on: true).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnF(), rig.Sim.StandbyBacklight == 80 && !rgbLcdBridge.PowerSuspended, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			using (Rig rig2 = new Rig())
			{
				rig2.Bridge.InfoAsync().GetAwaiter().GetResult();
				rig2.Bridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(), null, 0, 30).GetAwaiter().GetResult();
				RgbLcdBridge rgbLcdBridge2 = rig2.New();
				rig2.Acts.Clear();
				rgbLcdBridge2.KeepPowerAsync(90000L).GetAwaiter().GetResult();
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnf(), rig2.Acts.Count == 0 && rig2.Sim.StandbyBacklight == 80, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				using Rig rig3 = new Rig(3);
				RgbLcdBridge rgbLcdBridge3 = new RgbLcdBridge(rig3.SendPublic, Path.Combine(rig.Dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.te()), delegate
				{
				});
				rgbLcdBridge3.InfoAsync().GetAwaiter().GetResult();
				rig3.Acts.Clear();
				rgbLcdBridge3.StandbyAsync(on: false).GetAwaiter().GetResult();
				rgbLcdBridge3.KeepPowerAsync(90000L).GetAwaiter().GetResult();
				string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnG();
				int num3;
				if (!rgbLcdBridge3.View().Standby.Supported && rig3.Acts.Count == 0)
				{
					RgbLcdResultDto result2 = rgbLcdBridge3.View().Result;
					num3 = ((result2 != null && result2.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS() && !result2.Ok && result2.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mm()) ? 1 : 0);
				}
				else
				{
					num3 = 0;
				}
				t.Check(row4, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				using Rig rig4 = new Rig
				{
					Deferred = true
				};
				rig4.Bridge.InfoAsync().GetAwaiter().GetResult();
				rig4.Run();
				rig4.Bridge.InfoAsync().GetAwaiter().GetResult();
				rig4.Acts.Clear();
				rig4.Sim.Sent.Clear();
				rig4.Bridge.StandbyAsync(on: false).GetAwaiter().GetResult();
				string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fng();
				standby = rig4.Bridge.View().Standby;
				t.Check(row5, standby != null && standby.Pending && !standby.Off && standby.Value == 80 && rig4.Bridge.View().Result.Seq == 0 && rig4.Sim.StandbyBacklight == 80 && rig4.Sim.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				rig4.Run();
				rig4.Bridge.KeepPowerAsync(3000L).GetAwaiter().GetResult();
				string row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnH();
				standby = rig4.Bridge.View().Standby;
				int num4;
				if (standby != null && !standby.Pending && standby.Off && standby.Value == 0)
				{
					RgbLcdResultDto result3 = rig4.Bridge.View().Result;
					num4 = ((result3 != null && result3.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS() && result3.Ok) ? 1 : 0);
				}
				else
				{
					num4 = 0;
				}
				t.Check(row6, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				using Rig rig5 = new Rig();
				rig5.Bridge.InfoAsync().GetAwaiter().GetResult();
				rig5.Sim.IgnoreStandby = true;
				rig5.Bridge.StandbyAsync(on: false).GetAwaiter().GetResult();
				string row7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnh();
				standby = rig5.Bridge.View().Standby;
				int num5;
				if (standby != null && !standby.Off && standby.Value == 80 && !standby.Pending && standby.Err != null)
				{
					RgbLcdResultDto result4 = rig5.Bridge.View().Result;
					if (result4 != null && result4.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS() && !result4.Ok && rig5.Sim.Backlight == 64)
					{
						num5 = ((!rig5.Bridge.PowerSuspended) ? 1 : 0);
						goto IL_07b6;
					}
				}
				num5 = 0;
				goto IL_07b6;
				IL_07b6:
				t.Check(row7, (byte)num5 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				int calls5 = rig5.Calls;
				rig5.Bridge.KeepPowerAsync(20000L).GetAwaiter().GetResult();
				int calls6 = rig5.Calls;
				rig5.Bridge.KeepPowerAsync(20001L).GetAwaiter().GetResult();
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnI(), calls6 > calls5 && rig5.Calls == calls6 && rig5.Bridge.View().Standby.Err != null && !rig5.Bridge.View().Standby.Off, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				using Rig rig6 = new Rig();
				rig6.Bridge.InfoAsync().GetAwaiter().GetResult();
				rig6.Sim.StallOn = 220;
				rig6.Sim.StallNext = 3;
				rig6.Bridge.StandbyAsync(on: false).GetAwaiter().GetResult();
				string row8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fni();
				standby = rig6.Bridge.View().Standby;
				int num6;
				if (standby != null && standby.Supported && !standby.Off && !standby.Pending && standby.Value == -1 && standby.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PG())
				{
					RgbLcdResultDto result5 = rig6.Bridge.View().Result;
					num6 = ((result5 != null && result5.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS() && !result5.Ok && result5.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PG()) ? 1 : 0);
				}
				else
				{
					num6 = 0;
				}
				t.Check(row8, (byte)num6 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				rig6.Sim.StallOn = null;
				rig6.Bridge.StandbyAsync(on: false).GetAwaiter().GetResult();
				string row9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnJ();
				standby = rig6.Bridge.View().Standby;
				t.Check(row9, standby != null && standby.Supported && standby.Off && standby.Value == 0 && !standby.Pending && standby.Err == null && rig6.Bridge.View().Result.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				mismatch = new Rig
				{
					Deferred = true
				};
				try
				{
					wrongJob = false;
					RgbLcdBridge rgbLcdBridge4 = new RgbLcdBridge(Mismatch, null, delegate
					{
					});
					rgbLcdBridge4.InfoAsync().GetAwaiter().GetResult();
					mismatch.Run();
					rgbLcdBridge4.InfoAsync().GetAwaiter().GetResult();
					rgbLcdBridge4.StandbyAsync(on: false).GetAwaiter().GetResult();
					wrongJob = true;
					rgbLcdBridge4.InfoAsync().GetAwaiter().GetResult();
					string row10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnj();
					standby = rgbLcdBridge4.View().Standby;
					int num7;
					if (standby != null && !standby.Pending && !standby.Off && standby.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwW())
					{
						RgbLcdResultDto result6 = rgbLcdBridge4.View().Result;
						num7 = ((result6 != null && result6.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS() && !result6.Ok && result6.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwW()) ? 1 : 0);
					}
					else
					{
						num7 = 0;
					}
					t.Check(row10, (byte)num7 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					lostReply = new Rig();
					try
					{
						discard = false;
						RgbLcdBridge rgbLcdBridge5 = new RgbLcdBridge(DropStandby, null, delegate
						{
						});
						rgbLcdBridge5.InfoAsync().GetAwaiter().GetResult();
						rgbLcdBridge5.StandbyAsync(on: false).GetAwaiter().GetResult();
						discard = true;
						rgbLcdBridge5.StandbyAsync(on: true).GetAwaiter().GetResult();
						string row11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnK();
						int num8;
						if (lostReply.Sim.StandbyBacklight == 80)
						{
							standby = rgbLcdBridge5.View().Standby;
							num8 = ((standby != null && standby.Supported && !standby.Off && standby.Value == -1 && !standby.Pending && standby.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMC()) ? 1 : 0);
						}
						else
						{
							num8 = 0;
						}
						t.Check(row11, (byte)num8 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
						discard = false;
						rgbLcdBridge5.StandbyAsync(on: true).GetAwaiter().GetResult();
						string row12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnk();
						standby = rgbLcdBridge5.View().Standby;
						t.Check(row12, standby != null && standby.Supported && !standby.Off && standby.Value == 80 && !standby.Pending && standby.Err == null && rgbLcdBridge5.View().Result.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
						interrupted = new Rig();
						try
						{
							interrupted.Bridge.InfoAsync().GetAwaiter().GetResult();
							interrupted.Bridge.StandbyAsync(on: false).GetAwaiter().GetResult();
							interrupted.Sim.StandbyBacklight = 70;
							interrupted.Clock.Now += 3001L;
							throwing = true;
							RgbLcdBridge rgbLcdBridge6 = new RgbLcdBridge(Throwing, Path.Combine(interrupted.Dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.te()), delegate
							{
							});
							rgbLcdBridge6.KeepPowerAsync(0L).GetAwaiter().GetResult();
							int calls7 = interrupted.Calls;
							rgbLcdBridge6.KeepPowerAsync(1L).GetAwaiter().GetResult();
							string row13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnL();
							standby = rgbLcdBridge6.View().Standby;
							t.Check(row13, standby != null && standby.Supported && !standby.Off && standby.Value == -1 && !standby.Pending && standby.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO() && interrupted.Calls == calls7 && !rgbLcdBridge6.PowerSuspended && RgbLcdBridge.StageLock.CurrentCount == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
							throwing = false;
							rgbLcdBridge6.StandbyAsync(on: false).GetAwaiter().GetResult();
							string row14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnl();
							standby = rgbLcdBridge6.View().Standby;
							t.Check(row14, standby != null && standby.Supported && standby.Off && standby.Value == 0 && !standby.Pending && standby.Err == null && rgbLcdBridge6.View().Result.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
							int calls4 = 0;
							RgbLcdBridge rgbLcdBridge7 = new RgbLcdBridge(delegate
							{
								calls4++;
								return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, Ok: true, OldHelper: false, null, new RgbLcdDto
								{
									State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
									Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op(),
									Gen = 2,
									Backlight = 64
								}));
							}, null, delegate
							{
							});
							rgbLcdBridge7.InfoAsync().GetAwaiter().GetResult();
							rgbLcdBridge7.StandbyAsync(on: false).GetAwaiter().GetResult();
							string row15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnM();
							int num9;
							if (!rgbLcdBridge7.View().Standby.Supported && calls4 == 1)
							{
								RgbLcdResultDto result7 = rgbLcdBridge7.View().Result;
								num9 = ((result7 != null && result7.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS() && !result7.Ok && result7.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mm()) ? 1 : 0);
							}
							else
							{
								num9 = 0;
							}
							t.Check(row15, (byte)num9 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
							Lc3ServiceSuite.Probe sim = new Lc3ServiceSuite.Probe();
							Lc3LcdService lc3Service = Lc3ServiceSuite.Service(sim);
							calls4 = 0;
							RgbLcdBridge rgbLcdBridge8 = new RgbLcdBridge(delegate(RgbLcdRequestDto r)
							{
								calls4++;
								RgbLcdDto dto;
								string err;
								bool ok = lc3Service.Handle(r, out dto, out err);
								return Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: true, ok, OldHelper: false, err, dto));
							}, null, delegate
							{
							});
							rgbLcdBridge8.InfoAsync().GetAwaiter().GetResult();
							calls4 = 0;
							rgbLcdBridge8.StandbyAsync(on: false).GetAwaiter().GetResult();
							t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnm(), !rgbLcdBridge8.View().Standby.Supported && calls4 == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
							return;
						}
						finally
						{
							if (interrupted != null)
							{
								((IDisposable)interrupted).Dispose();
							}
						}
					}
					finally
					{
						if (lostReply != null)
						{
							((IDisposable)lostReply).Dispose();
						}
					}
				}
				finally
				{
					if (mismatch != null)
					{
						((IDisposable)mismatch).Dispose();
					}
				}
			}
			IL_114b:
			t.Check(row2, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig.Bridge.StandbyAsync(on: true).GetAwaiter().GetResult();
			string row16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnD();
			int num10;
			if (rig.Sim.StandbyBacklight == 80 && rig.Sim.Backlight == 64)
			{
				standby = rig.Bridge.View().Standby;
				num10 = ((standby != null && !standby.Off && standby.Value == 80 && !standby.Pending && standby.Err == null) ? 1 : 0);
			}
			else
			{
				num10 = 0;
			}
			t.Check(row16, (byte)num10 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig.Bridge.PowerAsync(on: false).GetAwaiter().GetResult();
			RgbLcdPowerWebDto power = rig.Bridge.View().Power;
			rig.Bridge.StandbyAsync(on: false).GetAwaiter().GetResult();
			row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnd();
			RgbLcdPowerWebDto power2 = rig.Bridge.View().Power;
			if (power2 != null && power2.Off && power2.Suspended)
			{
				standby = rig.Bridge.View().Standby;
				if (standby != null && standby.Off && !standby.Pending && rig.Sim.Backlight == 0)
				{
					num2 = (power.Off ? 1 : 0);
					goto IL_0191;
				}
			}
			num2 = 0;
			goto IL_0191;
		}
		async Task<NetworkHelperClient.RgbLcdReply> DropStandby(RgbLcdRequestDto request)
		{
			NetworkHelperClient.RgbLcdReply rgbLcdReply = await lostReply.SendPublic(request);
			return (discard && request.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS()) ? new NetworkHelperClient.RgbLcdReply(Reached: false, Ok: false, OldHelper: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMC(), null) : rgbLcdReply;
		}
		async Task<NetworkHelperClient.RgbLcdReply> Mismatch(RgbLcdRequestDto request)
		{
			NetworkHelperClient.RgbLcdReply rgbLcdReply2 = await mismatch.SendPublic(request);
			if (wrongJob)
			{
				RgbLcdJobDto rgbLcdJobDto = rgbLcdReply2.Lcd?.Job;
				if (rgbLcdJobDto != null)
				{
					rgbLcdJobDto.Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg();
				}
			}
			return rgbLcdReply2;
		}
		async Task<NetworkHelperClient.RgbLcdReply> Throwing(RgbLcdRequestDto request)
		{
			if (throwing && request.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS())
			{
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gLG());
			}
			return await interrupted.SendPublic(request);
		}
	}

	private static void StartupRestore(RgbTest t)
	{
		int[] array = new int[2] { 2, 3 };
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i];
			using Rig rig3 = new Rig(num);
			rig3.Bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNQ(), RyujinLcdSuite.Jpeg(320, 240, 192), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()).GetAwaiter().GetResult();
			RgbLcdSlotDto shown = rig3.Bridge.View().Shown;
			RgbLcdBridge rgbLcdBridge = rig3.New();
			rig3.Sim.Shown = (Kind: 33, Slot: 0);
			rgbLcdBridge.KeepSavedAsync(0L, () => true).GetAwaiter().GetResult();
			rgbLcdBridge.KeepSavedAsync(30000L, () => true).GetAwaiter().GetResult();
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnN() + num;
			bool ok;
			if (num != 2)
			{
				ok = rig3.Sim.Shown.Kind == 31 && rig3.Sim.Wallpaper == shown.Slot;
			}
			else
			{
				(byte Kind, byte Slot) shown2 = rig3.Sim.Shown;
				byte item = shown2.Kind;
				byte item2 = shown2.Slot;
				int slot = shown.Slot;
				ok = item == 17 && item2 == (byte)slot;
			}
			t.Check(row, ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		Rig rig2 = new Rig();
		try
		{
			rig2.Bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNn(), RyujinLcdSuite.Gif(320, 240, 3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()).GetAwaiter().GetResult();
			RgbLcdSlotDto shown3 = rig2.Bridge.View().Shown;
			RgbLcdBridge rgbLcdBridge2 = rig2.New();
			rig2.Sim.Shown = (Kind: 33, Slot: 0);
			rig2.Acts.Clear();
			rig2.Sim.Sent.Clear();
			long now = 0L;
			AgentSettings settings = new AgentSettings();
			bool allowed = true;
			using RgbLcdSysFeeder rgbLcdSysFeeder = new RgbLcdSysFeeder(new RgbLcdSysFeeder.Options
			{
				Settings = () => settings,
				Allowed = () => allowed,
				Bridge = rgbLcdBridge2,
				Send = rig2.SendPublic,
				Now = () => now
			});
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnn(), rig2.Acts.Count == 0 && rig2.Sim.Shown.Kind == 33, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			now = 30000L;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnO();
			(byte Kind, byte Slot) shown4 = rig2.Sim.Shown;
			byte item3 = shown4.Kind;
			byte item4 = shown4.Slot;
			int slot2 = shown3.Slot;
			t.Check(row2, item3 == 16 && item4 == (byte)slot2 && rig2.Acts.SequenceEqual(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK()
			}) && rgbLcdBridge2.View().Result.Seq == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fno(), !rig2.Sim.Sent.Any((byte[] r) => (uint)(r[1] - 114) <= 2u) && !rig2.Acts.Any((string a) => (a == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me() || a == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF() || a == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf() || a == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk()) ? true : false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig2.Acts.Clear();
			now += 300000L;
			rgbLcdSysFeeder.TickAsync().GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnP(), rig2.Acts.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLcdBridge rgbLcdBridge3 = rig2.New();
			rgbLcdBridge3.KeepSavedAsync(0L, () => false).GetAwaiter().GetResult();
			rgbLcdBridge3.KeepSavedAsync(90000L, () => false).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnp(), rig2.Acts.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLcdBridge rgbLcdBridge4 = rig2.New();
			rgbLcdBridge4.KeepSavedAsync(0L, () => true).GetAwaiter().GetResult();
			rig2.Old = true;
			rgbLcdBridge4.KeepSavedAsync(30000L, () => true).GetAwaiter().GetResult();
			int calls = rig2.Calls;
			rig2.Old = false;
			rgbLcdBridge4.KeepSavedAsync(30001L, () => true).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnQ(), rig2.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig2.Acts.Clear();
			rgbLcdBridge4.KeepSavedAsync(45000L, () => true).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnq(), rig2.Acts.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLcdBridge rgbLcdBridge5 = rig2.New();
			rgbLcdBridge5.KeepSavedAsync(0L, () => true).GetAwaiter().GetResult();
			rgbLcdBridge5.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL(), null, 0, 0).GetAwaiter().GetResult();
			rig2.Acts.Clear();
			rgbLcdBridge5.KeepSavedAsync(90000L, () => true).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnR(), rig2.Acts.Count == 0 && rig2.Sim.Shown.Kind == 20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig2.Bridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), shown3.Slot, 0).GetAwaiter().GetResult();
			RgbLcdBridge rgbLcdBridge6 = rig2.New();
			rgbLcdBridge6.KeepSavedAsync(0L, () => true).GetAwaiter().GetResult();
			rig2.Deferred = true;
			rgbLcdBridge6.KeepSavedAsync(30000L, () => true).GetAwaiter().GetResult();
			rig2.Acts.Clear();
			rgbLcdBridge6.KeepSavedAsync(33000L, () => true).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnr(), rig2.Acts.SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp() }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig2.Run();
			rgbLcdBridge6.KeepSavedAsync(36000L, () => true).GetAwaiter().GetResult();
			rig2.Acts.Clear();
			rgbLcdBridge6.KeepSavedAsync(90000L, () => true).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnS(), rig2.Acts.Count == 0 && rgbLcdBridge6.View().Result.Seq == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig2.Deferred = false;
			RgbLcdBridge rgbLcdBridge7 = rig2.New();
			AgentSettings sysSettings = new AgentSettings
			{
				Rgb = new RgbSettings
				{
					LcdSys = new RgbLcdSysSettings
					{
						On = true
					}
				}
			};
			using RgbLcdSysFeeder rgbLcdSysFeeder2 = new RgbLcdSysFeeder(new RgbLcdSysFeeder.Options
			{
				Settings = () => sysSettings,
				Allowed = () => true,
				Bridge = rgbLcdBridge7,
				Send = rig2.SendPublic
			});
			rgbLcdSysFeeder2.TickAsync().GetAwaiter().GetResult();
			rig2.Acts.Clear();
			rgbLcdBridge7.KeepSavedAsync(90000L, () => true).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fns(), rig2.Acts.Count == 0 && rig2.Sim.Shown.Kind == 33, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			TaskCompletionSource entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			bool block = true;
			RgbLcdBridge rgbLcdBridge8 = new RgbLcdBridge(async delegate(RgbLcdRequestDto req)
			{
				if (block && req.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp())
				{
					entered.SetResult();
					await release.Task;
				}
				return await rig2.SendPublic(req);
			}, Path.Combine(rig2.Dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.te()), delegate
			{
			});
			rgbLcdBridge8.KeepSavedAsync(0L, () => true).GetAwaiter().GetResult();
			Task task = rgbLcdBridge8.KeepSavedAsync(30000L, () => true);
			entered.Task.GetAwaiter().GetResult();
			Task task2 = rgbLcdBridge8.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL(), null, 0, 0);
			rig2.Acts.Clear();
			block = false;
			release.SetResult();
			Task.WhenAll(task, task2).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnT(), !rig2.Acts.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK()) && rig2.Sim.Shown.Kind == 20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rig2.Bridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), shown3.Slot, 0).GetAwaiter().GetResult();
			RgbLcdBridge rgbLcdBridge9 = rig2.New();
			rgbLcdBridge9.KeepSavedAsync(0L, () => true).GetAwaiter().GetResult();
			rig2.Sim.GifMap &= ~(1 << shown3.Slot);
			rig2.Clock.Now += 3001L;
			rig2.Acts.Clear();
			rgbLcdBridge9.KeepSavedAsync(30000L, () => true).GetAwaiter().GetResult();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnt(), rig2.Acts.SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp() }) && rgbLcdBridge9.View().Shown == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			if (rig2 != null)
			{
				((IDisposable)rig2).Dispose();
			}
		}
	}

	private static void Upload(RgbTest t)
	{
		using Rig rig = new Rig();
		byte[] array = RyujinLcdSuite.Gif(320, 240, 30, 20000);
		rig.Bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYo(), array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()).GetAwaiter().GetResult();
		RgbLcdWebDto rgbLcdWebDto = rig.Bridge.View();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnU(), rig.Acts.Count((string a) => a == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF()) == (array.Length + 196608 - 1) / 196608 && rig.Acts.First() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me() && rig.Acts.Last() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), rig.Acts));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnu(), rig.Sim.Files.TryGetValue((2, 7), out var value) && value.SequenceEqual(array), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnV();
		RgbLcdResultDto result = rgbLcdWebDto.Result;
		int num;
		if (result != null && result.Seq == 1 && result.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && result.Ok && rgbLcdWebDto.Files.Count == 1)
		{
			RgbLcdFileDto rgbLcdFileDto = rgbLcdWebDto.Files[0];
			if (rgbLcdFileDto != null && rgbLcdFileDto.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA() && rgbLcdFileDto.Slot == 7 && rgbLcdFileDto.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYo() && rgbLcdFileDto.Thumb == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH())
			{
				RgbLcdSlotDto shown = rgbLcdWebDto.Shown;
				if (shown != null && shown.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA() && shown.Slot == 7 && rgbLcdWebDto.Send == null && rgbLcdWebDto.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
				{
					num = (((rgbLcdWebDto.Gif & 0x80) != 0) ? 1 : 0);
					goto IL_021b;
				}
			}
		}
		num = 0;
		goto IL_021b;
		IL_021b:
		t.Check(row, (byte)num != 0, rgbLcdWebDto.Result.Err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnv(), rig.Pushes >= 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Bridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), 3, 0).GetAwaiter().GetResult();
		rgbLcdWebDto = rig.Bridge.View();
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnW();
		result = rgbLcdWebDto.Result;
		int num2;
		if (result != null && result.Seq == 2 && result.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() && result.Ok)
		{
			RgbLcdSlotDto shown2 = rgbLcdWebDto.Shown;
			if (shown2 != null && shown2.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && shown2.Slot == 3)
			{
				(byte Kind, byte Slot) shown3 = rig.Sim.Shown;
				byte item = shown3.Kind;
				byte item2 = shown3.Slot;
				num2 = ((item == 17 && item2 == 3) ? 1 : 0);
				goto IL_0313;
			}
		}
		num2 = 0;
		goto IL_0313;
		IL_03c9:
		string row3;
		int num3;
		t.Check(row3, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Bridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), 7, 0).GetAwaiter().GetResult();
		rgbLcdWebDto = rig.Bridge.View();
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnX();
		result = rgbLcdWebDto.Result;
		t.Check(row4, result != null && result.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk() && result.Ok && rgbLcdWebDto.Files.Count == 0 && !rig.Sim.Files.ContainsKey((2, 7)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnx(), RyujinLcdSuite.Gif(320, 240, 3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()).GetAwaiter().GetResult();
		rig.Sim.GifMap &= -129;
		rig.Sim.Files.Remove((2, 7));
		rig.Clock.Now += 3001L;
		rig.Bridge.InfoAsync().GetAwaiter().GetResult();
		rgbLcdWebDto = rig.Bridge.View();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnY(), rgbLcdWebDto.Files.Count == 0 && rgbLcdWebDto.Shown == null, rgbLcdWebDto.Files.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + rgbLcdWebDto.Shown?.Slot);
		rig.Bridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(), null, 0, 40).GetAwaiter().GetResult();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fny(), rig.Bridge.View().Backlight == 40 && rig.Sim.Backlight == 40, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int calls = rig.Calls;
		rig.Bridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnZ(), null, 0, 0).GetAwaiter().GetResult();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnz(), rig.Calls == calls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return;
		IL_0313:
		t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLcdBridge rgbLcdBridge = rig.New();
		row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnw();
		List<RgbLcdFileDto> files = rgbLcdBridge.View().Files;
		if (files != null && files.Count == 1)
		{
			RgbLcdFileDto rgbLcdFileDto2 = files[0];
			if (rgbLcdFileDto2 != null && rgbLcdFileDto2.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA() && rgbLcdFileDto2.Slot == 7 && rgbLcdFileDto2.Thumb == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH())
			{
				RgbLcdSlotDto shown4 = rgbLcdBridge.View().Shown;
				num3 = ((shown4 != null && shown4.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && shown4.Slot == 3) ? 1 : 0);
				goto IL_03c9;
			}
		}
		num3 = 0;
		goto IL_03c9;
	}

	private static void Deferred(RgbTest t)
	{
		using Rig rig = new Rig
		{
			Deferred = true
		};
		rig.Bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOA(), RyujinLcdSuite.Jpeg(320, 240, 192, 2000), null).GetAwaiter().GetResult();
		RgbLcdWebDto rgbLcdWebDto = rig.Bridge.View();
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOa();
		int num;
		if (rgbLcdWebDto.Result.Seq == 0)
		{
			RgbLcdJobWebDto job = rgbLcdWebDto.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && job.Running)
			{
				num = ((rgbLcdWebDto.Files.Count == 0) ? 1 : 0);
				goto IL_00a6;
			}
		}
		num = 0;
		goto IL_00a6;
		IL_00a6:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Run();
		rig.Bridge.InfoAsync().GetAwaiter().GetResult();
		rgbLcdWebDto = rig.Bridge.View();
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOB();
		RgbLcdResultDto result = rgbLcdWebDto.Result;
		int num2;
		if (result != null && result.Seq == 1 && result.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && result.Ok)
		{
			List<RgbLcdFileDto> files = rgbLcdWebDto.Files;
			if (files != null && files.Count == 1)
			{
				RgbLcdFileDto rgbLcdFileDto = files[0];
				if (rgbLcdFileDto != null && rgbLcdFileDto.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && rgbLcdFileDto.Slot == 7 && rgbLcdFileDto.Thumb == null)
				{
					RgbLcdSlotDto shown = rgbLcdWebDto.Shown;
					num2 = ((shown != null && shown.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && shown.Slot == 7) ? 1 : 0);
					goto IL_01a2;
				}
			}
		}
		num2 = 0;
		goto IL_01a2;
		IL_01a2:
		t.Check(row2, (byte)num2 != 0, rgbLcdWebDto.Result.Err);
	}

	private static void Failures(RgbTest t)
	{
		using Rig rig = new Rig();
		rig.Bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOb(), RyujinLcdSuite.Gif(640, 480, 3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()).GetAwaiter().GetResult();
		RgbLcdWebDto rgbLcdWebDto = rig.Bridge.View();
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOC();
		RgbLcdResultDto result = rgbLcdWebDto.Result;
		t.Check(row, result != null && result.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && !result.Ok && result.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw() && rgbLcdWebDto.Files.Count == 0 && rig.Sim.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Sim.GifMap = 255;
		rig.Bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOc(), RyujinLcdSuite.Gif(320, 240, 3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()).GetAwaiter().GetResult();
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOD();
		result = rig.Bridge.View().Result;
		t.Check(row2, result != null && !result.Ok && result.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ot(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Bridge.SendAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOd(), new byte[100], null).GetAwaiter().GetResult();
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOE();
		result = rig.Bridge.View().Result;
		t.Check(row3, result != null && !result.Ok && result.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		using Rig rig2 = new Rig
		{
			Old = true
		};
		rig2.Bridge.InfoAsync().GetAwaiter().GetResult();
		rig2.Bridge.ActAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL(), null, 0, 0).GetAwaiter().GetResult();
		RgbLcdWebDto rgbLcdWebDto2 = rig2.Bridge.View();
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flH();
		int num;
		if (rgbLcdWebDto2.Old)
		{
			result = rgbLcdWebDto2.Result;
			num = ((result != null && !result.Ok && result.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC()) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		t.Check(row4, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Sanitize(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOe(), RgbLcdBridge.CleanThumb(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMH() && RgbLcdBridge.CleanThumb(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOF()) == null && RgbLcdBridge.CleanThumb(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOf()) == null && RgbLcdBridge.CleanThumb(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOG()) == null && RgbLcdBridge.CleanThumb(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewy() + new string('A', 16384)) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOg(), RgbLcdBridge.CleanName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOH()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fOh() && RgbLcdBridge.CleanName(new string('x', 90)).Length == 64 && RgbLcdBridge.CleanName(null) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}
}
