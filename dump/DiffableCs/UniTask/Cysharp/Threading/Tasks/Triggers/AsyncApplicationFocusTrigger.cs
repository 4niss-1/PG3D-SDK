namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncApplicationFocusTrigger
{

	public AsyncApplicationFocusTrigger() { }

	public IAsyncOnApplicationFocusHandler GetOnApplicationFocusAsyncHandler() { }

	public IAsyncOnApplicationFocusHandler GetOnApplicationFocusAsyncHandler(CancellationToken cancellationToken) { }

	private void OnApplicationFocus(bool hasFocus) { }

	public UniTask<bool> OnApplicationFocusAsync() { }

	public UniTask<bool> OnApplicationFocusAsync(CancellationToken cancellationToken) { }

}
