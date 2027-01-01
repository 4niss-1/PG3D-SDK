namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal class MetricsSummaryAggregator
{
	[CompilerGenerated]
	private readonly Lazy<ConcurrentDictionary<string, SpanMetric>> <LazyMeasurements>k__BackingField; //Field offset: 0x10

	private Lazy<ConcurrentDictionary<string, SpanMetric>> LazyMeasurements
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal ConcurrentDictionary<string, SpanMetric> Measurements
	{
		 get { } //Length: 68
	}

	[CompilerGenerated]
	private Lazy<ConcurrentDictionary<string, SpanMetric>> get_LazyMeasurements() { }

	internal ConcurrentDictionary<string, SpanMetric> get_Measurements() { }

}
