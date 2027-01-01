namespace Org.BouncyCastle.Crypto.Tls;

public class ByteQueueStream : Stream
{
	private readonly ByteQueue buffer; //Field offset: 0x28

	public virtual int Available
	{
		 get { } //Length: 26
	}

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
		 get { } //Length: 62
	}

	public override long Position
	{
		 get { } //Length: 62
		 set { } //Length: 62
	}

	public ByteQueueStream() { }

	public override void Flush() { }

	public virtual int get_Available() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public virtual int Peek(byte[] buf) { }

	public virtual int Read(byte[] buf) { }

	public override int Read(byte[] buf, int off, int len) { }

	public override int ReadByte() { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public virtual int Skip(int n) { }

	public virtual void Write(byte[] buf) { }

	public override void Write(byte[] buf, int off, int len) { }

	public override void WriteByte(byte b) { }

}
