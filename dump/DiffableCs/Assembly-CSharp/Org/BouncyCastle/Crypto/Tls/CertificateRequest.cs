namespace Org.BouncyCastle.Crypto.Tls;

public class CertificateRequest
{
	protected readonly byte[] mCertificateTypes; //Field offset: 0x10
	protected readonly IList mSupportedSignatureAlgorithms; //Field offset: 0x18
	protected readonly IList mCertificateAuthorities; //Field offset: 0x20

	public virtual IList CertificateAuthorities
	{
		 get { } //Length: 5
	}

	public virtual byte[] CertificateTypes
	{
		 get { } //Length: 5
	}

	public virtual IList SupportedSignatureAlgorithms
	{
		 get { } //Length: 5
	}

	public CertificateRequest(byte[] certificateTypes, IList supportedSignatureAlgorithms, IList certificateAuthorities) { }

	public virtual void Encode(Stream output) { }

	public virtual IList get_CertificateAuthorities() { }

	public virtual byte[] get_CertificateTypes() { }

	public virtual IList get_SupportedSignatureAlgorithms() { }

	public static CertificateRequest Parse(TlsContext context, Stream input) { }

}
