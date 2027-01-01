namespace Org.BouncyCastle.Asn1;

public class DerNull : Asn1Null
{
	public static readonly DerNull Instance; //Field offset: 0x0
	private byte[] zeroBytes; //Field offset: 0x10

	private static DerNull() { }

	[Obsolete("Use static Instance object")]
	public DerNull() { }

	protected internal DerNull(int dummy) { }

	protected override bool Asn1Equals(Asn1Object asn1Object) { }

	protected override int Asn1GetHashCode() { }

	internal override void Encode(DerOutputStream derOut) { }

}
