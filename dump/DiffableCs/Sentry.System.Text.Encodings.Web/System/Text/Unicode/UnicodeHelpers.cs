namespace System.Text.Unicode;

internal static class UnicodeHelpers
{

	private static ReadOnlySpan<byte> DefinedCharsBitmapSpan
	{
		 get { } //Length: 76
	}

	private static ReadOnlySpan<byte> get_DefinedCharsBitmapSpan() { }

	internal static ReadOnlySpan<byte> GetDefinedBmpCodePointsBitmapLittleEndian() { }

	internal static void GetUtf16SurrogatePairFromAstralScalarValue(uint scalar, out char highSurrogate, out char lowSurrogate) { }

	internal static int GetUtf8RepresentationForScalarValue(uint scalar) { }

}
