namespace Org.BouncyCastle.Asn1;

public class DerBoolean : Asn1Object
{
	public static readonly DerBoolean False; //Field offset: 0x0
	public static readonly DerBoolean True; //Field offset: 0x8
	private readonly byte value; //Field offset: 0x10

	public bool IsTrue
	{
		 get { } //Length: 8
	}

	private static DerBoolean() { }

	public DerBoolean(byte[] val) { }

	private DerBoolean(bool value) { }

	protected override bool Asn1Equals(Asn1Object asn1Object) { }

	protected override int Asn1GetHashCode() { }

	internal override void Encode(DerOutputStream derOut) { }

	internal static DerBoolean FromOctetString(byte[] value) { }

	public bool get_IsTrue() { }

	public static DerBoolean GetInstance(object obj) { }

	public static DerBoolean GetInstance(bool value) { }

	public static DerBoolean GetInstance(Asn1TaggedObject obj, bool isExplicit) { }

	public override string ToString() { }

}
