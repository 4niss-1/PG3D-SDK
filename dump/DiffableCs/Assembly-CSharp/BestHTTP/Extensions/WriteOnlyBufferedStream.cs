namespace BestHTTP.Extensions;

public sealed class WriteOnlyBufferedStream : Stream
{
	private int _position; //Field offset: 0x28
	private byte[] buffer; //Field offset: 0x30
	private Stream stream; //Field offset: 0x38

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
		 get { } //Length: 27
	}

	public override long Position
	{
		 get { } //Length: 5
		 set { } //Length: 1700
	}

	public WriteOnlyBufferedStream(Stream stream, int bufferSize) { }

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

	public override void Write(byte[] bufferFrom, int offset, int count) { }

}
