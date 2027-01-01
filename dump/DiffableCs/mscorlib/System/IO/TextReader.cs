namespace System.IO;

public abstract class TextReader : MarshalByRefObject, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<object, int> <>9__17_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <ReadAsyncInternal>b__17_0(object state) { }

	}

	[CompilerGenerated]
	private struct <ReadToEndAsync>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<string> <>t__builder; //Field offset: 0x8
		public TextReader <>4__this; //Field offset: 0x20
		private StringBuilder <sb>5__2; //Field offset: 0x28
		private char[] <chars>5__3; //Field offset: 0x30
		private ConfiguredValueTaskAwaiter<int> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class NullTextReader : TextReader
	{

		public NullTextReader() { }

		public override int Read(char[] buffer, int index, int count) { }

		public override string ReadLine() { }

	}

	internal sealed class SyncTextReader : TextReader
	{
		internal readonly TextReader _in; //Field offset: 0x18

		internal SyncTextReader(TextReader t) { }

		public override void Close() { }

		protected override void Dispose(bool disposing) { }

		public override int Peek() { }

		public override int Read() { }

		public override int Read(char[] buffer, int index, int count) { }

		public override int ReadBlock(char[] buffer, int index, int count) { }

		public override string ReadLine() { }

		public override string ReadToEnd() { }

		public override Task<string> ReadToEndAsync() { }

	}

	public static readonly TextReader Null; //Field offset: 0x0

	private static TextReader() { }

	protected TextReader() { }

	public virtual void Close() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public virtual int Peek() { }

	public virtual int Read() { }

	public virtual int Read(char[] buffer, int index, int count) { }

	public virtual int Read(Span<char> buffer) { }

	internal virtual ValueTask<int> ReadAsyncInternal(Memory<char> buffer, CancellationToken cancellationToken) { }

	public virtual int ReadBlock(char[] buffer, int index, int count) { }

	public virtual string ReadLine() { }

	public virtual string ReadToEnd() { }

	[AsyncStateMachine(typeof(<ReadToEndAsync>d__14))]
	public virtual Task<string> ReadToEndAsync() { }

	public static TextReader Synchronized(TextReader reader) { }

}
