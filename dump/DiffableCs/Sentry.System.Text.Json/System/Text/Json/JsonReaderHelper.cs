namespace System.Text.Json;

[Extension]
internal static class JsonReaderHelper
{
	public static readonly UTF8Encoding s_utf8Encoding; //Field offset: 0x0

	private static JsonReaderHelper() { }

	[Extension]
	public static bool ContainsSpecialCharacters(ReadOnlySpan<char> text) { }

	public static ValueTuple<int, int> CountNewLines(ReadOnlySpan<byte> data) { }

	internal static string GetTextFromUtf8(ReadOnlySpan<byte> utf8Text) { }

	public static string GetUnescapedString(ReadOnlySpan<byte> utf8Source) { }

	internal static int GetUtf8ByteCount(ReadOnlySpan<char> text) { }

	internal static int GetUtf8FromText(ReadOnlySpan<char> text, Span<byte> dest) { }

	[Extension]
	public static int IndexOfQuoteOrAnyControlOrBackSlash(ReadOnlySpan<byte> span) { }

	public static bool IsHexDigit(byte nextByte) { }

	public static bool IsTokenTypePrimitive(JsonTokenType tokenType) { }

	private static int LocateFirstFoundByte(ulong match) { }

	private static int LocateFirstFoundByte(Vector<byte> match) { }

	[Extension]
	internal static JsonValueKind ToValueKind(JsonTokenType tokenType) { }

	public static string TranscodeHelper(ReadOnlySpan<byte> utf8Unescaped) { }

	private static bool TryEncodeToUtf8Bytes(uint scalar, Span<byte> utf8Destination, out int bytesWritten) { }

	public static bool TryGetEscapedDateTimeOffset(ReadOnlySpan<byte> source, out DateTimeOffset value) { }

	private static bool TryUnescape(ReadOnlySpan<byte> source, Span<byte> destination, int idx, out int written) { }

	internal static void Unescape(ReadOnlySpan<byte> source, Span<byte> destination, out int written) { }

	internal static void Unescape(ReadOnlySpan<byte> source, Span<byte> destination, int idx, out int written) { }

}
