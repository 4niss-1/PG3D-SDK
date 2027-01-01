namespace UnityEngine.AdaptivePerformance;

public delegate PerformanceBottleneckChangeHandler
{

	public PerformanceBottleneckChangeHandler(object object, nint method) { }

	public virtual void Invoke(PerformanceBottleneckChangeEventArgs bottleneckEventArgs) { }

}
