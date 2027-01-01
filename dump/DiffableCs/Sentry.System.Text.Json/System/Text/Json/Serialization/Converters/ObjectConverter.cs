namespace System.Text.Json.Serialization.Converters;

internal abstract class ObjectConverter
{

	public ObjectConverter() { }

	private protected override ConverterStrategy GetDefaultConverterStrategy() { }

	public sealed override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options) { }

	public sealed override void WriteAsPropertyName(Utf8JsonWriter writer, object value, JsonSerializerOptions options) { }

	internal sealed override void WriteAsPropertyNameCore(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}
