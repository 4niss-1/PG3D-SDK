namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncPointerExitTrigger : IPointerExitHandler, IEventSystemHandler
{

	public AsyncPointerExitTrigger() { }

	public IAsyncOnPointerExitHandler GetOnPointerExitAsyncHandler() { }

	public IAsyncOnPointerExitHandler GetOnPointerExitAsyncHandler(CancellationToken cancellationToken) { }

	public UniTask<PointerEventData> OnPointerExitAsync() { }

	public UniTask<PointerEventData> OnPointerExitAsync(CancellationToken cancellationToken) { }

	private void UnityEngine.EventSystems.IPointerExitHandler.OnPointerExit(PointerEventData eventData) { }

}
