namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncDragTrigger : IDragHandler, IEventSystemHandler
{

	public AsyncDragTrigger() { }

	public IAsyncOnDragHandler GetOnDragAsyncHandler() { }

	public IAsyncOnDragHandler GetOnDragAsyncHandler(CancellationToken cancellationToken) { }

	public UniTask<PointerEventData> OnDragAsync() { }

	public UniTask<PointerEventData> OnDragAsync(CancellationToken cancellationToken) { }

	private void UnityEngine.EventSystems.IDragHandler.OnDrag(PointerEventData eventData) { }

}
