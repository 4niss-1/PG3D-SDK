namespace Org.BouncyCastle.Crypto.Tls;

public class Certificate
{
	public static readonly Certificate EmptyChain; //Field offset: 0x0
	protected readonly X509CertificateStructure[] mCertificateList; //Field offset: 0x10

	public virtual bool IsEmpty
	{
		 get { } //Length: 30
	}

	public virtual int Length
	{
		 get { } //Length: 26
	}

	private static Certificate() { }

	public Certificate(X509CertificateStructure[] certificateList) { }

	protected virtual X509CertificateStructure[] CloneCertificateList() { }

	public virtual void Encode(Stream output) { }

	public virtual bool get_IsEmpty() { }

	public virtual int get_Length() { }

	public virtual X509CertificateStructure GetCertificateAt(int index) { }

	public virtual X509CertificateStructure[] GetCertificateList() { }

	public static Certificate Parse(Stream input) { }

}
