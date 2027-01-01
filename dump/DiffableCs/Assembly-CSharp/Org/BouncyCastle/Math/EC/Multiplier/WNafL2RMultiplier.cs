namespace Org.BouncyCastle.Math.EC.Multiplier;

public class WNafL2RMultiplier : AbstractECMultiplier
{

	public WNafL2RMultiplier() { }

	protected virtual int GetWindowSize(int bits) { }

	protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k) { }

}
