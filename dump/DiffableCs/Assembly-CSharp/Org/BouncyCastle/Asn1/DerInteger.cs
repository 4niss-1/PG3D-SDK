namespace Org.BouncyCastle.Asn1;

public class DerInteger : Asn1Object
{
	private readonly byte[] bytes; //Field offset: 0x10

	public BigInteger PositiveValue
	{
		 get { } //Length: 93
	}

	public BigInteger Value
	{
		 get { } //Length: 88
	}

	public DerInteger(int value) { }

	public DerInteger(BigInteger value) { }

	public DerInteger(byte[] bytes) { }

	protected override bool Asn1Equals(Asn1Object asn1Object) { }

	protected override int Asn1GetHashCode() { }

	internal override void Encode(DerOutputStream derOut) { }

	public BigInteger get_PositiveValue() { }

	public BigInteger get_Value() { }

	public static DerInteger GetInstance(object obj) { }

	public static DerInteger GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public override string ToString() { }

}
