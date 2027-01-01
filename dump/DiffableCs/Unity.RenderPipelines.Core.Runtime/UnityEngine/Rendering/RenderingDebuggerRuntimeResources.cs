namespace UnityEngine.Rendering;

[CategoryInfo(Name = "R : Rendering Debugger Resources", Order = 100)]
[ElementInfo(Order = 0)]
[HideInInspector]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
internal class RenderingDebuggerRuntimeResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
{
	private enum Version
	{
		Initial = 0,
		Count = 1,
		Last = 0,
	}

	[HideInInspector]
	[SerializeField]
	private Version m_version; //Field offset: 0x10

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.version
	{
		 get { } //Length: 4
	}

	public RenderingDebuggerRuntimeResources() { }

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_version() { }

}
