namespace System.Reflection.Internal;

[Extension]
internal static class EncodingHelper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal byte[] <.cctor>b__16_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public String_CreateStringFromEncoding createStringFromEncoding; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal string <LoadGetStringPlatform>b__0(Encoding encoding, byte* bytes, int byteCount) { }

	}

	internal delegate Encoding_GetString
	{

		public Encoding_GetString(object object, nint method) { }

		[NullableContext(1)]
		public virtual string Invoke(Encoding encoding, byte* bytes, int byteCount) { }

	}

	private delegate String_CreateStringFromEncoding
	{

		public String_CreateStringFromEncoding(object object, nint method) { }

		public virtual string Invoke(byte* bytes, int byteCount, Encoding encoding) { }

	}

	private static readonly ObjectPool<byte[]> s_pool; //Field offset: 0x0
	private static Encoding_GetString s_getStringPlatform; //Field offset: 0x8

	private static EncodingHelper() { }

	private static byte[] AcquireBuffer(int byteCount) { }

	[NullableContext(1)]
	public static string DecodeUtf8(byte* bytes, int byteCount, byte[] prefix, MetadataStringDecoder utf8Decoder) { }

	private static string DecodeUtf8Prefixed(byte* bytes, int byteCount, byte[] prefix, MetadataStringDecoder utf8Decoder) { }

	private static string GetStringUsingCreateStringFromEncoding(String_CreateStringFromEncoding createStringFromEncoding, byte* bytes, int byteCount, Encoding encoding) { }

	private static Encoding_GetString LoadGetStringPlatform() { }

	private static void ReleaseBuffer(byte[] buffer) { }

}
