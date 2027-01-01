namespace UnityEngine.AdaptivePerformance;

public delegate LifecycleEventHandler
{

	public LifecycleEventHandler(object object, nint method) { }

	public virtual void Invoke(IAdaptivePerformance instance, LifecycleChangeType changeType) { }

}
