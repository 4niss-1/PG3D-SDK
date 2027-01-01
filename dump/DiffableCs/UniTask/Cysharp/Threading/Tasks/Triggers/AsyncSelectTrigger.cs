namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncSelectTrigger : ISelectHandler, IEventSystemHandler
{

	public AsyncSelectTrigger() { }

	public IAsyncOnSelectHandler GetOnSelectAsyncHandler() { }

	public IAsyncOnSelectHandler GetOnSelectAsyncHandler(CancellationToken cancellationToken) { }

	public UniTask<BaseEventData> OnSelectAsync() { }

	public UniTask<BaseEventData> OnSelectAsync(CancellationToken cancellationToken) { }

	private void UnityEngine.EventSystems.ISelectHandler.OnSelect(BaseEventData eventData) { }

}
