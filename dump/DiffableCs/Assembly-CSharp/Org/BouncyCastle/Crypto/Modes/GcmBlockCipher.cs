namespace Org.BouncyCastle.Crypto.Modes;

public class GcmBlockCipher : IAeadBlockCipher
{
	private const int BlockSize; //Field offset: 0x0
	private readonly IBlockCipher cipher; //Field offset: 0x10
	private readonly IGcmMultiplier multiplier; //Field offset: 0x18
	private IGcmExponentiator exp; //Field offset: 0x20
	private bool forEncryption; //Field offset: 0x28
	private int macSize; //Field offset: 0x2C
	private byte[] nonce; //Field offset: 0x30
	private byte[] initialAssociatedText; //Field offset: 0x38
	private byte[] H; //Field offset: 0x40
	private byte[] J0; //Field offset: 0x48
	private byte[] bufBlock; //Field offset: 0x50
	private byte[] macBlock; //Field offset: 0x58
	private byte[] S; //Field offset: 0x60
	private byte[] S_at; //Field offset: 0x68
	private byte[] S_atPre; //Field offset: 0x70
	private byte[] counter; //Field offset: 0x78
	private uint blocksRemaining; //Field offset: 0x80
	private int bufOff; //Field offset: 0x84
	private ulong totalLength; //Field offset: 0x88
	private byte[] atBlock; //Field offset: 0x90
	private int atBlockPos; //Field offset: 0x98
	private ulong atLength; //Field offset: 0xA0
	private ulong atLengthPre; //Field offset: 0xA8

	public virtual string AlgorithmName
	{
		 get { } //Length: 100
	}

	public GcmBlockCipher(IBlockCipher c) { }

	public GcmBlockCipher(IBlockCipher c, IGcmMultiplier m) { }

	public int DoFinal(byte[] output, int outOff) { }

	private void gCTRBlock(byte[] block, byte[] output, int outOff) { }

	private void gCTRPartial(byte[] buf, int off, int len, byte[] output, int outOff) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetBlockSize() { }

	public virtual byte[] GetMac() { }

	private byte[] GetNextCounterBlock() { }

	public virtual int GetOutputSize(int len) { }

	public IBlockCipher GetUnderlyingCipher() { }

	public virtual int GetUpdateOutputSize(int len) { }

	private void gHASH(byte[] Y, byte[] b, int len) { }

	private void gHASHBlock(byte[] Y, byte[] b) { }

	private void gHASHPartial(byte[] Y, byte[] b, int off, int len) { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	private void InitCipher() { }

	private void OutputBlock(byte[] output, int offset) { }

	public virtual void ProcessAadByte(byte input) { }

	public virtual void ProcessAadBytes(byte[] inBytes, int inOff, int len) { }

	public virtual int ProcessByte(byte input, byte[] output, int outOff) { }

	public virtual int ProcessBytes(byte[] input, int inOff, int len, byte[] output, int outOff) { }

	public virtual void Reset() { }

	private void Reset(bool clearMac) { }

}
