namespace Org.BouncyCastle.Crypto.Tls;

internal class TlsStream : Stream
{
	private readonly TlsProtocol handler; //Field offset: 0x28

	public override bool CanRead
	{
		 get { } //Length: 47
	}

	public override bool CanSeek
	{
		 get { } //Length: 3
	}

	public override bool CanWrite
	{
		 get { } //Length: 47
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

	internal TlsStream(TlsProtocol handler) { }

	public override void Close() { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int Read(byte[] buf, int off, int len) { }

	public override int ReadByte() { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public override void Write(byte[] buf, int off, int len) { }

	public override void WriteByte(byte b) { }

}
