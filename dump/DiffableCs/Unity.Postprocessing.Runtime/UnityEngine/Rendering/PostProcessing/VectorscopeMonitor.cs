namespace UnityEngine.Rendering.PostProcessing;

public sealed class VectorscopeMonitor : Monitor
{
	private const int k_ThreadGroupSizeX; //Field offset: 0x0
	private const int k_ThreadGroupSizeY; //Field offset: 0x0
	public int size; //Field offset: 0x20
	public float exposure; //Field offset: 0x24
	private ComputeBuffer m_Data; //Field offset: 0x28

	public VectorscopeMonitor() { }

	internal override bool NeedsHalfRes() { }

	internal override void OnDisable() { }

	internal override void Render(PostProcessRenderContext context) { }

	internal override bool ShaderResourcesAvailable(PostProcessRenderContext context) { }

}
