namespace Org.BouncyCastle.Crypto.Tls;

public class TlsDHKeyExchange : AbstractTlsKeyExchange
{
	protected TlsSigner mTlsSigner; //Field offset: 0x28
	protected DHParameters mDHParameters; //Field offset: 0x30
	protected AsymmetricKeyParameter mServerPublicKey; //Field offset: 0x38
	protected TlsAgreementCredentials mAgreementCredentials; //Field offset: 0x40
	protected DHPrivateKeyParameters mDHAgreePrivateKey; //Field offset: 0x48
	protected DHPublicKeyParameters mDHAgreePublicKey; //Field offset: 0x50

	protected virtual int MinimumPrimeBits
	{
		 get { } //Length: 6
	}

	public override bool RequiresServerKeyExchange
	{
		 get { } //Length: 23
	}

	public TlsDHKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, DHParameters dhParameters) { }

	public override void GenerateClientKeyExchange(Stream output) { }

	public override byte[] GeneratePremasterSecret() { }

	protected virtual int get_MinimumPrimeBits() { }

	public override bool get_RequiresServerKeyExchange() { }

	public override void Init(TlsContext context) { }

	public override void ProcessClientCertificate(Certificate clientCertificate) { }

	public override void ProcessClientCredentials(TlsCredentials clientCredentials) { }

	public override void ProcessClientKeyExchange(Stream input) { }

	public override void ProcessServerCertificate(Certificate serverCertificate) { }

	public override void SkipServerCredentials() { }

	public override void ValidateCertificateRequest(CertificateRequest certificateRequest) { }

	protected virtual DHParameters ValidateDHParameters(DHParameters parameters) { }

}
