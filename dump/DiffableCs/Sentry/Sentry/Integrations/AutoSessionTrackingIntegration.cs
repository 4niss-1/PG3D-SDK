namespace Sentry.Integrations;

internal class AutoSessionTrackingIntegration : ISdkIntegration
{

	public AutoSessionTrackingIntegration() { }

	[NullableContext(1)]
	public void Register(IHub hub, SentryOptions options) { }

}
