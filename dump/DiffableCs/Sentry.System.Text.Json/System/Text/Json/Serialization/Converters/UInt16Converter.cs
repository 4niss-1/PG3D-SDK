namespace System.Text.Json.Serialization.Converters;

internal sealed class UInt16Converter
{

	public UInt16Converter() { }

	public override void Write(Utf8JsonWriter writer, ushort value, JsonSerializerOptions options) { }

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, ushort value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, ushort value, JsonNumberHandling handling) { }

}
