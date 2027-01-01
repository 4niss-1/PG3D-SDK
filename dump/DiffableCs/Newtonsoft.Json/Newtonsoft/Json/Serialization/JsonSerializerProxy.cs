namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
internal class JsonSerializerProxy : JsonSerializer
{
	[Nullable(2)]
	private readonly JsonSerializerInternalReader _serializerReader; //Field offset: 0xE0
	[Nullable(2)]
	private readonly JsonSerializerInternalWriter _serializerWriter; //Field offset: 0xE8
	internal readonly JsonSerializer _serializer; //Field offset: 0xF0

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public override event EventHandler<ErrorEventArgs> Error
	{
		 add { } //Length: 45
		 remove { } //Length: 45
	}

	public override bool CheckAdditionalContent
	{
		 get { } //Length: 45
		 set { } //Length: 45
	}

	public override ConstructorHandling ConstructorHandling
	{
		 set { } //Length: 45
	}

	public override StreamingContext Context
	{
		 get { } //Length: 65
		 set { } //Length: 58
	}

	public override IContractResolver ContractResolver
	{
		 get { } //Length: 45
		 set { } //Length: 45
	}

	public override JsonConverterCollection Converters
	{
		 get { } //Length: 45
	}

	public override DefaultValueHandling DefaultValueHandling
	{
		 set { } //Length: 45
	}

	[Nullable(2)]
	public override IEqualityComparer EqualityComparer
	{
		[NullableContext(2)]
		 set { } //Length: 45
	}

	public override Formatting Formatting
	{
		 get { } //Length: 45
		 set { } //Length: 45
	}

	public override Nullable<int> MaxDepth
	{
		 get { } //Length: 45
	}

	public override MetadataPropertyHandling MetadataPropertyHandling
	{
		 get { } //Length: 45
		 set { } //Length: 45
	}

	public override MissingMemberHandling MissingMemberHandling
	{
		 set { } //Length: 45
	}

	public override NullValueHandling NullValueHandling
	{
		 get { } //Length: 45
		 set { } //Length: 45
	}

	public override ObjectCreationHandling ObjectCreationHandling
	{
		 set { } //Length: 45
	}

	public override PreserveReferencesHandling PreserveReferencesHandling
	{
		 set { } //Length: 45
	}

	public override ReferenceLoopHandling ReferenceLoopHandling
	{
		 set { } //Length: 45
	}

	[Nullable(2)]
	public override IReferenceResolver ReferenceResolver
	{
		[NullableContext(2)]
		 set { } //Length: 45
	}

	public override ISerializationBinder SerializationBinder
	{
		 set { } //Length: 45
	}

	[Nullable(2)]
	public override ITraceWriter TraceWriter
	{
		[NullableContext(2)]
		 get { } //Length: 45
		[NullableContext(2)]
		 set { } //Length: 45
	}

	public override TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
	{
		 set { } //Length: 45
	}

	public override TypeNameHandling TypeNameHandling
	{
		 set { } //Length: 45
	}

	public JsonSerializerProxy(JsonSerializerInternalWriter serializerWriter) { }

	public JsonSerializerProxy(JsonSerializerInternalReader serializerReader) { }

	public override void add_Error(EventHandler<ErrorEventArgs> value) { }

	[NullableContext(2)]
	internal override object DeserializeInternal(JsonReader reader, Type objectType) { }

	public override bool get_CheckAdditionalContent() { }

	public override StreamingContext get_Context() { }

	public override IContractResolver get_ContractResolver() { }

	public override JsonConverterCollection get_Converters() { }

	public override Formatting get_Formatting() { }

	public override Nullable<int> get_MaxDepth() { }

	public override MetadataPropertyHandling get_MetadataPropertyHandling() { }

	public override NullValueHandling get_NullValueHandling() { }

	[NullableContext(2)]
	public override ITraceWriter get_TraceWriter() { }

	internal JsonSerializerInternalBase GetInternalSerializer() { }

	internal override void PopulateInternal(JsonReader reader, object target) { }

	public override void remove_Error(EventHandler<ErrorEventArgs> value) { }

	[NullableContext(2)]
	internal override void SerializeInternal(JsonWriter jsonWriter, object value, Type rootType) { }

	public override void set_CheckAdditionalContent(bool value) { }

	public override void set_ConstructorHandling(ConstructorHandling value) { }

	public override void set_Context(StreamingContext value) { }

	public override void set_ContractResolver(IContractResolver value) { }

	public override void set_DefaultValueHandling(DefaultValueHandling value) { }

	[NullableContext(2)]
	public override void set_EqualityComparer(IEqualityComparer value) { }

	public override void set_Formatting(Formatting value) { }

	public override void set_MetadataPropertyHandling(MetadataPropertyHandling value) { }

	public override void set_MissingMemberHandling(MissingMemberHandling value) { }

	public override void set_NullValueHandling(NullValueHandling value) { }

	public override void set_ObjectCreationHandling(ObjectCreationHandling value) { }

	public override void set_PreserveReferencesHandling(PreserveReferencesHandling value) { }

	public override void set_ReferenceLoopHandling(ReferenceLoopHandling value) { }

	[NullableContext(2)]
	public override void set_ReferenceResolver(IReferenceResolver value) { }

	public override void set_SerializationBinder(ISerializationBinder value) { }

	[NullableContext(2)]
	public override void set_TraceWriter(ITraceWriter value) { }

	public override void set_TypeNameAssemblyFormatHandling(TypeNameAssemblyFormatHandling value) { }

	public override void set_TypeNameHandling(TypeNameHandling value) { }

}
