namespace Org.BouncyCastle.Crypto.Engines;

public class IdeaEngine : IBlockCipher
{
	private const int BLOCK_SIZE; //Field offset: 0x0
	private static readonly int MASK; //Field offset: 0x0
	private static readonly int BASE; //Field offset: 0x4
	private int[] workingKey; //Field offset: 0x10

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public virtual bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static IdeaEngine() { }

	public IdeaEngine() { }

	private int AddInv(int x) { }

	private int BytesToWord(byte[] input, int inOff) { }

	private int[] ExpandKey(byte[] uKey) { }

	private int[] GenerateWorkingKey(bool forEncryption, byte[] userKey) { }

	public virtual string get_AlgorithmName() { }

	public virtual bool get_IsPartialBlockOkay() { }

	public virtual int GetBlockSize() { }

	private void IdeaFunc(int[] workingKey, byte[] input, int inOff, byte[] outBytes, int outOff) { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	private int[] InvertKey(int[] inKey) { }

	private int Mul(int x, int y) { }

	private int MulInv(int x) { }

	public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	public virtual void Reset() { }

	private void WordToBytes(int word, byte[] outBytes, int outOff) { }

}
