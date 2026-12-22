using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed class Lc3ServiceSuite : IRgbSelftestSuite
{
	internal sealed class Probe : IRyujinLink, IDisposable
	{
		public long Now;

		public string Model = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nN();

		public string Firmware = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMP();

		public bool RejectConfigWrite;

		public bool IgnoreConfigWrite;

		public bool RejectJpegPlay;

		public bool RejectAnimationPlay;

		public bool BadChunkAck;

		public bool ThrowReadback;

		public byte RejectCommand;

		public byte OmitCommand;

		public byte[] Config = new byte[14]
		{
			0, 0, 65, 86, 0, 0, 65, 0, 0, 0,
			162, 0, 65, 0
		};

		public readonly List<byte[]> Sent = new List<byte[]>();

		public readonly List<byte[]> BulkBytes = new List<byte[]>();

		private readonly Queue<byte[]> _replies = new Queue<byte[]>();

		public bool Send(byte[] r)
		{
			Sent.Add((byte[])r.Clone());
			if (r[1] == OmitCommand)
			{
				return true;
			}
			bool flag = ThrowReadback;
			if (flag)
			{
				byte b = r[1];
				flag = ((b == 208 || b == 221) ? true : false);
			}
			if (flag)
			{
				throw new IOException();
			}
			byte[] array = new byte[65];
			array[0] = 236;
			array[1] = (byte)(r[1] & 0x7Fu);
			if (r[1] == RejectCommand)
			{
				array[2] = 2;
				_replies.Enqueue(array);
				return true;
			}
			byte[] array2 = Array.Empty<byte>();
			byte[] array3 = null;
			switch (r[1])
			{
			case 129:
				array2 = Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGZ());
				break;
			case 130:
				array2 = Encoding.ASCII.GetBytes(Firmware);
				break;
			case 133:
				array2 = Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggA());
				break;
			case 134:
				array2 = Encoding.ASCII.GetBytes(Model);
				break;
			case 220:
				array2 = Config;
				break;
			case 241:
				array2 = new byte[9] { 1, 0, 128, 0, 0, 0, 64, 0, 0 };
				break;
			case 92:
				if (RejectConfigWrite)
				{
					array[2] = 2;
				}
				else if (!IgnoreConfigWrite)
				{
					Config = r.Skip(3).Take(14).ToArray();
				}
				break;
			case 81:
				array[2] = (byte)(((!RejectJpegPlay || r[2] != 17) && (!RejectAnimationPlay || r[2] != 20 || r[3] != 1)) ? 1u : 2u);
				break;
			case 113:
				array3 = new byte[3] { 238, 18, 0 };
				break;
			case 115:
				array3 = new byte[4]
				{
					238,
					19,
					0,
					r[2]
				};
				break;
			case 127:
				array2 = new byte[2] { 0, 16 };
				break;
			default:
				array[2] = 2;
				break;
			case 93:
			case 94:
			case 95:
			case 114:
				break;
			}
			Array.Copy(array2, 0, array, 3, array2.Length);
			_replies.Enqueue(array);
			if (array3 != null)
			{
				_replies.Enqueue(array3);
			}
			return true;
		}

		public byte[]? Read(int timeoutMs)
		{
			Now += ((_replies.Count != 0) ? 1 : timeoutMs);
			if (_replies.Count != 0)
			{
				return _replies.Dequeue();
			}
			return null;
		}

		public bool Bulk(byte[] chunk)
		{
			BulkBytes.Add((byte[])chunk.Clone());
			int num = chunk.Length - (BadChunkAck ? 1 : 0);
			_replies.Enqueue(new byte[5]
			{
				238,
				20,
				0,
				(byte)num,
				(byte)(num >> 8)
			});
			return true;
		}

		public void Dispose()
		{
		}
	}

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNq();

	public int Order => 64;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Probe probe = new Probe();
		Lc3LcdService lc3LcdService = Service(probe);
		RgbLcdDto dto;
		string err;
		bool flag = lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out dto, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNR(), flag && err == null && dto.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && dto.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm() && dto.Model == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nN() && dto.Fw == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMP() && dto.Width == 480 && dto.Height == 480 && !dto.StorageMapKnown && dto.Jpg == 0 && dto.Gif == 0 && dto.SysMax == 1 && dto.Sys == null && probe.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
			Value = 44
		}, out RgbLcdDto dto2, out err);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNr();
		int num;
		RgbLcdJobDto job;
		if (err == null)
		{
			job = dto2.Job;
			if (job != null && job.Ok && !job.Running && dto2.Backlight == 44 && probe.Config[2] == 44 && probe.Config[6] == 44)
			{
				num = ((probe.Config[12] == 44) ? 1 : 0);
				goto IL_018b;
			}
		}
		num = 0;
		goto IL_018b;
		IL_018b:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNS(), probe.Config[3] == 86 && probe.Config[10] == 162, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe probe2 = new Probe
		{
			Model = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNs()
		};
		Service(probe2).Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
			Value = 50
		}, out RgbLcdDto dto3, out string err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNT(), dto3.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu() && dto3.Job?.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NU() && probe2.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe probe3 = new Probe
		{
			Firmware = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNt()
		};
		Service(probe3).Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()
		}, out dto3, out err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNU(), dto3.Job?.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NU() && probe3.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Service(new Probe
		{
			RejectConfigWrite = true
		}).Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
			Value = 90
		}, out dto3, out err2);
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNu();
		job = dto3.Job;
		t.Check(row2, job != null && !job.Running && !job.Ok && dto3.Job.Err != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Service(new Probe
		{
			IgnoreConfigWrite = true
		}).Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
			Value = 90
		}, out dto3, out err2);
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNV();
		job = dto3.Job;
		t.Check(row3, job != null && !job.Running && !job.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Queue<Action> queue = new Queue<Action>();
		Probe probe4 = new Probe();
		Lc3LcdService lc3LcdService2 = Service(probe4, queue.Enqueue);
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto4, out err2);
		RgbLcdDto dto5;
		bool flag2 = lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()
		}, out dto5, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNv(), dto4.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP() && probe4.Sent.Count == 0 && queue.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNW(), !flag2 && err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		queue.Dequeue()();
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()
		}, out RgbLcdDto dto6, out err2);
		queue.Dequeue()();
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto7, out err2);
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNw();
		job = dto6.Job;
		int num2;
		if (job != null && job.Running)
		{
			job = dto7.Job;
			num2 = ((job != null && !job.Running && job.Ok && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		t.Check(row4, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		new Lc3LcdService(delegate
		{
			throw new IOException();
		}, () => 0L, delegate(Action action)
		{
			action();
		}).Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()
		}, out RgbLcdDto dto8, out err2);
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNX();
		job = dto8.Job;
		t.Check(row5, job != null && !job.Running && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNx(), !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Size = 100
		}, out dto5, out err) && err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNY(), !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(),
			Size = 100,
			Slot = 9
		}, out dto5, out err) && err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNy(), !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Size = 60001,
			Slot = 9
		}, out dto5, out err) && err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Size = 100,
			Slot = 9
		}, out dto5, out err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNZ(), !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 1,
			Data = new byte[100]
		}, out dto5, out err) && err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 0,
			Data = new byte[100]
		}, out dto5, out err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNz(), !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf(),
			Slot = 9
		}, out RgbLcdDto dto9, out err) && err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL() && dto9.Staged == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnA(), !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Slot = 8
		}, out dto5, out err) && err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fna(), !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
			Items = new List<RgbLcdSysItemDto>()
		}, out dto5, out err) && err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		UploadJobs(t);
		AnimationJobs(t);
		MonitoringJobs(t);
		PowerJobs(t);
		new RgbLcdRouter(new RgbLcdService(() => new RyujinOpen(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), () => 0L, delegate(Action a)
		{
			a();
		}), new LianLiLcdService(() => new LianLiOpen(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), () => 0L, delegate(Action a)
		{
			a();
		}), () => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm(), () => 0L, null, lc3LcdService).Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto10, out err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnB(), dto10.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm() && dto10.Width == 480, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void UploadJobs(RgbTest t)
	{
		byte[] array = Jpeg();
		Queue<Action> queue = new Queue<Action>();
		Probe probe = new Probe();
		Lc3LcdService lc3LcdService = Service(probe, queue.Enqueue);
		RgbLcdDto dto;
		string error;
		bool num = Stage(lc3LcdService, array, out dto, out error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnb();
		int num2;
		if (num && error == null && dto.Staged == 0)
		{
			RgbLcdJobDto job = dto.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && job.Slot == 9 && job.Running && !job.Ok && job.Pct == 0 && queue.Count == 1 && probe.Sent.Count == 0)
			{
				num2 = ((probe.BulkBytes.Count == 0) ? 1 : 0);
				goto IL_041f;
			}
		}
		num2 = 0;
		goto IL_041f;
		IL_00ea:
		string row2;
		int num3;
		t.Check(row2, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return;
		IL_00fe:
		string row3;
		int num4;
		t.Check(row3, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe probe2 = new Probe
		{
			RejectJpegPlay = true
		};
		RgbLcdDto dto2;
		string error2;
		bool num5 = Stage(Service(probe2), array, out dto2, out error2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK());
		row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnD();
		if (num5 && error2 == null)
		{
			RgbLcdJobDto job2 = dto2.Job;
			if (job2 != null && job2.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && job2.Slot == 9 && !job2.Running && !job2.Ok && job2.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nT() && job2.Pct == 99 && dto2.Staged == 0 && probe2.BulkBytes.SelectMany((byte[] b) => b).SequenceEqual(array) && probe2.Sent.Any((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue))
			{
				num3 = (probe2.Sent.Any((byte[] r) => r[1] == 81 && r[2] == 17 && r[4] == 9) ? 1 : 0);
				goto IL_00ea;
			}
		}
		num3 = 0;
		goto IL_00ea;
		IL_0264:
		string row4;
		int num6;
		t.Check(row4, (byte)num6 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe hid = new Probe();
		Lc3LcdService lc3LcdService2 = new Lc3LcdService(() => new Lc3Open(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gga()), () => hid.Now, delegate(Action action)
		{
			action();
		}, () => new Lc3Open(hid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggC()));
		RgbLcdDto dto3;
		string error3;
		bool flag = Stage(lc3LcdService2, array, out dto3, out error3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK());
		hid.Now += 3001L;
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto4, out string err);
		row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnc();
		if (flag && error3 == null)
		{
			RgbLcdJobDto job3 = dto3.Job;
			if (job3 != null && job3.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && !job3.Running && !job3.Ok && job3.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nw() && err == null && dto4.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && dto4.Fw == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMP() && hid.Sent.Count > 0 && hid.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])))
			{
				num4 = ((hid.BulkBytes.Count == 0) ? 1 : 0);
				goto IL_00fe;
			}
		}
		num4 = 0;
		goto IL_00fe;
		IL_041f:
		t.Check(row, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		queue.Dequeue()();
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto5, out error);
		row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnC();
		if (error == null)
		{
			RgbLcdJobDto job4 = dto5.Job;
			if (job4 != null && job4.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && job4.Slot == 9 && !job4.Running && job4.Ok && job4.Err == null && job4.Pct == 100 && probe.BulkBytes.SelectMany((byte[] b) => b).SequenceEqual(array) && probe.Sent.FindIndex((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue) >= 0 && probe.Sent.FindIndex((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue) < probe.Sent.FindIndex((byte[] r) => r[1] == 93 && r[4] == 17))
			{
				num6 = (probe.Sent.Any((byte[] r) => r[1] == 81 && r[2] == 17 && r[3] == 1 && r[4] == 9) ? 1 : 0);
				goto IL_0264;
			}
		}
		num6 = 0;
		goto IL_0264;
	}

	private static void AnimationJobs(RgbTest t)
	{
		byte[] array = Lc3AviSuite.Fixture(3);
		Queue<Action> queue = new Queue<Action>();
		Probe probe = new Probe();
		Lc3LcdService lc3LcdService = Service(probe, queue.Enqueue);
		RgbLcdDto dto;
		string error;
		bool num = Stage(lc3LcdService, array, out dto, out error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), 5);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnd();
		int num2;
		RgbLcdJobDto job;
		if (num && error == null && dto.Staged == 0)
		{
			job = dto.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && job.Slot == 5 && job.Running && job.Pct == 0 && queue.Count == 1 && probe.Sent.Count == 0)
			{
				num2 = ((probe.BulkBytes.Count == 0) ? 1 : 0);
				goto IL_00cf;
			}
		}
		num2 = 0;
		goto IL_00cf;
		IL_00cf:
		t.Check(row, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(ok: !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(),
			Slot = 5
		}, out RgbLcdDto dto2, out error) && error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi() && probe.Sent.Count == 0, row: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnE(), detail: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		queue.Dequeue()();
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto3, out error);
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fne();
		int num3;
		if (error == null)
		{
			job = dto3.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && job.Slot == 5 && !job.Running && job.Ok && job.Err == null && job.Pct == 100 && probe.BulkBytes.SelectMany((byte[] b) => b).SequenceEqual(array) && probe.Sent.FindIndex((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue) < probe.Sent.FindIndex((byte[] r) => r[1] == 93) && probe.Sent.Any((byte[] r) => r[1] == 81 && r[2] == 20 && r[3] == 1 && r[4] == 5))
			{
				num3 = ((!probe.Sent.Any((byte[] r) => r[1] == 114 && r[3] == 1)) ? 1 : 0);
				goto IL_09e0;
			}
		}
		num3 = 0;
		goto IL_09e0;
		IL_02e5:
		string row3;
		int num4;
		t.Check(row3, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe probe2 = new Probe
		{
			RejectAnimationPlay = true
		};
		Lc3LcdService lc3LcdService2 = Service(probe2);
		Stage(lc3LcdService2, array, out RgbLcdDto dto4, out string error2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), 5);
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnf();
		job = dto4.Job;
		t.Check(row4, job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && job.Slot == 5 && !job.Running && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nT() && job.Pct == 99 && probe2.Sent.Any((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		probe2.RejectAnimationPlay = false;
		probe2.Sent.Clear();
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(),
			Slot = 5
		}, out RgbLcdDto dto5, out error2);
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnG();
		job = dto5.Job;
		t.Check(row5, job != null && job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && job.Slot == 5 && job.Ok && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() && probe2.Sent.Any((byte[] r) => r[1] == 81 && r[2] == 20 && r[4] == 5) && !probe2.Sent.Any(delegate(byte[] r)
		{
			byte b4 = r[1];
			return ((uint)(b4 - 113) <= 2u || b4 == 127) ? true : false;
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		probe2.Sent.Clear();
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(),
			Slot = 5
		}, out RgbLcdDto dto6, out error2);
		string row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fng();
		job = dto6.Job;
		t.Check(row6, job != null && job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && job.Slot == 5 && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk() && job.Ok && probe2.Sent.Any((byte[] r) => r[1] == 114 && r[3] == 0 && r[4] == 5) && !probe2.Sent.Any((byte[] r) => r[1] == 114 && r[3] == 1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe probe3 = new Probe
		{
			BadChunkAck = true
		};
		Stage(Service(probe3), array, out RgbLcdDto dto7, out error2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), 5);
		string row7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnH();
		job = dto7.Job;
		t.Check(row7, job != null && job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && job.Slot == 5 && !job.Running && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OS() && job.Pct == 0 && !probe3.Sent.Any(delegate(byte[] r)
		{
			byte b3 = r[1];
			return b3 == 81 || b3 == 93 || (r[1] == 115 && r[2] == byte.MaxValue);
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe probe4 = new Probe();
		Lc3LcdService lc3LcdService3 = Service(probe4);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnh(), !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(),
			Size = 16777217,
			Slot = 5
		}, out dto2, out error) && error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml() && !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(),
			Size = array.Length,
			Slot = 9
		}, out dto2, out error) && error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM() && !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Slot = 5
		}, out dto2, out error) && !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(),
			Slot = 9
		}, out dto2, out error) && probe4.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(),
			Size = array.Length,
			Slot = 5
		}, out dto2, out error2);
		lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 0,
			Data = array
		}, out dto2, out error2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnI(), !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Slot = 5
		}, out RgbLcdDto dto8, out error) && error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nm() && dto8.Staged == array.Length && !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(),
			Slot = 9
		}, out dto2, out error) && error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM() && !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf(),
			Slot = 5
		}, out dto2, out error) && error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nm() && probe4.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(),
			Slot = 5
		}, out RgbLcdDto dto9, out error2);
		string row8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fni();
		job = dto9.Job;
		t.Check(row8, job != null && job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && job.Slot == 5 && job.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		probe4.Sent.Clear();
		byte[] array2 = (byte[])array.Clone();
		array2[112] = 72;
		RgbLcdDto dto10;
		bool flag = Stage(lc3LcdService3, array2, out dto10, out error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), 5);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnJ(), !flag && error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL() && dto10.Staged == 0 && probe4.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return;
		IL_09e0:
		t.Check(row2, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe probe5 = new Probe
		{
			ThrowReadback = true
		};
		Lc3LcdService service = Service(probe5);
		byte[] array3 = Lc3AviSuite.ReferenceFixture();
		RgbLcdDto dto11;
		bool num5 = Stage(service, array3, out dto11, out error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl(), 5);
		row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnF();
		if (num5 && error == null)
		{
			job = dto11.Job;
			if (job != null && job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && !job.Running && job.Ok && job.Err == null && job.Pct == 100 && probe5.BulkBytes.SelectMany((byte[] b) => b).SequenceEqual(array3) && probe5.Sent.Count((byte[] r) => r[1] == 208) == 1 && probe5.Sent.Count((byte[] r) => r[1] == 221) == 1)
			{
				num4 = ((!probe5.Sent.Any(delegate(byte[] r)
				{
					byte b2 = r[1];
					return b2 == 16 || b2 == 32 || (r[1] == 115 && r[2] == 3);
				})) ? 1 : 0);
				goto IL_02e5;
			}
		}
		num4 = 0;
		goto IL_02e5;
	}

	private static RgbLcdRequestDto SysRequest(string label = "CPU TEMP C", string value = "52.4", int seq = 0)
	{
		return new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
			Value = 0,
			Seq = seq,
			Items = new List<RgbLcdSysItemDto>
			{
				new RgbLcdSysItemDto
				{
					Label = label,
					Value = value
				}
			}
		};
	}

	private static void PowerJobs(RgbTest t)
	{
		Probe probe = new Probe();
		Queue<Action> queue = new Queue<Action>();
		Lc3LcdService lc3LcdService = Service(probe, queue.Enqueue);
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto, out string err);
		queue.Dequeue()();
		lc3LcdService.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out dto, out err);
		queue.Dequeue()();
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto2, out err);
		probe.Sent.Clear();
		RgbLcdDto dto3;
		string err2;
		bool num = lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 0
		}, out dto3, out err2);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnj();
		int num2;
		RgbLcdJobDto job;
		if (num && err2 == null)
		{
			job = dto3.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && job.Running && !job.Ok && dto3.Sys == null && dto3.Backlight == 65 && probe.Sent.Count == 0)
			{
				num2 = ((queue.Count == 1) ? 1 : 0);
				goto IL_0138;
			}
		}
		num2 = 0;
		goto IL_0138;
		IL_0124:
		string row2;
		int num3;
		t.Check(row2, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return;
		IL_0138:
		t.Check(row, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(ok: !lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 60
		}, out dto, out err2) && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi() && queue.Count == 1, row: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnK(), detail: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		queue.Dequeue()();
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto4, out err);
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnk();
		job = dto4.Job;
		t.Check(row3, job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && !job.Running && job.Ok && job.Err == null && dto4.Backlight == 0 && dto4.TotalKb == dto2.TotalKb && dto4.FreeKb == dto2.FreeKb && dto4.Sys == null && probe.Sent.Any((byte[] r) => r.SequenceEqual(Lc3LcdProtocol.Blank())) && probe.Sent.All(Lc3LcdProtocol.Allowed) && probe.Sent.All((byte[] r) => r[1] != 241) && probe.BulkBytes.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		probe.Sent.Clear();
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 63
		}, out dto, out err);
		queue.Dequeue()();
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto5, out err);
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnL();
		job = dto5.Job;
		t.Check(row4, job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && job.Ok && !job.Running && dto5.Backlight == 63 && probe.Sent.Any((byte[] r) => r.SequenceEqual(Lc3LcdProtocol.Preset())) && !probe.Sent.Any(delegate(byte[] r)
		{
			byte b = r[1];
			return ((uint)(b - 113) <= 2u || b == 127 || b == 241) ? true : false;
		}) && probe.BulkBytes.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		probe.Sent.Clear();
		lc3LcdService.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out dto, out err);
		queue.Dequeue()();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnl(), probe.Sent.Count((byte[] r) => r[1] == 94) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Lc3LcdService lc3LcdService2 = Service(new Probe());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnM(), !lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = -1
		}, out dto, out err2) && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR() && !lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 101
		}, out dto, out err2) && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Size = 100,
			Slot = 9
		}, out dto, out err);
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 0,
			Data = new byte[50]
		}, out dto, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnm(), !lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 0
		}, out RgbLcdDto dto6, out err2) && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi() && dto6.Staged == 50, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe probe2 = new Probe
		{
			RejectCommand = 81
		};
		queue.Clear();
		Lc3LcdService lc3LcdService3 = Service(probe2, queue.Enqueue);
		lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 0
		}, out RgbLcdDto dto7, out err);
		queue.Dequeue()();
		lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto8, out err);
		row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnN();
		job = dto7.Job;
		if (job != null && job.Running && !job.Ok)
		{
			job = dto8.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && !job.Running && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnn() && probe2.Config[2] == 0)
			{
				num3 = ((probe2.Sent.Count((byte[] r) => r[1] == 81) == 1) ? 1 : 0);
				goto IL_0124;
			}
		}
		num3 = 0;
		goto IL_0124;
	}

	private static void MonitoringJobs(RgbTest t)
	{
		Probe probe = new Probe();
		Lc3LcdService lc3LcdService = Service(probe);
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto, out string err);
		lc3LcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()
		}, out RgbLcdDto dto2, out err);
		probe.Sent.Clear();
		RgbLcdDto dto3;
		string err2;
		bool flag = lc3LcdService.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out dto3, out err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnO(), flag && err2 == null && dto3.SysMax == 1 && dto3.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && dto3.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && probe.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[9] { 134, 130, 129, 133, 220, 94, 93, 81, 95 }) && probe.Sent.All(Lc3LcdProtocol.Allowed) && probe.BulkBytes.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fno();
		int num;
		if (dto3.Job?.Id == dto2.Job?.Id)
		{
			RgbLcdJobDto job = dto3.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL() && job.Ok && !job.Running && dto3.TotalKb == dto.TotalKb)
			{
				num = ((dto3.FreeKb == dto.FreeKb) ? 1 : 0);
				goto IL_096a;
			}
		}
		num = 0;
		goto IL_096a;
		IL_0210:
		string row2;
		int num2;
		t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe probe2 = new Probe();
		Lc3LcdService lc3LcdService2 = Service(probe2);
		lc3LcdService2.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out RgbLcdDto dto4, out err);
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Slot = 9,
			Size = 100
		}, out RgbLcdDto dto5, out err);
		lc3LcdService2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 0,
			Data = new byte[40]
		}, out dto4, out err);
		probe2.Sent.Clear();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnX(), dto5.Sys == null && !lc3LcdService2.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt(), 1), out RgbLcdDto dto6, out err2) && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi() && dto6.Staged == 40 && probe2.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		probe2.Now += 120001L;
		lc3LcdService2.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out RgbLcdDto dto7, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnx(), dto7.Staged == 0 && dto7.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && probe2.Sent.Count((byte[] r) => r[1] == 94) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Queue<Action> queue = new Queue<Action>();
		Probe probe3 = new Probe();
		Lc3LcdService lc3LcdService3 = Service(probe3, queue.Enqueue);
		lc3LcdService3.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out RgbLcdDto dto8, out err);
		lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto9, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnY(), dto8.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY() && dto9.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY() && dto8.Job == null && probe3.Sent.Count == 0 && queue.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fny(), !lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Slot = 9
		}, out dto4, out err2) && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi() && queue.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		queue.Dequeue()();
		lc3LcdService3.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto10, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnZ(), dto10.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && dto10.Job == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe probe4 = new Probe();
		Lc3LcdService lc3LcdService4 = Service(probe4);
		lc3LcdService4.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()
		}, out RgbLcdDto dto11, out err);
		lc3LcdService4.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out dto4, out err);
		probe4.RejectCommand = 95;
		probe4.Sent.Clear();
		lc3LcdService4.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out RgbLcdDto dto12, out err);
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnz();
		int num3;
		if (dto12.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOA() && dto12.Job?.Id == dto11.Job?.Id)
		{
			RgbLcdJobDto job2 = dto12.Job;
			if (job2 != null && job2.Ok && job2.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL() && probe4.Sent.Count((byte[] r) => r[1] == 95) == 1)
			{
				num3 = ((!probe4.Sent.Any((byte[] r) => r[1] == 94)) ? 1 : 0);
				goto IL_06a4;
			}
		}
		num3 = 0;
		goto IL_06a4;
		IL_06a4:
		t.Check(row3, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		probe4.RejectCommand = 0;
		probe4.Sent.Clear();
		lc3LcdService4.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out RgbLcdDto dto13, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOa(), dto13.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && probe4.Sent.Count((byte[] r) => r[1] == 94) == 1 && probe4.Sent.Count((byte[] r) => r[1] == 95) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe probe5 = new Probe
		{
			Model = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOB()
		};
		Service(probe5).Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out RgbLcdDto dto14, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOb(), dto14.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NU() && dto14.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu() && probe5.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe probe6 = new Probe
		{
			OmitCommand = 220
		};
		Service(probe6).Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out RgbLcdDto dto15, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOC(), dto15.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOc() && probe6.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])) && probe6.Sent.Count((byte[] r) => r[1] == 220) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe hid = new Probe();
		int bulkOpens = 0;
		new Lc3LcdService(delegate
		{
			bulkOpens++;
			return new Lc3Open(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggB());
		}, () => hid.Now, delegate(Action a)
		{
			a();
		}, () => new Lc3Open(hid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggb())).Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out RgbLcdDto dto16, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOD(), dto16.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && bulkOpens == 0 && hid.BulkBytes.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return;
		IL_096a:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		probe.Sent.Clear();
		lc3LcdService.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf()), out RgbLcdDto dto17, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnP(), dto17.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && probe.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[6] { 134, 130, 129, 133, 220, 95 }) && dto17.Job?.Id == dto2.Job?.Id && dto17.FreeKb == dto.FreeKb, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		probe.Sent.Clear();
		lc3LcdService.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt(), 1), out RgbLcdDto dto18, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnp(), dto18.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && probe.Sent.Count((byte[] r) => r[1] == 94) == 1 && probe.Sent.Count((byte[] r) => r[1] == 95) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		probe.Sent.Clear();
		lc3LcdService.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmz()), out dto4, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnq(), probe.Sent.Count((byte[] r) => r[1] == 94) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		probe.Sent.Clear();
		probe.Firmware = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnR();
		lc3LcdService.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnr()), out RgbLcdDto dto19, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnS(), dto19.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && probe.Sent.Count((byte[] r) => r[1] == 94) == 1 && dto19.Fw == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Probe probe7 = new Probe();
		Lc3LcdService lc3LcdService5 = Service(probe7);
		RgbLcdRequestDto rgbLcdRequestDto = SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt());
		rgbLcdRequestDto.Items.Add(new RgbLcdSysItemDto
		{
			Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnQ(),
			Value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnr()
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fns(), !lc3LcdService5.Handle(rgbLcdRequestDto, out dto4, out err2) && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NN() && probe7.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLcdRequestDto rgbLcdRequestDto2 = SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt());
		rgbLcdRequestDto2.Value = 1;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnT(), !lc3LcdService5.Handle(rgbLcdRequestDto2, out dto4, out err2) && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR() && probe7.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnt(), !lc3LcdService5.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt(), 2), out dto4, out err2) && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mn() && probe7.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnU(), !lc3LcdService5.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out dto4, out err2) && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NN() && !lc3LcdService5.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnV()), out dto4, out err2) && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NN() && probe7.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string[] array = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk()
		};
		foreach (string text in array)
		{
			Probe probe8 = new Probe();
			Lc3LcdService lc3LcdService6 = Service(probe8);
			lc3LcdService6.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out dto4, out err);
			lc3LcdService6.Handle(new RgbLcdRequestDto
			{
				Act = text,
				Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
				Slot = 9
			}, out RgbLcdDto dto20, out err);
			probe8.Sent.Clear();
			lc3LcdService6.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out RgbLcdDto dto21, out err);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnv() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FnW(), dto20.Sys == null && dto21.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && probe8.Sent.Count((byte[] r) => r[1] == 94) == 1 && dto21.Job?.Id == dto20.Job?.Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		Probe probe9 = new Probe();
		Lc3LcdService lc3LcdService7 = Service(probe9);
		lc3LcdService7.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out dto4, out err);
		Stage(lc3LcdService7, Jpeg(), out RgbLcdDto dto22, out err, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK());
		probe9.Sent.Clear();
		lc3LcdService7.Handle(SysRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt()), out RgbLcdDto dto23, out err);
		row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fnw();
		if (dto22.Sys == null)
		{
			RgbLcdJobDto job3 = dto22.Job;
			if (job3 != null && job3.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && job3.Ok && dto23.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && dto23.Job?.Id == dto22.Job?.Id)
			{
				num2 = ((probe9.Sent.Count((byte[] r) => r[1] == 94) == 1) ? 1 : 0);
				goto IL_0210;
			}
		}
		num2 = 0;
		goto IL_0210;
	}

	private static bool Stage(Lc3LcdService service, byte[] jpeg, out RgbLcdDto dto, out string? error, string type = "jpg", int slot = 9)
	{
		if (!service.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = type,
			Slot = slot,
			Size = jpeg.Length
		}, out dto, out error) || error != null)
		{
			return false;
		}
		if (!service.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 0,
			Data = jpeg.Take(512).ToArray()
		}, out dto, out error) || error != null)
		{
			return false;
		}
		if (!service.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 1,
			Data = jpeg.Skip(512).ToArray()
		}, out dto, out error) || error != null)
		{
			return false;
		}
		if (service.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf(),
			Type = ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK()) ? null : type),
			Slot = slot
		}, out dto, out error))
		{
			return error == null;
		}
		return false;
	}

	private static byte[] Jpeg()
	{
		byte[] array = Convert.FromBase64String(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOd());
		byte[] array2 = new byte[1636];
		Array.Copy(array, array2, array.Length);
		array2[array.Length] = 24;
		array2[^3] = 31;
		array2[^2] = byte.MaxValue;
		array2[^1] = 217;
		return array2;
	}

	internal static Lc3LcdService Service(Probe sim, Action<Action>? run = null)
	{
		return new Lc3LcdService(() => new Lc3Open(sim, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn()), () => sim.Now, run ?? ((Action<Action>)delegate(Action a)
		{
			a();
		}));
	}
}
