namespace Sentry.Internal;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class SentryLogBatchProcessor
{

	internal SentryLogBatchProcessor(IHub hub, int batchCount, TimeSpan batchInterval, IClientReportRecorder clientReportRecorder, IDiagnosticLogger diagnosticLogger) { }

	protected override void CaptureEnvelope(IHub hub, SentryLog[] items) { }

}
