namespace System.Text.Json.Serialization;

internal abstract class JsonResumableConverter`1
{

	public override bool HandleNull
	{
		 get { } //Length: 3
	}

	protected JsonResumableConverter`1() { }

	public override bool get_HandleNull() { }

	public sealed override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

}
