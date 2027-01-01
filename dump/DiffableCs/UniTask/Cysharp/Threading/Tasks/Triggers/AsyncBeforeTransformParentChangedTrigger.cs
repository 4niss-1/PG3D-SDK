namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncBeforeTransformParentChangedTrigger
{

	public AsyncBeforeTransformParentChangedTrigger() { }

	public IAsyncOnBeforeTransformParentChangedHandler GetOnBeforeTransformParentChangedAsyncHandler() { }

	public IAsyncOnBeforeTransformParentChangedHandler GetOnBeforeTransformParentChangedAsyncHandler(CancellationToken cancellationToken) { }

	private void OnBeforeTransformParentChanged() { }

	public UniTask OnBeforeTransformParentChangedAsync() { }

	public UniTask OnBeforeTransformParentChangedAsync(CancellationToken cancellationToken) { }

}
