namespace Org.BouncyCastle.Asn1.X9;

public class X9Curve : Asn1Encodable
{
	private readonly ECCurve curve; //Field offset: 0x10
	private readonly byte[] seed; //Field offset: 0x18
	private readonly DerObjectIdentifier fieldIdentifier; //Field offset: 0x20

	public ECCurve Curve
	{
		 get { } //Length: 5
	}

	public X9Curve(ECCurve curve) { }

	public X9Curve(ECCurve curve, byte[] seed) { }

	public X9Curve(X9FieldID fieldID, Asn1Sequence seq) { }

	public ECCurve get_Curve() { }

	public byte[] GetSeed() { }

	public override Asn1Object ToAsn1Object() { }

}
