namespace System.Text.Json;

internal static class JsonWriterHelper
{
	private static readonly UTF8Encoding s_utf8Encoding; //Field offset: 0x0
	private static readonly StandardFormat s_dateTimeStandardFormat; //Field offset: 0x8
	private static readonly StandardFormat s_hexStandardFormat; //Field offset: 0xA

	private static ReadOnlySpan<byte> AllowList
	{
		 get { } //Length: 76
	}

	private static JsonWriterHelper() { }

	private static void EscapeNextBytes(byte value, Span<byte> destination, ref int written) { }

	private static void EscapeNextChars(char value, Span<char> destination, ref int written) { }

	public static void EscapeString(ReadOnlySpan<char> value, Span<char> destination, int indexOfFirstByteToEscape, JavaScriptEncoder encoder, out int written) { }

	private static void EscapeString(ReadOnlySpan<char> value, Span<char> destination, JavaScriptEncoder encoder, ref int written) { }

	public static void EscapeString(ReadOnlySpan<byte> value, Span<byte> destination, int indexOfFirstByteToEscape, JavaScriptEncoder encoder, out int written) { }

	private static void EscapeString(ReadOnlySpan<byte> value, Span<byte> destination, JavaScriptEncoder encoder, ref int written) { }

	private static ReadOnlySpan<byte> get_AllowList() { }

	public static int GetMaxEscapedLength(int textLength, int firstIndexToEscape) { }

	private static bool IsAsciiValue(char value) { }

	private static bool IsAsciiValue(byte value) { }

	public static int NeedsEscaping(ReadOnlySpan<char> value, JavaScriptEncoder encoder) { }

	public static int NeedsEscaping(ReadOnlySpan<byte> value, JavaScriptEncoder encoder) { }

	private static bool NeedsEscaping(byte value) { }

	private static bool NeedsEscapingNoBoundsCheck(char value) { }

	internal static OperationStatus ToUtf8(ReadOnlySpan<char> source, Span<byte> destination, out int written) { }

	public static void TrimDateTimeOffset(Span<byte> buffer, out int bytesWritten) { }

	public static void ValidateDouble(double value) { }

	internal static void ValidateNumber(ReadOnlySpan<byte> utf8FormattedNumber) { }

	public static void ValidateProperty(ReadOnlySpan<char> propertyName) { }

	public static void ValidateProperty(ReadOnlySpan<byte> propertyName) { }

	public static void ValidatePropertyAndValue(ReadOnlySpan<char> propertyName, ReadOnlySpan<char> value) { }

	public static void ValidateSingle(float value) { }

	public static void ValidateValue(ReadOnlySpan<char> value) { }

	public static void ValidateValue(ReadOnlySpan<byte> value) { }

	public static void WriteDateTimeOffsetTrimmed(Span<byte> buffer, DateTimeOffset value, out int bytesWritten) { }

	public static void WriteDateTimeTrimmed(Span<byte> buffer, DateTime value, out int bytesWritten) { }

	private static int WriteHex(int value, Span<char> destination, int written) { }

	public static void WriteIndentation(Span<byte> buffer, int indent) { }

}
