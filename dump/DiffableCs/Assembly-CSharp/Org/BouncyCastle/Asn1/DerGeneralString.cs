namespace Org.BouncyCastle.Asn1;

public class DerGeneralString : DerStringBase
{
	private readonly string str; //Field offset: 0x10

	public DerGeneralString(byte[] str) { }

	public DerGeneralString(string str) { }

	protected override bool Asn1Equals(Asn1Object asn1Object) { }

	internal override void Encode(DerOutputStream derOut) { }

	public static DerGeneralString GetInstance(object obj) { }

	public static DerGeneralString GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public byte[] GetOctets() { }

	public override string GetString() { }

}
