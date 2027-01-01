namespace Unity.Services.Core.Telemetry.Internal;

internal class Metrics : IMetrics
{
	[CompilerGenerated]
	private readonly IDictionary<string, string> <PackageTags>k__BackingField; //Field offset: 0x10

	public Metrics() { }

	private void Unity.Services.Core.Telemetry.Internal.IMetrics.SendGaugeMetric(string name, double value, IDictionary<string, string> tags) { }

	private void Unity.Services.Core.Telemetry.Internal.IMetrics.SendHistogramMetric(string name, double time, IDictionary<string, string> tags) { }

	private void Unity.Services.Core.Telemetry.Internal.IMetrics.SendSumMetric(string name, double value, IDictionary<string, string> tags) { }

}
