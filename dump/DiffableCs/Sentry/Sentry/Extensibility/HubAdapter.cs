namespace Sentry.Extensibility;

[DebuggerStepThrough]
[Nullable(0)]
[NullableContext(1)]
public sealed class HubAdapter : IHub, ISentryClient, ISentryScopeManager
{
	public static readonly HubAdapter Instance; //Field offset: 0x0

	public bool IsEnabled
	{
		[DebuggerStepThrough]
		 get { } //Length: 64
	}

	public SentryStructuredLogger Logger
	{
		[DebuggerStepThrough]
		 get { } //Length: 64
	}

	public SentryMetricEmitter Metrics
	{
		[DebuggerStepThrough]
		 get { } //Length: 64
	}

	private static HubAdapter() { }

	private HubAdapter() { }

	[DebuggerStepThrough]
	public void BindClient(ISentryClient client) { }

	[DebuggerStepThrough]
	public void BindException(Exception exception, ISpan span) { }

	public SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, Nullable<SentryId> sentryId = null, Nullable<TimeSpan> duration = null, Scope scope = null, Action<SentryMonitorOptions> monitorOptions = null) { }

	public bool CaptureEnvelope(Envelope envelope) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public SentryId CaptureEvent(SentryEvent evt, Scope scope, SentryHint hint = null) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope) { }

	public SentryId CaptureEvent(SentryEvent evt, SentryHint hint, Action<Scope> configureScope) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, SentryHint hint = null) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Scope scope = null, SentryHint hint = null) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public void CaptureSession(SessionUpdate sessionUpdate) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public void CaptureTransaction(SentryTransaction transaction) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	[DebuggerStepThrough]
	public void ConfigureScope(Action<Scope, TArg> configureScope, TArg arg) { }

	[DebuggerStepThrough]
	public void ConfigureScope(Action<Scope> configureScope) { }

	[DebuggerStepThrough]
	public Task ConfigureScopeAsync(Func<Scope, TArg, Task> configureScope, TArg arg) { }

	[DebuggerStepThrough]
	public Task ConfigureScopeAsync(Func<Scope, Task> configureScope) { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public TransactionContext ContinueTrace(SentryTraceHeader traceHeader, BaggageHeader baggageHeader, string name = null, string operation = null) { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public TransactionContext ContinueTrace(string traceHeader, string baggageHeader, string name = null, string operation = null) { }

	[DebuggerStepThrough]
	public void EndSession(SessionEndStatus status = 0) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public Task FlushAsync(TimeSpan timeout) { }

	[DebuggerStepThrough]
	public bool get_IsEnabled() { }

	[DebuggerStepThrough]
	public SentryStructuredLogger get_Logger() { }

	[DebuggerStepThrough]
	public SentryMetricEmitter get_Metrics() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public BaggageHeader GetBaggage() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public ISpan GetSpan() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public SentryTraceHeader GetTraceHeader() { }

	[DebuggerStepThrough]
	public void PauseSession() { }

	[DebuggerStepThrough]
	public IDisposable PushScope(TState state) { }

	[DebuggerStepThrough]
	public IDisposable PushScope() { }

	[DebuggerStepThrough]
	public void ResumeSession() { }

	[DebuggerStepThrough]
	public void SetTag(string key, string value) { }

	[DebuggerStepThrough]
	public void StartSession() { }

	[DebuggerStepThrough]
	public ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object> customSamplingContext) { }

	[DebuggerStepThrough]
	internal ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object> customSamplingContext, DynamicSamplingContext dynamicSamplingContext) { }

	[DebuggerStepThrough]
	public void UnsetTag(string key) { }

}
