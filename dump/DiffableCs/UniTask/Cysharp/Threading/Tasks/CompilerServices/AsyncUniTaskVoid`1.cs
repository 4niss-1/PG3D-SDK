namespace Cysharp.Threading.Tasks.CompilerServices;

internal sealed class AsyncUniTaskVoid`1 : IStateMachineRunner, ITaskPoolNode<AsyncUniTaskVoid<TStateMachine>>, IUniTaskSource
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TStateMachine> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.cctor>b__10_0() { }

	}

	private static TaskPool<AsyncUniTaskVoid<TStateMachine>> pool; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Action <ReturnAction>k__BackingField; //Field offset: 0x0
	private TStateMachine stateMachine; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Action <MoveNext>k__BackingField; //Field offset: 0x0
	private AsyncUniTaskVoid<TStateMachine> nextNode; //Field offset: 0x0

	public Action MoveNext
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AsyncUniTaskVoid<TStateMachine> NextNode
	{
		 get { } //Length: 8
	}

	public Action ReturnAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static AsyncUniTaskVoid`1() { }

	public AsyncUniTaskVoid`1() { }

	private void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

	private UniTaskStatus Cysharp.Threading.Tasks.IUniTaskSource.GetStatus(short token) { }

	private void Cysharp.Threading.Tasks.IUniTaskSource.OnCompleted(Action<object> continuation, object state, short token) { }

	private UniTaskStatus Cysharp.Threading.Tasks.IUniTaskSource.UnsafeGetStatus() { }

	[CompilerGenerated]
	public Action get_MoveNext() { }

	public AsyncUniTaskVoid<TStateMachine> get_NextNode() { }

	[CompilerGenerated]
	public Action get_ReturnAction() { }

	public void Return() { }

	[DebuggerHidden]
	private void Run() { }

	public static void SetStateMachine(ref TStateMachine stateMachine, ref IStateMachineRunner runnerFieldRef) { }

}
