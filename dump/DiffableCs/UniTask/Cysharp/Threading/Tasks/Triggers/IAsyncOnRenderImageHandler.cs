namespace Cysharp.Threading.Tasks.Triggers;

public interface IAsyncOnRenderImageHandler
{

	public UniTask<ValueTuple<RenderTexture, RenderTexture>> OnRenderImageAsync() { }

}
