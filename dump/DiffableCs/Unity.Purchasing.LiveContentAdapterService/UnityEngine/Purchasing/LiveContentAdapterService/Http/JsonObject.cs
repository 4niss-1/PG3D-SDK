namespace UnityEngine.Purchasing.LiveContentAdapterService.Http;

[JsonConverter(typeof(JsonObjectConverter))]
[Preserve]
internal class JsonObject : IDeserializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair<string, object>, string> <>9__8_0; //Field offset: 0x8
		public static Func<KeyValuePair<string, object>, IDeserializable> <>9__8_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <GetNewJsonObjectResponse>b__8_0(KeyValuePair<string, object> kv) { }

		internal IDeserializable <GetNewJsonObjectResponse>b__8_1(KeyValuePair<string, object> kv) { }

	}

	[Preserve]
	internal object obj; //Field offset: 0x10

	[Preserve]
	internal JsonObject(object obj) { }

	internal static Dictionary<string, IDeserializable> GetNewJsonObjectResponse(Dictionary<string, object> o) { }

}
