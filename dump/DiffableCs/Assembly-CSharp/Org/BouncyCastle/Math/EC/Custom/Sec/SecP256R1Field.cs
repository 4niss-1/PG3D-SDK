namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecP256R1Field
{
	internal static readonly uint[] P; //Field offset: 0x0
	internal const uint P7; //Field offset: 0x0
	internal const uint PExt15; //Field offset: 0x0
	internal static readonly uint[] PExt; //Field offset: 0x8

	private static SecP256R1Field() { }

	public SecP256R1Field() { }

	public static void Add(uint[] x, uint[] y, uint[] z) { }

	public static void AddExt(uint[] xx, uint[] yy, uint[] zz) { }

	public static void AddOne(uint[] x, uint[] z) { }

	private static void AddPInvTo(uint[] z) { }

	public static uint[] FromBigInteger(BigInteger x) { }

	public static void Half(uint[] x, uint[] z) { }

	public static void Multiply(uint[] x, uint[] y, uint[] z) { }

	public static void MultiplyAddToExt(uint[] x, uint[] y, uint[] zz) { }

	public static void Negate(uint[] x, uint[] z) { }

	public static void Reduce(uint[] xx, uint[] z) { }

	public static void Reduce32(uint x, uint[] z) { }

	public static void Square(uint[] x, uint[] z) { }

	public static void SquareN(uint[] x, int n, uint[] z) { }

	private static void SubPInvFrom(uint[] z) { }

	public static void Subtract(uint[] x, uint[] y, uint[] z) { }

	public static void SubtractExt(uint[] xx, uint[] yy, uint[] zz) { }

	public static void Twice(uint[] x, uint[] z) { }

}
