namespace Sentry.Infrastructure;

public class ConsoleDiagnosticLogger : DiagnosticLogger
{

	public ConsoleDiagnosticLogger(SentryLevel minimalLevel) { }

	[NullableContext(1)]
	protected override void LogMessage(string message) { }

}
