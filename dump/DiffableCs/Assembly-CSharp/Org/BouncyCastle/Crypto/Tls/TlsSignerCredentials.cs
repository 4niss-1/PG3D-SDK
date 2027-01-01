namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsSignerCredentials : TlsCredentials
{

	public SignatureAndHashAlgorithm SignatureAndHashAlgorithm
	{
		 get { } //Length: 0
	}

	public byte[] GenerateCertificateSignature(byte[] hash) { }

	public SignatureAndHashAlgorithm get_SignatureAndHashAlgorithm() { }

}
