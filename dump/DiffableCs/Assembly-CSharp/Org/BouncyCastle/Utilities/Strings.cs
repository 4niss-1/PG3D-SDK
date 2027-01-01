namespace Org.BouncyCastle.Utilities;

public abstract class Strings
{

	protected Strings() { }

	public static string FromAsciiByteArray(byte[] bytes) { }

	public static string FromByteArray(byte[] bs) { }

	public static string FromUtf8ByteArray(byte[] bytes) { }

	internal static bool IsOneOf(string s, string[] candidates) { }

	public static byte[] ToAsciiByteArray(char[] cs) { }

	public static byte[] ToAsciiByteArray(string s) { }

	public static byte[] ToByteArray(char[] cs) { }

	public static byte[] ToByteArray(string s) { }

	public static byte[] ToUtf8ByteArray(char[] cs) { }

	public static byte[] ToUtf8ByteArray(string s) { }

}
