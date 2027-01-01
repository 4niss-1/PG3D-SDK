namespace Org.BouncyCastle.Crypto.Tls;

public class TlsRsaSigner : AbstractTlsSigner
{

	public TlsRsaSigner() { }

	protected virtual IAsymmetricBlockCipher CreateRsaImpl() { }

	public override ISigner CreateSigner(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey) { }

	public override ISigner CreateVerifyer(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter publicKey) { }

	public override byte[] GenerateRawSignature(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey, byte[] hash) { }

	public override bool IsValidPublicKey(AsymmetricKeyParameter publicKey) { }

	protected virtual ISigner MakeSigner(SignatureAndHashAlgorithm algorithm, bool raw, bool forSigning, ICipherParameters cp) { }

	public override bool VerifyRawSignature(SignatureAndHashAlgorithm algorithm, byte[] sigBytes, AsymmetricKeyParameter publicKey, byte[] hash) { }

}
