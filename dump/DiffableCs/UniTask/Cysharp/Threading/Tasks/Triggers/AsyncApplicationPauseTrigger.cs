namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncApplicationPauseTrigger
{

	public AsyncApplicationPauseTrigger() { }

	public IAsyncOnApplicationPauseHandler GetOnApplicationPauseAsyncHandler() { }

	public IAsyncOnApplicationPauseHandler GetOnApplicationPauseAsyncHandler(CancellationToken cancellationToken) { }

	private void OnApplicationPause(bool pauseStatus) { }

	public UniTask<bool> OnApplicationPauseAsync() { }

	public UniTask<bool> OnApplicationPauseAsync(CancellationToken cancellationToken) { }

}
