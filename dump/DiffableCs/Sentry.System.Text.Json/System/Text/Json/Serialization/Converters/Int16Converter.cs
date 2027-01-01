namespace System.Text.Json.Serialization.Converters;

internal sealed class Int16Converter
{

	public Int16Converter() { }

	public override void Write(Utf8JsonWriter writer, short value, JsonSerializerOptions options) { }

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, short value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, short value, JsonNumberHandling handling) { }

}
