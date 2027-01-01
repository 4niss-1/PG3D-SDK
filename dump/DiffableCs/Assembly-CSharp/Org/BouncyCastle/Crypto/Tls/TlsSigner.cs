namespace Org.BouncyCastle.Crypto.Tls;

public interface TlsSigner
{

	public ISigner CreateSigner(AsymmetricKeyParameter privateKey) { }

	public ISigner CreateSigner(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey) { }

	public ISigner CreateVerifyer(AsymmetricKeyParameter publicKey) { }

	public ISigner CreateVerifyer(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter publicKey) { }

	public byte[] GenerateRawSignature(AsymmetricKeyParameter privateKey, byte[] md5AndSha1) { }

	public byte[] GenerateRawSignature(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey, byte[] hash) { }

	public void Init(TlsContext context) { }

	public bool IsValidPublicKey(AsymmetricKeyParameter publicKey) { }

	public bool VerifyRawSignature(byte[] sigBytes, AsymmetricKeyParameter publicKey, byte[] md5AndSha1) { }

	public bool VerifyRawSignature(SignatureAndHashAlgorithm algorithm, byte[] sigBytes, AsymmetricKeyParameter publicKey, byte[] hash) { }

}
