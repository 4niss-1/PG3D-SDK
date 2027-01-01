namespace Org.BouncyCastle.Crypto.Tls;

public abstract class AbstractTlsKeyExchange : TlsKeyExchange
{
	protected readonly int mKeyExchange; //Field offset: 0x10
	protected IList mSupportedSignatureAlgorithms; //Field offset: 0x18
	protected TlsContext mContext; //Field offset: 0x20

	public virtual bool RequiresServerKeyExchange
	{
		 get { } //Length: 3
	}

	protected AbstractTlsKeyExchange(int keyExchange, IList supportedSignatureAlgorithms) { }

	public abstract void GenerateClientKeyExchange(Stream output) { }

	public abstract byte[] GeneratePremasterSecret() { }

	public virtual byte[] GenerateServerKeyExchange() { }

	public virtual bool get_RequiresServerKeyExchange() { }

	public virtual void Init(TlsContext context) { }

	protected virtual DigitallySigned ParseSignature(Stream input) { }

	public virtual void ProcessClientCertificate(Certificate clientCertificate) { }

	public abstract void ProcessClientCredentials(TlsCredentials clientCredentials) { }

	public virtual void ProcessClientKeyExchange(Stream input) { }

	public virtual void ProcessServerCertificate(Certificate serverCertificate) { }

	public virtual void ProcessServerCredentials(TlsCredentials serverCredentials) { }

	public virtual void ProcessServerKeyExchange(Stream input) { }

	public virtual void SkipClientCredentials() { }

	public abstract void SkipServerCredentials() { }

	public virtual void SkipServerKeyExchange() { }

	public abstract void ValidateCertificateRequest(CertificateRequest certificateRequest) { }

}
