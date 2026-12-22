using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class ReplayRingBuffer : IDisposable
{
	private struct Frag
	{
		public long Pos;

		public int Len;

		public long Ticks;

		public byte[] Head;

		public long MediaStart;

		public long MediaEnd;

		public double SourceStart;

		public double SourceEnd;
	}

	public readonly record struct RingDrop(int OldW, int OldH, int NewW, int NewH, double LostSec)
	{
		public bool SizeChanged
		{
			get
			{
				if (OldW == NewW)
				{
					return OldH != NewH;
				}
				return true;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glj());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlK());
			builder.Append(OldW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glk());
			builder.Append(OldH.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlL());
			builder.Append(NewW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gll());
			builder.Append(NewH.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlM());
			builder.Append(LostSec.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glm());
			builder.Append(SizeChanged.ToString());
			return true;
		}
	}

	private readonly record struct Piece(byte[] Head, long Start, long Len, long MediaStart = 0L, long MediaEnd = 0L)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlN());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gln());
			builder.Append(Head);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlO());
			builder.Append(Start.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lu());
			builder.Append(Len.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glo());
			builder.Append(MediaStart.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlP());
			builder.Append(MediaEnd.ToString());
			return true;
		}
	}

	private const int MaxHeader = 1048576;

	private const int MaxFrags = 8192;

	private readonly object _lock = new object();

	private nint _buf;

	private readonly int _cap;

	private long _writePos;

	private long _basePos;

	private long _completeEnd;

	private readonly Frag[] _frags = new Frag[8192];

	private int _fHead;

	private int _fCount;

	private long _curFragPos = -1L;

	private long _curFragTicks;

	private long _pendingStart = -1L;

	private readonly byte[] _hdr = new byte[16];

	private int _hdrLen;

	private int _hdrNeed = 8;

	private long _boxLeft;

	private bool _inHeader = true;

	private readonly MemoryStream _headerMs = new MemoryStream();

	private byte[]? _head;

	private string _lastBox = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private long _captureEpoch;

	private double? _mediaOrigin;

	private FragmentTimeline.Track? _videoTrack;

	private bool _firstTimingSeen;

	internal Func<long> Now = () => DateTime.UtcNow.Ticks;

	private RingDrop? _drop;

	private readonly bool _virtual;

	private const uint MEM_COMMIT = 4096u;

	private const uint MEM_RESERVE = 8192u;

	private const uint MEM_RELEASE = 32768u;

	private const uint PAGE_READWRITE = 4u;

	private bool _ended;

	public long TimedCompleteThroughTicks
	{
		get
		{
			lock (_lock)
			{
				return (_fCount == 0) ? 0 : _frags[(_fHead + _fCount - 1) % 8192].MediaEnd;
			}
		}
	}

	public int Resets { get; private set; }

	public int CapacityBytes => _cap;

	public bool Locked { get; private set; }

	public long HeldBytes
	{
		get
		{
			lock (_lock)
			{
				return _writePos - _basePos;
			}
		}
	}

	public double HeldSeconds
	{
		get
		{
			lock (_lock)
			{
				return HeldSecondsLocked();
			}
		}
	}

	public bool HasContent
	{
		get
		{
			lock (_lock)
			{
				return _buf != IntPtr.Zero && _fCount > 0;
			}
		}
	}

	public long CompleteThroughTicks
	{
		get
		{
			lock (_lock)
			{
				return (_fCount == 0) ? 0 : _frags[(_fHead + _fCount - 1) % 8192].Ticks;
			}
		}
	}

	public event Action<RingDrop>? Dropped;

	public void SetCaptureEpochUtc(DateTime utc)
	{
		lock (_lock)
		{
			_captureEpoch = ((utc.Kind == DateTimeKind.Utc) ? utc.Ticks : utc.ToUniversalTime().Ticks);
			double? mediaOrigin = _mediaOrigin;
			if (!mediaOrigin.HasValue)
			{
				return;
			}
			double valueOrDefault = mediaOrigin.GetValueOrDefault();
			byte[] head = _head;
			if (head == null)
			{
				return;
			}
			for (int i = 0; i < _fCount; i++)
			{
				ref Frag reference = ref _frags[(_fHead + i) % 8192];
				if (reference.Head == head && !(reference.SourceEnd <= reference.SourceStart))
				{
					reference.MediaStart = _captureEpoch + (long)Math.Round((reference.SourceStart - valueOrDefault) * 10000000.0);
					reference.MediaEnd = _captureEpoch + (long)Math.Round((reference.SourceEnd - valueOrDefault) * 10000000.0);
				}
			}
		}
	}

	public static int CapacityFor(long bytes)
	{
		return (int)Math.Clamp(bytes, 8388608L, 1500000000L);
	}

	public ReplayRingBuffer(int capacityBytes)
	{
		_cap = CapacityFor(capacityBytes);
		_buf = VirtualAlloc(IntPtr.Zero, (nuint)_cap, 12288u, 4u);
		_virtual = _buf != IntPtr.Zero;
		if (!_virtual)
		{
			_buf = Marshal.AllocHGlobal(_cap);
		}
		else
		{
			Locked = TryLockPages();
		}
		for (int i = 0; i < _cap; i += 4096)
		{
			Marshal.WriteByte(_buf, i, 0);
		}
	}

	private bool TryLockPages()
	{
		try
		{
			nint currentProcess = GetCurrentProcess();
			long num = _cap + 67108864;
			if (GetProcessWorkingSetSizeEx(currentProcess, out var min, out var max, out var flags))
			{
				SetProcessWorkingSetSizeEx(currentProcess, (nuint)((ulong)min + (ulong)num), (nuint)((ulong)max + (ulong)num), flags);
			}
			if (VirtualLock(_buf, (nuint)_cap))
			{
				return true;
			}
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiB() + Marshal.GetLastWin32Error() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eib());
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiC() + ex.GetType().Name);
		}
		return false;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint VirtualAlloc(nint addr, nuint size, uint type, uint protect);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool VirtualFree(nint addr, nuint size, uint type);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool VirtualLock(nint addr, nuint size);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool VirtualUnlock(nint addr, nuint size);

	[DllImport("kernel32.dll")]
	private static extern nint GetCurrentProcess();

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetProcessWorkingSetSizeEx(nint h, out nuint min, out nuint max, out uint flags);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetProcessWorkingSetSizeEx(nint h, nuint min, nuint max, uint flags);

	private double HeldSecondsLocked()
	{
		if (_fCount != 0)
		{
			return (double)(Now() - _frags[_fHead].Ticks) / 10000000.0;
		}
		return 0.0;
	}

	public void Append(byte[] data, int offset, int count)
	{
		RingDrop? drop;
		lock (_lock)
		{
			AppendLocked(data, offset, count);
			drop = _drop;
			_drop = null;
		}
		if (drop.HasValue)
		{
			RingDrop valueOrDefault = drop.GetValueOrDefault();
			try
			{
				this.Dropped?.Invoke(valueOrDefault);
			}
			catch
			{
			}
		}
	}

	private void AppendLocked(byte[] data, int offset, int count)
	{
		if (_buf == IntPtr.Zero)
		{
			return;
		}
		int num = offset;
		int num2 = offset + count;
		while (num < num2)
		{
			if (_boxLeft > 0)
			{
				int num3 = (int)Math.Min(_boxLeft, num2 - num);
				Write(data, num, num3);
				num += num3;
				_boxLeft -= num3;
				continue;
			}
			int num4 = Math.Min(_hdrNeed - _hdrLen, num2 - num);
			Buffer.BlockCopy(data, num, _hdr, _hdrLen, num4);
			_hdrLen += num4;
			num += num4;
			if (_hdrLen >= _hdrNeed)
			{
				if (_hdrNeed == 8 && Be32(_hdr, 0) == 1)
				{
					_hdrNeed = 16;
					continue;
				}
				long num5 = ((_hdrNeed == 16) ? Be64(_hdr, 8) : Be32(_hdr, 0));
				string @string = Encoding.ASCII.GetString(_hdr, 4, 4);
				OnBoxStart(@string);
				Write(_hdr, 0, _hdrNeed);
				_boxLeft = ((num5 == 0L) ? long.MaxValue : Math.Max(0L, num5 - _hdrNeed));
				_hdrLen = 0;
				_hdrNeed = 8;
				continue;
			}
			break;
		}
	}

	private void OnBoxStart(string type)
	{
		_lastBox = type;
		if (_inHeader)
		{
			if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWM()) && !(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eic()))
			{
				return;
			}
			_inHeader = false;
			byte[] array = _headerMs.ToArray();
			_headerMs.SetLength(0L);
			if (_fCount > 0)
			{
				byte[] head = _frags[(_fHead + _fCount - 1) % 8192].Head;
				if (!SameCodecs(head, array))
				{
					(int W, int H) obj = VideoSize(head) ?? (0, 0);
					int item = obj.W;
					int item2 = obj.H;
					(int W, int H) obj2 = VideoSize(array) ?? (0, 0);
					int item3 = obj2.W;
					int item4 = obj2.H;
					_drop = new RingDrop(item, item2, item3, item4, HeldSecondsLocked());
					_fHead = (_fCount = 0);
				}
			}
			if (_fCount == 0)
			{
				_basePos = (_completeEnd = _writePos);
			}
			_head = array;
			_videoTrack = FragmentTimeline.ReadTrack(array);
			_pendingStart = _writePos;
			if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eic())
			{
				return;
			}
		}
		if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eic())
		{
			_pendingStart = _writePos;
		}
		else if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfl())
		{
			CloseFragment();
			_ended = true;
		}
		else if (!(type != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWM()))
		{
			CloseFragment();
			_curFragPos = ((_pendingStart >= 0) ? _pendingStart : _writePos);
			_curFragTicks = Now();
			_pendingStart = -1L;
		}
	}

	private void CloseFragment()
	{
		if (_curFragPos < 0 || _head == null)
		{
			return;
		}
		int num = (int)(_writePos - _curFragPos);
		_curFragPos = -1L;
		if (num <= 0)
		{
			return;
		}
		if (_fCount == 8192)
		{
			EvictOldest();
		}
		Frag frag = default(Frag);
		frag.Pos = _writePos - num;
		frag.Len = num;
		frag.Ticks = _curFragTicks;
		frag.Head = _head;
		Frag frag2 = frag;
		FragmentTimeline.Track? videoTrack = _videoTrack;
		FragmentTimeline.Span? span;
		if (videoTrack.HasValue)
		{
			FragmentTimeline.Track valueOrDefault = videoTrack.GetValueOrDefault();
			span = ReadFragmentTimeline(frag2.Pos, num, valueOrDefault);
		}
		else
		{
			span = null;
		}
		FragmentTimeline.Span? span2 = span;
		if (!_firstTimingSeen)
		{
			_firstTimingSeen = true;
			if (span2.HasValue)
			{
				FragmentTimeline.Span valueOrDefault2 = span2.GetValueOrDefault();
				if (valueOrDefault2.Keyframe)
				{
					_mediaOrigin = valueOrDefault2.Start;
				}
			}
		}
		if (span2.HasValue)
		{
			FragmentTimeline.Span valueOrDefault3 = span2.GetValueOrDefault();
			if (valueOrDefault3.Keyframe)
			{
				double? mediaOrigin = _mediaOrigin;
				if (mediaOrigin.HasValue)
				{
					double valueOrDefault4 = mediaOrigin.GetValueOrDefault();
					frag2.SourceStart = valueOrDefault3.Start;
					frag2.SourceEnd = valueOrDefault3.End;
					if (_captureEpoch > 0)
					{
						frag2.MediaStart = _captureEpoch + (long)Math.Round((valueOrDefault3.Start - valueOrDefault4) * 10000000.0);
						frag2.MediaEnd = _captureEpoch + (long)Math.Round((valueOrDefault3.End - valueOrDefault4) * 10000000.0);
					}
				}
			}
		}
		_frags[(_fHead + _fCount) % 8192] = frag2;
		_fCount++;
		_completeEnd = _writePos;
	}

	private FragmentTimeline.Span? ReadFragmentTimeline(long pos, int len, FragmentTimeline.Track track)
	{
		byte[] array = new byte[16];
		long num = pos + len;
		while (pos + 8 <= num)
		{
			CopyOut(pos, array, 0, 8);
			long num2 = Be32(array, 0);
			int num3 = 8;
			if (num2 == 1)
			{
				if (pos + 16 > num)
				{
					return null;
				}
				CopyOut(pos, array, 0, 16);
				num2 = Be64(array, 8);
				num3 = 16;
			}
			if (num2 < num3 || num2 > num - pos)
			{
				return null;
			}
			if (Encoding.ASCII.GetString(array, 4, 4) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWM())
			{
				if (num2 > 1048576)
				{
					return null;
				}
				byte[] array2 = new byte[(int)num2];
				CopyOut(pos, array2, 0, array2.Length);
				return FragmentTimeline.Read(array2, track);
			}
			pos += num2;
		}
		return null;
	}

	public void EndStream()
	{
		lock (_lock)
		{
			SealLocked();
		}
	}

	private void SealLocked()
	{
		if (!_inHeader && _curFragPos >= 0 && _hdrLen == 0 && _boxLeft == 0L && _lastBox == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DkZ())
		{
			CloseFragment();
		}
	}

	public void BeginStream()
	{
		lock (_lock)
		{
			if (_buf != IntPtr.Zero)
			{
				SealLocked();
				if (_fCount == 0)
				{
					ResetLocked();
					return;
				}
				_writePos = _completeEnd;
				_curFragPos = (_pendingStart = -1L);
				_hdrLen = 0;
				_hdrNeed = 8;
				_boxLeft = 0L;
				_lastBox = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				_inHeader = true;
				_headerMs.SetLength(0L);
				_head = null;
				_ended = false;
				_captureEpoch = 0L;
				_mediaOrigin = null;
				_videoTrack = null;
				_firstTimingSeen = false;
			}
		}
	}

	private void EvictOldest()
	{
		if (_fCount != 0)
		{
			ref Frag reference = ref _frags[_fHead];
			_basePos = reference.Pos + reference.Len;
			_fHead = (_fHead + 1) % 8192;
			_fCount--;
		}
	}

	private void Write(byte[] src, int off, int n)
	{
		if (_ended)
		{
			return;
		}
		if (_inHeader)
		{
			if (_headerMs.Length + n <= 1048576)
			{
				_headerMs.Write(src, off, n);
			}
			return;
		}
		while (_writePos + n - _basePos > _cap)
		{
			if (_fCount == 0)
			{
				ResetLocked();
				return;
			}
			EvictOldest();
		}
		int num = (int)(_writePos % _cap);
		int num2 = Math.Min(n, _cap - num);
		Marshal.Copy(src, off, IntPtr.Add(_buf, num), num2);
		if (num2 < n)
		{
			Marshal.Copy(src, off + num2, _buf, n - num2);
		}
		_writePos += n;
	}

	private void ResetLocked()
	{
		_writePos = (_basePos = (_completeEnd = 0L));
		_fHead = (_fCount = 0);
		_curFragPos = (_pendingStart = -1L);
		_hdrLen = 0;
		_hdrNeed = 8;
		_boxLeft = 0L;
		_lastBox = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		_inHeader = true;
		_headerMs.SetLength(0L);
		_head = null;
		_ended = false;
		_captureEpoch = 0L;
		_mediaOrigin = null;
		_videoTrack = null;
		_firstTimingSeen = false;
		Resets++;
	}

	private List<Piece> PiecesLocked(double seconds)
	{
		List<Piece> list = new List<Piece>();
		if (_fCount == 0 || _completeEnd <= _basePos)
		{
			return list;
		}
		long num = Now() - (long)(Math.Max(1.0, seconds) * 10000000.0);
		int i;
		for (i = 0; i < _fCount && _frags[(_fHead + i) % 8192].Ticks < num; i++)
		{
		}
		if (i >= _fCount)
		{
			i = _fCount - 1;
		}
		if (i > 0 && _frags[(_fHead + i - 1) % 8192].Head == _frags[(_fHead + i) % 8192].Head && _frags[(_fHead + i) % 8192].Ticks >= num)
		{
			i--;
		}
		while (i < _fCount)
		{
			Frag frag = _frags[(_fHead + i) % 8192];
			long num2 = Math.Max(frag.Pos, _basePos);
			long num3 = frag.Pos + frag.Len;
			long mediaEnd = frag.MediaEnd;
			bool flag = frag.MediaStart > 0 && frag.MediaEnd > frag.MediaStart;
			for (i++; i < _fCount; i++)
			{
				Frag frag2 = _frags[(_fHead + i) % 8192];
				if (frag2.Head != frag.Head)
				{
					break;
				}
				num3 = frag2.Pos + frag2.Len;
				flag &= frag2.MediaStart > 0 && frag2.MediaEnd > frag2.MediaStart && Math.Abs(frag2.MediaStart - mediaEnd) <= 2000000;
				mediaEnd = frag2.MediaEnd;
			}
			if (num3 > num2)
			{
				list.Add(new Piece(frag.Head, num2, num3 - num2, flag ? frag.MediaStart : 0, flag ? mediaEnd : 0));
			}
		}
		return list;
	}

	public List<long> WritePieces(double seconds, Func<int, Stream> open, Action<double>? onProgress = null)
	{
		IReadOnlyList<WebcamDevices.Segment> timeline;
		return WritePiecesTimed(seconds, open, out timeline, onProgress);
	}

	public List<long> WritePiecesTimed(double seconds, Func<int, Stream> open, out IReadOnlyList<WebcamDevices.Segment> timeline, Action<double>? onProgress = null)
	{
		lock (_lock)
		{
			List<Piece> list = PiecesLocked(seconds);
			timeline = ((list.Count > 0 && list.All((Piece p) => p.MediaStart > 0 && p.MediaEnd > p.MediaStart)) ? list.Select((Piece p) => new WebcamDevices.Segment(new DateTime(p.MediaStart, DateTimeKind.Utc), (double)(p.MediaEnd - p.MediaStart) / 10000000.0)).ToArray() : Array.Empty<WebcamDevices.Segment>());
			return WriteSelectedLocked(list, open, onProgress);
		}
	}

	public List<long> WriteWindow(DateTime fromUtc, DateTime throughUtc, Func<int, Stream> open, out IReadOnlyList<WebcamDevices.Segment> timeline)
	{
		lock (_lock)
		{
			timeline = Array.Empty<WebcamDevices.Segment>();
			if (_buf == IntPtr.Zero || throughUtc <= fromUtc)
			{
				return new List<long>();
			}
			Frag[] source = (from i in Enumerable.Range(0, _fCount)
				select _frags[(_fHead + i) % 8192]).ToArray();
			Frag[] chosen = source.Where((Frag f) => f.MediaStart > 0 && f.MediaEnd > fromUtc.Ticks && f.MediaStart < throughUtc.Ticks).ToArray();
			if (chosen.Length == 0 || chosen[0].MediaStart > fromUtc.Ticks + 1000000 || chosen[^1].MediaEnd < throughUtc.Ticks - 1000000 || chosen.Any((Frag f) => f.Head != chosen[0].Head))
			{
				return new List<long>();
			}
			for (int j = 1; j < chosen.Length; j++)
			{
				if (Math.Abs(chosen[j].MediaStart - chosen[j - 1].MediaEnd) > 2000000)
				{
					return new List<long>();
				}
			}
			Frag frag = chosen[0];
			Frag frag2 = chosen[^1];
			Piece item = new Piece(frag.Head, frag.Pos, frag2.Pos + frag2.Len - frag.Pos, frag.MediaStart, frag2.MediaEnd);
			timeline = new WebcamDevices.Segment[1]
			{
				new WebcamDevices.Segment(new DateTime(item.MediaStart, DateTimeKind.Utc), (double)(item.MediaEnd - item.MediaStart) / 10000000.0)
			};
			return WriteSelectedLocked(new List<Piece> { item }, open, null);
		}
	}

	private List<long> WriteSelectedLocked(List<Piece> pieces, Func<int, Stream> open, Action<double>? onProgress)
	{
		List<long> list = new List<long>();
		lock (_lock)
		{
			if (_buf == IntPtr.Zero)
			{
				return list;
			}
			long num = 0L;
			long num2 = 0L;
			foreach (Piece piece2 in pieces)
			{
				num += piece2.Len;
			}
			ArrayPool<byte> shared = ArrayPool<byte>.Shared;
			byte[] array = shared.Rent(4194304);
			try
			{
				for (int i = 0; i < pieces.Count; i++)
				{
					Piece piece = pieces[i];
					using Stream stream = open(i);
					stream.Write(piece.Head, 0, piece.Head.Length);
					long num3 = piece.Start;
					long num4 = piece.Len;
					while (num4 > 0)
					{
						int num5 = (int)Math.Min(num4, array.Length);
						CopyOut(num3, array, 0, num5);
						stream.Write(array, 0, num5);
						num3 += num5;
						num4 -= num5;
						num2 += num5;
						onProgress?.Invoke((num <= 0) ? 1.0 : ((double)num2 / (double)num));
					}
					list.Add(piece.Head.Length + piece.Len);
				}
				return list;
			}
			finally
			{
				shared.Return(array);
			}
		}
	}

	private void CopyOut(long from, byte[] dst, int dstOff, int n)
	{
		int num = (int)(from % _cap);
		int num2 = Math.Min(n, _cap - num);
		Marshal.Copy(IntPtr.Add(_buf, num), dst, dstOff, num2);
		if (num2 < n)
		{
			Marshal.Copy(_buf, dst, dstOff + num2, n - num2);
		}
	}

	private static bool SameCodecs(byte[] a, byte[] b)
	{
		if (a == b)
		{
			return true;
		}
		byte[] array = CodecSignature(a);
		byte[] array2 = CodecSignature(b);
		if (array != null && array2 != null)
		{
			return array.AsSpan().SequenceEqual(array2);
		}
		return false;
	}

	internal static byte[]? CodecSignature(byte[] head)
	{
		try
		{
			MemoryStream memoryStream = new MemoryStream();
			int num = 0;
			foreach (var (text, num2, end) in Boxes(head, 0, head.Length))
			{
				if (text != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiD())
				{
					continue;
				}
				foreach (var (text2, trakStart, trakEnd) in Boxes(head, num2 + 8, end))
				{
					if (!(text2 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eid()))
					{
						var (num3, tuple4) = TrakParts(head, trakStart, trakEnd);
						if (num3 < 0 || tuple4.Item1 < 0)
						{
							return null;
						}
						memoryStream.Write(head, num3, 4);
						memoryStream.Write(head, tuple4.Item1, tuple4.Item2 - tuple4.Item1);
						num++;
					}
				}
			}
			return (num > 0) ? memoryStream.ToArray() : null;
		}
		catch
		{
			return null;
		}
	}

	internal static (int W, int H)? VideoSize(byte[] head)
	{
		try
		{
			foreach (var (text, num, end) in Boxes(head, 0, head.Length))
			{
				if (text != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiD())
				{
					continue;
				}
				foreach (var (text2, trakStart, trakEnd) in Boxes(head, num + 8, end))
				{
					if (text2 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eid())
					{
						continue;
					}
					var (num2, tuple4) = TrakParts(head, trakStart, trakEnd);
					if (num2 >= 0 && tuple4.Item1 >= 0 && !(Encoding.ASCII.GetString(head, num2, 4) != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxs()))
					{
						int num3 = tuple4.Item1 + 16 + 32;
						if (num3 + 4 > tuple4.Item2)
						{
							return null;
						}
						return ((head[num3] << 8) | head[num3 + 1], (head[num3 + 2] << 8) | head[num3 + 3]);
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static (int Hdlr, (int Start, int End) Stsd) TrakParts(byte[] b, int trakStart, int trakEnd)
	{
		int item = -1;
		(int, int) item2 = (-1, -1);
		foreach (var (text, num, end) in Boxes(b, trakStart + 8, trakEnd))
		{
			if (text != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxr())
			{
				continue;
			}
			foreach (var (text2, num2, num3) in Boxes(b, num + 8, end))
			{
				if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxS() && num2 + 20 <= num3)
				{
					item = num2 + 16;
				}
				if (text2 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAy())
				{
					continue;
				}
				foreach (var (text3, num4, end2) in Boxes(b, num2 + 8, num3))
				{
					if (text3 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAZ())
					{
						continue;
					}
					foreach (var (text4, item3, item4) in Boxes(b, num4 + 8, end2))
					{
						if (text4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAz())
						{
							item2 = (item3, item4);
						}
					}
				}
			}
		}
		return (Hdlr: item, Stsd: item2);
	}

	private static IEnumerable<(string Type, int Start, int End)> Boxes(byte[] b, int start, int end)
	{
		long size;
		for (int o = start; o + 8 <= end; o += (int)size)
		{
			size = Be32(b, o);
			if (size == 1 && o + 16 <= end)
			{
				size = Be64(b, o + 8);
			}
			else if (size == 0L)
			{
				size = end - o;
			}
			if (size >= 8 && o + size <= end)
			{
				yield return (Type: Encoding.ASCII.GetString(b, o + 4, 4), Start: o, End: (int)(o + size));
				continue;
			}
			break;
		}
	}

	private static uint Be32(byte[] b, int o)
	{
		return (uint)((b[o] << 24) | (b[o + 1] << 16) | (b[o + 2] << 8) | b[o + 3]);
	}

	private static long Be64(byte[] b, int o)
	{
		long num = 0L;
		for (int i = 0; i < 8; i++)
		{
			num = (num << 8) | b[o + i];
		}
		return num;
	}

	public void Dispose()
	{
		lock (_lock)
		{
			if (_buf != IntPtr.Zero)
			{
				if (_virtual)
				{
					if (Locked)
					{
						try
						{
							VirtualUnlock(_buf, (nuint)_cap);
						}
						catch
						{
						}
					}
					try
					{
						VirtualFree(_buf, UIntPtr.Zero, 32768u);
					}
					catch
					{
					}
				}
				else
				{
					Marshal.FreeHGlobal(_buf);
				}
				_buf = IntPtr.Zero;
			}
			_headerMs.Dispose();
		}
	}
}
