namespace Org.BouncyCastle.Crypto.Modes;

public class CbcBlockCipher : IBlockCipher
{
	private byte[] IV; //Field offset: 0x10
	private byte[] cbcV; //Field offset: 0x18
	private byte[] cbcNextV; //Field offset: 0x20
	private int blockSize; //Field offset: 0x28
	private IBlockCipher cipher; //Field offset: 0x30
	private bool encrypting; //Field offset: 0x38

	public string AlgorithmName
	{
		 get { } //Length: 100
	}

	public bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	public CbcBlockCipher(IBlockCipher cipher) { }

	private int DecryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff) { }

	private int EncryptBlock(byte[] input, int inOff, byte[] outBytes, int outOff) { }

	public string get_AlgorithmName() { }

	public bool get_IsPartialBlockOkay() { }

	public int GetBlockSize() { }

	public IBlockCipher GetUnderlyingCipher() { }

	public void Init(bool forEncryption, ICipherParameters parameters) { }

	public int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	public void Reset() { }

}
