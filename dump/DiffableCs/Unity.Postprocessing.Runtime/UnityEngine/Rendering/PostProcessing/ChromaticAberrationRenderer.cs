namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
internal sealed class ChromaticAberrationRenderer
{
	private Texture2D m_InternalSpectralLut; //Field offset: 0x20

	public ChromaticAberrationRenderer() { }

	public override void Release() { }

	public override void Render(PostProcessRenderContext context) { }

}
