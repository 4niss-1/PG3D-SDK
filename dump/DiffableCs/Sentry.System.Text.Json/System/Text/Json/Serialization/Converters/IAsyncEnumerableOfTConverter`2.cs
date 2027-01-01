namespace System.Text.Json.Serialization.Converters;

internal sealed class IAsyncEnumerableOfTConverter`2
{

	internal override bool SupportsCreateObjectDelegate
	{
		 get { } //Length: 3
	}

	public IAsyncEnumerableOfTConverter`2() { }

	internal override bool get_SupportsCreateObjectDelegate() { }

	internal override bool OnTryWrite(Utf8JsonWriter writer, TAsyncEnumerable value, JsonSerializerOptions options, ref WriteStack state) { }

	protected override bool OnWriteResume(Utf8JsonWriter writer, TAsyncEnumerable value, JsonSerializerOptions options, ref WriteStack state) { }

}
