namespace System.IO.Compression;

public sealed class BrotliStream : Stream
{
	[CompilerGenerated]
	private struct <FinishReadAsyncMemory>d__41 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		public BrotliStream <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		public Memory<byte> buffer; //Field offset: 0x38
		private int <totalWritten>5__2; //Field offset: 0x48
		private ConfiguredValueTaskAwaiter<int> <>u__1; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FlushAsyncCore>d__55 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public BrotliStream <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private OperationStatus <lastResult>5__2; //Field offset: 0x30
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteAsyncMemoryCore>d__52 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public BrotliStream <>4__this; //Field offset: 0x20
		public ReadOnlyMemory<byte> buffer; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x38
		private OperationStatus <lastResult>5__2; //Field offset: 0x40
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int DefaultInternalBufferSize; //Field offset: 0x0
	private Stream _stream; //Field offset: 0x28
	private readonly byte[] _buffer; //Field offset: 0x30
	private readonly bool _leaveOpen; //Field offset: 0x38
	private readonly CompressionMode _mode; //Field offset: 0x3C
	private int _activeAsyncOperation; //Field offset: 0x40
	private BrotliDecoder _decoder; //Field offset: 0x48
	private int _bufferOffset; //Field offset: 0x58
	private int _bufferCount; //Field offset: 0x5C
	private BrotliEncoder _encoder; //Field offset: 0x60

	private bool AsyncOperationIsActive
	{
		 get { } //Length: 8
	}

	public Stream BaseStream
	{
		 get { } //Length: 5
	}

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
		 get { } //Length: 62
	}

	public override long Position
	{
		 get { } //Length: 62
		 set { } //Length: 62
	}

	public BrotliStream(Stream stream, CompressionMode mode) { }

	public BrotliStream(Stream stream, CompressionMode mode, bool leaveOpen) { }

	public BrotliStream(Stream stream, CompressionLevel compressionLevel, bool leaveOpen) { }

	public BrotliStream(Stream stream, CompressionLevel compressionLevel) { }

	private void AsyncOperationCompleting() { }

	private void AsyncOperationStarting() { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	protected override void Dispose(bool disposing) { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	private void EnsureNoActiveAsyncOperation() { }

	private void EnsureNotDisposed() { }

	[AsyncStateMachine(typeof(<FinishReadAsyncMemory>d__41))]
	private ValueTask<int> FinishReadAsyncMemory(Memory<byte> buffer, CancellationToken cancellationToken) { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<FlushAsyncCore>d__55))]
	private Task FlushAsyncCore(CancellationToken cancellationToken) { }

	private bool get_AsyncOperationIsActive() { }

	public Stream get_BaseStream() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override int Read(Span<byte> buffer) { }

	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = null) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	private static void ThrowInvalidBeginCall() { }

	private static void ValidateParameters(byte[] array, int offset, int count) { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override void Write(ReadOnlySpan<byte> buffer) { }

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<WriteAsyncMemoryCore>d__52))]
	private Task WriteAsyncMemoryCore(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken) { }

	internal void WriteCore(ReadOnlySpan<byte> buffer, bool isFinalBlock = false) { }

}
