namespace System.Net;

internal abstract class WebReadStream : Stream
{
	[CompilerGenerated]
	private struct <ReadAsync>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		public WebReadStream <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public byte[] buffer; //Field offset: 0x30
		public int offset; //Field offset: 0x38
		public int size; //Field offset: 0x3C
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly WebOperation <Operation>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Stream <InnerStream>k__BackingField; //Field offset: 0x30
	private bool disposed; //Field offset: 0x38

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

	protected Stream InnerStream
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override long Length
	{
		 get { } //Length: 62
	}

	public WebOperation Operation
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override long Position
	{
		 get { } //Length: 62
		 set { } //Length: 62
	}

	public WebReadStream(WebOperation operation, Stream innerStream) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback cb, object state) { }

	protected override void Dispose(bool disposing) { }

	public override int EndRead(IAsyncResult r) { }

	internal virtual Task FinishReading(CancellationToken cancellationToken) { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	[CompilerGenerated]
	protected Stream get_InnerStream() { }

	public override long get_Length() { }

	[CompilerGenerated]
	public WebOperation get_Operation() { }

	public override long get_Position() { }

	protected Exception GetException(Exception e) { }

	protected abstract Task<int> ProcessReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	public override int Read(byte[] buffer, int offset, int size) { }

	[AsyncStateMachine(typeof(<ReadAsync>d__28))]
	public sealed override Task<int> ReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void SetLength(long value) { }

	public override void Write(byte[] buffer, int offset, int count) { }

}
