namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class Hub : IHub, ISentryClient, ISentryScopeManager, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Action<Scope, SentryPropagationContext> <>9__46_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal void <ContinueTrace>b__46_0(Scope scope, SentryPropagationContext propagationContext) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		[Nullable(0)]
		public ISpan span; //Field offset: 0x10

		public <>c__DisplayClass40_0() { }

		internal ISpan <BindException>b__0(Exception _) { }

	}

	[CompilerGenerated]
	private struct <ConfigureScopeAsync>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Hub <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public Func<Scope, Task> configureScope; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ConfigureScopeAsync>d__31`1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public Hub <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0, 1})]
		public Func<Scope, TArg, Task> configureScope; //Field offset: 0x0
		[Nullable(0)]
		public TArg arg; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x0

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FlushAsync>d__72 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Hub <>4__this; //Field offset: 0x20
		public TimeSpan timeout; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly object _sessionPauseLock; //Field offset: 0x10
	private readonly ISystemClock _clock; //Field offset: 0x18
	private readonly ISessionManager _sessionManager; //Field offset: 0x20
	private readonly SentryOptions _options; //Field offset: 0x28
	private readonly ISampleRandHelper _sampleRandHelper; //Field offset: 0x30
	private readonly RandomValuesFactory _randomValuesFactory; //Field offset: 0x38
	private readonly IReplaySession _replaySession; //Field offset: 0x40
	private readonly List<IDisposable> _integrationsToCleanup; //Field offset: 0x48
	[Nullable(2)]
	private readonly BackpressureMonitor _backpressureMonitor; //Field offset: 0x50
	private InterlockedBoolean _isPersistedSessionRecovered; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ConditionalWeakTable<Exception, ISpan> <ExceptionToSpanMap>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IInternalScopeManager <ScopeManager>k__BackingField; //Field offset: 0x68
	private InterlockedBoolean _isEnabled; //Field offset: 0x70
	[CompilerGenerated]
	private readonly SentryStructuredLogger <Logger>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly SentryMetricEmitter <Metrics>k__BackingField; //Field offset: 0x80

	private ISentryClient CurrentClient
	{
		 get { } //Length: 189
	}

	private Scope CurrentScope
	{
		 get { } //Length: 188
	}

	internal ConditionalWeakTable<Exception, ISpan> ExceptionToSpanMap
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsEnabled
	{
		 get { } //Length: 25
	}

	public SentryStructuredLogger Logger
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SentryMetricEmitter Metrics
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal SentryOptions Options
	{
		 get { } //Length: 5
	}

	internal IInternalScopeManager ScopeManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[NullableContext(2)]
	internal Hub(SentryOptions options, ISentryClient client = null, ISessionManager sessionManager = null, ISystemClock clock = null, IInternalScopeManager scopeManager = null, RandomValuesFactory randomValuesFactory = null, IReplaySession replaySession = null, ISampleRandHelper sampleRandHelper = null, BackpressureMonitor backpressureMonitor = null) { }

	private void AddBreadcrumbForException(SentryEvent evt, Scope scope) { }

	private void ApplyTraceContextToEvent(SentryEvent evt, IExternalPropagationContext propagationContext) { }

	private void ApplyTraceContextToEvent(SentryEvent evt, SentryPropagationContext propagationContext) { }

	private void ApplyTraceContextToEvent(SentryEvent evt, ISpan span) { }

	public void BindClient(ISentryClient client) { }

	public void BindException(Exception exception, ISpan span) { }

	internal bool CaptureAttachment(SentryId eventId, SentryAttachment attachment) { }

	public SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, Nullable<SentryId> sentryId = null, Nullable<TimeSpan> duration = null, Scope scope = null, Action<SentryMonitorOptions> configureMonitorOptions = null) { }

	public bool CaptureEnvelope(Envelope envelope) { }

	public SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope) { }

	public SentryId CaptureEvent(SentryEvent evt, SentryHint hint, Action<Scope> configureScope) { }

	[NullableContext(2)]
	public SentryId CaptureEvent(SentryEvent evt, Scope scope = null, SentryHint hint = null) { }

	private SentryId CaptureEvent(SentryEvent evt, SentryHint hint, Scope scope) { }

	public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, SentryHint hint = null) { }

	[NullableContext(2)]
	public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Scope scope = null, SentryHint hint = null) { }

	public void CaptureSession(SessionUpdate sessionUpdate) { }

	public void CaptureTransaction(SentryTransaction transaction) { }

	[NullableContext(2)]
	public void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	public void ConfigureScope(Action<Scope, TArg> configureScope, TArg arg) { }

	public void ConfigureScope(Action<Scope> configureScope) { }

	[AsyncStateMachine(typeof(<ConfigureScopeAsync>d__31`1))]
	public Task ConfigureScopeAsync(Func<Scope, TArg, Task> configureScope, TArg arg) { }

	[AsyncStateMachine(typeof(<ConfigureScopeAsync>d__30))]
	public Task ConfigureScopeAsync(Func<Scope, Task> configureScope) { }

	[NullableContext(2)]
	public TransactionContext ContinueTrace(string traceHeader, string baggageHeader, string name = null, string operation = null) { }

	[NullableContext(2)]
	public TransactionContext ContinueTrace(SentryTraceHeader traceHeader, BaggageHeader baggageHeader, string name = null, string operation = null) { }

	public void Dispose() { }

	private void EndSession(DateTimeOffset timestamp, SessionEndStatus status) { }

	public void EndSession(SessionEndStatus status = 0) { }

	[AsyncStateMachine(typeof(<FlushAsync>d__72))]
	public Task FlushAsync(TimeSpan timeout) { }

	private ISentryClient get_CurrentClient() { }

	private Scope get_CurrentScope() { }

	[CompilerGenerated]
	internal ConditionalWeakTable<Exception, ISpan> get_ExceptionToSpanMap() { }

	public bool get_IsEnabled() { }

	[CompilerGenerated]
	public SentryStructuredLogger get_Logger() { }

	[CompilerGenerated]
	public SentryMetricEmitter get_Metrics() { }

	internal SentryOptions get_Options() { }

	[CompilerGenerated]
	internal IInternalScopeManager get_ScopeManager() { }

	public BaggageHeader GetBaggage() { }

	private ISpan GetLinkedSpan(SentryEvent evt) { }

	[NullableContext(2)]
	public ISpan GetSpan() { }

	public SentryTraceHeader GetTraceHeader() { }

	public void PauseSession() { }

	public IDisposable PushScope(TState state) { }

	public IDisposable PushScope() { }

	public void ResumeSession() { }

	public void SetTag(string key, string value) { }

	[NullableContext(2)]
	internal bool ShouldContinueTrace(BaggageHeader baggageHeader) { }

	public void StartSession() { }

	internal ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object> customSamplingContext, DynamicSamplingContext dynamicSamplingContext) { }

	public ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object> customSamplingContext) { }

	public void UnsetTag(string key) { }

}
