namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class SentrySpan : ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ISentryJsonSerializable
{
	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, SpanId> <0>__FromJson; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JsonElement, SentryId> <1>__FromJson; //Field offset: 0x8
		[Nullable(0)]
		public static Func<JsonElement, Measurement> <2>__FromJson; //Field offset: 0x10

	}

	[CompilerGenerated]
	private SpanId <SpanId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<SpanId> <ParentSpanId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private SentryId <TraceId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private DateTimeOffset <StartTimestamp>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <EndTimestamp>k__BackingField; //Field offset: 0x48
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<string, Measurement> _measurements; //Field offset: 0x60
	[CompilerGenerated]
	private string <Operation>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Nullable(2)]
	private string <Description>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private Nullable<SpanStatus> <Status>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Nullable<bool> <IsSampled>k__BackingField; //Field offset: 0x80
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<string, string> _tags; //Field offset: 0x88
	[Nullable(2)]
	private readonly MetricsSummary _metricsSummary; //Field offset: 0x90
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	private Dictionary<string, object> _data; //Field offset: 0x98

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<string, object> Data
	{
		 get { } //Length: 132
	}

	[Nullable(2)]
	public string Description
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	public Nullable<DateTimeOffset> EndTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 21
		[CompilerGenerated]
		private set { } //Length: 18
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	[Obsolete("Use Data")]
	public IReadOnlyDictionary<string, object> Extra
	{
		 get { } //Length: 132
	}

	public bool IsFinished
	{
		 get { } //Length: 50
	}

	public Nullable<bool> IsSampled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public IReadOnlyDictionary<string, Measurement> Measurements
	{
		 get { } //Length: 123
	}

	public string Operation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<SpanId> ParentSpanId
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public SpanId SpanId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public DateTimeOffset StartTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Nullable<SpanStatus> Status
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public IReadOnlyDictionary<string, string> Tags
	{
		 get { } //Length: 132
	}

	public SentryId TraceId
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public SentrySpan(ISpan tracer) { }

	public SentrySpan(Nullable<SpanId> parentSpanId, string operation) { }

	public static SentrySpan FromJson(JsonElement json) { }

	public IReadOnlyDictionary<string, object> get_Data() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Description() { }

	[CompilerGenerated]
	public Nullable<DateTimeOffset> get_EndTimestamp() { }

	public IReadOnlyDictionary<string, object> get_Extra() { }

	public bool get_IsFinished() { }

	[CompilerGenerated]
	public Nullable<bool> get_IsSampled() { }

	public IReadOnlyDictionary<string, Measurement> get_Measurements() { }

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

	public SentryTraceHeader GetTraceHeader() { }

	internal void Redact() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Description(string value) { }

	[CompilerGenerated]
	private void set_EndTimestamp(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	internal void set_IsSampled(Nullable<bool> value) { }

	[CompilerGenerated]
	public void set_Operation(string value) { }

	[CompilerGenerated]
	private void set_ParentSpanId(Nullable<SpanId> value) { }

	[CompilerGenerated]
	private void set_SpanId(SpanId value) { }

	[CompilerGenerated]
	private void set_StartTimestamp(DateTimeOffset value) { }

	[CompilerGenerated]
	public void set_Status(Nullable<SpanStatus> value) { }

	[CompilerGenerated]
	private void set_TraceId(SentryId value) { }

	public void SetData(string key, object value) { }

	[Obsolete("Use SetData")]
	public void SetExtra(string key, object value) { }

	public void SetTag(string key, string value) { }

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}
