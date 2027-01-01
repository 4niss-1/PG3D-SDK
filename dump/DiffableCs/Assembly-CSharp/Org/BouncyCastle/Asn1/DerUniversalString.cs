namespace Org.BouncyCastle.Asn1;

public class DerUniversalString : DerStringBase
{
	private static readonly char[] table; //Field offset: 0x0
	private readonly byte[] str; //Field offset: 0x10

	private static DerUniversalString() { }

	public DerUniversalString(byte[] str) { }

	protected override bool Asn1Equals(Asn1Object asn1Object) { }

	internal override void Encode(DerOutputStream derOut) { }

	public static DerUniversalString GetInstance(object obj) { }

	public static DerUniversalString GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public byte[] GetOctets() { }

	public override string GetString() { }

}
