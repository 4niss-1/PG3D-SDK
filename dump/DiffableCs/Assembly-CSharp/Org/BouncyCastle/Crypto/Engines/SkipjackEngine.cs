namespace Org.BouncyCastle.Crypto.Engines;

public class SkipjackEngine : IBlockCipher
{
	private const int BLOCK_SIZE; //Field offset: 0x0
	private static readonly short[] ftable; //Field offset: 0x0
	private int[] key0; //Field offset: 0x10
	private int[] key1; //Field offset: 0x18
	private int[] key2; //Field offset: 0x20
	private int[] key3; //Field offset: 0x28
	private bool encrypting; //Field offset: 0x30

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public virtual bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static SkipjackEngine() { }

	public SkipjackEngine() { }

	public virtual int DecryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff) { }

	public virtual int EncryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff) { }

	private int G(int k, int w) { }

	public virtual string get_AlgorithmName() { }

	public virtual bool get_IsPartialBlockOkay() { }

	public virtual int GetBlockSize() { }

	private int H(int k, int w) { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	public virtual void Reset() { }

}
