namespace Org.BouncyCastle.Crypto;

public class BufferedBlockCipher : BufferedCipherBase
{
	internal byte[] buf; //Field offset: 0x10
	internal int bufOff; //Field offset: 0x18
	internal bool forEncryption; //Field offset: 0x1C
	internal IBlockCipher cipher; //Field offset: 0x20

	public override string AlgorithmName
	{
		 get { } //Length: 70
	}

	protected BufferedBlockCipher() { }

	public BufferedBlockCipher(IBlockCipher cipher) { }

	public override byte[] DoFinal() { }

	public override byte[] DoFinal(byte[] input, int inOff, int inLen) { }

	public override int DoFinal(byte[] output, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetBlockSize() { }

	public override int GetOutputSize(int length) { }

	public override int GetUpdateOutputSize(int length) { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override int ProcessByte(byte input, byte[] output, int outOff) { }

	public override byte[] ProcessByte(byte input) { }

	public override byte[] ProcessBytes(byte[] input, int inOff, int length) { }

	public override int ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff) { }

	public override void Reset() { }

}
