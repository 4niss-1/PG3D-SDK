namespace System.Text.Json.Serialization.Metadata;

internal sealed class EmptyJsonTypeInfoResolver : IJsonTypeInfoResolver, IBuiltInJsonTypeInfoResolver
{

	public EmptyJsonTypeInfoResolver() { }

	public JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options) { }

	public bool IsCompatibleWithOptions(JsonSerializerOptions _) { }

}
