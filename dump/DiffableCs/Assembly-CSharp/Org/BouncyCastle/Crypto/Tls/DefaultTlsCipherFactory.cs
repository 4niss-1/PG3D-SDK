namespace Org.BouncyCastle.Crypto.Tls;

public class DefaultTlsCipherFactory : AbstractTlsCipherFactory
{

	public DefaultTlsCipherFactory() { }

	protected virtual IAeadBlockCipher CreateAeadBlockCipher_Aes_Ccm() { }

	protected virtual IAeadBlockCipher CreateAeadBlockCipher_Aes_Gcm() { }

	protected virtual IAeadBlockCipher CreateAeadBlockCipher_Aes_Ocb() { }

	protected virtual IAeadBlockCipher CreateAeadBlockCipher_Camellia_Gcm() { }

	protected virtual IBlockCipher CreateAesBlockCipher() { }

	protected virtual TlsBlockCipher CreateAESCipher(TlsContext context, int cipherKeySize, int macAlgorithm) { }

	protected virtual IBlockCipher CreateAesEngine() { }

	protected virtual IBlockCipher CreateCamelliaBlockCipher() { }

	protected virtual TlsBlockCipher CreateCamelliaCipher(TlsContext context, int cipherKeySize, int macAlgorithm) { }

	protected virtual IBlockCipher CreateCamelliaEngine() { }

	protected virtual TlsCipher CreateChaCha20Poly1305(TlsContext context) { }

	public override TlsCipher CreateCipher(TlsContext context, int encryptionAlgorithm, int macAlgorithm) { }

	protected virtual TlsAeadCipher CreateCipher_Aes_Ccm(TlsContext context, int cipherKeySize, int macSize) { }

	protected virtual TlsAeadCipher CreateCipher_Aes_Gcm(TlsContext context, int cipherKeySize, int macSize) { }

	protected virtual TlsAeadCipher CreateCipher_Aes_Ocb(TlsContext context, int cipherKeySize, int macSize) { }

	protected virtual TlsAeadCipher CreateCipher_Camellia_Gcm(TlsContext context, int cipherKeySize, int macSize) { }

	protected virtual IBlockCipher CreateDesEdeBlockCipher() { }

	protected virtual TlsBlockCipher CreateDesEdeCipher(TlsContext context, int macAlgorithm) { }

	protected virtual IDigest CreateHMacDigest(int macAlgorithm) { }

	protected virtual TlsNullCipher CreateNullCipher(TlsContext context, int macAlgorithm) { }

	protected virtual TlsStreamCipher CreateRC4Cipher(TlsContext context, int cipherKeySize, int macAlgorithm) { }

	protected virtual IStreamCipher CreateRC4StreamCipher() { }

	protected virtual IBlockCipher CreateSeedBlockCipher() { }

	protected virtual TlsBlockCipher CreateSeedCipher(TlsContext context, int macAlgorithm) { }

}
