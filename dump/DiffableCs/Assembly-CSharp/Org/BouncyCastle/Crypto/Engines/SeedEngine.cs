namespace Org.BouncyCastle.Crypto.Engines;

public class SeedEngine : IBlockCipher
{
	private const int BlockSize; //Field offset: 0x0
	private static readonly uint[] SS0; //Field offset: 0x0
	private static readonly uint[] SS1; //Field offset: 0x8
	private static readonly uint[] SS2; //Field offset: 0x10
	private static readonly uint[] SS3; //Field offset: 0x18
	private static readonly uint[] KC; //Field offset: 0x20
	private int[] wKey; //Field offset: 0x10
	private bool forEncryption; //Field offset: 0x18

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public virtual bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static SeedEngine() { }

	public SeedEngine() { }

	private long bytesToLong(byte[] src, int srcOff) { }

	private int[] createWorkingKey(byte[] inKey) { }

	private int extractW0(long lVal) { }

	private int extractW1(long lVal) { }

	private long F(int ki0, int ki1, long r) { }

	private int G(int x) { }

	public virtual string get_AlgorithmName() { }

	public virtual bool get_IsPartialBlockOkay() { }

	public virtual int GetBlockSize() { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	private void longToBytes(byte[] dest, int destOff, long value) { }

	private int phaseCalc1(int r0, int ki0, int r1, int ki1) { }

	private int phaseCalc2(int r0, int ki0, int r1, int ki1) { }

	public virtual int ProcessBlock(byte[] inBuf, int inOff, byte[] outBuf, int outOff) { }

	public virtual void Reset() { }

	private long rotateLeft8(long x) { }

	private long rotateRight8(long x) { }

}
