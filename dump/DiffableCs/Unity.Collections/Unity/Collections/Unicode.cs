namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
public struct Unicode
{
	[GenerateTestsForBurstCompatibility]
	public struct Rune
	{
		public int value; //Field offset: 0x0

		[ExcludeFromBurstCompatTesting("Takes managed object")]
		public override bool Equals(object obj) { }

		public override int GetHashCode() { }

	}


	public static Rune ReplacementCharacter
	{
		 get { } //Length: 6
	}

	public static Rune get_ReplacementCharacter() { }

	public static bool IsValidCodePoint(int codepoint) { }

	public static bool NotTrailer(byte b) { }

	public static ConversionError UcsToUtf16(char* buffer, ref int index, int capacity, Rune rune) { }

	public static ConversionError Utf8ToUcs(out Rune rune, byte* buffer, ref int index, int capacity) { }

	public static ConversionError Utf8ToUtf16(byte* utf8Buffer, int utf8Length, char* utf16Buffer, out int utf16Length, int utf16Capacity) { }

}
