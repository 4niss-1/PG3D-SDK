namespace Cysharp.Threading.Tasks.CompilerServices;

internal sealed class AsyncUniTask`2 : IStateMachineRunnerPromise<T>, IUniTaskSource<T>, IUniTaskSource, ITaskPoolNode<AsyncUniTask<TStateMachine, T>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TStateMachine, T> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.cctor>b__12_0() { }

	}

	private static TaskPool<AsyncUniTask<TStateMachine, T>> pool; //Field offset: 0x0
	private readonly Action returnDelegate; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Action <MoveNext>k__BackingField; //Field offset: 0x0
	private TStateMachine stateMachine; //Field offset: 0x0
	private UniTaskCompletionSourceCore<T> core; //Field offset: 0x0
	private AsyncUniTask<TStateMachine, T> nextNode; //Field offset: 0x0

	public Action MoveNext
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AsyncUniTask<TStateMachine, T> NextNode
	{
		 get { } //Length: 8
	}

	public UniTask<T> Task
	{
		[DebuggerHidden]
		 get { } //Length: 77
	}

	private static AsyncUniTask`2() { }

	private AsyncUniTask`2() { }

	[DebuggerHidden]
	private void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

	[CompilerGenerated]
	public Action get_MoveNext() { }

	public AsyncUniTask<TStateMachine, T> get_NextNode() { }

	[DebuggerHidden]
	public UniTask<T> get_Task() { }

	[DebuggerHidden]
	public T GetResult(short token) { }

	[DebuggerHidden]
	public UniTaskStatus GetStatus(short token) { }

	[DebuggerHidden]
	public void OnCompleted(Action<object> continuation, object state, short token) { }

	private void Return() { }

	[DebuggerHidden]
	private void Run() { }

	[DebuggerHidden]
	public void SetException(Exception exception) { }

	[DebuggerHidden]
	public void SetResult(T result) { }

	public static void SetStateMachine(ref TStateMachine stateMachine, ref IStateMachineRunnerPromise<T> runnerPromiseFieldRef) { }

	[DebuggerHidden]
	public UniTaskStatus UnsafeGetStatus() { }

}
