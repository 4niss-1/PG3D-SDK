namespace UnityEngine.AdaptivePerformance;

public delegate PerformanceModeEventHandler
{

	public PerformanceModeEventHandler(object object, nint method) { }

	public virtual void Invoke(PerformanceMode performanceMode) { }

}
