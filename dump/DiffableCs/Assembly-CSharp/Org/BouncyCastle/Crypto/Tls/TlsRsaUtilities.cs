namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsRsaUtilities
{

	protected TlsRsaUtilities() { }

	public static byte[] GenerateEncryptedPreMasterSecret(TlsContext context, RsaKeyParameters rsaServerPublicKey, Stream output) { }

	public static byte[] SafeDecryptPreMasterSecret(TlsContext context, RsaKeyParameters rsaServerPrivateKey, byte[] encryptedPreMasterSecret) { }

}
