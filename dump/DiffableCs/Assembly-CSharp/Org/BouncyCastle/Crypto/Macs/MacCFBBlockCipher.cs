namespace Org.BouncyCastle.Crypto.Macs;

internal class MacCFBBlockCipher : IBlockCipher
{
	private byte[] IV; //Field offset: 0x10
	private byte[] cfbV; //Field offset: 0x18
	private byte[] cfbOutV; //Field offset: 0x20
	private readonly int blockSize; //Field offset: 0x28
	private readonly IBlockCipher cipher; //Field offset: 0x30

	public string AlgorithmName
	{
		 get { } //Length: 147
	}

	public bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	public MacCFBBlockCipher(IBlockCipher cipher, int bitBlockSize) { }

	public string get_AlgorithmName() { }

	public bool get_IsPartialBlockOkay() { }

	public int GetBlockSize() { }

	public void GetMacBlock(byte[] mac) { }

	public void Init(bool forEncryption, ICipherParameters parameters) { }

	public int ProcessBlock(byte[] input, int inOff, byte[] outBytes, int outOff) { }

	public void Reset() { }

}
