namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsEncryptionCredentials : TlsCredentials
{

	public byte[] DecryptPreMasterSecret(byte[] encryptedPreMasterSecret) { }

}
