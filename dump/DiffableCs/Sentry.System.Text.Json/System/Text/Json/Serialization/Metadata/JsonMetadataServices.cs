namespace System.Text.Json.Serialization.Metadata;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Nullable(0)]
[NullableContext(1)]
internal static class JsonMetadataServices
{
	private static JsonConverter<bool> s_booleanConverter; //Field offset: 0x0
	private static JsonConverter<byte[]> s_byteArrayConverter; //Field offset: 0x8
	private static JsonConverter<byte> s_byteConverter; //Field offset: 0x10
	private static JsonConverter<char> s_charConverter; //Field offset: 0x18
	private static JsonConverter<DateTime> s_dateTimeConverter; //Field offset: 0x20
	private static JsonConverter<DateTimeOffset> s_dateTimeOffsetConverter; //Field offset: 0x28
	private static JsonConverter<decimal> s_decimalConverter; //Field offset: 0x30
	private static JsonConverter<double> s_doubleConverter; //Field offset: 0x38
	private static JsonConverter<Guid> s_guidConverter; //Field offset: 0x40
	private static JsonConverter<short> s_int16Converter; //Field offset: 0x48
	private static JsonConverter<int> s_int32Converter; //Field offset: 0x50
	private static JsonConverter<long> s_int64Converter; //Field offset: 0x58
	private static JsonConverter<JsonElement> s_jsonElementConverter; //Field offset: 0x60
	private static JsonConverter<JsonDocument> s_jsonDocumentConverter; //Field offset: 0x68
	private static JsonConverter<Memory<byte>> s_memoryByteConverter; //Field offset: 0x70
	private static JsonConverter<ReadOnlyMemory<byte>> s_readOnlyMemoryByteConverter; //Field offset: 0x78
	private static JsonConverter<object> s_objectConverter; //Field offset: 0x80
	private static JsonConverter<float> s_singleConverter; //Field offset: 0x88
	private static JsonConverter<sbyte> s_sbyteConverter; //Field offset: 0x90
	private static JsonConverter<string> s_stringConverter; //Field offset: 0x98
	private static JsonConverter<TimeSpan> s_timeSpanConverter; //Field offset: 0xA0
	private static JsonConverter<ushort> s_uint16Converter; //Field offset: 0xA8
	private static JsonConverter<uint> s_uint32Converter; //Field offset: 0xB0
	private static JsonConverter<ulong> s_uint64Converter; //Field offset: 0xB8
	private static JsonConverter<Uri> s_uriConverter; //Field offset: 0xC0
	private static JsonConverter<Version> s_versionConverter; //Field offset: 0xC8

