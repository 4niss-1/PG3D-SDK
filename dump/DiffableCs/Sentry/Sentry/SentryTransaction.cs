namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class SentryTransaction : ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ISpan, bool> <>9__122_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<ISpan, SentrySpan> <>9__122_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<ISpan, SentrySpan> <>9__122_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<JsonElement, string> <>9__135_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <FromJson>b__135_0(JsonElement j) { }

		[NullableContext(0)]
		internal bool <FromTracerSpans>b__122_0(ISpan s) { }

		[NullableContext(0)]
		internal SentrySpan <FromTracerSpans>b__122_1(ISpan s) { }

		[NullableContext(0)]
		internal SentrySpan <FromTracerSpans>b__122_2(ISpan s) { }

	}

	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, SentryId> <0>__FromJson; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JsonElement, SentryRequest> <1>__FromJson; //Field offset: 0x8
		[Nullable(0)]
		public static Func<JsonElement, SentryContexts> <2>__FromJson; //Field offset: 0x10
		[Nullable(0)]
		public static Func<JsonElement, SentryUser> <3>__FromJson; //Field offset: 0x18
		[Nullable(0)]
		public static Func<JsonElement, SdkVersion> <4>__FromJson; //Field offset: 0x20
		[Nullable(0)]
		public static Func<JsonElement, Breadcrumb> <5>__FromJson; //Field offset: 0x28
		[Nullable(0)]
		public static Func<JsonElement, Measurement> <6>__FromJson; //Field offset: 0x30
		[Nullable(0)]
		public static Func<JsonElement, SentrySpan> <7>__FromJson; //Field offset: 0x38

	}

	[CompilerGenerated]
	private SentryId <EventId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TransactionNameSource <NameSource>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(2)]
	private string <Platform>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[Nullable(2)]
	private string <Release>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(2)]
	private string <Distribution>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private DateTimeOffset <StartTimestamp>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <EndTimestamp>k__BackingField; //Field offset: 0x58
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<string, Measurement> _measurements; //Field offset: 0x70
	[CompilerGenerated]
	private Nullable<double> <SampleRate>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Nullable<SentryLevel> <Level>k__BackingField; //Field offset: 0x88
	[Nullable(2)]
	private SentryRequest _request; //Field offset: 0x90
	private readonly SentryContexts _contexts; //Field offset: 0x98
	[Nullable(2)]
	private SentryUser _user; //Field offset: 0xA0
	[CompilerGenerated]
	[Nullable(2)]
	private string <Environment>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private SdkVersion <Sdk>k__BackingField; //Field offset: 0xB0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<string> _fingerprint; //Field offset: 0xB8
	private List<Breadcrumb> _breadcrumbs; //Field offset: 0xC0
	private Dictionary<string, string> _tags; //Field offset: 0xC8
	private SentrySpan[] _spans; //Field offset: 0xD0
	[Nullable(2)]
	private readonly MetricsSummary _metricsSummary; //Field offset: 0xD8
	[CompilerGenerated]
	[Nullable(2)]
	private DynamicSamplingContext <DynamicSamplingContext>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[Nullable(2)]
	private ITransactionProfiler <TransactionProfiler>k__BackingField; //Field offset: 0xE8

	public IReadOnlyCollection<Breadcrumb> Breadcrumbs
	{
		 get { } //Length: 8
	}

	public SentryContexts Contexts
	{
		 get { } //Length: 8
		 set { } //Length: 33
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<string, object> Data
	{
		 get { } //Length: 42
	}

	[Nullable(2)]
	public string Description
	{
		[NullableContext(2)]
		 get { } //Length: 42
		[NullableContext(2)]
		 set { } //Length: 59
	}

	[Nullable(2)]
	public string Distribution
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	[Nullable(2)]
	internal DynamicSamplingContext DynamicSamplingContext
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
		 get { } //Length: 21
		[CompilerGenerated]
		internal set { } //Length: 18
	}

	[Nullable(2)]
	public string Environment
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	public SentryId EventId
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	[Obsolete("Use Data")]
	public IReadOnlyDictionary<string, object> Extra
	{
		 get { } //Length: 42
	}

	public IReadOnlyList<string> Fingerprint
	{
		 get { } //Length: 72
		 set { } //Length: 19
	}

	public bool IsFinished
	{
		 get { } //Length: 50
	}

	public Nullable<bool> IsSampled
	{
		 get { } //Length: 42
		internal set { } //Length: 215
	}

	public Nullable<SentryLevel> Level
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public IReadOnlyDictionary<string, Measurement> Measurements
	{
		 get { } //Length: 123
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TransactionNameSource NameSource
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public string Operation
	{
		 get { } //Length: 42
		private set { } //Length: 59
	}

	public Nullable<SpanId> ParentSpanId
	{
		 get { } //Length: 54
		private set { } //Length: 51
	}

	[Nullable(2)]
	public string Platform
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	[Nullable(2)]
	public string Release
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	public SentryRequest Request
	{
		 get { } //Length: 115
		 set { } //Length: 19
	}

	public Nullable<double> SampleRate
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public SdkVersion Sdk
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	[Nullable(2)]
	private string Sentry.IEventLike.TransactionName
	{
		[NullableContext(2)]
		 get { } //Length: 5
		[NullableContext(2)]
		 set { } //Length: 91
	}

	public SpanId SpanId
	{
		 get { } //Length: 42
		private set { } //Length: 48
	}

	public IReadOnlyCollection<SentrySpan> Spans
	{
		 get { } //Length: 8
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
		 get { } //Length: 42
		private set { } //Length: 48
	}

	public IReadOnlyDictionary<string, string> Tags
	{
		 get { } //Length: 8
	}

	public SentryId TraceId
	{
		 get { } //Length: 54
		private set { } //Length: 51
	}

	[Nullable(2)]
	internal ITransactionProfiler TransactionProfiler
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 19
	}

	public SentryUser User
	{
		 get { } //Length: 115
		 set { } //Length: 19
	}

	public SentryTransaction(ITransactionTracer tracer) { }

	private SentryTransaction(string name, TransactionNameSource nameSource) { }

	public void AddBreadcrumb(Breadcrumb breadcrumb) { }

	public static SentryTransaction FromJson(JsonElement json) { }

	internal static SentrySpan[] FromTracerSpans(ITransactionTracer tracer) { }

	public IReadOnlyCollection<Breadcrumb> get_Breadcrumbs() { }

	public SentryContexts get_Contexts() { }

	public IReadOnlyDictionary<string, object> get_Data() { }

	[NullableContext(2)]
	public string get_Description() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Distribution() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal DynamicSamplingContext get_DynamicSamplingContext() { }

	[CompilerGenerated]
	public Nullable<DateTimeOffset> get_EndTimestamp() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Environment() { }

	[CompilerGenerated]
	public SentryId get_EventId() { }

	public IReadOnlyDictionary<string, object> get_Extra() { }

	public IReadOnlyList<string> get_Fingerprint() { }

	public bool get_IsFinished() { }

	public Nullable<bool> get_IsSampled() { }

	[CompilerGenerated]
	public Nullable<SentryLevel> get_Level() { }

	public IReadOnlyDictionary<string, Measurement> get_Measurements() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public TransactionNameSource get_NameSource() { }

	public string get_Operation() { }

	public Nullable<SpanId> get_ParentSpanId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Platform() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Release() { }

	public SentryRequest get_Request() { }

	[CompilerGenerated]
	public Nullable<double> get_SampleRate() { }

	[CompilerGenerated]
	public SdkVersion get_Sdk() { }

	public SpanId get_SpanId() { }

	public IReadOnlyCollection<SentrySpan> get_Spans() { }

	[CompilerGenerated]
	public DateTimeOffset get_StartTimestamp() { }

	public Nullable<SpanStatus> get_Status() { }

	public IReadOnlyDictionary<string, string> get_Tags() { }

	public SentryId get_TraceId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal ITransactionProfiler get_TransactionProfiler() { }

	public SentryUser get_User() { }

	public SentryTraceHeader GetTraceHeader() { }

	internal void Redact() { }

	[NullableContext(2)]
	private string Sentry.IEventLike.get_TransactionName() { }

	[NullableContext(2)]
	private void Sentry.IEventLike.set_TransactionName(string value) { }

	public void set_Contexts(SentryContexts value) { }

	[NullableContext(2)]
	public void set_Description(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Distribution(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_DynamicSamplingContext(DynamicSamplingContext value) { }

	[CompilerGenerated]
	internal void set_EndTimestamp(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Environment(string value) { }

	[CompilerGenerated]
	private void set_EventId(SentryId value) { }

	public void set_Fingerprint(IReadOnlyList<string> value) { }

	internal void set_IsSampled(Nullable<bool> value) { }

	[CompilerGenerated]
	public void set_Level(Nullable<SentryLevel> value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	private void set_Operation(string value) { }

	private void set_ParentSpanId(Nullable<SpanId> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Platform(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Release(string value) { }

	public void set_Request(SentryRequest value) { }

	[CompilerGenerated]
	internal void set_SampleRate(Nullable<double> value) { }

	[CompilerGenerated]
	internal void set_Sdk(SdkVersion value) { }

	private void set_SpanId(SpanId value) { }

	[CompilerGenerated]
	private void set_StartTimestamp(DateTimeOffset value) { }

	private void set_Status(Nullable<SpanStatus> value) { }

	private void set_TraceId(SentryId value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_TransactionProfiler(ITransactionProfiler value) { }

	public void set_User(SentryUser value) { }

	public void SetData(string key, object value) { }

	[Obsolete("Use SetData")]
	public void SetExtra(string key, object value) { }

	public void SetTag(string key, string value) { }

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}
