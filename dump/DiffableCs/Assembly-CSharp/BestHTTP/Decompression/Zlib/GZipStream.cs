namespace BestHTTP.Decompression.Zlib;

internal class GZipStream : Stream
{
	internal static readonly DateTime _unixEpoch; //Field offset: 0x0
	internal static readonly Encoding iso8859dash1; //Field offset: 0x8
	public Nullable<DateTime> LastModified; //Field offset: 0x28
	private int _headerByteCount; //Field offset: 0x38
	internal ZlibBaseStream _baseStream; //Field offset: 0x40
	private bool _disposed; //Field offset: 0x48
	private bool _firstReadDone; //Field offset: 0x49
	private string _FileName; //Field offset: 0x50
	private string _Comment; //Field offset: 0x58
	private int _Crc32; //Field offset: 0x60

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

	public string Comment
	{
		 get { } //Length: 5
		 set { } //Length: 109
	}

	public int Crc32
	{
		 get { } //Length: 4
	}

	public string FileName
	{
		 get { } //Length: 5
		 set { } //Length: 462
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
		 get { } //Length: 87
		 set { } //Length: 62
	}

	public virtual long TotalIn
	{
		 get { } //Length: 36
	}

	public virtual long TotalOut
	{
		 get { } //Length: 36
	}

	private static GZipStream() { }

	public GZipStream(Stream stream, CompressionMode mode) { }

	public GZipStream(Stream stream, CompressionMode mode, CompressionLevel level) { }

	public GZipStream(Stream stream, CompressionMode mode, bool leaveOpen) { }

	public GZipStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen) { }

	public static byte[] CompressBuffer(byte[] b) { }

	public static byte[] CompressString(string s) { }

	protected override void Dispose(bool disposing) { }

	private int EmitHeader() { }

	public override void Flush() { }

	public int get_BufferSize() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public string get_Comment() { }

	public int get_Crc32() { }

	public string get_FileName() { }

	public virtual FlushType get_FlushMode() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public virtual long get_TotalIn() { }

	public virtual long get_TotalOut() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public void set_BufferSize(int value) { }

	public void set_Comment(string value) { }

	public void set_FileName(string value) { }

	public virtual void set_FlushMode(FlushType value) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public static byte[] UncompressBuffer(byte[] compressed) { }

	public static string UncompressString(byte[] compressed) { }

	public override void Write(byte[] buffer, int offset, int count) { }

}
