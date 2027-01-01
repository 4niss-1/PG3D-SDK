namespace System.Text.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
internal abstract class JsonConverter`1 : JsonConverter
{
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0x0
	private JsonConverter<T> _fallbackConverterForPropertyNameSerialization; //Field offset: 0x0

	[Nullable(2)]
	internal override Type ElementType
	{
		 get { } //Length: 3
	}

	public virtual bool HandleNull
	{
		 get { } //Length: 25
	}

	[Nullable(2)]
	internal override Type KeyType
	{
		 get { } //Length: 3
	}

	public sealed override Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected internal JsonConverter`1() { }

	public override bool CanConvert(Type typeToConvert) { }

	internal sealed override JsonTypeInfo CreateJsonTypeInfo(JsonSerializerOptions options) { }

	internal override Type get_ElementType() { }

	public virtual bool get_HandleNull() { }

	internal override Type get_KeyType() { }

	[CompilerGenerated]
	public sealed override Type get_Type() { }

	private protected override ConverterStrategy GetDefaultConverterStrategy() { }

	private JsonConverter<T> GetFallbackConverterForPropertyNameSerialization(JsonSerializerOptions options) { }

	private static bool IsNull(T value) { }

	internal virtual bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state) { }

	internal sealed override bool OnTryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state) { }

	internal bool TryWrite(Utf8JsonWriter writer, in T value, JsonSerializerOptions options, ref WriteStack state) { }

	internal sealed override bool TryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state) { }

	internal bool TryWriteDataExtensionProperty(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state) { }

	internal void VerifyWrite(int originalDepth, Utf8JsonWriter writer) { }

	public abstract void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

	internal sealed override void WriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options) { }

	public virtual void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

	internal sealed override void WriteAsPropertyNameAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, T value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal sealed override void WriteAsPropertyNameCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal bool WriteCore(Utf8JsonWriter writer, in T value, JsonSerializerOptions options, ref WriteStack state) { }

	internal virtual void WriteNumberWithCustomHandling(Utf8JsonWriter writer, T value, JsonNumberHandling handling) { }

	internal sealed override void WriteNumberWithCustomHandlingAsObject(Utf8JsonWriter writer, object value, JsonNumberHandling handling) { }

}
