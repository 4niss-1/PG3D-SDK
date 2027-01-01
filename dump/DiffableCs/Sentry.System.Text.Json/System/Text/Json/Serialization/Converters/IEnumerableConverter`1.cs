namespace System.Text.Json.Serialization.Converters;

internal sealed class IEnumerableConverter`1
{
	private readonly bool _isDeserializable; //Field offset: 0x0

	internal override bool SupportsCreateObjectDelegate
	{
		 get { } //Length: 3
	}

	public IEnumerableConverter`1() { }

	internal override bool get_SupportsCreateObjectDelegate() { }

	protected override bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}
