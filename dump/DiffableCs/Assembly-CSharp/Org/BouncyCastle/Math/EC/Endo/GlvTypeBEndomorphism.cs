namespace Org.BouncyCastle.Math.EC.Endo;

public class GlvTypeBEndomorphism : GlvEndomorphism, ECEndomorphism
{
	protected readonly ECCurve m_curve; //Field offset: 0x10
	protected readonly GlvTypeBParameters m_parameters; //Field offset: 0x18
	protected readonly ECPointMap m_pointMap; //Field offset: 0x20

	public virtual bool HasEfficientPointMap
	{
		 get { } //Length: 3
	}

	public virtual ECPointMap PointMap
	{
		 get { } //Length: 5
	}

	public GlvTypeBEndomorphism(ECCurve curve, GlvTypeBParameters parameters) { }

	protected virtual BigInteger CalculateB(BigInteger k, BigInteger g, int t) { }

	public virtual BigInteger[] DecomposeScalar(BigInteger k) { }

	public virtual bool get_HasEfficientPointMap() { }

	public virtual ECPointMap get_PointMap() { }

}
