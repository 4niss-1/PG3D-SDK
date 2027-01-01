namespace UnityEngine.Purchasing.Telemetry;

internal class TelemetryMetricsService : ITelemetryMetricsService
{
	private readonly ITelemetryMetricsInstanceWrapper m_TelemetryMetricsInstanceWrapper; //Field offset: 0x10

	public TelemetryMetricsService(ITelemetryMetricsInstanceWrapper telemetryMetricsInstanceWrapper) { }

	public ITelemetryMetricEvent CreateAndStartMetricEvent(TelemetryMetricDefinition metricDefinition) { }

	public void ExecuteTimedAction(Action timedAction, TelemetryMetricDefinition metricDefinition) { }

}
