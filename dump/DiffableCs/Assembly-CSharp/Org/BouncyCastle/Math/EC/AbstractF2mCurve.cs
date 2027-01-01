namespace Org.BouncyCastle.Math.EC;

public abstract class AbstractF2mCurve : ECCurve
{
	private BigInteger[] si; //Field offset: 0x50

	public virtual bool IsKoblitz
	{
		 get { } //Length: 142
	}

	protected AbstractF2mCurve(int m, int k1, int k2, int k3) { }

	private static IFiniteField BuildField(int m, int k1, int k2, int k3) { }

	public override ECPoint CreatePoint(BigInteger x, BigInteger y, bool withCompression) { }

	protected override ECPoint DecompressPoint(int yTilde, BigInteger X1) { }

	public virtual bool get_IsKoblitz() { }

	internal virtual BigInteger[] GetSi() { }

	public static BigInteger Inverse(int m, int[] ks, BigInteger x) { }

	public override bool IsValidFieldElement(BigInteger x) { }

	private ECFieldElement SolveQuadradicEquation(ECFieldElement beta) { }

}
