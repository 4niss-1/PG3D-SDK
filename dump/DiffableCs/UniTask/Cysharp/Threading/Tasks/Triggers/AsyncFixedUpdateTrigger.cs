namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncFixedUpdateTrigger
{

	public AsyncFixedUpdateTrigger() { }

	private void FixedUpdate() { }

	public UniTask FixedUpdateAsync() { }

	public UniTask FixedUpdateAsync(CancellationToken cancellationToken) { }

	public IAsyncFixedUpdateHandler GetFixedUpdateAsyncHandler() { }

	public IAsyncFixedUpdateHandler GetFixedUpdateAsyncHandler(CancellationToken cancellationToken) { }

}
