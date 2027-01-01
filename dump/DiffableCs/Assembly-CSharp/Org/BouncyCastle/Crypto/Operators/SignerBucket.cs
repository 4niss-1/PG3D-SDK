namespace Org.BouncyCastle.Crypto.Operators;

internal class SignerBucket : Stream
{
	protected readonly ISigner signer; //Field offset: 0x28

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
		 get { } //Length: 3
	}

	public override long Position
	{
		 get { } //Length: 62
		 set { } //Length: 62
	}

	public SignerBucket(ISigner signer) { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override int ReadByte() { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long length) { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override void WriteByte(byte b) { }

}
