namespace Org.BouncyCastle.Crypto.Modes;

public interface IAeadBlockCipher
{

	public string AlgorithmName
	{
		 get { } //Length: 0
	}

	public int DoFinal(byte[] outBytes, int outOff) { }

	public string get_AlgorithmName() { }

	public int GetBlockSize() { }

	public byte[] GetMac() { }

	public int GetOutputSize(int len) { }

	public IBlockCipher GetUnderlyingCipher() { }

	public int GetUpdateOutputSize(int len) { }

	public void Init(bool forEncryption, ICipherParameters parameters) { }

	public void ProcessAadByte(byte input) { }

	public void ProcessAadBytes(byte[] inBytes, int inOff, int len) { }

	public int ProcessByte(byte input, byte[] outBytes, int outOff) { }

	public int ProcessBytes(byte[] inBytes, int inOff, int len, byte[] outBytes, int outOff) { }

	public void Reset() { }

}
