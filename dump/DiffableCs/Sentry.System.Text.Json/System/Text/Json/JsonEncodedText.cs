namespace System.Text.Json;

[IsReadOnly]
internal struct JsonEncodedText : IEquatable<JsonEncodedText>
{
	internal readonly byte[] _utf8Value; //Field offset: 0x0
	internal readonly string _value; //Field offset: 0x8

	public ReadOnlySpan<byte> EncodedUtf8Bytes
	{
		 get { } //Length: 86
	}

	private JsonEncodedText(byte[] utf8Value) { }

	[NullableContext(1)]
	public static JsonEncodedText Encode(string value, JavaScriptEncoder encoder = null) { }

	public static JsonEncodedText Encode(ReadOnlySpan<char> value, JavaScriptEncoder encoder = null) { }

	private static JsonEncodedText EncodeHelper(ReadOnlySpan<byte> utf8Value, JavaScriptEncoder encoder) { }

	public bool Equals(JsonEncodedText other) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public ReadOnlySpan<byte> get_EncodedUtf8Bytes() { }

	public override int GetHashCode() { }

	[NullableContext(1)]
	public override string ToString() { }

	private static JsonEncodedText TranscodeAndEncode(ReadOnlySpan<char> value, JavaScriptEncoder encoder) { }

}
