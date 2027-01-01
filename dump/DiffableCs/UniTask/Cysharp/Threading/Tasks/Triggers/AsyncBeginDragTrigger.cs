namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncBeginDragTrigger : IBeginDragHandler, IEventSystemHandler
{

	public AsyncBeginDragTrigger() { }

	public IAsyncOnBeginDragHandler GetOnBeginDragAsyncHandler() { }

	public IAsyncOnBeginDragHandler GetOnBeginDragAsyncHandler(CancellationToken cancellationToken) { }

	public UniTask<PointerEventData> OnBeginDragAsync() { }

	public UniTask<PointerEventData> OnBeginDragAsync(CancellationToken cancellationToken) { }

	private void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(PointerEventData eventData) { }

}
