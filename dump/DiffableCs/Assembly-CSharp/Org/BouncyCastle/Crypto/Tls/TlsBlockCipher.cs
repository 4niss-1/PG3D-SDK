namespace Org.BouncyCastle.Crypto.Tls;

public class TlsBlockCipher : TlsCipher
{
	protected readonly TlsContext context; //Field offset: 0x10
	protected readonly byte[] randomData; //Field offset: 0x18
	protected readonly bool useExplicitIV; //Field offset: 0x20
	protected readonly bool encryptThenMac; //Field offset: 0x21
	protected readonly IBlockCipher encryptCipher; //Field offset: 0x28
	protected readonly IBlockCipher decryptCipher; //Field offset: 0x30
	protected readonly TlsMac mWriteMac; //Field offset: 0x38
	protected readonly TlsMac mReadMac; //Field offset: 0x40

	public virtual TlsMac ReadMac
	{
		 get { } //Length: 5
	}

	public virtual TlsMac WriteMac
	{
		 get { } //Length: 5
	}

	public TlsBlockCipher(TlsContext context, IBlockCipher clientWriteCipher, IBlockCipher serverWriteCipher, IDigest clientWriteDigest, IDigest serverWriteDigest, int cipherKeySize) { }

	protected virtual int CheckPaddingConstantTime(byte[] buf, int off, int len, int blockSize, int macSize) { }

	protected virtual int ChooseExtraPadBlocks(SecureRandom r, int max) { }

	public virtual byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len) { }

	public virtual byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len) { }

	public virtual TlsMac get_ReadMac() { }

	public virtual TlsMac get_WriteMac() { }

	public virtual int GetPlaintextLimit(int ciphertextLimit) { }

	protected virtual int LowestBitSet(int x) { }

}
