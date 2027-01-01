namespace Cysharp.Threading.Tasks.Triggers;

public interface IAsyncOnAudioFilterReadHandler
{

	public UniTask<ValueTuple<float[], int>> OnAudioFilterReadAsync() { }

}
