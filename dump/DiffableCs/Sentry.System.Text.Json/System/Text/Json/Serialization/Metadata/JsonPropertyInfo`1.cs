namespace System.Text.Json.Serialization.Metadata;

internal sealed class JsonPropertyInfo`1 : JsonPropertyInfo
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Action<object, T> typedSetter; //Field offset: 0x0

		public <>c__DisplayClass10_0() { }

		internal void <SetSetter>b__0(object obj, object value) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_1
	{
		public Action<object, object> untypedSet; //Field offset: 0x0

		public <>c__DisplayClass10_1() { }

		internal void <SetSetter>b__1(object obj, T value) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public Func<object, T, bool> typedPredicate; //Field offset: 0x0

		public <>c__DisplayClass15_0() { }

		internal bool <SetShouldSerialize>b__0(object obj, object value) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_1
	{
		public Func<object, object, bool> untypedPredicate; //Field offset: 0x0

		public <>c__DisplayClass15_1() { }

		internal bool <SetShouldSerialize>b__1(object obj, T value) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public Func<object, T> typedGetter; //Field offset: 0x0

		public <>c__DisplayClass9_0() { }

		internal object <SetGetter>b__0(object obj) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_1
	{
		public Func<object, object> untypedGet; //Field offset: 0x0

		public <>c__DisplayClass9_1() { }

		internal T <SetGetter>b__1(object obj) { }

	}

	[CompilerGenerated]
	private static class <>O
	{
		public static Func<object, T, bool> <0>__ShouldSerializeIgnoreConditionNever; //Field offset: 0x0
		public static Func<object, T, bool> <1>__ShouldSerializeIgnoreConditionAlways; //Field offset: 0x0
		public static Func<object, T, bool> <2>__ShouldSerializeIgnoreWhenWritingDefault; //Field offset: 0x0

	}

	private Func<object, T> _typedGet; //Field offset: 0x0
	private Action<object, T> _typedSet; //Field offset: 0x0
	private Func<object, T, bool> _shouldSerializeTyped; //Field offset: 0x0
	private JsonConverter<T> _typedEffectiveConverter; //Field offset: 0x0

	internal JsonConverter<T> EffectiveConverter
	{
		 get { } //Length: 8
	}

	internal Func<object, T> Get
	{
		 get { } //Length: 8
		 set { } //Length: 38
	}

	internal override bool PropertyTypeCanBeNull
	{
		 get { } //Length: 3
	}

	internal Action<object, T> Set
	{
		 set { } //Length: 38
	}

	internal Func<object, T, bool> ShouldSerialize
	{
		 get { } //Length: 8
		 set { } //Length: 38
	}

	internal JsonPropertyInfo`1(Type declaringType, JsonTypeInfo declaringTypeInfo, JsonSerializerOptions options) { }

	[CompilerGenerated]
	internal static bool <ConfigureIgnoreCondition>g__ShouldSerializeIgnoreConditionAlways|31_1(object _, T value) { }

	[CompilerGenerated]
	internal static bool <ConfigureIgnoreCondition>g__ShouldSerializeIgnoreConditionNever|31_0(object _, T value) { }

	[CompilerGenerated]
	internal static bool <ConfigureIgnoreCondition>g__ShouldSerializeIgnoreWhenWritingDefault|31_2(object _, T value) { }

	private protected override void ConfigureIgnoreCondition(Nullable<JsonIgnoreCondition> ignoreCondition) { }

	internal override JsonParameterInfo CreateJsonParameterInfo(JsonParameterInfoValues parameterInfoValues) { }

	private protected override void DetermineEffectiveConverter(JsonTypeInfo jsonTypeInfo) { }

	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	internal override void DetermineReflectionPropertyAccessors(MemberInfo memberInfo, bool useNonPublicAccessors) { }

	internal JsonConverter<T> get_EffectiveConverter() { }

	internal Func<object, T> get_Get() { }

	internal override bool get_PropertyTypeCanBeNull() { }

	internal Func<object, T, bool> get_ShouldSerialize() { }

	internal override bool GetMemberAndWriteJson(object obj, ref WriteStack state, Utf8JsonWriter writer) { }

	internal override bool GetMemberAndWriteJsonExtensionData(object obj, ref WriteStack state, Utf8JsonWriter writer) { }

	private static bool IsDefaultValue(T value) { }

	internal void set_Get(Func<object, T> value) { }

	internal void set_Set(Action<object, T> value) { }

	internal void set_ShouldSerialize(Func<object, T, bool> value) { }

	private protected override void SetGetter(Delegate getter) { }

	private protected override void SetSetter(Delegate setter) { }

	private protected override void SetShouldSerialize(Delegate predicate) { }

}
