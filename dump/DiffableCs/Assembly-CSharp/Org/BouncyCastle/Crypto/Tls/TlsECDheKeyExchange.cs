namespace Org.BouncyCastle.Crypto.Tls;

public class TlsECDheKeyExchange : TlsECDHKeyExchange
{
	protected TlsSignerCredentials mServerCredentials; //Field offset: 0x68

	public TlsECDheKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, int[] namedCurves, byte[] clientECPointFormats, byte[] serverECPointFormats) { }

	public override byte[] GenerateServerKeyExchange() { }

	protected virtual ISigner InitVerifyer(TlsSigner tlsSigner, SignatureAndHashAlgorithm algorithm, SecurityParameters securityParameters) { }

	public override void ProcessClientCredentials(TlsCredentials clientCredentials) { }

	public override void ProcessServerCredentials(TlsCredentials serverCredentials) { }

	public override void ProcessServerKeyExchange(Stream input) { }

	public override void ValidateCertificateRequest(CertificateRequest certificateRequest) { }

}
