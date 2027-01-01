namespace Org.BouncyCastle.Crypto.Signers;

public class HMacDsaKCalculator : IDsaKCalculator
{
	private readonly HMac hMac; //Field offset: 0x10
	private readonly byte[] K; //Field offset: 0x18
	private readonly byte[] V; //Field offset: 0x20
	private BigInteger n; //Field offset: 0x28

	public virtual bool IsDeterministic
	{
		 get { } //Length: 3
	}

	public HMacDsaKCalculator(IDigest digest) { }

	private BigInteger BitsToInt(byte[] t) { }

	public virtual bool get_IsDeterministic() { }

	public virtual void Init(BigInteger n, SecureRandom random) { }

	public void Init(BigInteger n, BigInteger d, byte[] message) { }

	public virtual BigInteger NextK() { }

}
