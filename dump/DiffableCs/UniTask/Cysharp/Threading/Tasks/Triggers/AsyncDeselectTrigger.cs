namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncDeselectTrigger : IDeselectHandler, IEventSystemHandler
{

	public AsyncDeselectTrigger() { }

	public IAsyncOnDeselectHandler GetOnDeselectAsyncHandler() { }

	public IAsyncOnDeselectHandler GetOnDeselectAsyncHandler(CancellationToken cancellationToken) { }

	public UniTask<BaseEventData> OnDeselectAsync() { }

	public UniTask<BaseEventData> OnDeselectAsync(CancellationToken cancellationToken) { }

	private void UnityEngine.EventSystems.IDeselectHandler.OnDeselect(BaseEventData eventData) { }

}
