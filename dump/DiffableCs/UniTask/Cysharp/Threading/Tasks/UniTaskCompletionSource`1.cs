namespace Cysharp.Threading.Tasks;

public class UniTaskCompletionSource`1 : IUniTaskSource<T>, IUniTaskSource
{
	private CancellationToken cancellationToken; //Field offset: 0x0
	private T result; //Field offset: 0x0
	private ExceptionHolder exception; //Field offset: 0x0
	private object gate; //Field offset: 0x0
	private Action<object> singleContinuation; //Field offset: 0x0
	private object singleState; //Field offset: 0x0
	private List<ValueTuple<Action<object>, object>> secondaryContinuationList; //Field offset: 0x0
	private int intStatus; //Field offset: 0x0
	private bool handled; //Field offset: 0x0

	public UniTask<T> Task
	{
		[DebuggerHidden]
		 get { } //Length: 60
	}

	public UniTaskCompletionSource`1() { }

	[DebuggerHidden]
	private void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

	[DebuggerHidden]
	public UniTask<T> get_Task() { }

	[DebuggerHidden]
	public T GetResult(short token) { }

	[DebuggerHidden]
	public UniTaskStatus GetStatus(short token) { }

	[DebuggerHidden]
	internal void MarkHandled() { }

	[DebuggerHidden]
	public void OnCompleted(Action<object> continuation, object state, short token) { }

	[DebuggerHidden]
	public bool TrySetCanceled(CancellationToken cancellationToken = null) { }

	[DebuggerHidden]
	public bool TrySetException(Exception exception) { }

	[DebuggerHidden]
	public bool TrySetResult(T result) { }

	[DebuggerHidden]
	private bool TrySignalCompletion(UniTaskStatus status) { }

	[DebuggerHidden]
	public UniTaskStatus UnsafeGetStatus() { }

}
