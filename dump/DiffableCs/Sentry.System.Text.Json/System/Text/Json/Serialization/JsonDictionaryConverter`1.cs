namespace System.Text.Json.Serialization;

internal abstract class JsonDictionaryConverter`1
{

	internal override bool SupportsCreateObjectDelegate
	{
		 get { } //Length: 3
	}

	protected JsonDictionaryConverter`1() { }

	internal override bool get_SupportsCreateObjectDelegate() { }

	private protected sealed override ConverterStrategy GetDefaultConverterStrategy() { }

	protected internal abstract bool OnWriteResume(Utf8JsonWriter writer, TDictionary dictionary, JsonSerializerOptions options, ref WriteStack state) { }

}
