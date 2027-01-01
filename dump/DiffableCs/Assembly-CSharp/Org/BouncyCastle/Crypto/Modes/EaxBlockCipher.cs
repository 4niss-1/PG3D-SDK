namespace Org.BouncyCastle.Crypto.Modes;

public class EaxBlockCipher : IAeadBlockCipher
{
	private enum Tag
	{
		N = 0,
		H = 1,
		C = 2,
	}

	private SicBlockCipher cipher; //Field offset: 0x10
	private bool forEncryption; //Field offset: 0x18
	private int blockSize; //Field offset: 0x1C
	private IMac mac; //Field offset: 0x20
	private byte[] nonceMac; //Field offset: 0x28
	private byte[] associatedTextMac; //Field offset: 0x30
	private byte[] macBlock; //Field offset: 0x38
	private int macSize; //Field offset: 0x40
	private byte[] bufBlock; //Field offset: 0x48
	private int bufOff; //Field offset: 0x50
	private bool cipherInitialized; //Field offset: 0x54
	private byte[] initialAssociatedText; //Field offset: 0x58

	public virtual string AlgorithmName
	{
		 get { } //Length: 127
	}

	public EaxBlockCipher(IBlockCipher cipher) { }

	private void CalculateMac() { }

	public virtual int DoFinal(byte[] outBytes, int outOff) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetBlockSize() { }

	public virtual byte[] GetMac() { }

	public virtual int GetOutputSize(int len) { }

	public virtual IBlockCipher GetUnderlyingCipher() { }

	public virtual int GetUpdateOutputSize(int len) { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	private void InitCipher() { }

	private int Process(byte b, byte[] outBytes, int outOff) { }

	public virtual void ProcessAadByte(byte input) { }

	public virtual void ProcessAadBytes(byte[] inBytes, int inOff, int len) { }

	public virtual int ProcessByte(byte input, byte[] outBytes, int outOff) { }

	public virtual int ProcessBytes(byte[] inBytes, int inOff, int len, byte[] outBytes, int outOff) { }

	private void Reset(bool clearMac) { }

	public virtual void Reset() { }

	private bool VerifyMac(byte[] mac, int off) { }

}
