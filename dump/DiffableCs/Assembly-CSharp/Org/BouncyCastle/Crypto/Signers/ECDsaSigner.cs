namespace Org.BouncyCastle.Crypto.Signers;

public class ECDsaSigner : IDsa
{
	private static readonly BigInteger Eight; //Field offset: 0x0
	protected readonly IDsaKCalculator kCalculator; //Field offset: 0x10
	protected ECKeyParameters key; //Field offset: 0x18
	protected SecureRandom random; //Field offset: 0x20

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static ECDsaSigner() { }

	public ECDsaSigner() { }

	public ECDsaSigner(IDsaKCalculator kCalculator) { }

	protected virtual BigInteger CalculateE(BigInteger n, byte[] message) { }

	protected virtual ECMultiplier CreateBasePointMultiplier() { }

	public virtual BigInteger[] GenerateSignature(byte[] message) { }

	public virtual string get_AlgorithmName() { }

	protected virtual ECFieldElement GetDenominator(int coordinateSystem, ECPoint p) { }

	public virtual void Init(bool forSigning, ICipherParameters parameters) { }

	protected virtual SecureRandom InitSecureRandom(bool needed, SecureRandom provided) { }

	public virtual bool VerifySignature(byte[] message, BigInteger r, BigInteger s) { }

}
