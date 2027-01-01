namespace Org.BouncyCastle.Crypto.Parameters;

public class DesEdeParameters : DesParameters
{
	public const int DesEdeKeyLength; //Field offset: 0x0

	public DesEdeParameters(byte[] key) { }

	public DesEdeParameters(byte[] key, int keyOff, int keyLen) { }

	private static byte[] FixKey(byte[] key, int keyOff, int keyLen) { }

	public static bool IsReal2Key(byte[] key, int offset) { }

	public static bool IsReal3Key(byte[] key, int offset) { }

	public static bool IsRealEdeKey(byte[] key, int offset) { }

	public static bool IsWeakKey(byte[] key, int offset, int length) { }

	public static bool IsWeakKey(byte[] key, int offset) { }

	public static bool IsWeakKey(byte[] key) { }

}
