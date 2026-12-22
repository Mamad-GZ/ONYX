using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;

namespace ONYX.HydroShift2LcdLab;

internal sealed class H2Session
{
	private sealed class ReplyClock : IServiceWaiter
	{
		private readonly Stopwatch clock = Stopwatch.StartNew();

		public long ElapsedMilliseconds => clock.ElapsedMilliseconds;

		public void Wait(int milliseconds, CancellationToken cancellationToken)
		{
			if (cancellationToken.WaitHandle.WaitOne(milliseconds))
			{
				cancellationToken.ThrowIfCancellationRequested();
			}
		}
	}

	internal const int BulkPhaseBudgetMilliseconds = 20000;

	internal const int ReplyBudgetMilliseconds = 2000;

	internal const int ReplyReadLimit = 8;

	internal const int EmptyReplyPollMilliseconds = 5;

	internal const int EmptyReplyReadLimit = 400;

	private const int ReplySliceMilliseconds = 250;

	private const int BufferWaitBudgetMilliseconds = 8000;

	private readonly IHardwareTransport _transport;

	private readonly LabEvidence _evidence;

	private readonly IServiceWaiter _replyClock;

	private readonly Func<long> _elapsedMilliseconds;

	private readonly HashSet<int> _sent = new HashSet<int>();

	private readonly HashSet<int> _seen = new HashSet<int>();

	private long _started;

	private bool _firmwareConflict;

	private uint _tick;

	private byte[] _lastExpectedReply;

	public H2Session(IHardwareTransport transport, LabEvidence evidence, Func<long> elapsedMilliseconds = null, IServiceWaiter replyClock = null)
	{
		_transport = transport ?? throw new ArgumentNullException("transport");
		_evidence = evidence ?? throw new ArgumentNullException("evidence");
		_replyClock = replyClock ?? new ReplyClock();
		_elapsedMilliseconds = elapsedMilliseconds ?? ((Func<long>)(() => _replyClock.ElapsedMilliseconds - _started));
	}

	internal static void ValidateSample(byte[] jpeg)
	{
		try
		{
			HydroShift2Protocol.ValidateJpeg(jpeg);
			using MemoryStream stream = new MemoryStream(jpeg, writable: false);
			using Image image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
			if (image.Width != 480 || image.Height != 480 || image.RawFormat.Guid != ImageFormat.Jpeg.Guid)
			{
				throw new H2SessionException("invalid_sample", "Sample is not a decoded 480x480 JPEG.");
			}
			using Bitmap image2 = new Bitmap(480, 480, PixelFormat.Format24bppRgb);
			using Graphics graphics = Graphics.FromImage(image2);
			graphics.DrawImageUnscaled(image, 0, 0);
		}
		catch (H2SessionException)
		{
			throw;
		}
		catch (Exception)
		{
			throw new H2SessionException("invalid_sample", "Sample failed baseline JPEG validation or complete image decoding.");
		}
	}

