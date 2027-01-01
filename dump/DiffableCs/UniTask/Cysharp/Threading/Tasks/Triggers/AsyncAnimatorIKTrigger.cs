namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncAnimatorIKTrigger
{

	public AsyncAnimatorIKTrigger() { }

	public IAsyncOnAnimatorIKHandler GetOnAnimatorIKAsyncHandler() { }

	public IAsyncOnAnimatorIKHandler GetOnAnimatorIKAsyncHandler(CancellationToken cancellationToken) { }

	private void OnAnimatorIK(int layerIndex) { }

	public UniTask<int> OnAnimatorIKAsync() { }

	public UniTask<int> OnAnimatorIKAsync(CancellationToken cancellationToken) { }

}
