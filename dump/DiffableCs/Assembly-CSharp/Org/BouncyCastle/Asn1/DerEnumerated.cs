namespace Org.BouncyCastle.Asn1;

public class DerEnumerated : Asn1Object
{
	private static readonly DerEnumerated[] cache; //Field offset: 0x0
	private readonly byte[] bytes; //Field offset: 0x10

	public BigInteger Value
	{
		 get { } //Length: 88
	}

	private static DerEnumerated() { }

	public DerEnumerated(int val) { }

	public DerEnumerated(BigInteger val) { }

	public DerEnumerated(byte[] bytes) { }

	protected override bool Asn1Equals(Asn1Object asn1Object) { }

	protected override int Asn1GetHashCode() { }

	internal override void Encode(DerOutputStream derOut) { }

	internal static DerEnumerated FromOctetString(byte[] enc) { }

	public BigInteger get_Value() { }

	public static DerEnumerated GetInstance(object obj) { }

	public static DerEnumerated GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

}
