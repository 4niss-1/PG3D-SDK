namespace System.Text.Json.Serialization;

internal abstract class JsonDictionaryConverter`3
{
	protected JsonConverter<TKey> _keyConverter; //Field offset: 0x0
	protected JsonConverter<TValue> _valueConverter; //Field offset: 0x0

	internal override Type ElementType
	{
		 get { } //Length: 56
	}

	internal override Type KeyType
	{
		 get { } //Length: 57
	}

	protected JsonDictionaryConverter`3() { }

	internal override Type get_ElementType() { }

	internal override Type get_KeyType() { }

	protected static JsonConverter<T> GetConverter(JsonTypeInfo typeInfo) { }

	internal sealed override bool OnTryWrite(Utf8JsonWriter writer, TDictionary dictionary, JsonSerializerOptions options, ref WriteStack state) { }

}
