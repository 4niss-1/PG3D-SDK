namespace Org.BouncyCastle.Crypto.Tls;

public abstract class TlsDsaSigner : AbstractTlsSigner
{

	protected abstract byte SignatureAlgorithm
	{
		 get { } //Length: 0
	}

	protected TlsDsaSigner() { }

	protected abstract IDsa CreateDsaImpl(byte hashAlgorithm) { }

	public override ISigner CreateSigner(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey) { }

	public override ISigner CreateVerifyer(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter publicKey) { }

	public override byte[] GenerateRawSignature(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey, byte[] hash) { }

	protected abstract byte get_SignatureAlgorithm() { }

	protected virtual ICipherParameters MakeInitParameters(bool forSigning, ICipherParameters cp) { }

	protected virtual ISigner MakeSigner(SignatureAndHashAlgorithm algorithm, bool raw, bool forSigning, ICipherParameters cp) { }

	public override bool VerifyRawSignature(SignatureAndHashAlgorithm algorithm, byte[] sigBytes, AsymmetricKeyParameter publicKey, byte[] hash) { }

}
