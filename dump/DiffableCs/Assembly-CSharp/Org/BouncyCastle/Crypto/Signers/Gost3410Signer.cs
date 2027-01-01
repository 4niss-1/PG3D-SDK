namespace Org.BouncyCastle.Crypto.Signers;

public class Gost3410Signer : IDsa
{
	private Gost3410KeyParameters key; //Field offset: 0x10
	private SecureRandom random; //Field offset: 0x18

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public Gost3410Signer() { }

	public virtual BigInteger[] GenerateSignature(byte[] message) { }

	public virtual string get_AlgorithmName() { }

	public virtual void Init(bool forSigning, ICipherParameters parameters) { }

	public virtual bool VerifySignature(byte[] message, BigInteger r, BigInteger s) { }

}
