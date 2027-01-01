namespace Org.BouncyCastle.Crypto.Tls;

public class TlsRsaKeyExchange : AbstractTlsKeyExchange
{
	protected AsymmetricKeyParameter mServerPublicKey; //Field offset: 0x28
	protected RsaKeyParameters mRsaServerPublicKey; //Field offset: 0x30
	protected TlsEncryptionCredentials mServerCredentials; //Field offset: 0x38
	protected byte[] mPremasterSecret; //Field offset: 0x40

	public TlsRsaKeyExchange(IList supportedSignatureAlgorithms) { }

	public override void GenerateClientKeyExchange(Stream output) { }

	public override byte[] GeneratePremasterSecret() { }

	public override void ProcessClientCredentials(TlsCredentials clientCredentials) { }

	public override void ProcessClientKeyExchange(Stream input) { }

	public override void ProcessServerCertificate(Certificate serverCertificate) { }

	public override void ProcessServerCredentials(TlsCredentials serverCredentials) { }

	public override void SkipServerCredentials() { }

	public override void ValidateCertificateRequest(CertificateRequest certificateRequest) { }

	protected virtual RsaKeyParameters ValidateRsaPublicKey(RsaKeyParameters key) { }

}
