namespace Org.BouncyCastle.Utilities.Zlib;

public class ZOutputStream : Stream
{
	private const int BufferSize; //Field offset: 0x0
	protected ZStream z; //Field offset: 0x28
	protected int flushLevel; //Field offset: 0x30
	protected byte[] buf; //Field offset: 0x38
	protected byte[] buf1; //Field offset: 0x40
	protected bool compress; //Field offset: 0x48
	protected Stream output; //Field offset: 0x50
	protected bool closed; //Field offset: 0x58

	public sealed override bool CanRead
	{
		 get { } //Length: 3
	}

	public sealed override bool CanSeek
	{
		 get { } //Length: 3
	}

	public sealed override bool CanWrite
	{
		 get { } //Length: 8
	}

	public virtual int FlushMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public sealed override long Length
	{
		 get { } //Length: 62
	}

	public sealed override long Position
	{
		 get { } //Length: 62
		 set { } //Length: 62
	}

	public virtual long TotalIn
	{
		 get { } //Length: 27
	}

	public virtual long TotalOut
	{
		 get { } //Length: 27
	}

	public ZOutputStream(Stream output) { }

	public ZOutputStream(Stream output, bool nowrap) { }

	public ZOutputStream(Stream output, ZStream z) { }

	public ZOutputStream(Stream output, int level) { }

	public ZOutputStream(Stream output, int level, bool nowrap) { }

	public override void Close() { }

	private void DoClose() { }

	public virtual void End() { }

	public virtual void Finish() { }

	public override void Flush() { }

	public sealed override bool get_CanRead() { }

	public sealed override bool get_CanSeek() { }

	public sealed override bool get_CanWrite() { }

	public virtual int get_FlushMode() { }

	public sealed override long get_Length() { }

	public sealed override long get_Position() { }

	public virtual long get_TotalIn() { }

	public virtual long get_TotalOut() { }

	private static ZStream GetDefaultZStream(bool nowrap) { }

	public sealed override int Read(byte[] buffer, int offset, int count) { }

	public sealed override long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_FlushMode(int value) { }

	public sealed override void set_Position(long value) { }

	public sealed override void SetLength(long value) { }

	public override void Write(byte[] b, int off, int len) { }

	public override void WriteByte(byte b) { }

}
