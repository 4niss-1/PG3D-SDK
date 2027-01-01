namespace Org.BouncyCastle.Crypto;

public interface IWrapper
{

	public string AlgorithmName
	{
		 get { } //Length: 0
	}

	public string get_AlgorithmName() { }

	public void Init(bool forWrapping, ICipherParameters parameters) { }

	public byte[] Unwrap(byte[] input, int inOff, int length) { }

	public byte[] Wrap(byte[] input, int inOff, int length) { }

}
