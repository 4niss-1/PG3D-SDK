namespace BestHTTP.Decompression.Zlib;

internal class ZlibBaseStream : Stream
{
	internal enum StreamMode
	{
		Writer = 0,
		Reader = 1,
		Undefined = 2,
	}

	protected internal ZlibCodec _z; //Field offset: 0x28
	protected internal StreamMode _streamMode; //Field offset: 0x30
	protected internal FlushType _flushMode; //Field offset: 0x34
	protected internal ZlibStreamFlavor _flavor; //Field offset: 0x38
	protected internal CompressionMode _compressionMode; //Field offset: 0x3C
	protected internal CompressionLevel _level; //Field offset: 0x40
	protected internal bool _leaveOpen; //Field offset: 0x44
	protected internal byte[] _workingBuffer; //Field offset: 0x48
	protected internal int _bufferSize; //Field offset: 0x50
	protected internal int windowBitsMax; //Field offset: 0x54
	protected internal byte[] _buf1; //Field offset: 0x58
	protected internal Stream _stream; //Field offset: 0x60
	protected internal CompressionStrategy Strategy; //Field offset: 0x68
	private CRC32 crc; //Field offset: 0x70
	protected internal string _GzipFileName; //Field offset: 0x78
	protected internal string _GzipComment; //Field offset: 0x80
	protected internal DateTime _GzipMtime; //Field offset: 0x88
	protected internal int _gzipHeaderByteCount; //Field offset: 0x90
	private bool nomoreinput; //Field offset: 0x94

	protected internal bool _wantCompress
	{
		 get { } //Length: 8
	}

	public override bool CanRead
	{
		 get { } //Length: 42
	}

	public override bool CanSeek
	{
		 get { } //Length: 42
	}

	public override bool CanWrite
	{
		 get { } //Length: 42
	}

	internal int Crc32
	{
		 get { } //Length: 20
	}

	public override long Length
	{
		 get { } //Length: 42
	}

	public override long Position
	{
		 get { } //Length: 62
		 set { } //Length: 62
	}

	private byte[] workingBuffer
	{
		 get { } //Length: 85
	}

	private ZlibCodec z
	{
		 get { } //Length: 233
	}

	private int _ReadAndValidateGzipHeader() { }

	public ZlibBaseStream(Stream stream, CompressionMode compressionMode, CompressionLevel level, ZlibStreamFlavor flavor, bool leaveOpen) { }

	public ZlibBaseStream(Stream stream, CompressionMode compressionMode, CompressionLevel level, ZlibStreamFlavor flavor, bool leaveOpen, int windowBits) { }

	public override void Close() { }

	public static void CompressBuffer(byte[] b, Stream compressor) { }

	public static void CompressString(string s, Stream compressor) { }

	private void end() { }

	private void finish() { }

	public override void Flush() { }

	protected internal bool get__wantCompress() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	internal int get_Crc32() { }

	public override long get_Length() { }

	public override long get_Position() { }

	private byte[] get_workingBuffer() { }

	private ZlibCodec get_z() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	private string ReadZeroTerminatedString() { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public static byte[] UncompressBuffer(byte[] compressed, Stream decompressor) { }

	public static string UncompressString(byte[] compressed, Stream decompressor) { }

	public override void Write(byte[] buffer, int offset, int count) { }

}
