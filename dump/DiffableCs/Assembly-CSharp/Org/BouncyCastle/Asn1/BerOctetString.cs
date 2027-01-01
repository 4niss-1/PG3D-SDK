namespace Org.BouncyCastle.Asn1;

public class BerOctetString : DerOctetString, IEnumerable
{
	private const int MaxLength; //Field offset: 0x0
	private readonly IEnumerable octs; //Field offset: 0x18

	public BerOctetString(byte[] str) { }

	public BerOctetString(IEnumerable octets) { }

	public BerOctetString(Asn1Object obj) { }

	public BerOctetString(Asn1Encodable obj) { }

	internal override void Encode(DerOutputStream derOut) { }

	public static BerOctetString FromSequence(Asn1Sequence seq) { }

	private IList GenerateOcts() { }

	public IEnumerator GetEnumerator() { }

	[Obsolete("Use GetEnumerator() instead")]
	public IEnumerator GetObjects() { }

	public override byte[] GetOctets() { }

	private static byte[] ToBytes(IEnumerable octs) { }

}
