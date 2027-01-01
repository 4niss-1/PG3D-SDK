namespace Org.BouncyCastle.Math.EC;

public abstract class AbstractF2mPoint : ECPointBase
{

	protected AbstractF2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	protected AbstractF2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	protected override bool SatisfiesCurveEquation() { }

	public override ECPoint ScaleX(ECFieldElement scale) { }

	public override ECPoint ScaleY(ECFieldElement scale) { }

	public override ECPoint Subtract(ECPoint b) { }

	public virtual AbstractF2mPoint Tau() { }

	public virtual AbstractF2mPoint TauPow(int pow) { }

}
