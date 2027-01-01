namespace System.Text.Json.Serialization.Converters;

internal sealed class CastingConverter`1
{
	private readonly JsonConverter _sourceConverter; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <HandleNull>k__BackingField; //Field offset: 0x0

	internal override Type ElementType
	{
		 get { } //Length: 42
	}

	public override bool HandleNull
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal override Type KeyType
	{
		 get { } //Length: 42
	}

	internal override JsonConverter SourceConverterForCastingConverter
	{
		 get { } //Length: 5
	}

	internal override bool SupportsCreateObjectDelegate
	{
		 get { } //Length: 42
	}

	internal CastingConverter`1(JsonConverter sourceConverter) { }

	internal override Type get_ElementType() { }

	[CompilerGenerated]
	public override bool get_HandleNull() { }

	internal override Type get_KeyType() { }

	internal override JsonConverter get_SourceConverterForCastingConverter() { }

	internal override bool get_SupportsCreateObjectDelegate() { }

	internal override bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state) { }

	public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

	public override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, T value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, T value, JsonNumberHandling handling) { }

}
