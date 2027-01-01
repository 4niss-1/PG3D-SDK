namespace System.Reflection.Internal;

internal sealed class ReadOnlyUnmanagedMemoryStream : Stream
{
	private readonly byte* _data; //Field offset: 0x28
	private readonly int _length; //Field offset: 0x30
	private int _position; //Field offset: 0x34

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
		 get { } //Length: 5
	}

	public override long Position
	{
		 get { } //Length: 5
		 set { } //Length: 23
	}

	public ReadOnlyUnmanagedMemoryStream(byte* data, int length) { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	[NullableContext(1)]
	public override int Read(byte[] buffer, int offset, int count) { }

	public override int ReadByte() { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	[NullableContext(1)]
	public override void Write(byte[] buffer, int offset, int count) { }

}