	public void SendSample(byte[] jpeg, CancellationToken token, bool streaming = false)
	{
		ValidateSample(jpeg);
		ValidateOverlay();
		_evidence.Outcome = "transfer_in_progress";
		_evidence.Rendering = "unverified";
		_evidence.SampleBytes = jpeg.Length;
		_evidence.SampleSha256 = SampleImage.Hash(jpeg);
		_evidence.FirmwareReadback = "unavailable";
		LabEvidence evidence = _evidence;
		string firmwareReplyPhase = (_evidence.FirmwareReplyRelation = null);
		evidence.FirmwareReplyPhase = firmwareReplyPhase;
		_evidence.OverlayCleanup = "not_attempted";
		_evidence.OverlayBytes = 0;
		_evidence.OverlaySha256 = null;
		_sent.Clear();
		_seen.Clear();
		_firmwareConflict = false;
		_tick = Math.Max(1u, (uint)(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() & 0x7FFFFFFF));
		_started = _replyClock.ElapsedMilliseconds;
		try
		{
			Drain(token);
			Write("stop_play", HydroShift2Protocol.BuildStopPlay(_tick++), token);
			Receive("stop_play_reply", H2Command.StopPlay, token, streaming ? 250 : 2000);
			Write("get_version", HydroShift2Protocol.BuildGetVersion(_tick++), token);
			Receive("get_version_reply", H2Command.GetVersion, token, streaming ? 250 : 2000);
			Write("stop_clock", HydroShift2Protocol.BuildStopClock(_tick++), token);
			Receive("stop_clock_reply", H2Command.StopClock, token, streaming ? 250 : 2000);
			byte[] array = TransparentOverlay.Bytes();
			_evidence.OverlayBytes = array.Length;
			_evidence.OverlaySha256 = SampleImage.Hash(array);
			_evidence.OverlayCleanup = "write_in_progress";
			Write("transparent_overlay", HydroShift2Protocol.BuildTransparentOverlay(_tick++), token);
			_evidence.OverlayCleanup = "transparent_png_usb_write_completed";
			Receive("transparent_overlay_reply", H2Command.TransparentOverlay, token, streaming ? 250 : 2000);
			Write("jpeg", HydroShift2Protocol.BuildJpeg(jpeg, _tick++), token);
			if (streaming)
			{
				_evidence.FramesWritten++;
				RequireFrameReply("jpeg_reply", token);
			}
			else
			{
				Receive("jpeg_reply", H2Command.Jpeg, token);
			}
			Check(token);
			_evidence.Outcome = "usb_transfer_completed";
		}
		catch (OperationCanceledException)
		{
			_evidence.Outcome = "cancelled";
			throw;
		}
		catch (Exception)
		{
			_evidence.Outcome = "stopped";
			throw;
		}
	}

	internal void Play(IReadOnlyList<byte[]> frames, IReadOnlyList<int> delays, CancellationToken token, Action ready, Action guard)
	{
		_evidence.ExperimentSequence = "stop_play, get_version_optional_metadata, stop_clock, transparent_png_overlay, jpeg_stream";
		_evidence.AnimationFrames = frames.Count;
		SendSample(frames[0], token, streaming: true);
		guard();
		ready();
		long elapsedMilliseconds = _replyClock.ElapsedMilliseconds;
		long num = 0L;
		foreach (int delay in delays)
		{
			num += delay;
		}
		long num2 = elapsedMilliseconds + delays[0];
		long num3 = 0L;
		while (true)
		{
			token.ThrowIfCancellationRequested();
			long num4 = num2 - _replyClock.ElapsedMilliseconds;
			if (num4 > 0)
			{
				_replyClock.Wait((int)Math.Min(num4, 10000L), token);
			}
			token.ThrowIfCancellationRequested();
			guard();
			_started = _replyClock.ElapsedMilliseconds;
			long num5 = _replyClock.ElapsedMilliseconds - elapsedMilliseconds;
			long num6 = num5 / num;
			long num7 = num5 % num;
			int num8 = 0;
			long num9 = delays[0];
			while (num8 + 1 < delays.Count && num7 >= num9)
			{
				num9 += delays[++num8];
			}
			long num10 = num6 * frames.Count + num8;
			_evidence.FramesSkipped += Math.Max(0L, num10 - num3 - 1);
			Write("stream_jpeg", HydroShift2Protocol.BuildJpeg(frames[num8], _tick++), token);
			_evidence.FramesWritten++;
			RequireFrameReply("stream_reply", token);
			num3 = num10;
			num2 = elapsedMilliseconds + num6 * num + num9;
		}
	}

