namespace System.Net;

internal class FtpDataStream : Stream, ICloseEx
{
	private FtpWebRequest _request; //Field offset: 0x28
	private NetworkStream _networkStream; //Field offset: 0x30
	private bool _writeable; //Field offset: 0x38
	private bool _readable; //Field offset: 0x39
	private bool _isFullyRead; //Field offset: 0x3A
	private bool _closing; //Field offset: 0x3B

	public override bool CanRead
	{
		 get { } //Length: 5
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
		 get { } //Length: 5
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

	internal FtpDataStream(NetworkStream networkStream, FtpWebRequest request, TriState writeOnly) { }

	private void AsyncReadCallback(IAsyncResult ar) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	private void CheckError() { }

	protected override void Dispose(bool disposing) { }

	public override int EndRead(IAsyncResult ar) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanTimeout() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int get_ReadTimeout() { }

	public override int get_WriteTimeout() { }

	public override int Read(byte[] buffer, int offset, int size) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void set_ReadTimeout(int value) { }

	public override void set_WriteTimeout(int value) { }

	public override void SetLength(long value) { }

	internal void SetSocketTimeoutOption(int timeout) { }

	private void System.Net.ICloseEx.CloseEx(CloseExState closeState) { }

	public override void Write(byte[] buffer, int offset, int size) { }

}
