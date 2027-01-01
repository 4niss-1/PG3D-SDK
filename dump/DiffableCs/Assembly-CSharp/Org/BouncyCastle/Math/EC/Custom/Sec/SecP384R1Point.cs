namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecP384R1Point : AbstractFpPoint
{

	public SecP384R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y) { }

	public SecP384R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal SecP384R1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public override ECPoint Add(ECPoint b) { }

	protected override ECPoint Detach() { }

	public override ECPoint Negate() { }

	public override ECPoint ThreeTimes() { }

	public override ECPoint Twice() { }

	public override ECPoint TwicePlus(ECPoint b) { }

}
