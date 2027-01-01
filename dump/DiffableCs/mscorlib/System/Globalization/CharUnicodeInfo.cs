namespace System.Globalization;

public static class CharUnicodeInfo
{

	private static ReadOnlySpan<byte> CategoriesValue
	{
		 get { } //Length: 76
	}

	private static ReadOnlySpan<byte> CategoryLevel1Index
	{
		 get { } //Length: 76
	}

	private static ReadOnlySpan<byte> CategoryLevel2Index
	{
		 get { } //Length: 76
	}

	private static ReadOnlySpan<byte> CategoryLevel3Index
	{
		 get { } //Length: 76
	}

	private static ReadOnlySpan<byte> NumericLevel1Index
	{
		 get { } //Length: 76
	}

	private static ReadOnlySpan<byte> NumericLevel2Index
	{
		 get { } //Length: 76
	}

	private static ReadOnlySpan<byte> NumericLevel3Index
	{
		 get { } //Length: 76
	}

	private static ReadOnlySpan<byte> NumericValues
	{
		 get { } //Length: 76
	}

	private static ReadOnlySpan<byte> get_CategoriesValue() { }

	private static ReadOnlySpan<byte> get_CategoryLevel1Index() { }

	private static ReadOnlySpan<byte> get_CategoryLevel2Index() { }

	private static ReadOnlySpan<byte> get_CategoryLevel3Index() { }

	private static ReadOnlySpan<byte> get_NumericLevel1Index() { }

	private static ReadOnlySpan<byte> get_NumericLevel2Index() { }

	private static ReadOnlySpan<byte> get_NumericLevel3Index() { }

	private static ReadOnlySpan<byte> get_NumericValues() { }

	public static double GetNumericValue(char ch) { }

	public static UnicodeCategory GetUnicodeCategory(char ch) { }

	public static UnicodeCategory GetUnicodeCategory(string s, int index) { }

	public static UnicodeCategory GetUnicodeCategory(int codePoint) { }

	internal static int InternalConvertToUtf32(string s, int index) { }

	internal static int InternalConvertToUtf32(string s, int index, out int charLength) { }

	internal static byte InternalGetCategoryValue(int ch, int offset) { }

	internal static double InternalGetNumericValue(int ch) { }

	internal static UnicodeCategory InternalGetUnicodeCategory(string str, int index, out int charLength) { }

	internal static UnicodeCategory InternalGetUnicodeCategory(string value, int index) { }

	internal static bool IsCombiningCategory(UnicodeCategory uc) { }

	internal static bool IsWhiteSpace(string s, int index) { }

	internal static bool IsWhiteSpace(char c) { }

}
