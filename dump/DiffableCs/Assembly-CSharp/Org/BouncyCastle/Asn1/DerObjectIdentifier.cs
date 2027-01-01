namespace Org.BouncyCastle.Asn1;

public class DerObjectIdentifier : Asn1Object
{
	private const long LONG_LIMIT; //Field offset: 0x0
	private static readonly DerObjectIdentifier[] cache; //Field offset: 0x0
	private readonly string identifier; //Field offset: 0x10
	private byte[] body; //Field offset: 0x18

	public string Id
	{
		 get { } //Length: 5
	}

	private static DerObjectIdentifier() { }

	public DerObjectIdentifier(string identifier) { }

	internal DerObjectIdentifier(DerObjectIdentifier oid, string branchID) { }

	internal DerObjectIdentifier(byte[] bytes) { }

	protected override bool Asn1Equals(Asn1Object asn1Object) { }

	protected override int Asn1GetHashCode() { }

	public virtual DerObjectIdentifier Branch(string branchID) { }

	private void DoOutput(MemoryStream bOut) { }

	internal override void Encode(DerOutputStream derOut) { }

	internal static DerObjectIdentifier FromOctetString(byte[] enc) { }

	public string get_Id() { }

	internal byte[] GetBody() { }

	public static DerObjectIdentifier GetInstance(Asn1TaggedObject obj, bool explicitly) { }

	public static DerObjectIdentifier GetInstance(object obj) { }

	private static bool IsValidBranchID(string branchID, int start) { }

	private static bool IsValidIdentifier(string identifier) { }

	private static string MakeOidStringFromBytes(byte[] bytes) { }

	public virtual bool On(DerObjectIdentifier stem) { }

	public override string ToString() { }

	private void WriteField(Stream outputStream, long fieldValue) { }

	private void WriteField(Stream outputStream, BigInteger fieldValue) { }

}
