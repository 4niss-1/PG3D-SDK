namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncPointerDownTrigger : IPointerDownHandler, IEventSystemHandler
{

	public AsyncPointerDownTrigger() { }

	public IAsyncOnPointerDownHandler GetOnPointerDownAsyncHandler() { }

	public IAsyncOnPointerDownHandler GetOnPointerDownAsyncHandler(CancellationToken cancellationToken) { }

	public UniTask<PointerEventData> OnPointerDownAsync() { }

	public UniTask<PointerEventData> OnPointerDownAsync(CancellationToken cancellationToken) { }

	private void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(PointerEventData eventData) { }

}
