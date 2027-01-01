namespace Org.BouncyCastle.Math.Raw;

internal abstract class Mod
{
	private static readonly SecureRandom RandomSource; //Field offset: 0x0

	private static Mod() { }

	protected Mod() { }

	public static void Add(uint[] p, uint[] x, uint[] y, uint[] z) { }

	private static int GetTrailingZeroes(uint x) { }

	private static void InversionResult(uint[] p, int ac, uint[] a, uint[] z) { }

	private static void InversionStep(uint[] p, uint[] u, int uLen, uint[] x, ref int xc) { }

	public static void Invert(uint[] p, uint[] x, uint[] z) { }

	public static uint[] Random(uint[] p) { }

	public static void Subtract(uint[] p, uint[] x, uint[] y, uint[] z) { }

}
