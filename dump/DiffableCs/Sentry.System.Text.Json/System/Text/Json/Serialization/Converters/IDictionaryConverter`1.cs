namespace System.Text.Json.Serialization.Converters;

internal sealed class IDictionaryConverter`1
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TDictionary> <>9; //Field offset: 0x0
		public static Func<object> <>9__5_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal object <ConfigureJsonTypeInfo>b__5_0() { }

	}


	internal override bool CanPopulate
	{
		 get { } //Length: 3
	}

	public IDictionaryConverter`1() { }

	internal override void ConfigureJsonTypeInfo(JsonTypeInfo jsonTypeInfo, JsonSerializerOptions options) { }

	internal override bool get_CanPopulate() { }

	protected internal override bool OnWriteResume(Utf8JsonWriter writer, TDictionary value, JsonSerializerOptions options, ref WriteStack state) { }

}
