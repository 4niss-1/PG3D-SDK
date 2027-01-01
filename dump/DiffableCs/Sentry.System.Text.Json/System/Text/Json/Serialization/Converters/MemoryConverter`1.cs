namespace System.Text.Json.Serialization.Converters;

internal sealed class MemoryConverter`1
{

	internal override bool CanHaveMetadata
	{
		 get { } //Length: 3
	}

	public override bool HandleNull
	{
		 get { } //Length: 3
	}

	public MemoryConverter`1() { }

	internal override bool get_CanHaveMetadata() { }

	public override bool get_HandleNull() { }

	protected override bool OnWriteResume(Utf8JsonWriter writer, Memory<T> value, JsonSerializerOptions options, ref WriteStack state) { }

}
