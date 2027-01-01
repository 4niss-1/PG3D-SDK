namespace Org.BouncyCastle.Math.EC;

public abstract class AbstractFpCurve : ECCurve
{

	protected AbstractFpCurve(BigInteger q) { }

	protected override ECPoint DecompressPoint(int yTilde, BigInteger X1) { }

	public override bool IsValidFieldElement(BigInteger x) { }

}
