namespace Org.BouncyCastle.Crypto;

public interface ISigner
{

	public string AlgorithmName
	{
		 get { } //Length: 0
	}

	public void BlockUpdate(byte[] input, int inOff, int length) { }

	public byte[] GenerateSignature() { }

	public string get_AlgorithmName() { }

	public void Init(bool forSigning, ICipherParameters parameters) { }

	public void Reset() { }

	public void Update(byte input) { }

	public bool VerifySignature(byte[] signature) { }

}
