namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
[TupleElementNames(new IL2CPP_TYPE_STRING[] {"source", "destination"})]
public sealed class AsyncRenderImageTrigger
{

	public AsyncRenderImageTrigger() { }

	public IAsyncOnRenderImageHandler GetOnRenderImageAsyncHandler() { }

	public IAsyncOnRenderImageHandler GetOnRenderImageAsyncHandler(CancellationToken cancellationToken) { }

	private void OnRenderImage(RenderTexture source, RenderTexture destination) { }

	public UniTask<ValueTuple<RenderTexture, RenderTexture>> OnRenderImageAsync() { }

	public UniTask<ValueTuple<RenderTexture, RenderTexture>> OnRenderImageAsync(CancellationToken cancellationToken) { }

}
