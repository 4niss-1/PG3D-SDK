namespace UnityEngine.Rendering.PostProcessing;

public sealed class LightMeterMonitor : Monitor
{
	public int width; //Field offset: 0x20
	public int height; //Field offset: 0x24
	public bool showCurves; //Field offset: 0x28

	public LightMeterMonitor() { }

	internal override void Render(PostProcessRenderContext context) { }

	internal override bool ShaderResourcesAvailable(PostProcessRenderContext context) { }

}
