namespace Cysharp.Threading.Tasks;

public class UniTaskCompletionSource : IUniTaskSource
{
	private CancellationToken cancellationToken; //Field offset: 0x10
	private ExceptionHolder exception; //Field offset: 0x18
	private object gate; //Field offset: 0x20
	private Action<object> singleContinuation; //Field offset: 0x28
	private object singleState; //Field offset: 0x30
	private List<ValueTuple<Action<object>, object>> secondaryContinuationList; //Field offset: 0x38
	private int intStatus; //Field offset: 0x40
	private bool handled; //Field offset: 0x44

	public UniTask Task
	{
		[DebuggerHidden]
		 get { } //Length: 45
	}

	public UniTaskCompletionSource() { }

	[DebuggerHidden]
	public UniTask get_Task() { }

	[DebuggerHidden]
	public void GetResult(short token) { }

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
	public bool TrySetResult() { }

	[DebuggerHidden]
	private bool TrySignalCompletion(UniTaskStatus status) { }

	[DebuggerHidden]
	public UniTaskStatus UnsafeGetStatus() { }

}
