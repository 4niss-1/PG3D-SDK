namespace System.Text.Json.Serialization.Converters;

internal abstract class IEnumerableDefaultConverter`2
{

	internal override bool CanHaveMetadata
	{
		 get { } //Length: 3
	}

	protected IEnumerableDefaultConverter`2() { }

	internal override bool get_CanHaveMetadata() { }

	protected override bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}
