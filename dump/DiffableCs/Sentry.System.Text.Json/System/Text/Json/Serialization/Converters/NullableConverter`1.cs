namespace System.Text.Json.Serialization.Converters;

internal sealed class NullableConverter`1
{
	private readonly JsonConverter<T> _elementConverter; //Field offset: 0x0

	internal override bool CanPopulate
	{
		 get { } //Length: 42
	}

	internal override bool ConstructorIsParameterized
	{
		 get { } //Length: 42
	}

	internal override Type ElementType
	{
		 get { } //Length: 56
	}

	public override bool HandleNull
	{
		 get { } //Length: 3
	}

	public NullableConverter`1(JsonConverter<T> elementConverter) { }

	internal override bool get_CanPopulate() { }

	internal override bool get_ConstructorIsParameterized() { }

	internal override Type get_ElementType() { }

	public override bool get_HandleNull() { }

	internal override bool OnTryWrite(Utf8JsonWriter writer, Nullable<T> value, JsonSerializerOptions options, ref WriteStack state) { }

	public override void Write(Utf8JsonWriter writer, Nullable<T> value, JsonSerializerOptions options) { }

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, Nullable<T> value, JsonNumberHandling handling) { }

}
