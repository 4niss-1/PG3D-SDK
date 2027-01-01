namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncDropTrigger : IDropHandler, IEventSystemHandler
{

	public AsyncDropTrigger() { }

	public IAsyncOnDropHandler GetOnDropAsyncHandler() { }

	public IAsyncOnDropHandler GetOnDropAsyncHandler(CancellationToken cancellationToken) { }

	public UniTask<PointerEventData> OnDropAsync() { }

	public UniTask<PointerEventData> OnDropAsync(CancellationToken cancellationToken) { }

	private void UnityEngine.EventSystems.IDropHandler.OnDrop(PointerEventData eventData) { }

}
