namespace Org.BouncyCastle.Crypto;

public interface IDsa
{

	public string AlgorithmName
	{
		 get { } //Length: 0
	}

	public BigInteger[] GenerateSignature(byte[] message) { }

	public string get_AlgorithmName() { }

	public void Init(bool forSigning, ICipherParameters parameters) { }

	public bool VerifySignature(byte[] message, BigInteger r, BigInteger s) { }

}
