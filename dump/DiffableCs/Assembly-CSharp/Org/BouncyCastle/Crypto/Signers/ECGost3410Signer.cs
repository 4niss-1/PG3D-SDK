namespace Org.BouncyCastle.Crypto.Signers;

public class ECGost3410Signer : IDsa
{
	private ECKeyParameters key; //Field offset: 0x10
	private SecureRandom random; //Field offset: 0x18

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public ECGost3410Signer() { }

	protected virtual ECMultiplier CreateBasePointMultiplier() { }

	public virtual BigInteger[] GenerateSignature(byte[] message) { }

	public virtual string get_AlgorithmName() { }

	public virtual void Init(bool forSigning, ICipherParameters parameters) { }

	public virtual bool VerifySignature(byte[] message, BigInteger r, BigInteger s) { }

}
