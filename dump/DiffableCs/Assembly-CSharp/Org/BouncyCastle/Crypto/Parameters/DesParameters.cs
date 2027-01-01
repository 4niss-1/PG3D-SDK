namespace Org.BouncyCastle.Crypto.Parameters;

public class DesParameters : KeyParameter
{
	public const int DesKeyLength; //Field offset: 0x0
	private const int N_DES_WEAK_KEYS; //Field offset: 0x0
	private static readonly byte[] DES_weak_keys; //Field offset: 0x0

	private static DesParameters() { }

	public DesParameters(byte[] key) { }

	public DesParameters(byte[] key, int keyOff, int keyLen) { }

	public static bool IsWeakKey(byte[] key, int offset) { }

	public static bool IsWeakKey(byte[] key) { }

	public static byte SetOddParity(byte b) { }

	public static void SetOddParity(byte[] bytes) { }

	public static void SetOddParity(byte[] bytes, int off, int len) { }

}