	private void RequireFrameReply(string phase, CancellationToken token)
	{
		if (!Receive(phase, H2Command.Jpeg, token))
		{
			throw new H2SessionException("frame_reply_timeout", "JPEG reply deadline expired; no further frames were sent.");
		}
		_evidence.FramesAcknowledged++;
		if (_lastExpectedReply.Length < 9)
		{
			throw new H2SessionException("frame_feedback_missing", "JPEG reply has no buffer feedback; stream stopped.");
		}
		_evidence.LastJpegBufferLevel = _lastExpectedReply[8];
		WaitForBuffer(token);
	}

	private void WaitForBuffer(CancellationToken token)
	{
		long elapsedMilliseconds = _replyClock.ElapsedMilliseconds;
		try
		{
			for (int i = 0; i < 160; i++)
			{
				Check(token);
				long num = 8000 - (_replyClock.ElapsedMilliseconds - elapsedMilliseconds);
				if (num <= 0)
				{
					break;
				}
				bool flag = false;
				for (int j = 0; j < 32; j++)
				{
					if (Read("buffer_query_drain", 1, token).Length == 0)
					{
						flag = true;
						break;
					}
					if (_replyClock.ElapsedMilliseconds - elapsedMilliseconds >= 8000)
					{
						break;
					}
				}
				if (!flag)
				{
					throw new H2SessionException("receive_queue_busy", "Buffer-query receive queue did not become quiet; no further command sent.");
				}
				num = 8000 - (_replyClock.ElapsedMilliseconds - elapsedMilliseconds);
				if (num <= 0)
				{
					break;
				}
				_evidence.BufferQueries++;
				Write("buffer_query", HydroShift2Protocol.BuildQueryBufferLevel(_tick++), token);
				num = 8000 - (_replyClock.ElapsedMilliseconds - elapsedMilliseconds);
				if (num <= 0)
				{
					break;
				}
				bool flag2 = Receive("buffer_query_reply", H2Command.QueryBufferLevel, token, (int)Math.Min(2000L, num));
				if (_replyClock.ElapsedMilliseconds - elapsedMilliseconds >= 8000)
				{
					break;
				}
				if (!flag2 || _lastExpectedReply.Length < 9)
				{
					throw new H2SessionException("frame_buffer_feedback_missing", "QueryBlock feedback unavailable; stream stopped.");
				}
				byte b = _lastExpectedReply[8];
				_evidence.LastBufferQueryLevel = b;
				if (b <= 2)
				{
					return;
				}
				num = 8000 - (_replyClock.ElapsedMilliseconds - elapsedMilliseconds);
				if (num > 0)
				{
					_replyClock.Wait((int)Math.Min(50L, num), token);
				}
			}
			throw new H2SessionException("frame_buffer_timeout", "Panel buffer did not drain within its bounded wait; no further JPEG sent.");
		}
		finally
		{
			_evidence.BufferWaitMilliseconds += _replyClock.ElapsedMilliseconds - elapsedMilliseconds;
		}
	}

	internal void SetBrightness(int value, CancellationToken token)
	{
		byte[] packet = HydroShift2Protocol.BuildBrightness(value, Math.Max(1u, (uint)(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() & 0x7FFFFFFF)));
		_started = _replyClock.ElapsedMilliseconds;
		_evidence.ExperimentSequence = "brightness_only";
		_evidence.BacklightRequested = value;
		_evidence.Outcome = "transfer_in_progress";
		_evidence.Rendering = "unverified";
		try
		{
			Drain(token);
			Write("brightness", packet, token);
			if (!Receive("brightness_reply", H2Command.Brightness, token))
			{
				throw new H2SessionException("power_reply_timeout", "Brightness reply deadline expired; the physical backlight is unverified.");
			}
			_evidence.Outcome = "usb_transfer_completed";
		}
		catch (OperationCanceledException)
		{
			_evidence.Outcome = "cancelled";
			throw;
		}
		catch (Exception)
		{
			_evidence.Outcome = "stopped";
			throw;
		}
	}

