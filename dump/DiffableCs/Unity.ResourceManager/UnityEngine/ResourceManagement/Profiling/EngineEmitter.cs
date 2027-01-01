namespace UnityEngine.ResourceManagement.Profiling;

public class EngineEmitter : IProfilerEmitter
{

	public bool IsEnabled
	{
		 get { } //Length: 7
	}

	public EngineEmitter() { }

	public void EmitFrameMetaData(Guid id, int tag, Array data) { }

	public bool get_IsEnabled() { }

	public void InitialiseCallbacks(Action<float> d) { }

}
