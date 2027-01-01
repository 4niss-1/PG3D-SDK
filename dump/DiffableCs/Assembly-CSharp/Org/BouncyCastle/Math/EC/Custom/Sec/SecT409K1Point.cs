namespace Org.BouncyCastle.Math.EC.Custom.Sec;

internal class SecT409K1Point : AbstractF2mPoint
{

	protected internal override bool CompressionYTilde
	{
		 get { } //Length: 136
	}

	public override ECFieldElement YCoord
	{
		 get { } //Length: 265
	}

	public SecT409K1Point(ECCurve curve, ECFieldElement x, ECFieldElement y) { }

	public SecT409K1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal SecT409K1Point(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	public override ECPoint Add(ECPoint b) { }

	protected override ECPoint Detach() { }

	protected internal override bool get_CompressionYTilde() { }

	public override ECFieldElement get_YCoord() { }

	public override ECPoint Negate() { }

	public override ECPoint Twice() { }

	public override ECPoint TwicePlus(ECPoint b) { }

}
