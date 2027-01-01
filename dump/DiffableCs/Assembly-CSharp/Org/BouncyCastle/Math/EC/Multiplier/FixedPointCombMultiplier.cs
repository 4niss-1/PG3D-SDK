namespace Org.BouncyCastle.Math.EC.Multiplier;

public class FixedPointCombMultiplier : AbstractECMultiplier
{

	public FixedPointCombMultiplier() { }

	protected virtual int GetWidthForCombSize(int combSize) { }

	protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k) { }

}
