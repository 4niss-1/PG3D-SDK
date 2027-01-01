namespace Sentry.Internal.Http;

internal class DefaultSentryHttpClientFactory : ISentryHttpClientFactory
{

	public DefaultSentryHttpClientFactory() { }

	[NullableContext(1)]
	public HttpClient Create(SentryOptions options) { }

	[NullableContext(1)]
	private static bool SupportsAutomaticDecompression(HttpClientHandler handler) { }

}
