namespace Org.BouncyCastle.Crypto;

public interface IDigest
{

	public string AlgorithmName
	{
		 get { } //Length: 0
	}

	public void BlockUpdate(byte[] input, int inOff, int length) { }

	public int DoFinal(byte[] output, int outOff) { }

	public string get_AlgorithmName() { }

	public int GetByteLength() { }

	public int GetDigestSize() { }

	public void Reset() { }

	public void Update(byte input) { }

}
