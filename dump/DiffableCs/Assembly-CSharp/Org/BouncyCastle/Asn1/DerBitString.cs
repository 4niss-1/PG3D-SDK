namespace Org.BouncyCastle.Asn1;

public class DerBitString : DerStringBase
{
	private static readonly char[] table; //Field offset: 0x0
	protected readonly byte[] mData; //Field offset: 0x10
	protected readonly int mPadBits; //Field offset: 0x18

	public virtual int IntValue
	{
		 get { } //Length: 232
	}

	public virtual int PadBits
	{
		 get { } //Length: 4
	}

	private static DerBitString() { }

	public DerBitString(byte[] data, int padBits) { }

	public DerBitString(byte[] data) { }

	public DerBitString(int namedBits) { }

	public DerBitString(Asn1Encodable obj) { }

	protected override bool Asn1Equals(Asn1Object asn1Object) { }

	protected override int Asn1GetHashCode() { }

	internal override void Encode(DerOutputStream derOut) { }

	internal static DerBitString FromAsn1Octets(byte[] octets) { }

	public virtual int get_IntValue() { }

	public virtual int get_PadBits() { }

	public virtual byte[] GetBytes() { }

	public static DerBitString GetInstance(object obj) { }

	public static DerBitString GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public virtual byte[] GetOctets() { }

	public override string GetString() { }

}
