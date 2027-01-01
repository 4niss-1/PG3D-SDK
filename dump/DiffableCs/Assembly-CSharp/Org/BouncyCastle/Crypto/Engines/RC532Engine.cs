namespace Org.BouncyCastle.Crypto.Engines;

public class RC532Engine : IBlockCipher
{
	private static readonly int P32; //Field offset: 0x0
	private static readonly int Q32; //Field offset: 0x4
	private int _noRounds; //Field offset: 0x10
	private int[] _S; //Field offset: 0x18
	private bool forEncryption; //Field offset: 0x20

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public virtual bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static RC532Engine() { }

	public RC532Engine() { }

	private int BytesToWord(byte[] src, int srcOff) { }

	private int DecryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff) { }

	private int EncryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff) { }

	public virtual string get_AlgorithmName() { }

	public virtual bool get_IsPartialBlockOkay() { }

	public virtual int GetBlockSize() { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	public virtual void Reset() { }

	private int RotateLeft(int x, int y) { }

	private int RotateRight(int x, int y) { }

	private void SetKey(byte[] key) { }

	private void WordToBytes(int word, byte[] dst, int dstOff) { }

}
