namespace Org.BouncyCastle.Crypto;

public class BufferedAeadBlockCipher : BufferedCipherBase
{
	private readonly IAeadBlockCipher cipher; //Field offset: 0x10

	public override string AlgorithmName
	{
		 get { } //Length: 70
	}

	public BufferedAeadBlockCipher(IAeadBlockCipher cipher) { }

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
