namespace UnityEngine;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UnityWebRequestWWWModule"})]
internal class WWWTranscoder
{
	private static byte[] ucHexChars; //Field offset: 0x0
	private static byte[] lcHexChars; //Field offset: 0x8
	private static byte urlEscapeChar; //Field offset: 0x10
	private static byte[] urlSpace; //Field offset: 0x18
	private static byte[] dataSpace; //Field offset: 0x20
	private static byte[] urlForbidden; //Field offset: 0x28
	private static byte qpEscapeChar; //Field offset: 0x30
	private static byte[] qpSpace; //Field offset: 0x38
	private static byte[] qpForbidden; //Field offset: 0x40

	private static WWWTranscoder() { }

	private static void Byte2Hex(byte b, byte[] hexChars, out byte byte0, out byte byte1) { }

	private static bool ByteArrayContains(byte[] array, byte b) { }

	private static bool ByteSubArrayEquals(byte[] array, int index, byte[] comperand) { }

	public static string DataEncode(string toEncode, Encoding e) { }

	public static byte[] DataEncode(byte[] toEncode) { }

	public static byte[] Decode(byte[] input, byte escapeChar, byte[] space) { }

	public static byte[] Encode(byte[] input, byte escapeChar, byte[] space, byte[] forbidden, bool uppercase) { }

	private static byte Hex2Byte(byte[] b, int offset) { }

	public static string QPEncode(string toEncode, Encoding e) { }

	public static bool SevenBitClean(string s, Encoding e) { }

	public static bool SevenBitClean(byte* input, int inputLength) { }

	public static byte[] URLDecode(byte[] toEncode) { }

	public static byte[] URLEncode(byte[] toEncode) { }

}
