namespace UnityEngine.Rendering.PostProcessing;

public abstract class PostProcessEffectRenderer
{
	protected bool m_ResetHistory; //Field offset: 0x10

	protected PostProcessEffectRenderer() { }

	public virtual DepthTextureMode GetCameraFlags() { }

	public virtual void Init() { }

	public virtual void Release() { }

	public abstract void Render(PostProcessRenderContext context) { }

	public virtual void ResetHistory() { }

	internal abstract void SetSettings(PostProcessEffectSettings settings) { }

}
