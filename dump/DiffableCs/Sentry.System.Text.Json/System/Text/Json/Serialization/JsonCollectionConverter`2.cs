namespace System.Text.Json.Serialization;

internal abstract class JsonCollectionConverter`2
{

	internal override Type ElementType
	{
		 get { } //Length: 56
	}

	internal override bool SupportsCreateObjectDelegate
	{
		 get { } //Length: 3
	}

	protected JsonCollectionConverter`2() { }

	internal override Type get_ElementType() { }

	internal override bool get_SupportsCreateObjectDelegate() { }

	private protected sealed override ConverterStrategy GetDefaultConverterStrategy() { }

	protected static JsonConverter<TElement> GetElementConverter(ref WriteStack state) { }

	internal override bool OnTryWrite(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

	protected abstract bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}
