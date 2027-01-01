namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public sealed class SpanTracer : IBaseTracer, ISpan, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, IDisposable
{
	private readonly IHub _hub; //Field offset: 0x10
	private readonly SentryStopwatch _stopwatch; //Field offset: 0x18
	[Nullable(2)]
	private string _origin; //Field offset: 0x30
	private readonly Instrumenter _instrumenter; //Field offset: 0x38
	[CompilerGenerated]
	private readonly TransactionTracer <Transaction>k__BackingField; //Field offset: 0x40
	private readonly Lazy<MetricsSummaryAggregator> _metricsSummary; //Field offset: 0x48
	[CompilerGenerated]
	private SpanId <SpanId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Nullable<SpanId> <ParentSpanId>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly SentryId <TraceId>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private DateTimeOffset <StartTimestamp>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <EndTimestamp>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<string, Measurement> <InternalMeasurements>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private string <Operation>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[Nullable(2)]
	private string <Description>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private Nullable<SpanStatus> <Status>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private bool <IsSentryRequest>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private Nullable<bool> <IsSampled>k__BackingField; //Field offset: 0xC1
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private ConcurrentDictionary<string, string> <InternalTags>k__BackingField; //Field offset: 0xC8
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private readonly ConcurrentDictionary<string, object> _data; //Field offset: 0xD0
	[CompilerGenerated]
	[Nullable(2)]
	private Func<bool> <IsFiltered>k__BackingField; //Field offset: 0xD8

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<string, object> Data
	{
		 get { } //Length: 8
	}

	[Nullable(2)]
	public string Description
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	public Nullable<DateTimeOffset> EndTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 27
		[CompilerGenerated]
		internal set { } //Length: 24
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<string, object> Extra
	{
		 get { } //Length: 8
	}

	internal bool HasMetrics
	{
		 get { } //Length: 68
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	internal Dictionary<string, Measurement> InternalMeasurements
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	internal ConcurrentDictionary<string, string> InternalTags
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	[Nullable(2)]
	internal Func<bool> IsFiltered
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public bool IsFinished
	{
		 get { } //Length: 53
	}

	public Nullable<bool> IsSampled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal bool IsSentryRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<string, Measurement> Measurements
	{
		 get { } //Length: 132
	}

	internal MetricsSummaryAggregator MetricsSummary
	{
		 get { } //Length: 68
	}

	public string Operation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	[Nullable(2)]
	internal string Origin
	{
		[NullableContext(2)]
		 set { } //Length: 177
	}

	public Nullable<SpanId> ParentSpanId
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	private bool Sentry.IBaseTracer.IsOtelInstrumenter
	{
		 get { } //Length: 8
	}

	public SpanId SpanId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 5
	}

	public DateTimeOffset StartTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public Nullable<SpanStatus> Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IReadOnlyDictionary<string, string> Tags
	{
		 get { } //Length: 132
	}

	public SentryId TraceId
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	internal TransactionTracer Transaction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal SpanTracer(IHub hub, TransactionTracer transaction, SpanId spanId, Nullable<SpanId> parentSpanId, SentryId traceId, string operation, Instrumenter instrumenter = 0) { }

	public void Dispose() { }

	public void Finish(SpanStatus status) { }

	public void Finish() { }

	public IReadOnlyDictionary<string, object> get_Data() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Description() { }

	[CompilerGenerated]
	public Nullable<DateTimeOffset> get_EndTimestamp() { }

	public IReadOnlyDictionary<string, object> get_Extra() { }

	internal bool get_HasMetrics() { }

	[CompilerGenerated]
	internal Dictionary<string, Measurement> get_InternalMeasurements() { }

	[CompilerGenerated]
	internal ConcurrentDictionary<string, string> get_InternalTags() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal Func<bool> get_IsFiltered() { }

	public bool get_IsFinished() { }

	[CompilerGenerated]
	public Nullable<bool> get_IsSampled() { }

	[CompilerGenerated]
	internal bool get_IsSentryRequest() { }

	public IReadOnlyDictionary<string, Measurement> get_Measurements() { }

	internal MetricsSummaryAggregator get_MetricsSummary() { }

	[CompilerGenerated]
	public string get_Operation() { }

	[CompilerGenerated]
	public Nullable<SpanId> get_ParentSpanId() { }

	[CompilerGenerated]
	public SpanId get_SpanId() { }

	[CompilerGenerated]
	public DateTimeOffset get_StartTimestamp() { }

	[CompilerGenerated]
	public Nullable<SpanStatus> get_Status() { }

	public IReadOnlyDictionary<string, string> get_Tags() { }

	[CompilerGenerated]
	public SentryId get_TraceId() { }

	[CompilerGenerated]
	internal TransactionTracer get_Transaction() { }

	public SentryTraceHeader GetTraceHeader() { }

	private bool Sentry.IBaseTracer.get_IsOtelInstrumenter() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Description(string value) { }

	[CompilerGenerated]
	internal void set_EndTimestamp(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	private void set_InternalMeasurements(Dictionary<string, Measurement> value) { }

	[CompilerGenerated]
	private void set_InternalTags(ConcurrentDictionary<string, string> value) { }

	[CompilerGenerated]
	internal void set_IsSampled(Nullable<bool> value) { }

	[CompilerGenerated]
	public void set_Operation(string value) { }

	[NullableContext(2)]
	internal void set_Origin(string value) { }

	[CompilerGenerated]
	internal void set_ParentSpanId(Nullable<SpanId> value) { }

	[CompilerGenerated]
	internal void set_SpanId(SpanId value) { }

	[CompilerGenerated]
	internal void set_StartTimestamp(DateTimeOffset value) { }

	[CompilerGenerated]
	public void set_Status(Nullable<SpanStatus> value) { }

	public void SetData(string key, object value) { }

	public void SetExtra(string key, object value) { }

	public void SetTag(string key, string value) { }

	public ISpan StartChild(string operation) { }

}
