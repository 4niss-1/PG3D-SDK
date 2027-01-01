namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
internal class BinaryConverter : JsonConverter
{
	[Nullable(2)]
	private static ReflectionObject _reflectionObject; //Field offset: 0x0

	public BinaryConverter() { }

	public override bool CanConvert(Type objectType) { }

	private static void EnsureReflectionObject(Type t) { }

	private byte[] GetByteArray(object value) { }

	private byte[] ReadByteArray(JsonReader reader) { }

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}
