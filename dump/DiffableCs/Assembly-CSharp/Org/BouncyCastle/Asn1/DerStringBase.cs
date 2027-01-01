namespace Org.BouncyCastle.Asn1;

public abstract class DerStringBase : Asn1Object, IAsn1String
{

	protected DerStringBase() { }

	protected override int Asn1GetHashCode() { }

	public abstract string GetString() { }

	public override string ToString() { }

}
