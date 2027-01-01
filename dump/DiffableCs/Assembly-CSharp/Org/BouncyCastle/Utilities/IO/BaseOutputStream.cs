namespace Org.BouncyCastle.Utilities.IO;

public abstract class BaseOutputStream : Stream
{
	private bool closed; //Field offset: 0x28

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

	public sealed override long Length
	{
		 get { } //Length: 62
	}

	public sealed override long Position
	{
		 get { } //Length: 62
		 set { } //Length: 62
	}

	protected BaseOutputStream() { }

	public override void Close() { }

	public override void Flush() { }

	public sealed override bool get_CanRead() { }

	public sealed override bool get_CanSeek() { }

	public sealed override bool get_CanWrite() { }

	public sealed override long get_Length() { }

	public sealed override long get_Position() { }

	public sealed override int Read(byte[] buffer, int offset, int count) { }

	public sealed override long Seek(long offset, SeekOrigin origin) { }

	public sealed override void set_Position(long value) { }

	public sealed override void SetLength(long value) { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public virtual void Write(byte[] buffer) { }

}
