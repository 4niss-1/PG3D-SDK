namespace Org.BouncyCastle.Crypto.Signers;

public class ECNRSigner : IDsa
{
	private bool forSigning; //Field offset: 0x10
	private ECKeyParameters key; //Field offset: 0x18
	private SecureRandom random; //Field offset: 0x20

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public ECNRSigner() { }

	public virtual BigInteger[] GenerateSignature(byte[] message) { }

	public virtual string get_AlgorithmName() { }

	public virtual void Init(bool forSigning, ICipherParameters parameters) { }

	public virtual bool VerifySignature(byte[] message, BigInteger r, BigInteger s) { }

}
