namespace Org.BouncyCastle.Crypto.Tls;

public class Chacha20Poly1305 : TlsCipher
{
	private static readonly byte[] Zeroes; //Field offset: 0x0
	protected readonly TlsContext context; //Field offset: 0x10
	protected readonly ChaCha7539Engine encryptCipher; //Field offset: 0x18
	protected readonly ChaCha7539Engine decryptCipher; //Field offset: 0x20
	protected readonly byte[] encryptIV; //Field offset: 0x28
	protected readonly byte[] decryptIV; //Field offset: 0x30

	private static Chacha20Poly1305() { }

	public Chacha20Poly1305(TlsContext context) { }

	protected virtual byte[] CalculateNonce(long seqNo, byte[] iv) { }

	protected virtual byte[] CalculateRecordMac(KeyParameter macKey, byte[] additionalData, byte[] buf, int off, int len) { }

	public virtual byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len) { }

	public virtual byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len) { }

	protected virtual KeyParameter GenerateRecordMacKey(IStreamCipher cipher) { }

	protected virtual byte[] GetAdditionalData(long seqNo, byte type, int len) { }

	public virtual int GetPlaintextLimit(int ciphertextLimit) { }

	protected virtual KeyParameter InitRecord(IStreamCipher cipher, bool forEncryption, long seqNo, byte[] iv) { }

	protected virtual void UpdateRecordMacLength(IMac mac, int len) { }

	protected virtual void UpdateRecordMacText(IMac mac, byte[] buf, int off, int len) { }

}
