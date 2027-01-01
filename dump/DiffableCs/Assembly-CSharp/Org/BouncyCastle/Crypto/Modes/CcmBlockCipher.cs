namespace Org.BouncyCastle.Crypto.Modes;

public class CcmBlockCipher : IAeadBlockCipher
{
	private static readonly int BlockSize; //Field offset: 0x0
	private readonly IBlockCipher cipher; //Field offset: 0x10
	private readonly byte[] macBlock; //Field offset: 0x18
	private bool forEncryption; //Field offset: 0x20
	private byte[] nonce; //Field offset: 0x28
	private byte[] initialAssociatedText; //Field offset: 0x30
	private int macSize; //Field offset: 0x38
	private ICipherParameters keyParam; //Field offset: 0x40
	private readonly MemoryStream associatedText; //Field offset: 0x48
	private readonly MemoryStream data; //Field offset: 0x50

	public virtual string AlgorithmName
	{
		 get { } //Length: 100
	}

	private static CcmBlockCipher() { }

	public CcmBlockCipher(IBlockCipher cipher) { }

	private int CalculateMac(byte[] data, int dataOff, int dataLen, byte[] macBlock) { }

	public virtual int DoFinal(byte[] outBytes, int outOff) { }

	public virtual string get_AlgorithmName() { }

	private int GetAssociatedTextLength() { }

	public virtual int GetBlockSize() { }

	public virtual byte[] GetMac() { }

	public virtual int GetOutputSize(int len) { }

	public virtual IBlockCipher GetUnderlyingCipher() { }

	public virtual int GetUpdateOutputSize(int len) { }

	private bool HasAssociatedText() { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	public virtual void ProcessAadByte(byte input) { }

	public virtual void ProcessAadBytes(byte[] inBytes, int inOff, int len) { }

	public virtual int ProcessByte(byte input, byte[] outBytes, int outOff) { }

	public virtual int ProcessBytes(byte[] inBytes, int inOff, int inLen, byte[] outBytes, int outOff) { }

	public virtual byte[] ProcessPacket(byte[] input, int inOff, int inLen) { }

	public virtual int ProcessPacket(byte[] input, int inOff, int inLen, byte[] output, int outOff) { }

	public virtual void Reset() { }

}
