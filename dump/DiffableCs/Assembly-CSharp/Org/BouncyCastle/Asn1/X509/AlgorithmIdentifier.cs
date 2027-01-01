namespace Org.BouncyCastle.Asn1.X509;

public class AlgorithmIdentifier : Asn1Encodable
{
	private readonly DerObjectIdentifier algorithm; //Field offset: 0x10
	private readonly Asn1Encodable parameters; //Field offset: 0x18

	public virtual DerObjectIdentifier Algorithm
	{
		 get { } //Length: 5
	}

	[Obsolete("Use 'Algorithm' property instead")]
	public virtual DerObjectIdentifier ObjectID
	{
		 get { } //Length: 5
	}

	public virtual Asn1Encodable Parameters
	{
		 get { } //Length: 5
	}

	public AlgorithmIdentifier(DerObjectIdentifier algorithm) { }

	[Obsolete("Use version taking a DerObjectIdentifier")]
	public AlgorithmIdentifier(string algorithm) { }

	public AlgorithmIdentifier(DerObjectIdentifier algorithm, Asn1Encodable parameters) { }

	internal AlgorithmIdentifier(Asn1Sequence seq) { }

	public virtual DerObjectIdentifier get_Algorithm() { }

	public virtual DerObjectIdentifier get_ObjectID() { }

	public virtual Asn1Encodable get_Parameters() { }

	public static AlgorithmIdentifier GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static AlgorithmIdentifier GetInstance(object obj) { }

	public override Asn1Object ToAsn1Object() { }

}