	public static JsonConverter<bool> BooleanConverter
	{
		 get { } //Length: 181
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<byte[]> ByteArrayConverter
	{
		 get { } //Length: 187
	}

	public static JsonConverter<byte> ByteConverter
	{
		 get { } //Length: 191
	}

	public static JsonConverter<char> CharConverter
	{
		 get { } //Length: 187
	}

	public static JsonConverter<DateTime> DateTimeConverter
	{
		 get { } //Length: 187
	}

	public static JsonConverter<DateTimeOffset> DateTimeOffsetConverter
	{
		 get { } //Length: 187
	}

	public static JsonConverter<decimal> DecimalConverter
	{
		 get { } //Length: 191
	}

	public static JsonConverter<double> DoubleConverter
	{
		 get { } //Length: 191
	}

	public static JsonConverter<Guid> GuidConverter
	{
		 get { } //Length: 187
	}

	public static JsonConverter<short> Int16Converter
	{
		 get { } //Length: 191
	}

	public static JsonConverter<int> Int32Converter
	{
		 get { } //Length: 191
	}

	public static JsonConverter<long> Int64Converter
	{
		 get { } //Length: 191
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<JsonDocument> JsonDocumentConverter
	{
		 get { } //Length: 187
	}

	public static JsonConverter<JsonElement> JsonElementConverter
	{
		 get { } //Length: 187
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	public static JsonConverter<Memory<byte>> MemoryByteConverter
	{
		 get { } //Length: 187
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<object> ObjectConverter
	{
		 get { } //Length: 199
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	public static JsonConverter<ReadOnlyMemory<byte>> ReadOnlyMemoryByteConverter
	{
		 get { } //Length: 187
	}

	[CLSCompliant(False)]
	public static JsonConverter<sbyte> SByteConverter
	{
		 get { } //Length: 200
	}

	public static JsonConverter<float> SingleConverter
	{
		 get { } //Length: 200
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<string> StringConverter
	{
		 get { } //Length: 196
	}

	public static JsonConverter<TimeSpan> TimeSpanConverter
	{
		 get { } //Length: 196
	}

	[CLSCompliant(False)]
	public static JsonConverter<ushort> UInt16Converter
	{
		 get { } //Length: 200
	}

	[CLSCompliant(False)]
	public static JsonConverter<uint> UInt32Converter
	{
		 get { } //Length: 200
	}

	[CLSCompliant(False)]
	public static JsonConverter<ulong> UInt64Converter
	{
		 get { } //Length: 200
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<Uri> UriConverter
	{
		 get { } //Length: 196
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public static JsonConverter<Version> VersionConverter
	{
		 get { } //Length: 196
	}

	private static JsonTypeInfo<T> CreateCore(JsonSerializerOptions options, JsonCollectionInfoValues<T> collectionInfo, JsonConverter<T> converter, object createObjectWithArgs = null, object addFunc = null) { }

	private static JsonTypeInfo<T> CreateCore(JsonConverter converter, JsonSerializerOptions options) { }

	public static JsonTypeInfo<TCollection> CreateDictionaryInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<TCollection> CreateIEnumerableInfo(JsonSerializerOptions options, JsonCollectionInfoValues<TCollection> collectionInfo) { }

	public static JsonTypeInfo<T> CreateValueInfo(JsonSerializerOptions options, JsonConverter converter) { }

	public static JsonConverter<bool> get_BooleanConverter() { }

	public static JsonConverter<byte[]> get_ByteArrayConverter() { }

	public static JsonConverter<byte> get_ByteConverter() { }

	public static JsonConverter<char> get_CharConverter() { }

	public static JsonConverter<DateTime> get_DateTimeConverter() { }

	public static JsonConverter<DateTimeOffset> get_DateTimeOffsetConverter() { }

	public static JsonConverter<decimal> get_DecimalConverter() { }

	public static JsonConverter<double> get_DoubleConverter() { }

	public static JsonConverter<Guid> get_GuidConverter() { }

	public static JsonConverter<short> get_Int16Converter() { }

	public static JsonConverter<int> get_Int32Converter() { }

	public static JsonConverter<long> get_Int64Converter() { }

	public static JsonConverter<JsonDocument> get_JsonDocumentConverter() { }

	public static JsonConverter<JsonElement> get_JsonElementConverter() { }

	public static JsonConverter<Memory<byte>> get_MemoryByteConverter() { }

	public static JsonConverter<object> get_ObjectConverter() { }

	public static JsonConverter<ReadOnlyMemory<byte>> get_ReadOnlyMemoryByteConverter() { }

	public static JsonConverter<sbyte> get_SByteConverter() { }

	public static JsonConverter<float> get_SingleConverter() { }

	public static JsonConverter<string> get_StringConverter() { }

	public static JsonConverter<TimeSpan> get_TimeSpanConverter() { }

	public static JsonConverter<ushort> get_UInt16Converter() { }

	public static JsonConverter<uint> get_UInt32Converter() { }

	public static JsonConverter<ulong> get_UInt64Converter() { }

	public static JsonConverter<Uri> get_UriConverter() { }

	public static JsonConverter<Version> get_VersionConverter() { }

	internal static void PopulateProperties(JsonTypeInfo typeInfo, JsonPropertyInfoList propertyList, Func<JsonSerializerContext, JsonPropertyInfo[]> propInitFunc) { }

}
