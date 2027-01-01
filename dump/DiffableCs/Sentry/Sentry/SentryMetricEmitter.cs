namespace Sentry;

public abstract class SentryMetricEmitter
{

	private protected SentryMetricEmitter() { }

	[NullableContext(1)]
	internal static SentryMetricEmitter Create(IHub hub, SentryOptions options, ISystemClock clock) { }

	[NullableContext(1)]
	internal static SentryMetricEmitter Create(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval) { }

	protected internal abstract void Flush() { }

}
