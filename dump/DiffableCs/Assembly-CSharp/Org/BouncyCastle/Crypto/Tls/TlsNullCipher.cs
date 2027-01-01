namespace Org.BouncyCastle.Crypto.Tls;

public class TlsNullCipher : TlsCipher
{
	protected readonly TlsContext context; //Field offset: 0x10
	protected readonly TlsMac writeMac; //Field offset: 0x18
	protected readonly TlsMac readMac; //Field offset: 0x20

	public TlsNullCipher(TlsContext context) { }

	public TlsNullCipher(TlsContext context, IDigest clientWriteDigest, IDigest serverWriteDigest) { }

	public virtual byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len) { }

	public virtual byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len) { }

	public virtual int GetPlaintextLimit(int ciphertextLimit) { }

}
