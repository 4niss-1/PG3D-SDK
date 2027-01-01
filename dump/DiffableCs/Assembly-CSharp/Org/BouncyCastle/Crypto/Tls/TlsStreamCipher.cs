namespace Org.BouncyCastle.Crypto.Tls;

public class TlsStreamCipher : TlsCipher
{
	protected readonly TlsContext context; //Field offset: 0x10
	protected readonly IStreamCipher encryptCipher; //Field offset: 0x18
	protected readonly IStreamCipher decryptCipher; //Field offset: 0x20
	protected readonly TlsMac writeMac; //Field offset: 0x28
	protected readonly TlsMac readMac; //Field offset: 0x30
	protected readonly bool usesNonce; //Field offset: 0x38

	public TlsStreamCipher(TlsContext context, IStreamCipher clientWriteCipher, IStreamCipher serverWriteCipher, IDigest clientWriteDigest, IDigest serverWriteDigest, int cipherKeySize, bool usesNonce) { }

	protected virtual void CheckMac(long seqNo, byte type, byte[] recBuf, int recStart, int recEnd, byte[] calcBuf, int calcOff, int calcLen) { }

	public virtual byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len) { }

	public virtual byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len) { }

	public virtual int GetPlaintextLimit(int ciphertextLimit) { }

	protected virtual void UpdateIV(IStreamCipher cipher, bool forEncryption, long seqNo) { }

}
