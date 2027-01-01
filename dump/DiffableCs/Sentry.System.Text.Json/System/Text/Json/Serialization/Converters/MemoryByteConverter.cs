namespace System.Text.Json.Serialization.Converters;

internal sealed class MemoryByteConverter
{

	public override bool HandleNull
	{
		 get { } //Length: 3
	}

	public MemoryByteConverter() { }

	public override bool get_HandleNull() { }

	public override void Write(Utf8JsonWriter writer, Memory<byte> value, JsonSerializerOptions options) { }

}
