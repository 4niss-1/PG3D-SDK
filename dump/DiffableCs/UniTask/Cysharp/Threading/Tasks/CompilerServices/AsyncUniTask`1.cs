namespace Cysharp.Threading.Tasks.CompilerServices;

internal sealed class AsyncUniTask`1 : IStateMachineRunnerPromise, IUniTaskSource, ITaskPoolNode<AsyncUniTask<TStateMachine>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TStateMachine> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.cctor>b__12_0() { }

	}

	private static TaskPool<AsyncUniTask<TStateMachine>> pool; //Field offset: 0x0
	private readonly Action returnDelegate; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Action <MoveNext>k__BackingField; //Field offset: 0x0
	private TStateMachine stateMachine; //Field offset: 0x0
	private UniTaskCompletionSourceCore<AsyncUnit> core; //Field offset: 0x0
	private AsyncUniTask<TStateMachine> nextNode; //Field offset: 0x0

	public Action MoveNext
	{
		[CompilerGenerated]
		 get { } //Length: 42
	}

	public AsyncUniTask<TStateMachine> NextNode
	{
		 get { } //Length: 33
	}

	public UniTask Task
	{
		[DebuggerHidden]
		 get { } //Length: 134
	}

	private static AsyncUniTask`1() { }

	private AsyncUniTask`1() { }

	[CompilerGenerated]
	public Action get_MoveNext() { }

	public AsyncUniTask<TStateMachine> get_NextNode() { }

	[DebuggerHidden]
	public UniTask get_Task() { }

	[DebuggerHidden]
	public void GetResult(short token) { }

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
	public void SetResult() { }

	public static void SetStateMachine(ref TStateMachine stateMachine, ref IStateMachineRunnerPromise runnerPromiseFieldRef) { }

	[DebuggerHidden]
	public UniTaskStatus UnsafeGetStatus() { }

}
