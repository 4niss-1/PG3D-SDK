namespace Org.BouncyCastle.Crypto.Tls;

public class TlsAeadCipher : TlsCipher
{
	public const int NONCE_RFC5288; //Field offset: 0x0
	internal const int NONCE_DRAFT_CHACHA20_POLY1305; //Field offset: 0x0
	protected readonly TlsContext context; //Field offset: 0x10
	protected readonly int macSize; //Field offset: 0x18
	protected readonly int record_iv_length; //Field offset: 0x1C
	protected readonly IAeadBlockCipher encryptCipher; //Field offset: 0x20
	protected readonly IAeadBlockCipher decryptCipher; //Field offset: 0x28
	protected readonly byte[] encryptImplicitNonce; //Field offset: 0x30
	protected readonly byte[] decryptImplicitNonce; //Field offset: 0x38
	protected readonly int nonceMode; //Field offset: 0x40

	public TlsAeadCipher(TlsContext context, IAeadBlockCipher clientWriteCipher, IAeadBlockCipher serverWriteCipher, int cipherKeySize, int macSize) { }

	internal TlsAeadCipher(TlsContext context, IAeadBlockCipher clientWriteCipher, IAeadBlockCipher serverWriteCipher, int cipherKeySize, int macSize, int nonceMode) { }

	public virtual byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len) { }

	public virtual byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len) { }

	protected virtual byte[] GetAdditionalData(long seqNo, byte type, int len) { }

	public virtual int GetPlaintextLimit(int ciphertextLimit) { }

}
