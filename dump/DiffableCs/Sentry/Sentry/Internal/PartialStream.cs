namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class PartialStream : Stream
{
	[CompilerGenerated]
	private struct <ReadAsync>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PartialStream <>4__this; //Field offset: 0x20
		public int count; //Field offset: 0x28
		[Nullable(0)]
		public byte[] buffer; //Field offset: 0x30
		public int offset; //Field offset: 0x38
		public CancellationToken cancellationToken; //Field offset: 0x40
		[Nullable(0)]
		private ConfiguredValueTaskAwaiter<int> <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly Stream _innerStream; //Field offset: 0x28
	private readonly long _offset; //Field offset: 0x30
	private readonly Nullable<long> _length; //Field offset: 0x38
	private long _position; //Field offset: 0x48

	public override bool CanRead
	{
		 get { } //Length: 42
	}

	public override bool CanSeek
	{
		 get { } //Length: 42
	}

	public override bool CanWrite
	{
		 get { } //Length: 3
	}

	public override long Length
	{
		 get { } //Length: 120
	}

	public override long Position
	{
		 get { } //Length: 5
		 set { } //Length: 175
	}

	public PartialStream(Stream innerStream, long offset, Nullable<long> length) { }

	[ExcludeFromCodeCoverage]
	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanWrite() { }

	public override long get_Length() { }

	public override long get_Position() { }

	[ExcludeFromCodeCoverage]
	public override int Read(byte[] buffer, int offset, int count) { }

	[AsyncStateMachine(typeof(<ReadAsync>d__16))]
	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	[ExcludeFromCodeCoverage]
	public override void SetLength(long value) { }

	[ExcludeFromCodeCoverage]
	public override void Write(byte[] buffer, int offset, int count) { }

}
