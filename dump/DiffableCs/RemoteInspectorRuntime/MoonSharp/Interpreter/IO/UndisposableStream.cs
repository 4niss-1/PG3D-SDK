namespace MoonSharp.Interpreter.IO;

internal class UndisposableStream : Stream
{
	private Stream m_Stream; //Field offset: 0x28

	public override bool CanRead
	{
		 get { } //Length: 42
	}

	public override bool CanSeek
	{
		 get { } //Length: 42
	}

	public override bool CanTimeout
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

	public override int ReadTimeout
	{
		 get { } //Length: 42
		 set { } //Length: 42
	}

	public override int WriteTimeout
	{
		 get { } //Length: 42
		 set { } //Length: 42
	}

	public UndisposableStream(Stream stream) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public override void Close() { }

	protected override void Dispose(bool disposing) { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	public override bool Equals(object obj) { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanTimeout() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int get_ReadTimeout() { }

	public override int get_WriteTimeout() { }

	public override int GetHashCode() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override int ReadByte() { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void set_ReadTimeout(int value) { }

	public override void set_WriteTimeout(int value) { }

	public override void SetLength(long value) { }

	public override string ToString() { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override void WriteByte(byte value) { }

}
