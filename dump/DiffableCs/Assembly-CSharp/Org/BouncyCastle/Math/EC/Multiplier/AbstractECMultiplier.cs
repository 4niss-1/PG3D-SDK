namespace Org.BouncyCastle.Math.EC.Multiplier;

public abstract class AbstractECMultiplier : ECMultiplier
{

	protected AbstractECMultiplier() { }

	public virtual ECPoint Multiply(ECPoint p, BigInteger k) { }

	protected abstract ECPoint MultiplyPositive(ECPoint p, BigInteger k) { }

}
