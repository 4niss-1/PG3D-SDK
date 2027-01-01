namespace Org.BouncyCastle.Crypto.Tls;

public class TlsDheKeyExchange : TlsDHKeyExchange
{
	protected TlsSignerCredentials mServerCredentials; //Field offset: 0x58

	public TlsDheKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, DHParameters dhParameters) { }

	public override byte[] GenerateServerKeyExchange() { }

	protected virtual ISigner InitVerifyer(TlsSigner tlsSigner, SignatureAndHashAlgorithm algorithm, SecurityParameters securityParameters) { }

	public override void ProcessServerCredentials(TlsCredentials serverCredentials) { }

	public override void ProcessServerKeyExchange(Stream input) { }

}
