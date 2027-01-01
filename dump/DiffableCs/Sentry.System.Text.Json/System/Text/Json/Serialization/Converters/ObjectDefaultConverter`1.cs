namespace System.Text.Json.Serialization.Converters;

internal class ObjectDefaultConverter`1
{

	internal override bool CanHaveMetadata
	{
		 get { } //Length: 3
	}

	internal override bool SupportsCreateObjectDelegate
	{
		 get { } //Length: 3
	}

	public ObjectDefaultConverter`1() { }

	internal override bool get_CanHaveMetadata() { }

	internal override bool get_SupportsCreateObjectDelegate() { }

	internal sealed override bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state) { }

}
