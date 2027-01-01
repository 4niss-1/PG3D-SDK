namespace Org.BouncyCastle.Asn1.X509;

public class DigestInfo : Asn1Encodable
{
	private readonly byte[] digest; //Field offset: 0x10
	private readonly AlgorithmIdentifier algID; //Field offset: 0x18

	public AlgorithmIdentifier AlgorithmID
	{
		 get { } //Length: 5
	}

	public DigestInfo(AlgorithmIdentifier algID, byte[] digest) { }

	private DigestInfo(Asn1Sequence seq) { }

	public AlgorithmIdentifier get_AlgorithmID() { }

	public byte[] GetDigest() { }

	public static DigestInfo GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static DigestInfo GetInstance(object obj) { }

	public override Asn1Object ToAsn1Object() { }

}
