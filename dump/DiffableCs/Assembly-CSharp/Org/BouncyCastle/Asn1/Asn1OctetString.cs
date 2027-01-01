namespace Org.BouncyCastle.Asn1;

public abstract class Asn1OctetString : Asn1Object, Asn1OctetStringParser, IAsn1Convertible
{
	internal byte[] str; //Field offset: 0x10

	public Asn1OctetStringParser Parser
	{
		 get { } //Length: 4
	}

	internal Asn1OctetString(byte[] str) { }

	internal Asn1OctetString(Asn1Encodable obj) { }

	protected override bool Asn1Equals(Asn1Object asn1Object) { }

	protected override int Asn1GetHashCode() { }

	public Asn1OctetStringParser get_Parser() { }

	public static Asn1OctetString GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public static Asn1OctetString GetInstance(object obj) { }

	public virtual byte[] GetOctets() { }

	public Stream GetOctetStream() { }

	public override string ToString() { }

}
