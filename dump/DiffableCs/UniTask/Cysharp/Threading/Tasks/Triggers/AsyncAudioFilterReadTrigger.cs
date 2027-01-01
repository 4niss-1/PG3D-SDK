namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
[TupleElementNames(new IL2CPP_TYPE_STRING[] {"data", "channels"})]
public sealed class AsyncAudioFilterReadTrigger
{

	public AsyncAudioFilterReadTrigger() { }

	public IAsyncOnAudioFilterReadHandler GetOnAudioFilterReadAsyncHandler() { }

	public IAsyncOnAudioFilterReadHandler GetOnAudioFilterReadAsyncHandler(CancellationToken cancellationToken) { }

	private void OnAudioFilterRead(float[] data, int channels) { }

	public UniTask<ValueTuple<float[], int>> OnAudioFilterReadAsync() { }

	public UniTask<ValueTuple<float[], int>> OnAudioFilterReadAsync(CancellationToken cancellationToken) { }

}
