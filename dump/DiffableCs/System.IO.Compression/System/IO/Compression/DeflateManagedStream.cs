namespace System.IO.Compression;

internal sealed class DeflateManagedStream : Stream
{
	[CompilerGenerated]
	private struct <ReadAsyncCore>d__40 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		public Task<int> readTask; //Field offset: 0x20
		public DeflateManagedStream <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		public byte[] array; //Field offset: 0x38
		public int offset; //Field offset: 0x40
		public int count; //Field offset: 0x44
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteAsyncCore>d__47 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public DeflateManagedStream <>4__this; //Field offset: 0x20
		public byte[] array; //Field offset: 0x28
		public int offset; //Field offset: 0x30
		public int count; //Field offset: 0x34
		public CancellationToken cancellationToken; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal const int DefaultBufferSize; //Field offset: 0x0
	private Stream _stream; //Field offset: 0x28
	private CompressionMode _mode; //Field offset: 0x30
	private bool _leaveOpen; //Field offset: 0x34
	private InflaterManaged _inflater; //Field offset: 0x38
	private DeflaterManaged _deflater; //Field offset: 0x40
	private byte[] _buffer; //Field offset: 0x48
	private int _asyncOperations; //Field offset: 0x50
	private IFileFormatWriter _formatWriter; //Field offset: 0x58
	private bool _wroteHeader; //Field offset: 0x60
	private bool _wroteBytes; //Field offset: 0x61

	public override bool CanRead
	{
		 get { } //Length: 40
	}

	public override bool CanSeek
	{
		 get { } //Length: 3
	}

	public override bool CanWrite
	{
		 get { } //Length: 40
	}

	public override long Length
	{
		 get { } //Length: 78
	}

	public override long Position
	{
		 get { } //Length: 78
		 set { } //Length: 78
	}

	internal DeflateManagedStream(Stream stream, CompressionMethodValues method) { }

	[CompilerGenerated]
	[DebuggerHidden]
	private Task <>n__0(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	protected override void Dispose(bool disposing) { }

	private void DoMaintenance(byte[] array, int offset, int count) { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	private void EnsureCompressionMode() { }

	private void EnsureDecompressionMode() { }

	private void EnsureNotDisposed() { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	internal void InitializeInflater(Stream stream, bool leaveOpen, IFileFormatReader reader = null, CompressionMethodValues method = 8) { }

	private void PurgeBuffers(bool disposing) { }

	public override int Read(byte[] array, int offset, int count) { }

	public override Task<int> ReadAsync(byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ReadAsyncCore>d__40))]
	private Task<int> ReadAsyncCore(Task<int> readTask, byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	internal void SetFileFormatWriter(IFileFormatWriter writer) { }

	public override void SetLength(long value) { }

	private static void ThrowCannotReadFromDeflateManagedStreamException() { }

	private static void ThrowCannotWriteToDeflateManagedStreamException() { }

	private static void ThrowStreamClosedException() { }

	private void ValidateParameters(byte[] array, int offset, int count) { }

	public override void Write(byte[] array, int offset, int count) { }

	public override Task WriteAsync(byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<WriteAsyncCore>d__47))]
	private Task WriteAsyncCore(byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	private void WriteDeflaterOutput() { }

}
