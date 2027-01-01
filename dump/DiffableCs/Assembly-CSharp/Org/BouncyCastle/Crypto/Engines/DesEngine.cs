namespace Org.BouncyCastle.Crypto.Engines;

public class DesEngine : IBlockCipher
{
	internal const int BLOCK_SIZE; //Field offset: 0x0
	private static readonly short[] bytebit; //Field offset: 0x0
	private static readonly int[] bigbyte; //Field offset: 0x8
	private static readonly byte[] pc1; //Field offset: 0x10
	private static readonly byte[] totrot; //Field offset: 0x18
	private static readonly byte[] pc2; //Field offset: 0x20
	private static readonly uint[] SP1; //Field offset: 0x28
	private static readonly uint[] SP2; //Field offset: 0x30
	private static readonly uint[] SP3; //Field offset: 0x38
	private static readonly uint[] SP4; //Field offset: 0x40
	private static readonly uint[] SP5; //Field offset: 0x48
	private static readonly uint[] SP6; //Field offset: 0x50
	private static readonly uint[] SP7; //Field offset: 0x58
	private static readonly uint[] SP8; //Field offset: 0x60
	private int[] workingKey; //Field offset: 0x10

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public virtual bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static DesEngine() { }

	public DesEngine() { }

	internal static void DesFunc(int[] wKey, byte[] input, int inOff, byte[] outBytes, int outOff) { }

	protected static int[] GenerateWorkingKey(bool encrypting, byte[] key) { }

	public virtual string get_AlgorithmName() { }

	public virtual bool get_IsPartialBlockOkay() { }

	public virtual int GetBlockSize() { }

	public virtual int[] GetWorkingKey() { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	public virtual void Reset() { }

}
