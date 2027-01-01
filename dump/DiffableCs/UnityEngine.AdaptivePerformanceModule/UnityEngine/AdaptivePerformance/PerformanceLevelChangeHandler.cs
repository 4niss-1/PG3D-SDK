namespace UnityEngine.AdaptivePerformance;

public delegate PerformanceLevelChangeHandler
{

	public PerformanceLevelChangeHandler(object object, nint method) { }

	public virtual void Invoke(PerformanceLevelChangeEventArgs levelChangeEventArgs) { }

}
