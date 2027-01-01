namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
internal sealed class AmbientOcclusionRenderer
{
	private IAmbientOcclusionMethod[] m_Methods; //Field offset: 0x20

	public AmbientOcclusionRenderer() { }

	public IAmbientOcclusionMethod Get() { }

	public override DepthTextureMode GetCameraFlags() { }

	public MultiScaleVO GetMultiScaleVO() { }

	public ScalableAO GetScalableAO() { }

	public override void Init() { }

	public bool IsAmbientOnly(PostProcessRenderContext context) { }

	public override void Release() { }

	public override void Render(PostProcessRenderContext context) { }

}
