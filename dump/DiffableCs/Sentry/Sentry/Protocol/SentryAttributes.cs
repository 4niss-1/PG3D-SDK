namespace Sentry.Protocol;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal class SentryAttributes : ISentryJsonSerializable
{

	public SentryAttributes(int capacity) { }

	internal void SetAttribute(string key, string value) { }

	internal void SetDefaultAttributes(SentryOptions options, SdkVersion sdk) { }

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}
