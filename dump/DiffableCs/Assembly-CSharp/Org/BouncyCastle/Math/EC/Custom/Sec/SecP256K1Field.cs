namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecP256K1Field
{
	internal static readonly uint[] P; //Field offset: 0x0
	private const uint P7; //Field offset: 0x0
	private const uint PExt15; //Field offset: 0x0
	private const uint PInv33; //Field offset: 0x0
	internal static readonly uint[] PExt; //Field offset: 0x8
	private static readonly uint[] PExtInv; //Field offset: 0x10

	private static SecP256K1Field() { }

	public SecP256K1Field() { }

	public static void Add(uint[] x, uint[] y, uint[] z) { }

	public static void AddExt(uint[] xx, uint[] yy, uint[] zz) { }

	public static void AddOne(uint[] x, uint[] z) { }

	public static uint[] FromBigInteger(BigInteger x) { }

	public static void Half(uint[] x, uint[] z) { }

	public static void Multiply(uint[] x, uint[] y, uint[] z) { }

	public static void MultiplyAddToExt(uint[] x, uint[] y, uint[] zz) { }

	public static void Negate(uint[] x, uint[] z) { }

	public static void Reduce(uint[] xx, uint[] z) { }

	public static void Reduce32(uint x, uint[] z) { }

	public static void Square(uint[] x, uint[] z) { }

	public static void SquareN(uint[] x, int n, uint[] z) { }

	public static void Subtract(uint[] x, uint[] y, uint[] z) { }

	public static void SubtractExt(uint[] xx, uint[] yy, uint[] zz) { }

	public static void Twice(uint[] x, uint[] z) { }

}
