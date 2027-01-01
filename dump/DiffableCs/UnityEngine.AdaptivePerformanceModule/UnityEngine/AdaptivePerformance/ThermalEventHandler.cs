namespace UnityEngine.AdaptivePerformance;

public delegate ThermalEventHandler
{

	public ThermalEventHandler(object object, nint method) { }

	public virtual void Invoke(ThermalMetrics thermalMetrics) { }

}
