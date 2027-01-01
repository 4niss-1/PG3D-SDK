namespace Org.BouncyCastle.Utilities;

public abstract class BigIntegers
{
	private const int MaxIterations; //Field offset: 0x0

	protected BigIntegers() { }

	public static byte[] AsUnsignedByteArray(BigInteger n) { }

	public static byte[] AsUnsignedByteArray(int length, BigInteger n) { }

	public static BigInteger CreateRandomInRange(BigInteger min, BigInteger max, SecureRandom random) { }

}
