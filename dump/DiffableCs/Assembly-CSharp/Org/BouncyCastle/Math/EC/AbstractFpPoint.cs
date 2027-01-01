namespace Org.BouncyCastle.Math.EC;

public abstract class AbstractFpPoint : ECPointBase
{

	protected internal override bool CompressionYTilde
	{
		 get { } //Length: 60
	}

	protected AbstractFpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	protected AbstractFpPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	protected internal override bool get_CompressionYTilde() { }

	protected override bool SatisfiesCurveEquation() { }

	public override ECPoint Subtract(ECPoint b) { }

}
