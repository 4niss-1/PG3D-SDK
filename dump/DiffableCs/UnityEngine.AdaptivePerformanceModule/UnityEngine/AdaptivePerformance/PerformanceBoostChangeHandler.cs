namespace UnityEngine.AdaptivePerformance;

public delegate PerformanceBoostChangeHandler
{

	public PerformanceBoostChangeHandler(object object, nint method) { }

	public virtual void Invoke(PerformanceBoostChangeEventArgs boostEventArgs) { }

}
