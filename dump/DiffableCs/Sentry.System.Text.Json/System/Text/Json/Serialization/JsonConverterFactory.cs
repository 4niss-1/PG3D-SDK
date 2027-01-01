namespace System.Text.Json.Serialization;

[Nullable(0)]
[NullableContext(2)]
internal abstract class JsonConverterFactory : JsonConverter
{

	internal sealed override Type ElementType
	{
		 get { } //Length: 3
	}

	internal sealed override Type KeyType
	{
		 get { } //Length: 3
	}

	public sealed override Type Type
	{
		 get { } //Length: 3
	}

	protected JsonConverterFactory() { }

	[NullableContext(1)]
	public abstract JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) { }

	internal sealed override Type get_ElementType() { }

	internal sealed override Type get_KeyType() { }

	public sealed override Type get_Type() { }

	internal JsonConverter GetConverterInternal(Type typeToConvert, JsonSerializerOptions options) { }

	private protected override ConverterStrategy GetDefaultConverterStrategy() { }

	internal sealed override bool OnTryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state) { }

	internal sealed override bool TryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state) { }

	internal sealed override void WriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options) { }

	internal sealed override void WriteAsPropertyNameAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options) { }

	internal sealed override void WriteAsPropertyNameCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal sealed override void WriteNumberWithCustomHandlingAsObject(Utf8JsonWriter writer, object value, JsonNumberHandling handling) { }

}
