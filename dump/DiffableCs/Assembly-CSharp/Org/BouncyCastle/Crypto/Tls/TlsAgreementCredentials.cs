namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsAgreementCredentials : TlsCredentials
{

	public byte[] GenerateAgreement(AsymmetricKeyParameter peerPublicKey) { }

}
