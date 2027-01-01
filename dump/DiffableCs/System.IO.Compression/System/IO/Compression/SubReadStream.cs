namespace System.IO.Compression;

internal sealed class SubReadStream : Stream
{
	private readonly long _startInSuperStream; //Field offset: 0x28
	private long _positionInSuperStream; //Field offset: 0x30
	private readonly long _endInSuperStream; //Field offset: 0x38
	private readonly Stream _superStream; //Field offset: 0x40
	private bool _canRead; //Field offset: 0x48
	private bool _isDisposed; //Field offset: 0x49

	public override bool CanRead
	{
		 get { } //Length: 62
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
		 get { } //Length: 30
	}

	public override long Position
	{
		 get { } //Length: 30
		 set { } //Length: 85
	}

	public SubReadStream(Stream superStream, long startPosition, long maxLength) { }

	protected override void Dispose(bool disposing) { }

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

	private void ThrowIfCantRead() { }

	private void ThrowIfDisposed() { }

	public override void Write(byte[] buffer, int offset, int count) { }

}
