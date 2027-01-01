namespace Org.BouncyCastle.Math.EC.Custom.Djb;

internal class Curve25519Field
{
	internal static readonly uint[] P; //Field offset: 0x0
	private const uint P7; //Field offset: 0x0
	private const uint PInv; //Field offset: 0x0
	private static readonly uint[] PExt; //Field offset: 0x8

	private static Curve25519Field() { }

	public Curve25519Field() { }

	public static void Add(uint[] x, uint[] y, uint[] z) { }

	public static void AddExt(uint[] xx, uint[] yy, uint[] zz) { }

	public static void AddOne(uint[] x, uint[] z) { }

	private static uint AddPExtTo(uint[] zz) { }

	private static uint AddPTo(uint[] z) { }

	public static uint[] FromBigInteger(BigInteger x) { }

	public static void Half(uint[] x, uint[] z) { }

	public static void Multiply(uint[] x, uint[] y, uint[] z) { }

	public static void MultiplyAddToExt(uint[] x, uint[] y, uint[] zz) { }

	public static void Negate(uint[] x, uint[] z) { }

	public static void Reduce(uint[] xx, uint[] z) { }

	public static void Reduce27(uint x, uint[] z) { }

	public static void Square(uint[] x, uint[] z) { }

	public static void SquareN(uint[] x, int n, uint[] z) { }

	private static int SubPExtFrom(uint[] zz) { }

	private static int SubPFrom(uint[] z) { }

	public static void Subtract(uint[] x, uint[] y, uint[] z) { }

	public static void SubtractExt(uint[] xx, uint[] yy, uint[] zz) { }

	public static void Twice(uint[] x, uint[] z) { }

}
