namespace Org.BouncyCastle.Crypto.Tls;

public class TlsECDHKeyExchange : AbstractTlsKeyExchange
{
	protected TlsSigner mTlsSigner; //Field offset: 0x28
	protected int[] mNamedCurves; //Field offset: 0x30
	protected byte[] mClientECPointFormats; //Field offset: 0x38
	protected byte[] mServerECPointFormats; //Field offset: 0x40
	protected AsymmetricKeyParameter mServerPublicKey; //Field offset: 0x48
	protected TlsAgreementCredentials mAgreementCredentials; //Field offset: 0x50
	protected ECPrivateKeyParameters mECAgreePrivateKey; //Field offset: 0x58
	protected ECPublicKeyParameters mECAgreePublicKey; //Field offset: 0x60

	public override bool RequiresServerKeyExchange
	{
		 get { } //Length: 21
	}

	public TlsECDHKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, int[] namedCurves, byte[] clientECPointFormats, byte[] serverECPointFormats) { }

	public override void GenerateClientKeyExchange(Stream output) { }

	public override byte[] GeneratePremasterSecret() { }

	public override byte[] GenerateServerKeyExchange() { }

	public override bool get_RequiresServerKeyExchange() { }

	public override void Init(TlsContext context) { }

	public override void ProcessClientCertificate(Certificate clientCertificate) { }

	public override void ProcessClientCredentials(TlsCredentials clientCredentials) { }

	public override void ProcessClientKeyExchange(Stream input) { }

	public override void ProcessServerCertificate(Certificate serverCertificate) { }

	public override void ProcessServerKeyExchange(Stream input) { }

	public override void SkipServerCredentials() { }

	public override void ValidateCertificateRequest(CertificateRequest certificateRequest) { }

}
