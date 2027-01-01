namespace Org.BouncyCastle.Asn1;

public class DerVideotexString : DerStringBase
{
	private readonly byte[] mString; //Field offset: 0x10

	public DerVideotexString(byte[] encoding) { }

	protected override bool Asn1Equals(Asn1Object asn1Object) { }

	protected override int Asn1GetHashCode() { }

	internal override void Encode(DerOutputStream derOut) { }

	public static DerVideotexString GetInstance(object obj) { }

	public static DerVideotexString GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public byte[] GetOctets() { }

	public override string GetString() { }

}
