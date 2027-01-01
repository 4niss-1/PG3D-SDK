namespace Org.BouncyCastle.Crypto;

public interface IBufferedCipher
{

	public string AlgorithmName
	{
		 get { } //Length: 0
	}

	public int DoFinal(byte[] input, byte[] output, int outOff) { }

	public int DoFinal(byte[] input, int inOff, int length, byte[] output, int outOff) { }

	public int DoFinal(byte[] output, int outOff) { }

	public byte[] DoFinal(byte[] input, int inOff, int length) { }

	public byte[] DoFinal() { }

	public byte[] DoFinal(byte[] input) { }

	public string get_AlgorithmName() { }

	public int GetBlockSize() { }

	public int GetOutputSize(int inputLen) { }

	public int GetUpdateOutputSize(int inputLen) { }

	public void Init(bool forEncryption, ICipherParameters parameters) { }

	public byte[] ProcessByte(byte input) { }

	public int ProcessByte(byte input, byte[] output, int outOff) { }

	public byte[] ProcessBytes(byte[] input, int inOff, int length) { }

	public int ProcessBytes(byte[] input, byte[] output, int outOff) { }

	public byte[] ProcessBytes(byte[] input) { }

	public int ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff) { }

	public void Reset() { }

}
