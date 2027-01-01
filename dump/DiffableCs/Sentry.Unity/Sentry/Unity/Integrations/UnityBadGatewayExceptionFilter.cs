namespace Sentry.Unity.Integrations;

internal class UnityBadGatewayExceptionFilter : IExceptionFilter
{
	[Nullable(1)]
	internal const string Message; //Field offset: 0x0

	public UnityBadGatewayExceptionFilter() { }

	[NullableContext(1)]
	public bool Filter(Exception ex) { }

}