	internal static void ValidateOverlay()
	{
		try
		{
			using MemoryStream stream = new MemoryStream(TransparentOverlay.Bytes(), writable: false);
			using Image image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
			using Bitmap image2 = new Bitmap(480, 480, PixelFormat.Format32bppArgb);
			using Graphics graphics = Graphics.FromImage(image2);
			if (image.Width != 480 || image.Height != 480 || image.RawFormat.Guid != ImageFormat.Png.Guid)
			{
				throw new InvalidOperationException();
			}
			graphics.DrawImageUnscaled(image, 0, 0);
		}
		catch (Exception)
		{
			throw new H2SessionException("invalid_overlay", "Internal transparent foreground failed complete PNG decoding; no test commands sent.");
		}
	}

	private bool Receive(string phase, H2Command expected, CancellationToken token, int budget = 2000)
	{
		_lastExpectedReply = null;
		long elapsedMilliseconds = _replyClock.ElapsedMilliseconds;
		int num = 0;
		int num2 = 0;
		while (num < 8 && num2 < 400)
		{
			Check(token);
			long num3 = budget - (_replyClock.ElapsedMilliseconds - elapsedMilliseconds);
			if (num3 <= 0)
			{
				return false;
			}
			long val = 20000 - _elapsedMilliseconds();
			int num4 = (int)Math.Min(Math.Min(250L, num3), val);
			if (num4 <= 0)
			{
				Check(token);
				return false;
			}
			long elapsedMilliseconds2 = _replyClock.ElapsedMilliseconds;
			byte[] array = Read(phase, num4, token, expected);
			Check(token);
			if (_replyClock.ElapsedMilliseconds - elapsedMilliseconds >= budget)
			{
				if (array.Length != 0)
				{
					_evidence.Events[_evidence.Events.Count - 1].Result = "reply_after_deadline";
				}
				return false;
			}
			if (array.Length >= 8 && (uint)array[0] == (uint)expected && (expected != H2Command.GetVersion || HydroShift2Protocol.TryParseFirmware(array, out string _)))
			{
				_lastExpectedReply = array;
				return true;
			}
			if (array.Length == 0)
			{
				num2++;
				long num5 = Math.Min(5 - (_replyClock.ElapsedMilliseconds - elapsedMilliseconds2), budget - (_replyClock.ElapsedMilliseconds - elapsedMilliseconds));
				if (num5 > 0)
				{
					long elapsedMilliseconds3 = _replyClock.ElapsedMilliseconds;
					_replyClock.Wait((int)num5, token);
					_evidence.EmptyReplyWaitMilliseconds += Math.Max(0L, _replyClock.ElapsedMilliseconds - elapsedMilliseconds3);
				}
			}
			else
			{
				num++;
			}
		}
		return false;
	}

	private void Drain(CancellationToken token)
	{
		for (int i = 0; i < 4; i++)
		{
			if (Read("rx_drain", 40, token).Length == 0)
			{
				return;
			}
		}
		throw new H2SessionException("receive_queue_busy", "Receive queue did not become empty within the bounded preflight; no commands sent.");
	}

