namespace System.Text.Json.Serialization.Converters;

internal abstract class DictionaryDefaultConverter`3
{

	internal override bool CanHaveMetadata
	{
		 get { } //Length: 3
	}

	protected DictionaryDefaultConverter`3() { }

	internal override bool get_CanHaveMetadata() { }

	protected internal override bool OnWriteResume(Utf8JsonWriter writer, TDictionary value, JsonSerializerOptions options, ref WriteStack state) { }

}
