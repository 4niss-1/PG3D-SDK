namespace Org.BouncyCastle.Asn1;

public class DerVisibleString : DerStringBase
{
	private readonly string str; //Field offset: 0x10

	public DerVisibleString(byte[] str) { }

	public DerVisibleString(string str) { }

	protected override bool Asn1Equals(Asn1Object asn1Object) { }

	protected override int Asn1GetHashCode() { }

	internal override void Encode(DerOutputStream derOut) { }

	public static DerVisibleString GetInstance(object obj) { }

	public static DerVisibleString GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public byte[] GetOctets() { }

	public override string GetString() { }

}
