namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncPointerEnterTrigger : IPointerEnterHandler, IEventSystemHandler
{

	public AsyncPointerEnterTrigger() { }

	public IAsyncOnPointerEnterHandler GetOnPointerEnterAsyncHandler() { }

	public IAsyncOnPointerEnterHandler GetOnPointerEnterAsyncHandler(CancellationToken cancellationToken) { }

	public UniTask<PointerEventData> OnPointerEnterAsync() { }

	public UniTask<PointerEventData> OnPointerEnterAsync(CancellationToken cancellationToken) { }

	private void UnityEngine.EventSystems.IPointerEnterHandler.OnPointerEnter(PointerEventData eventData) { }

}
