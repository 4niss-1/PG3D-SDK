namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecT571Field
{
	private const ulong M59; //Field offset: 0x0
	private const ulong RM; //Field offset: 0x0
	private static readonly ulong[] ROOT_Z; //Field offset: 0x0

	private static SecT571Field() { }

	public SecT571Field() { }

	public static void Add(ulong[] x, ulong[] y, ulong[] z) { }

	private static void Add(ulong[] x, int xOff, ulong[] y, int yOff, ulong[] z, int zOff) { }

	private static void AddBothTo(ulong[] x, int xOff, ulong[] y, int yOff, ulong[] z, int zOff) { }

	public static void AddExt(ulong[] xx, ulong[] yy, ulong[] zz) { }

	public static void AddOne(ulong[] x, ulong[] z) { }

	public static ulong[] FromBigInteger(BigInteger x) { }

	protected static void ImplMultiply(ulong[] x, ulong[] y, ulong[] zz) { }

	protected static void ImplMulwAcc(ulong[] xs, ulong y, ulong[] z, int zOff) { }

	protected static void ImplSquare(ulong[] x, ulong[] zz) { }

	public static void Invert(ulong[] x, ulong[] z) { }

	public static void Multiply(ulong[] x, ulong[] y, ulong[] z) { }

	public static void MultiplyAddToExt(ulong[] x, ulong[] y, ulong[] zz) { }

	public static void Reduce(ulong[] xx, ulong[] z) { }

	public static void Reduce5(ulong[] z, int zOff) { }

	public static void Sqrt(ulong[] x, ulong[] z) { }

	public static void Square(ulong[] x, ulong[] z) { }

	public static void SquareAddToExt(ulong[] x, ulong[] zz) { }

	public static void SquareN(ulong[] x, int n, ulong[] z) { }

	public static uint Trace(ulong[] x) { }

}
