namespace System.Text.Json.Serialization.Converters;

internal sealed class UriConverter
{

	public UriConverter() { }

	public override void Write(Utf8JsonWriter writer, Uri value, JsonSerializerOptions options) { }

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, Uri value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}
