namespace System.Text.Json.Serialization.Metadata;

internal sealed class JsonTypeInfo`1 : JsonTypeInfo
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public Func<object> untypedCreateObject; //Field offset: 0x0

		public <>c__DisplayClass29_0() { }

		internal T <SetCreateObject>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_1
	{
		public Func<T> typedDelegate; //Field offset: 0x0

		public <>c__DisplayClass29_1() { }

		internal object <SetCreateObject>b__1() { }

	}

	private Action<Utf8JsonWriter, T> _serialize; //Field offset: 0x0
	private Func<T> _typedCreateObject; //Field offset: 0x0
	[CompilerGenerated]
	private readonly JsonConverter<T> <EffectiveConverter>k__BackingField; //Field offset: 0x0

	[Nullable(1)]
	internal JsonConverter<T> EffectiveConverter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public Action<Utf8JsonWriter, T> SerializeHandler
	{
		 get { } //Length: 8
		internal set { } //Length: 58
	}

	internal JsonTypeInfo`1(JsonConverter converter, JsonSerializerOptions options) { }

	private protected override JsonPropertyInfo CreateJsonPropertyInfo(JsonTypeInfo declaringTypeInfo, Type declaringType, JsonSerializerOptions options) { }

	private protected override JsonPropertyInfo CreatePropertyInfoForTypeInfo() { }

	[CompilerGenerated]
	internal JsonConverter<T> get_EffectiveConverter() { }

	public Action<Utf8JsonWriter, T> get_SerializeHandler() { }

	internal void Serialize(Utf8JsonWriter writer, in T rootValue, object rootValueBoxed = null) { }

	internal sealed override void SerializeAsObject(Utf8JsonWriter writer, object rootValue) { }

	internal void set_SerializeHandler(Action<Utf8JsonWriter, T> value) { }

	private protected override void SetCreateObject(Delegate createObject) { }

}
