namespace Sentry.Extensibility;

[Nullable(0)]
[NullableContext(1)]
public class DisabledHub : IHub, ISentryClient, ISentryScopeManager, IDisposable
{
	public static readonly DisabledHub Instance; //Field offset: 0x0

	public bool IsEnabled
	{
		 get { } //Length: 3
	}

	public SentryStructuredLogger Logger
	{
		 get { } //Length: 137
	}

	public SentryMetricEmitter Metrics
	{
		 get { } //Length: 137
	}

	private static DisabledHub() { }

	private DisabledHub() { }

	public void BindClient(ISentryClient client) { }

	public void BindException(Exception exception, ISpan span) { }

	public SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, Nullable<SentryId> sentryId = null, Nullable<TimeSpan> duration = null, Scope scope = null, Action<SentryMonitorOptions> configureMonitorOptions = null) { }

	public bool CaptureEnvelope(Envelope envelope) { }

	[NullableContext(2)]
	public SentryId CaptureEvent(SentryEvent evt, Scope scope = null, SentryHint hint = null) { }

	public SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope) { }

	public SentryId CaptureEvent(SentryEvent evt, SentryHint hint, Action<Scope> configureScope) { }

	[NullableContext(2)]
	public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Scope scope = null, SentryHint hint = null) { }

	public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, SentryHint hint = null) { }

	public void CaptureSession(SessionUpdate sessionUpdate) { }

	[NullableContext(2)]
	public void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	public void CaptureTransaction(SentryTransaction transaction) { }

	public void ConfigureScope(Action<Scope> configureScope) { }

	public void ConfigureScope(Action<Scope, TArg> configureScope, TArg arg) { }

	public Task ConfigureScopeAsync(Func<Scope, TArg, Task> configureScope, TArg arg) { }

	public Task ConfigureScopeAsync(Func<Scope, Task> configureScope) { }

	[NullableContext(2)]
	public TransactionContext ContinueTrace(string traceHeader, string baggageHeader, string name = null, string operation = null) { }

	[NullableContext(2)]
	public TransactionContext ContinueTrace(SentryTraceHeader traceHeader, BaggageHeader baggageHeader, string name = null, string operation = null) { }

	public void Dispose() { }

	public void EndSession(SessionEndStatus status = 0) { }

	public Task FlushAsync(TimeSpan timeout) { }

	public bool get_IsEnabled() { }

	public SentryStructuredLogger get_Logger() { }

	public SentryMetricEmitter get_Metrics() { }

	[NullableContext(2)]
	public BaggageHeader GetBaggage() { }

	[NullableContext(2)]
	public ISpan GetSpan() { }

	[NullableContext(2)]
	public SentryTraceHeader GetTraceHeader() { }

	public void PauseSession() { }

	public IDisposable PushScope(TState state) { }

	public IDisposable PushScope() { }

	public void ResumeSession() { }

	public void SetTag(string key, string value) { }

	public void StartSession() { }

	public ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object> customSamplingContext) { }

	public void UnsetTag(string key) { }

}
