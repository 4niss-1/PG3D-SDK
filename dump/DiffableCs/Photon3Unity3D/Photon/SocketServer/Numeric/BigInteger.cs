namespace Photon.SocketServer.Numeric;

internal class BigInteger
{
	public static readonly int[] primesBelow2000; //Field offset: 0x0
	private uint[] data; //Field offset: 0x10
	public int dataLength; //Field offset: 0x18

	private static BigInteger() { }

	public BigInteger(uint[] inData) { }

	public BigInteger(byte[] inData) { }

	public BigInteger() { }

	public BigInteger(long value) { }

	public BigInteger(BigInteger bi) { }

	private BigInteger BarrettReduction(BigInteger x, BigInteger n, BigInteger constant) { }

	public int bitCount() { }

	public override bool Equals(object o) { }

	public static BigInteger GenerateRandom(int bits) { }

	public void genRandomBits(int bits, Random rand) { }

	public byte[] GetBytes() { }

	public override int GetHashCode() { }

	public BigInteger ModPow(BigInteger exp, BigInteger n) { }

	private static void multiByteDivide(BigInteger bi1, BigInteger bi2, BigInteger outQuotient, BigInteger outRemainder) { }

	public static BigInteger op_Addition(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_Division(BigInteger bi1, BigInteger bi2) { }

	public static bool op_Equality(BigInteger bi1, BigInteger bi2) { }

	public static bool op_GreaterThan(BigInteger bi1, BigInteger bi2) { }

	public static bool op_GreaterThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_Implicit(long value) { }

	public static BigInteger op_Implicit(int value) { }

	public static BigInteger op_LeftShift(BigInteger bi1, int shiftVal) { }

	public static bool op_LessThan(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_Modulus(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_Multiply(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_Subtraction(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_UnaryNegation(BigInteger bi1) { }

	private static int shiftLeft(uint[] buffer, int shiftVal) { }

	private static int shiftRight(uint[] buffer, int shiftVal) { }

	private static void singleByteDivide(BigInteger bi1, BigInteger bi2, BigInteger outQuotient, BigInteger outRemainder) { }

	public override string ToString() { }

	public string ToString(int radix) { }

}