	private void Write(string phase, byte[] packet, CancellationToken token)
	{
		Check(token);
		if (!HydroShift2Protocol.Allowed(packet))
		{
			throw new H2SessionException("forbidden_packet", "The LCD-only guard refused this packet before USB write.");
		}
		TransferEvent transferEvent = new TransferEvent
		{
			Utc = LabEvidence.Utc(),
			Phase = phase,
			Length = packet.Length,
			Sha256 = SampleImage.Hash(packet),
			Result = "attempted"
		};
		Record(transferEvent);
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			_transport.WriteExact(packet);
			transferEvent.Result = "full_usb_write";
			HydroShift2Protocol.TryClassify(packet, out var command, out var _);
			_sent.Add((int)command);
		}
		catch (Exception)
		{
			transferEvent.Result = "write_failed_completion_not_assumed";
			throw;
		}
		finally
		{
			transferEvent.ElapsedMilliseconds = stopwatch.ElapsedMilliseconds;
		}
	}

	private byte[] Read(string phase, int timeout, CancellationToken token, H2Command? expected = null)
	{
		Check(token);
		TransferEvent transferEvent = new TransferEvent
		{
			Utc = LabEvidence.Utc(),
			Phase = phase,
			Result = "attempted",
			ExpectedReplyCommand = (expected.HasValue ? new int?((int)expected.Value) : ((int?)null))
		};
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			byte[] array = _transport.ReadBounded(512, timeout) ?? throw new H2SessionException("invalid_transport_reply", "Transport returned a null read result.");
			if (array.Length > 512)
			{
				throw new H2SessionException("invalid_transport_reply", "Transport exceeded the bounded read length.");
			}
			transferEvent.Length = array.Length;
			transferEvent.Result = ((array.Length == 0) ? "no_reply" : "reply_not_rendering_proof");
			if (array.Length != 0)
			{
				transferEvent.Sha256 = SampleImage.Hash(array);
				transferEvent.ReplyCommand = array[0];
				if (array.Length >= 9 && (array[0] == 101 || array[0] == 122))
				{
					transferEvent.ReplyValue8 = array[8];
				}
				TransferEvent transferEvent2 = transferEvent;
				string replyRelation;
				if (expected.HasValue)
				{
					if (array.Length < 8)
					{
						replyRelation = "short_unverified_reply";
					}
					else if (_sent.Contains(array[0]))
					{
						if (_seen.Contains(array[0]))
						{
							replyRelation = "duplicate_or_late";
						}
						else
						{
							replyRelation = (((uint)array[0] == (uint)expected.Value) ? "expected_opcode_unverified" : "delayed_previous_command");
						}
					}
					else
					{
						replyRelation = "unsolicited_or_unknown";
					}
				}
				else
				{
					replyRelation = ((phase == "buffer_query_drain") ? "available_reply_discarded" : "pre_session_discarded");
				}
				transferEvent2.ReplyRelation = replyRelation;
				if (expected.HasValue && array.Length >= 8 && _sent.Contains(array[0]))
				{
					_seen.Add(array[0]);
				}
				if (expected.HasValue && _sent.Contains(10) && HydroShift2Protocol.TryParseFirmware(array, out string firmware))
				{
					if (_evidence.FirmwareReadback != "unavailable" && _evidence.FirmwareReadback != firmware)
					{
						_firmwareConflict = true;
					}
					_evidence.FirmwareReadback = (_firmwareConflict ? "conflicting_replies" : firmware);
					_evidence.FirmwareReplyPhase = phase;
					_evidence.FirmwareReplyRelation = transferEvent.ReplyRelation;
				}
			}
			return array;
		}
		catch (Exception)
		{
			transferEvent.Result = "read_failed";
			throw;
		}
		finally
		{
			transferEvent.ElapsedMilliseconds = stopwatch.ElapsedMilliseconds;
			Record(transferEvent);
		}
	}

	private void Check(CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		if (_elapsedMilliseconds() >= 20000)
		{
			throw new H2SessionException("bulk_phase_deadline", "Bulk phase exceeded its budget; no further commands are sent.");
		}
	}

	private void Record(TransferEvent entry)
	{
		if (entry.Result == "no_reply" && _evidence.Events.Count > 0)
		{
			TransferEvent transferEvent = _evidence.Events[_evidence.Events.Count - 1];
			if (transferEvent.Result == "no_reply" && transferEvent.Phase == entry.Phase && transferEvent.ExpectedReplyCommand == entry.ExpectedReplyCommand)
			{
				transferEvent.RepeatCount += entry.RepeatCount;
				transferEvent.ElapsedMilliseconds += entry.ElapsedMilliseconds;
				return;
			}
		}
		if (_evidence.Events.Count >= 192)
		{
			_evidence.Events.RemoveAt(64);
			_evidence.DroppedTransferEvents++;
		}
		_evidence.Events.Add(entry);
	}
}
