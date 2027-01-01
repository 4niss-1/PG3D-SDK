namespace ExitGames.Client.Photon;

public class StreamBuffer : Stream
{
	private const int DefaultInitialSize; //Field offset: 0x0
	private int pos; //Field offset: 0x28
	private int len; //Field offset: 0x2C
	private byte[] buf; //Field offset: 0x30

	public override bool CanRead
	{
		 get { } //Length: 5
	}

	public override bool CanSeek
	{
		 get { } //Length: 5
	}

	public override bool CanWrite
	{
		 get { } //Length: 5
	}

	public override long Length
	{
		 get { } //Length: 7
	}

	public override long Position
	{
		 get { } //Length: 7
		 set { } //Length: 20
	}

	public StreamBuffer(int size = 0) { }

	public StreamBuffer(byte[] buf) { }

	private bool CheckSize(int size) { }

	public void Compact() { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public byte[] GetBuffer() { }

	public byte[] GetBufferAndAdvance(int length, out int offset) { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override int ReadByte() { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public void SetCapacityMinimum(int neededSize) { }

	public override void SetLength(long value) { }

	public byte[] ToArray() { }

	public override void Write(byte[] buffer, int srcOffset, int count) { }

	public override void WriteByte(byte value) { }

}
