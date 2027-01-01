namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public sealed class TransactionTracer : IBaseTracer, ITransactionTracer, ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Action<Scope, TransactionTracer> <>9__151_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal void <Finish>b__151_0(Scope scope, TransactionTracer transactionTracer) { }

	}

	[Nullable(0)]
	private class LastActiveSpanTracker
	{
		private readonly object _lock; //Field offset: 0x10
		private readonly Lazy<Stack<ISpan>> _trackedSpans; //Field offset: 0x18

		private Stack<ISpan> TrackedSpans
		{
			 get { } //Length: 68
		}

		public LastActiveSpanTracker() { }

		public void Clear() { }

		private Stack<ISpan> get_TrackedSpans() { }

		[NullableContext(2)]
		public ISpan PeekActive() { }

		public void Push(ISpan span) { }

	}

	private readonly IHub _hub; //Field offset: 0x10
	[Nullable(2)]
	private readonly SentryOptions _options; //Field offset: 0x18
	[Nullable(2)]
	private readonly Timer _idleTimer; //Field offset: 0x20
	private readonly SentryStopwatch _stopwatch; //Field offset: 0x28
	private InterlockedBoolean _hasFinished; //Field offset: 0x40
	private InterlockedBoolean _cancelIdleTimeout; //Field offset: 0x44
	private readonly Instrumenter _instrumenter; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Nullable<SpanId> <ParentSpanId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private TransactionNameSource <NameSource>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Nullable(2)]
	private string <Platform>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[Nullable(2)]
	private string <Release>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[Nullable(2)]
	private string <Distribution>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private DateTimeOffset <StartTimestamp>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <EndTimestamp>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[Nullable(2)]
	private string <Description>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private Nullable<double> <SampleRate>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private Nullable<double> <SampleRand>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private Nullable<SentryLevel> <Level>k__BackingField; //Field offset: 0xD8
	[Nullable(2)]
	private SentryRequest _request; //Field offset: 0xE0
	private readonly SentryContexts _contexts; //Field offset: 0xE8
	[Nullable(2)]
	private SentryUser _user; //Field offset: 0xF0
	[CompilerGenerated]
	[Nullable(2)]
	private string <Environment>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private SdkVersion <Sdk>k__BackingField; //Field offset: 0x100
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<string> _fingerprint; //Field offset: 0x108
	private readonly ConcurrentBagLite<Breadcrumb> _breadcrumbs; //Field offset: 0x110
	private readonly ConcurrentDictionary<string, string> _tags; //Field offset: 0x118
	private readonly ConcurrentBagLite<ISpan> _spans; //Field offset: 0x120
	private readonly ConcurrentDictionary<string, Measurement> _measurements; //Field offset: 0x128
	private readonly Lazy<MetricsSummaryAggregator> _metricsSummary; //Field offset: 0x130
	[CompilerGenerated]
	[Nullable(2)]
	private DynamicSamplingContext <DynamicSamplingContext>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[Nullable(2)]
	private ITransactionProfiler <TransactionProfiler>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private bool <IsSentryRequest>k__BackingField; //Field offset: 0x148
	private readonly LastActiveSpanTracker _activeSpanTracker; //Field offset: 0x150

	public IReadOnlyCollection<Breadcrumb> Breadcrumbs
	{
		 get { } //Length: 8
	}

	public SentryContexts Contexts
	{
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IReadOnlyDictionary<string, object> Data
	{
		 get { } //Length: 42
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

	[Nullable(2)]
	public string Distribution
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 16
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
		 get { } //Length: 27
		[CompilerGenerated]
		internal set { } //Length: 24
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

	internal bool HasMetrics
	{
		 get { } //Length: 71
	}

	public bool IsFinished
	{
		 get { } //Length: 53
	}

	public Nullable<bool> IsSampled
	{
		 get { } //Length: 68
	}

	internal bool IsSentryRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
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
		 get { } //Length: 8
	}

	internal MetricsSummaryAggregator MetricsSummary
	{
		 get { } //Length: 71
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TransactionNameSource NameSource
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Operation
	{
		 get { } //Length: 42
		 set { } //Length: 59
	}

	[Nullable(2)]
	internal string Origin
	{
		[NullableContext(2)]
		 set { } //Length: 57
	}

	public Nullable<SpanId> ParentSpanId
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	[Nullable(2)]
	public string Platform
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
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
	}

	internal Nullable<double> SampleRand
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Nullable<double> SampleRate
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		internal set { } //Length: 11
	}

	public SdkVersion Sdk
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private bool Sentry.IBaseTracer.IsOtelInstrumenter
	{
		 get { } //Length: 8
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

	public IReadOnlyCollection<ISpan> Spans
	{
		 get { } //Length: 8
	}

	public DateTimeOffset StartTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		internal set { } //Length: 11
	}

	public Nullable<SpanStatus> Status
	{
		 get { } //Length: 42
		 set { } //Length: 48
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
	}

	internal TransactionTracer(IHub hub, ITransactionContext context, Nullable<TimeSpan> idleTimeout = null) { }

	public TransactionTracer(IHub hub, ITransactionContext context) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private void <.ctor>b__138_0(object state) { }

	public void AddBreadcrumb(Breadcrumb breadcrumb) { }

	private void AddChildSpan(SpanTracer span) { }

	public void Dispose() { }

	public void Finish(SpanStatus status) { }

	public void Finish() { }

	public IReadOnlyCollection<Breadcrumb> get_Breadcrumbs() { }

	public SentryContexts get_Contexts() { }

	public IReadOnlyDictionary<string, object> get_Data() { }

	[CompilerGenerated]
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

	public IReadOnlyDictionary<string, object> get_Extra() { }

	public IReadOnlyList<string> get_Fingerprint() { }

	internal bool get_HasMetrics() { }

	public bool get_IsFinished() { }

	public Nullable<bool> get_IsSampled() { }

	[CompilerGenerated]
	internal bool get_IsSentryRequest() { }

	[CompilerGenerated]
	public Nullable<SentryLevel> get_Level() { }

	public IReadOnlyDictionary<string, Measurement> get_Measurements() { }

	internal MetricsSummaryAggregator get_MetricsSummary() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public TransactionNameSource get_NameSource() { }

	public string get_Operation() { }

	[CompilerGenerated]
	public Nullable<SpanId> get_ParentSpanId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Platform() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Release() { }

	public SentryRequest get_Request() { }

	[CompilerGenerated]
	internal Nullable<double> get_SampleRand() { }

	[CompilerGenerated]
	public Nullable<double> get_SampleRate() { }

	[CompilerGenerated]
	public SdkVersion get_Sdk() { }

	public SpanId get_SpanId() { }

	public IReadOnlyCollection<ISpan> get_Spans() { }

	[CompilerGenerated]
	public DateTimeOffset get_StartTimestamp() { }

	public Nullable<SpanStatus> get_Status() { }

	public IReadOnlyDictionary<string, string> get_Tags() { }

	public SentryId get_TraceId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal ITransactionProfiler get_TransactionProfiler() { }

	public SentryUser get_User() { }

	[NullableContext(2)]
	public ISpan GetLastActiveSpan() { }

	public SentryTraceHeader GetTraceHeader() { }

	private void ReleaseSpans() { }

	private bool Sentry.IBaseTracer.get_IsOtelInstrumenter() { }

	[NullableContext(2)]
	private string Sentry.IEventLike.get_TransactionName() { }

	[NullableContext(2)]
	private void Sentry.IEventLike.set_TransactionName(string value) { }

	[CompilerGenerated]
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

	public void set_Fingerprint(IReadOnlyList<string> value) { }

	[CompilerGenerated]
	public void set_Level(Nullable<SentryLevel> value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_NameSource(TransactionNameSource value) { }

	public void set_Operation(string value) { }

	[NullableContext(2)]
	internal void set_Origin(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Release(string value) { }

	[CompilerGenerated]
	internal void set_SampleRand(Nullable<double> value) { }

	[CompilerGenerated]
	internal void set_SampleRate(Nullable<double> value) { }

	private void set_SpanId(SpanId value) { }

	[CompilerGenerated]
	internal void set_StartTimestamp(DateTimeOffset value) { }

	public void set_Status(Nullable<SpanStatus> value) { }

	private void set_TraceId(SentryId value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_TransactionProfiler(ITransactionProfiler value) { }

	[Obsolete("Use SetData")]
	public void SetExtra(string key, object value) { }

	public void SetTag(string key, string value) { }

	public ISpan StartChild(string operation) { }

	internal ISpan StartChild(Nullable<SpanId> spanId, SpanId parentSpanId, string operation, Instrumenter instrumenter = 0) { }

}
