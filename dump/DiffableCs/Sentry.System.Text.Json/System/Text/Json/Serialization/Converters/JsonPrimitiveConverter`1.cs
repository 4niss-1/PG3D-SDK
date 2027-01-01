namespace System.Text.Json.Serialization.Converters;

internal abstract class JsonPrimitiveConverter`1
{

	protected JsonPrimitiveConverter`1() { }

	public sealed override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

}
