namespace Org.BouncyCastle.Crypto.Signers;

public class DsaSigner : IDsa
{
	protected readonly IDsaKCalculator kCalculator; //Field offset: 0x10
	protected DsaKeyParameters key; //Field offset: 0x18
	protected SecureRandom random; //Field offset: 0x20

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public DsaSigner() { }

	public DsaSigner(IDsaKCalculator kCalculator) { }

	protected virtual BigInteger CalculateE(BigInteger n, byte[] message) { }

	public virtual BigInteger[] GenerateSignature(byte[] message) { }

	public virtual string get_AlgorithmName() { }

	public virtual void Init(bool forSigning, ICipherParameters parameters) { }

	protected virtual SecureRandom InitSecureRandom(bool needed, SecureRandom provided) { }

	public virtual bool VerifySignature(byte[] message, BigInteger r, BigInteger s) { }

}
