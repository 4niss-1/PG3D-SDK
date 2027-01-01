namespace Org.BouncyCastle.Crypto.Tls;

public class AbstractTlsCipherFactory : TlsCipherFactory
{

	public AbstractTlsCipherFactory() { }

	public virtual TlsCipher CreateCipher(TlsContext context, int encryptionAlgorithm, int macAlgorithm) { }

}
