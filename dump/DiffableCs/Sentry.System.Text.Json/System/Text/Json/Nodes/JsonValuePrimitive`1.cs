namespace System.Text.Json.Nodes;

internal sealed class JsonValuePrimitive`1
{
	private static readonly JsonSerializerOptions s_defaultOptions; //Field offset: 0x0
	private readonly JsonConverter<TValue> _converter; //Field offset: 0x0

	private static JsonValuePrimitive`1() { }

	public JsonValuePrimitive`1(TValue value, JsonConverter<TValue> converter, Nullable<JsonNodeOptions> options = null) { }

	public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}
