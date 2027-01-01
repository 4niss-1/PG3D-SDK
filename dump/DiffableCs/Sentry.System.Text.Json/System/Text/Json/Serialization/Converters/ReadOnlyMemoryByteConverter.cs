namespace System.Text.Json.Serialization.Converters;

internal sealed class ReadOnlyMemoryByteConverter
{

	public override bool HandleNull
	{
		 get { } //Length: 3
	}

	public ReadOnlyMemoryByteConverter() { }

	public override bool get_HandleNull() { }

	public override void Write(Utf8JsonWriter writer, ReadOnlyMemory<byte> value, JsonSerializerOptions options) { }

}
