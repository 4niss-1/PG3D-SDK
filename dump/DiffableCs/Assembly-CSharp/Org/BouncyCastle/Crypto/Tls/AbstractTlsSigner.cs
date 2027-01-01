namespace Org.BouncyCastle.Crypto.Tls;

public abstract class AbstractTlsSigner : TlsSigner
{
	protected TlsContext mContext; //Field offset: 0x10

	protected AbstractTlsSigner() { }

	public virtual ISigner CreateSigner(AsymmetricKeyParameter privateKey) { }

	public abstract ISigner CreateSigner(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey) { }

	public virtual ISigner CreateVerifyer(AsymmetricKeyParameter publicKey) { }

	public abstract ISigner CreateVerifyer(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter publicKey) { }

	public virtual byte[] GenerateRawSignature(AsymmetricKeyParameter privateKey, byte[] md5AndSha1) { }

	public abstract byte[] GenerateRawSignature(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey, byte[] hash) { }

	public virtual void Init(TlsContext context) { }

	public abstract bool IsValidPublicKey(AsymmetricKeyParameter publicKey) { }

	public virtual bool VerifyRawSignature(byte[] sigBytes, AsymmetricKeyParameter publicKey, byte[] md5AndSha1) { }

	public abstract bool VerifyRawSignature(SignatureAndHashAlgorithm algorithm, byte[] sigBytes, AsymmetricKeyParameter publicKey, byte[] hash) { }

}
