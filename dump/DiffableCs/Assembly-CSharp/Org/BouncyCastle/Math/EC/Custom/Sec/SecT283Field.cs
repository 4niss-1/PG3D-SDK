namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecT283Field
{
	private const ulong M27; //Field offset: 0x0
	private const ulong M57; //Field offset: 0x0
	private static readonly ulong[] ROOT_Z; //Field offset: 0x0

	private static SecT283Field() { }

	public SecT283Field() { }

	public static void Add(ulong[] x, ulong[] y, ulong[] z) { }

	public static void AddExt(ulong[] xx, ulong[] yy, ulong[] zz) { }

	public static void AddOne(ulong[] x, ulong[] z) { }

	public static ulong[] FromBigInteger(BigInteger x) { }

	protected static void ImplCompactExt(ulong[] zz) { }

	protected static void ImplExpand(ulong[] x, ulong[] z) { }

	protected static void ImplMultiply(ulong[] x, ulong[] y, ulong[] zz) { }

	protected static void ImplMulw(ulong x, ulong y, ulong[] z, int zOff) { }

	protected static void ImplSquare(ulong[] x, ulong[] zz) { }

	public static void Invert(ulong[] x, ulong[] z) { }

	public static void Multiply(ulong[] x, ulong[] y, ulong[] z) { }

	public static void MultiplyAddToExt(ulong[] x, ulong[] y, ulong[] zz) { }

	public static void Reduce(ulong[] xx, ulong[] z) { }

	public static void Reduce37(ulong[] z, int zOff) { }

	public static void Sqrt(ulong[] x, ulong[] z) { }

	public static void Square(ulong[] x, ulong[] z) { }

	public static void SquareAddToExt(ulong[] x, ulong[] zz) { }

	public static void SquareN(ulong[] x, int n, ulong[] z) { }

	public static uint Trace(ulong[] x) { }

}
