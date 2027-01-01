namespace Org.BouncyCastle.Math.EC;

public class F2mPoint : AbstractF2mPoint
{

	protected internal override bool CompressionYTilde
	{
		 get { } //Length: 261
	}

	public override ECFieldElement YCoord
	{
		 get { } //Length: 327
	}

	public F2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y) { }

	public F2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) { }

	internal F2mPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) { }

	[Obsolete("Use ECCurve.Infinity property")]
	public F2mPoint(ECCurve curve) { }

	public override ECPoint Add(ECPoint b) { }

	protected override ECPoint Detach() { }

	protected internal override bool get_CompressionYTilde() { }

	public override ECFieldElement get_YCoord() { }

	public override ECPoint Negate() { }

	public override ECPoint Twice() { }

	public override ECPoint TwicePlus(ECPoint b) { }

}
