namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncUpdateSelectedTrigger : IUpdateSelectedHandler, IEventSystemHandler
{

	public AsyncUpdateSelectedTrigger() { }

	public IAsyncOnUpdateSelectedHandler GetOnUpdateSelectedAsyncHandler() { }

	public IAsyncOnUpdateSelectedHandler GetOnUpdateSelectedAsyncHandler(CancellationToken cancellationToken) { }

	public UniTask<BaseEventData> OnUpdateSelectedAsync() { }

	public UniTask<BaseEventData> OnUpdateSelectedAsync(CancellationToken cancellationToken) { }

	private void UnityEngine.EventSystems.IUpdateSelectedHandler.OnUpdateSelected(BaseEventData eventData) { }

}
