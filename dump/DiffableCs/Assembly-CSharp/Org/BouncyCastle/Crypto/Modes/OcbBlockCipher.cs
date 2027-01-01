namespace Org.BouncyCastle.Crypto.Modes;

public class OcbBlockCipher : IAeadBlockCipher
{
	private const int BLOCK_SIZE; //Field offset: 0x0
	private readonly IBlockCipher hashCipher; //Field offset: 0x10
	private readonly IBlockCipher mainCipher; //Field offset: 0x18
	private bool forEncryption; //Field offset: 0x20
	private int macSize; //Field offset: 0x24
	private byte[] initialAssociatedText; //Field offset: 0x28
	private IList L; //Field offset: 0x30
	private byte[] L_Asterisk; //Field offset: 0x38
	private byte[] L_Dollar; //Field offset: 0x40
	private byte[] KtopInput; //Field offset: 0x48
	private byte[] Stretch; //Field offset: 0x50
	private byte[] OffsetMAIN_0; //Field offset: 0x58
	private byte[] hashBlock; //Field offset: 0x60
	private byte[] mainBlock; //Field offset: 0x68
	private int hashBlockPos; //Field offset: 0x70
	private int mainBlockPos; //Field offset: 0x74
	private long hashBlockCount; //Field offset: 0x78
	private long mainBlockCount; //Field offset: 0x80
	private byte[] OffsetHASH; //Field offset: 0x88
	private byte[] Sum; //Field offset: 0x90
	private byte[] OffsetMAIN; //Field offset: 0x98
	private byte[] Checksum; //Field offset: 0xA0
	private byte[] macBlock; //Field offset: 0xA8

	public virtual string AlgorithmName
	{
		 get { } //Length: 100
	}

	public OcbBlockCipher(IBlockCipher hashCipher, IBlockCipher mainCipher) { }

	protected virtual void Clear(byte[] bs) { }

	public virtual int DoFinal(byte[] output, int outOff) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetBlockSize() { }

	protected virtual byte[] GetLSub(int n) { }

	public virtual byte[] GetMac() { }

	public virtual int GetOutputSize(int len) { }

	public virtual IBlockCipher GetUnderlyingCipher() { }

	public virtual int GetUpdateOutputSize(int len) { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	protected static byte[] OCB_double(byte[] block) { }

	protected static void OCB_extend(byte[] block, int pos) { }

	protected static int OCB_ntz(long x) { }

	public virtual void ProcessAadByte(byte input) { }

	public virtual void ProcessAadBytes(byte[] input, int off, int len) { }

	public virtual int ProcessByte(byte input, byte[] output, int outOff) { }

	public virtual int ProcessBytes(byte[] input, int inOff, int len, byte[] output, int outOff) { }

	protected virtual void ProcessHashBlock() { }

	protected virtual void ProcessMainBlock(byte[] output, int outOff) { }

	protected virtual int ProcessNonce(byte[] N) { }

	protected virtual void Reset(bool clearMac) { }

	public virtual void Reset() { }

	protected static int ShiftLeft(byte[] block, byte[] output) { }

	protected virtual void UpdateHASH(byte[] LSub) { }

	protected static void Xor(byte[] block, byte[] val) { }

}
