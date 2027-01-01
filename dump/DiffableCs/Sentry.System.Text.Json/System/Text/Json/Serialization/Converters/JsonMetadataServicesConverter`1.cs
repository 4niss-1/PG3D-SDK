namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonMetadataServicesConverter`1
{
	[CompilerGenerated]
	private readonly JsonConverter<T> <Converter>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <HandleNull>k__BackingField; //Field offset: 0x0

	internal override bool CanHaveMetadata
	{
		 get { } //Length: 42
	}

	internal override bool CanPopulate
	{
		 get { } //Length: 42
	}

	internal override bool ConstructorIsParameterized
	{
		 get { } //Length: 42
	}

	internal JsonConverter<T> Converter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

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

	internal override bool SupportsCreateObjectDelegate
	{
		 get { } //Length: 42
	}

	public JsonMetadataServicesConverter`1(JsonConverter<T> converter) { }

	internal override void ConfigureJsonTypeInfo(JsonTypeInfo jsonTypeInfo, JsonSerializerOptions options) { }

	internal override bool get_CanHaveMetadata() { }

	internal override bool get_CanPopulate() { }

	internal override bool get_ConstructorIsParameterized() { }

	[CompilerGenerated]
	internal JsonConverter<T> get_Converter() { }

	internal override Type get_ElementType() { }

	[CompilerGenerated]
	public override bool get_HandleNull() { }

	internal override Type get_KeyType() { }

	internal override bool get_SupportsCreateObjectDelegate() { }

	internal override bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state) { }

}
