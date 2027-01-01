namespace Cysharp.Threading.Tasks;

public abstract class MoveNextSource : IUniTaskSource<bool>, IUniTaskSource
{
	protected UniTaskCompletionSourceCore<bool> completionSource; //Field offset: 0x10

	protected MoveNextSource() { }

	private void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

	public bool GetResult(short token) { }

	public UniTaskStatus GetStatus(short token) { }

	public void OnCompleted(Action<object> continuation, object state, short token) { }

	public UniTaskStatus UnsafeGetStatus() { }

}
