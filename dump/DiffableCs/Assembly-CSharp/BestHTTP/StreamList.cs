namespace BestHTTP;

public sealed class StreamList : Stream
{
	private Stream[] Streams; //Field offset: 0x28
	private int CurrentIdx; //Field offset: 0x30

	public override bool CanRead
	{
		 get { } //Length: 86
	}

	public override bool CanSeek
	{
		 get { } //Length: 3
	}

	public override bool CanWrite
	{
		 get { } //Length: 86
	}

	public override long Length
	{
		 get { } //Length: 171
	}

	public override long Position
	{
		 get { } //Length: 78
		 set { } //Length: 78
	}

	public StreamList(Stream[] streams) { }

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

	public override void Write(byte[] buffer, int offset, int count) { }

	public void Write(string str) { }

}
