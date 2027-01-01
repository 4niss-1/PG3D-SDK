namespace System.IO;

[ComVisible(True)]
public class FileStream : Stream
{
	private delegate ReadDelegate
	{

		public ReadDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(byte[] buffer, int offset, int count, AsyncCallback callback, object object) { }

		public virtual int EndInvoke(IAsyncResult result) { }

		public virtual int Invoke(byte[] buffer, int offset, int count) { }

	}

	private delegate WriteDelegate
	{

		public WriteDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(byte[] buffer, int offset, int count, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(byte[] buffer, int offset, int count) { }

	}

	private static byte[] buf_recycle; //Field offset: 0x0
	private static readonly object buf_recycle_lock; //Field offset: 0x8
	private byte[] buf; //Field offset: 0x28
	private string name; //Field offset: 0x30
	private SafeFileHandle safeHandle; //Field offset: 0x38
	private bool isExposed; //Field offset: 0x40
	private long append_startpos; //Field offset: 0x48
	private FileAccess access; //Field offset: 0x50
	private bool owner; //Field offset: 0x54
	private bool async; //Field offset: 0x55
	private bool canseek; //Field offset: 0x56
	private bool anonymous; //Field offset: 0x57
	private bool buf_dirty; //Field offset: 0x58
	private int buf_size; //Field offset: 0x5C
	private int buf_length; //Field offset: 0x60
	private int buf_offset; //Field offset: 0x64
	private long buf_start; //Field offset: 0x68

	public override bool CanRead
	{
		 get { } //Length: 17
	}

	public override bool CanSeek
	{
		 get { } //Length: 5
	}

	public override bool CanWrite
	{
		 get { } //Length: 17
	}

	public override long Length
	{
		 get { } //Length: 416
	}

	public virtual string Name
	{
		 get { } //Length: 5
	}

	public override long Position
	{
		 get { } //Length: 436
		 set { } //Length: 156
	}

	public virtual SafeFileHandle SafeFileHandle
	{
		 get { } //Length: 62
	}

	private static FileStream() { }

	internal FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool anonymous, FileOptions options) { }

	internal FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool isAsync, bool anonymous) { }

	public FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, FileOptions options) { }

	public FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool useAsync) { }

	[Obsolete("Use FileStream(SafeFileHandle handle, FileAccess access, int bufferSize) instead")]
	public FileStream(nint handle, FileAccess access, bool ownsHandle, int bufferSize) { }

	public FileStream(string path, FileMode mode, FileAccess access, FileShare share) { }

	public FileStream(string path, FileMode mode, FileAccess access) { }

	public FileStream(string path, FileMode mode) { }

	internal FileStream(nint handle, FileAccess access, bool ownsHandle, int bufferSize, bool isAsync, bool isConsoleWrapper) { }

	public FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize) { }

	public override IAsyncResult BeginRead(byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject) { }

	public override IAsyncResult BeginWrite(byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject) { }

	protected override void Dispose(bool disposing) { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	private void ExposeHandle() { }

	protected override void Finalize() { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	private void FlushBuffer() { }

	private void FlushBufferIfDirty() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public virtual string get_Name() { }

	public override long get_Position() { }

	public virtual SafeFileHandle get_SafeFileHandle() { }

	private string GetSecureFileName(string filename) { }

	private string GetSecureFileName(string filename, bool full) { }

	private void Init(SafeFileHandle safeHandle, FileAccess access, bool ownsHandle, int bufferSize, bool isAsync, bool isConsoleWrapper) { }

	private void InitBuffer(int size, bool isZeroSize) { }

	public override int Read(out byte[] array, int offset, int count) { }

	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override int ReadByte() { }

	private int ReadData(SafeHandle safeHandle, byte[] buf, int offset, int count) { }

	private int ReadInternal(byte[] dest, int offset, int count) { }

	private int ReadSegment(byte[] dest, int dest_offset, int count) { }

	private void RefillBuffer() { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public override void Write(byte[] array, int offset, int count) { }

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override void WriteByte(byte value) { }

	private void WriteInternal(byte[] src, int offset, int count) { }

	private int WriteSegment(byte[] src, int src_offset, int count) { }

}
