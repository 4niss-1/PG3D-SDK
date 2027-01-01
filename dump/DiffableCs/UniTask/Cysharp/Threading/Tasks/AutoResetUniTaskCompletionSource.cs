namespace Cysharp.Threading.Tasks;

public class AutoResetUniTaskCompletionSource : IUniTaskSource, ITaskPoolNode<AutoResetUniTaskCompletionSource>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.cctor>b__4_0() { }

	}

	private static TaskPool<AutoResetUniTaskCompletionSource> pool; //Field offset: 0x0
	private AutoResetUniTaskCompletionSource nextNode; //Field offset: 0x10
	private UniTaskCompletionSourceCore<AsyncUnit> core; //Field offset: 0x18

	public AutoResetUniTaskCompletionSource NextNode
	{
		 get { } //Length: 5
	}

	private static AutoResetUniTaskCompletionSource() { }

	private AutoResetUniTaskCompletionSource() { }

	[DebuggerHidden]
	public static AutoResetUniTaskCompletionSource Create() { }

	[DebuggerHidden]
	public static AutoResetUniTaskCompletionSource CreateFromCanceled(CancellationToken cancellationToken, out short token) { }

	public AutoResetUniTaskCompletionSource get_NextNode() { }

	[DebuggerHidden]
	public void GetResult(short token) { }

	[DebuggerHidden]
	public UniTaskStatus GetStatus(short token) { }

	[DebuggerHidden]
	public void OnCompleted(Action<object> continuation, object state, short token) { }

	[DebuggerHidden]
	private bool TryReturn() { }

	[DebuggerHidden]
	public bool TrySetCanceled(CancellationToken cancellationToken = null) { }

	[DebuggerHidden]
	public UniTaskStatus UnsafeGetStatus() { }

}
