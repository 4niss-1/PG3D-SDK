namespace Org.BouncyCastle.Crypto.Engines;

public class RC2Engine : IBlockCipher
{
	private static readonly byte[] piTable; //Field offset: 0x0
	private const int BLOCK_SIZE; //Field offset: 0x0
	private int[] workingKey; //Field offset: 0x10
	private bool encrypting; //Field offset: 0x18

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public virtual bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	private static RC2Engine() { }

	public RC2Engine() { }

	private void DecryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff) { }

	private void EncryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff) { }

	private int[] GenerateWorkingKey(byte[] key, int bits) { }

	public virtual string get_AlgorithmName() { }

	public virtual bool get_IsPartialBlockOkay() { }

	public virtual int GetBlockSize() { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	public virtual void Reset() { }

	private int RotateWordLeft(int x, int y) { }

}
