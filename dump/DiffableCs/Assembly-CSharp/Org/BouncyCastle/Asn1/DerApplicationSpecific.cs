namespace Org.BouncyCastle.Asn1;

public class DerApplicationSpecific : Asn1Object
{
	private readonly bool isConstructed; //Field offset: 0x10
	private readonly int tag; //Field offset: 0x14
	private readonly byte[] octets; //Field offset: 0x18

	public int ApplicationTag
	{
		 get { } //Length: 4
	}

	internal DerApplicationSpecific(bool isConstructed, int tag, byte[] octets) { }

	public DerApplicationSpecific(int tag, byte[] octets) { }

	public DerApplicationSpecific(int tag, Asn1Encodable obj) { }

	public DerApplicationSpecific(bool isExplicit, int tag, Asn1Encodable obj) { }

	public DerApplicationSpecific(int tagNo, Asn1EncodableVector vec) { }

	protected override bool Asn1Equals(Asn1Object asn1Object) { }

	protected override int Asn1GetHashCode() { }

	internal override void Encode(DerOutputStream derOut) { }

	public int get_ApplicationTag() { }

	public byte[] GetContents() { }

	private int GetLengthOfHeader(byte[] data) { }

	public Asn1Object GetObject() { }

	public Asn1Object GetObject(int derTagNo) { }

	public bool IsConstructed() { }

	private byte[] ReplaceTagNumber(int newTag, byte[] input) { }

}
