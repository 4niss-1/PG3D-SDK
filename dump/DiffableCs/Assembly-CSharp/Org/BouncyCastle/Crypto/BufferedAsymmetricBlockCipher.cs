namespace Org.BouncyCastle.Crypto;

public class BufferedAsymmetricBlockCipher : BufferedCipherBase
{
	private readonly IAsymmetricBlockCipher cipher; //Field offset: 0x10
	private byte[] buffer; //Field offset: 0x18
	private int bufOff; //Field offset: 0x20

	public override string AlgorithmName
	{
		 get { } //Length: 70
	}

	public BufferedAsymmetricBlockCipher(IAsymmetricBlockCipher cipher) { }

	public override byte[] DoFinal() { }

	public override byte[] DoFinal(byte[] input, int inOff, int length) { }

	public override string get_AlgorithmName() { }

	public override int GetBlockSize() { }

	internal int GetBufferPosition() { }

	public override int GetOutputSize(int length) { }

	public override int GetUpdateOutputSize(int length) { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override byte[] ProcessByte(byte input) { }

	public override byte[] ProcessBytes(byte[] input, int inOff, int length) { }

	public override void Reset() { }

}
