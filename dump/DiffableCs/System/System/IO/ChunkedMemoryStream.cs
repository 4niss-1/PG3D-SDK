namespace System.IO;

internal sealed class ChunkedMemoryStream : Stream
{
	private sealed class MemoryChunk
	{
		internal readonly byte[] _buffer; //Field offset: 0x10
		internal int _freeOffset; //Field offset: 0x18
		internal MemoryChunk _next; //Field offset: 0x20

		internal MemoryChunk(int bufferSize) { }

	}

	private MemoryChunk _headChunk; //Field offset: 0x28
	private MemoryChunk _currentChunk; //Field offset: 0x30
	private int _totalLength; //Field offset: 0x38

	public override bool CanRead
	{
		 get { } //Length: 3
	}

	public override bool CanSeek
	{
		 get { } //Length: 3
	}

	public override bool CanWrite
	{
		 get { } //Length: 3
	}

	public override long Length
	{
		 get { } //Length: 5
	}

	public override long Position
	{
		 get { } //Length: 62
		 set { } //Length: 62
	}

	private void AppendChunk(long count) { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public byte[] ToArray() { }

	public override void Write(byte[] buffer, int offset, int count) { }

}
