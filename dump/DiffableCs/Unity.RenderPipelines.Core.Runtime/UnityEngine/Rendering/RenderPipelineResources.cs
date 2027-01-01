namespace UnityEngine.Rendering;

public abstract class RenderPipelineResources : ScriptableObject
{

	protected virtual string packagePath
	{
		 get { } //Length: 3
	}

	internal string packagePath_Internal
	{
		 get { } //Length: 20
	}

	protected RenderPipelineResources() { }

	protected virtual string get_packagePath() { }

	internal string get_packagePath_Internal() { }

}
