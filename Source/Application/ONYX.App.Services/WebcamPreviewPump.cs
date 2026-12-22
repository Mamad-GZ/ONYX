using System;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class WebcamPreviewPump
{
	internal sealed class MultipartParser
	{
		[CompilerGenerated]
		private Action<byte[]> _003Cpublish_003EP;

		private readonly byte[] _header;

		private int _headerCount;

		private int _bodyCount;

		private byte[]? _body;

		private long _skip;

		internal int RetainedBytes
		{
			get
			{
				int num = _header.Length;
				byte[]? body = _body;
				return num + ((body != null) ? body.Length : 0);
			}
		}

		public MultipartParser(Action<byte[]> publish)
		{
			_003Cpublish_003EP = publish;
			_header = new byte[4096];
		}

		internal void Append(ReadOnlySpan<byte> data)
		{
			while (!data.IsEmpty)
			{
				if (_skip > 0)
				{
					int num = (int)Math.Min(_skip, data.Length);
					_skip -= num;
					data = data.Slice(num, data.Length - num);
					continue;
				}
				byte[] body = _body;
				if (body != null)
				{
					int num2 = Math.Min(body.Length - _bodyCount, data.Length);
					data.Slice(0, num2).CopyTo(body.AsSpan(_bodyCount));
					_bodyCount += num2;
					data = data.Slice(num2, data.Length - num2);
					if (_bodyCount == body.Length)
					{
						_body = null;
						_bodyCount = 0;
						if (body[0] == byte.MaxValue && body[1] == 216 && body[^2] == byte.MaxValue && body[^1] == 217)
						{
							_003Cpublish_003EP(body);
						}
					}
					continue;
				}
				if (_headerCount == _header.Length)
				{
					_header.AsSpan(_headerCount - 3, 3).CopyTo(_header);
					_headerCount = 3;
				}
				_header[_headerCount++] = data[0];
				data = data.Slice(1, data.Length - 1);
				if (_headerCount < 4 || !_header.AsSpan(_headerCount - 4, 4).SequenceEqual("\r\n\r\n"u8))
				{
					continue;
				}
				string @string = Encoding.ASCII.GetString(_header, 0, _headerCount);
				_headerCount = 0;
				long result = 0L;
				string[] array = @string.Split(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cy());
				foreach (string text in array)
				{
					if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gop(), StringComparison.OrdinalIgnoreCase))
					{
						long.TryParse(text.AsSpan(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gop().Length).Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out result);
					}
				}
				if (result >= 4 && result <= 524288)
				{
					_body = new byte[(int)result];
				}
				else if (result > 0)
				{
					_skip = result;
				}
			}
		}
	}

	internal const int MaxFrameBytes = 524288;

	internal const int MaxHeaderBytes = 4096;

	private readonly object _sync = new object();

	private readonly NamedPipeServerStream _pipe;

	private readonly CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly Task _reader;

	private WebcamPreviewFrame? _latest;

	private long _sequence;

	private bool _enabled = true;

	private bool _stopped;

	internal WebcamPreviewPump(string pipeName)
	{
		_pipe = new NamedPipeServerStream(pipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous, 65536, 65536);
		_reader = ReadAsync();
	}

	internal WebcamPreviewFrame? GetFrame(int maxAgeMilliseconds = 1500)
	{
		lock (_sync)
		{
			WebcamPreviewFrame latest = _latest;
			return (!_stopped && _enabled && (object)latest != null && Environment.TickCount64 - latest.ReceivedTick <= Math.Clamp(maxAgeMilliseconds, 1, 5000)) ? latest : null;
		}
	}

	internal void SetEnabled(bool enabled)
	{
		lock (_sync)
		{
			_enabled = enabled && !_stopped;
			if (!_enabled)
			{
				_latest = null;
			}
		}
	}

	internal void Clear()
	{
		lock (_sync)
		{
			_latest = null;
		}
	}

	private void Publish(byte[] jpeg)
	{
		lock (_sync)
		{
			if (!_stopped && _enabled)
			{
				_latest = new WebcamPreviewFrame(jpeg, ++_sequence, Environment.TickCount64);
			}
		}
	}

	private async Task ReadAsync()
	{
		_ = 1;
		try
		{
			await _pipe.WaitForConnectionAsync(_cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			MultipartParser parser = new MultipartParser(Publish);
			byte[] read = new byte[32768];
			while (!_cts.IsCancellationRequested)
			{
				int num = await _pipe.ReadAsync(read.AsMemory(), _cts.Token).ConfigureAwait(continueOnCapturedContext: false);
				if (num != 0)
				{
					parser.Append(read.AsSpan(0, num));
					continue;
				}
				break;
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (ObjectDisposedException)
		{
		}
		catch (IOException)
		{
		}
		finally
		{
			Clear();
		}
	}

	internal async Task StopAsync()
	{
		lock (_sync)
		{
			if (!_stopped)
			{
				_stopped = true;
				_enabled = false;
				_latest = null;
				_cts.Cancel();
				_pipe.Dispose();
			}
		}
		await _reader.ConfigureAwait(continueOnCapturedContext: false);
		_cts.Dispose();
	}
}
