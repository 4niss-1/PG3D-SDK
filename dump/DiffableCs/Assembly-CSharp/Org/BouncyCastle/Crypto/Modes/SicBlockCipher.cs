namespace Org.BouncyCastle.Crypto.Modes;

public class SicBlockCipher : IBlockCipher
{
	private readonly IBlockCipher cipher; //Field offset: 0x10
	private readonly int blockSize; //Field offset: 0x18
	private readonly byte[] counter; //Field offset: 0x20
	private readonly byte[] counterOut; //Field offset: 0x28
	private byte[] IV; //Field offset: 0x30

	public virtual string AlgorithmName
	{
		 get { } //Length: 100
	}

	public virtual bool IsPartialBlockOkay
	{
		 get { } //Length: 3
	}

	public SicBlockCipher(IBlockCipher cipher) { }

	public virtual string get_AlgorithmName() { }

	public virtual bool get_IsPartialBlockOkay() { }

	public virtual int GetBlockSize() { }

	public virtual IBlockCipher GetUnderlyingCipher() { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	public virtual int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff) { }

	public virtual void Reset() { }

}
