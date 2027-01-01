namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal sealed class UnityLogHandlerIntegration : ISdkIntegration, ILogHandler
{
	[Nullable(2)]
	private IHub _hub; //Field offset: 0x10
	private SentryUnityOptions _options; //Field offset: 0x18
	private ILogHandler _unityLogHandler; //Field offset: 0x20

	public UnityLogHandlerIntegration() { }

	public void LogException(Exception exception, Object context) { }

	public void LogFormat(LogType logType, Object context, string format, object[] args) { }

	internal void ProcessException(Exception exception, Object context) { }

	public void Register(IHub hub, SentryOptions sentryOptions) { }

}
