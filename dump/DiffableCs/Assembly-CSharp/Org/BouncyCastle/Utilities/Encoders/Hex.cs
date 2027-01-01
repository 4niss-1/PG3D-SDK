namespace Org.BouncyCastle.Utilities.Encoders;

public sealed class Hex
{
	private static readonly IEncoder encoder; //Field offset: 0x0

	private static Hex() { }

	private Hex() { }

	public static byte[] Decode(byte[] data) { }

	public static byte[] Decode(string data) { }

	public static int Decode(string data, Stream outStream) { }

	public static byte[] Encode(byte[] data) { }

	public static byte[] Encode(byte[] data, int off, int length) { }

	public static int Encode(byte[] data, Stream outStream) { }

	public static int Encode(byte[] data, int off, int length, Stream outStream) { }

	public static string ToHexString(byte[] data) { }

	public static string ToHexString(byte[] data, int off, int length) { }

}
