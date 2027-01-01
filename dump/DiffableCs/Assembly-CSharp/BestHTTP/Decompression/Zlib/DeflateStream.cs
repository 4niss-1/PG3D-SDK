namespace BestHTTP.Decompression.Zlib;

internal class DeflateStream : Stream
{
	internal ZlibBaseStream _baseStream; //Field offset: 0x28
	internal Stream _innerStream; //Field offset: 0x30
	private bool _disposed; //Field offset: 0x38

	public int BufferSize
	{
		 get { } //Length: 26
		 set { } //Length: 358
	}

	public override bool CanRead
	{
		 get { } //Length: 139
	}

	public override bool CanSeek
	{
		 get { } //Length: 3
	}

	public override bool CanWrite
	{
		 get { } //Length: 139
	}

	public virtual FlushType FlushMode
	{
		 get { } //Length: 26
		 set { } //Length: 114
	}

	public override long Length
	{
		 get { } //Length: 62
	}

	public override long Position
	{
		 get { } //Length: 73
		 set { } //Length: 62
	}

	public CompressionStrategy Strategy
	{
		 get { } //Length: 26
		 set { } //Length: 114
	}

	public virtual long TotalIn
	{
		 get { } //Length: 36
	}

	public virtual long TotalOut
	{
		 get { } //Length: 36
	}

	public DeflateStream(Stream stream, CompressionMode mode) { }

	public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level) { }

	public DeflateStream(Stream stream, CompressionMode mode, bool leaveOpen) { }

	public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen) { }

	public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen, int windowBits) { }

	public static byte[] CompressBuffer(byte[] b) { }

	public static byte[] CompressString(string s) { }

	protected override void Dispose(bool disposing) { }

	public override void Flush() { }

	public int get_BufferSize() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public virtual FlushType get_FlushMode() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public CompressionStrategy get_Strategy() { }

	public virtual long get_TotalIn() { }

	public virtual long get_TotalOut() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public void set_BufferSize(int value) { }

	public virtual void set_FlushMode(FlushType value) { }

	public override void set_Position(long value) { }

	public void set_Strategy(CompressionStrategy value) { }

	public override void SetLength(long value) { }

	public static byte[] UncompressBuffer(byte[] compressed) { }

	public static string UncompressString(byte[] compressed) { }

	public override void Write(byte[] buffer, int offset, int count) { }

}
