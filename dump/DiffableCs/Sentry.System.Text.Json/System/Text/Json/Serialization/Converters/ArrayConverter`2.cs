namespace System.Text.Json.Serialization.Converters;

internal sealed class ArrayConverter`2
{

	internal override bool CanHaveMetadata
	{
		 get { } //Length: 3
	}

	internal override bool SupportsCreateObjectDelegate
	{
		 get { } //Length: 3
	}

	public ArrayConverter`2() { }

	internal override bool get_CanHaveMetadata() { }

	internal override bool get_SupportsCreateObjectDelegate() { }

	protected override bool OnWriteResume(Utf8JsonWriter writer, TElement[] array, JsonSerializerOptions options, ref WriteStack state) { }

}
