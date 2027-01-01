namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
internal sealed class GrainRenderer
{
	private const int k_SampleCount; //Field offset: 0x0
	private RenderTexture m_GrainLookupRT; //Field offset: 0x20
	private int m_SampleIndex; //Field offset: 0x28

	public GrainRenderer() { }

	private RenderTextureFormat GetLookupFormat() { }

	public override void Release() { }

	public override void Render(PostProcessRenderContext context) { }

}
