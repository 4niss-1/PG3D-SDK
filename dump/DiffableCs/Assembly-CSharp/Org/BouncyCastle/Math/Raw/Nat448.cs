namespace Org.BouncyCastle.Math.Raw;

internal abstract class Nat448
{

	protected Nat448() { }

	public static void Copy64(ulong[] x, ulong[] z) { }

	public static ulong[] Create64() { }

	public static ulong[] CreateExt64() { }

	public static bool Eq64(ulong[] x, ulong[] y) { }

	public static ulong[] FromBigInteger64(BigInteger x) { }

	public static bool IsOne64(ulong[] x) { }

	public static bool IsZero64(ulong[] x) { }

	public static BigInteger ToBigInteger64(ulong[] x) { }

}
