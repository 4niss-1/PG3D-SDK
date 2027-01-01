namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class DisabledSentryStructuredLogger : SentryStructuredLogger
{
	[CompilerGenerated]
	private static readonly DisabledSentryStructuredLogger <Instance>k__BackingField; //Field offset: 0x0

	internal static DisabledSentryStructuredLogger Instance
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	private static DisabledSentryStructuredLogger() { }

	internal DisabledSentryStructuredLogger() { }

	protected internal override void CaptureLog(SentryLog log) { }

	protected internal override void Flush() { }

	[CompilerGenerated]
	internal static DisabledSentryStructuredLogger get_Instance() { }

}
