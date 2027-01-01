namespace System.Text.Json.Serialization.Converters;

internal sealed class TimeSpanConverter
{

	public TimeSpanConverter() { }

	public override void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options) { }

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}
