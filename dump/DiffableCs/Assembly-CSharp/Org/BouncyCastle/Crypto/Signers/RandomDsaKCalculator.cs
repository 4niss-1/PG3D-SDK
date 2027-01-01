namespace Org.BouncyCastle.Crypto.Signers;

public class RandomDsaKCalculator : IDsaKCalculator
{
	private BigInteger q; //Field offset: 0x10
	private SecureRandom random; //Field offset: 0x18

	public virtual bool IsDeterministic
	{
		 get { } //Length: 3
	}

	public RandomDsaKCalculator() { }

	public virtual bool get_IsDeterministic() { }

	public virtual void Init(BigInteger n, SecureRandom random) { }

	public virtual void Init(BigInteger n, BigInteger d, byte[] message) { }

	public virtual BigInteger NextK() { }

}
