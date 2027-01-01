namespace Org.BouncyCastle.Math.EC.Custom.Djb;

internal class Curve25519Point : AbstractFpPoint
{

	public Curve25519Point(ECCurve curve, ECFieldElement x, ECFieldElement y) { }

	public Curve25519Point(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal Curve25519Point(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public override ECPoint Add(ECPoint b) { }

	protected virtual Curve25519FieldElement CalculateJacobianModifiedW(Curve25519FieldElement Z, uint[] ZSquared) { }

	protected override ECPoint Detach() { }

	protected virtual Curve25519FieldElement GetJacobianModifiedW() { }

	public override ECFieldElement GetZCoord(int index) { }

	public override ECPoint Negate() { }

	public override ECPoint ThreeTimes() { }

	public override ECPoint Twice() { }

	protected virtual Curve25519Point TwiceJacobianModified(bool calculateW) { }

	public override ECPoint TwicePlus(ECPoint b) { }

}
