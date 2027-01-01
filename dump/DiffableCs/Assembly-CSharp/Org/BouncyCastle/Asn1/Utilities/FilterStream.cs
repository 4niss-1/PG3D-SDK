namespace Org.BouncyCastle.Asn1.Utilities;

public class FilterStream : Stream
{
	protected readonly Stream s; //Field offset: 0x28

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

	public override long Length
	{
		 get { } //Length: 42
	}

	public override long Position
	{
		 get { } //Length: 42
		 set { } //Length: 42
	}

	public FilterStream(Stream s) { }

	public override void Close() { }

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

	public override void SetLength(long value) { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override void WriteByte(byte value) { }

}
