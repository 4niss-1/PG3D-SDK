namespace System.Text.Json.Serialization.Converters;

internal sealed class VersionConverter
{

	public VersionConverter() { }

	public override void Write(Utf8JsonWriter writer, Version value, JsonSerializerOptions options) { }

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, Version value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}
