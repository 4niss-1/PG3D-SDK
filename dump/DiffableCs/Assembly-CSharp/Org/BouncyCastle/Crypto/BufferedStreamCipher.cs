namespace Org.BouncyCastle.Crypto;

public class BufferedStreamCipher : BufferedCipherBase
{
	private readonly IStreamCipher cipher; //Field offset: 0x10

	public override string AlgorithmName
	{
		 get { } //Length: 70
	}

	public BufferedStreamCipher(IStreamCipher cipher) { }

	public override byte[] DoFinal() { }

	public override byte[] DoFinal(byte[] input, int inOff, int length) { }

	public override string get_AlgorithmName() { }

	public override int GetBlockSize() { }

	public override int GetOutputSize(int inputLen) { }

	public override int GetUpdateOutputSize(int inputLen) { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override byte[] ProcessByte(byte input) { }

	public override int ProcessByte(byte input, byte[] output, int outOff) { }

	public override byte[] ProcessBytes(byte[] input, int inOff, int length) { }

	public override int ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff) { }

	public override void Reset() { }

}
