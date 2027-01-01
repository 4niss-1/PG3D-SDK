namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncJointBreakTrigger
{

	public AsyncJointBreakTrigger() { }

	public IAsyncOnJointBreakHandler GetOnJointBreakAsyncHandler() { }

	public IAsyncOnJointBreakHandler GetOnJointBreakAsyncHandler(CancellationToken cancellationToken) { }

	private void OnJointBreak(float breakForce) { }

	public UniTask<float> OnJointBreakAsync() { }

	public UniTask<float> OnJointBreakAsync(CancellationToken cancellationToken) { }

}
