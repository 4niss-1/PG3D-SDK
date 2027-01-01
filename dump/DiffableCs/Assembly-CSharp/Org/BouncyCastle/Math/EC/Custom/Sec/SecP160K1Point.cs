namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecP160K1Point : AbstractFpPoint
{

	public SecP160K1Point(ECCurve curve, ECFieldElement x, ECFieldElement y) { }

	public SecP160K1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal SecP160K1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public override ECPoint Add(ECPoint b) { }

	protected override ECPoint Detach() { }

	public override ECPoint Negate() { }

	public override ECPoint ThreeTimes() { }

	public override ECPoint Twice() { }

	public override ECPoint TwicePlus(ECPoint b) { }

}
