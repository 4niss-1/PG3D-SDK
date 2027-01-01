namespace Org.BouncyCastle.Crypto.Paddings;

public class PaddedBufferedBlockCipher : BufferedBlockCipher
{
	private readonly IBlockCipherPadding padding; //Field offset: 0x28

	public PaddedBufferedBlockCipher(IBlockCipher cipher, IBlockCipherPadding padding) { }

	public PaddedBufferedBlockCipher(IBlockCipher cipher) { }

	public override int DoFinal(byte[] output, int outOff) { }

	public override int GetOutputSize(int length) { }

	public override int GetUpdateOutputSize(int length) { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override int ProcessByte(byte input, byte[] output, int outOff) { }

	public override int ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff) { }

}
