namespace Org.BouncyCastle.Crypto.Signers;

public class RsaDigestSigner : ISigner
{
	private static readonly IDictionary oidMap; //Field offset: 0x0
	private readonly IAsymmetricBlockCipher rsaEngine; //Field offset: 0x10
	private readonly AlgorithmIdentifier algId; //Field offset: 0x18
	private readonly IDigest digest; //Field offset: 0x20
	private bool forSigning; //Field offset: 0x28

	public virtual string AlgorithmName
	{
		 get { } //Length: 100
	}

	private static RsaDigestSigner() { }

	public RsaDigestSigner(IDigest digest) { }

	public RsaDigestSigner(IDigest digest, DerObjectIdentifier digestOid) { }

	public RsaDigestSigner(IDigest digest, AlgorithmIdentifier algId) { }

	public virtual void BlockUpdate(byte[] input, int inOff, int length) { }

	private byte[] DerEncode(byte[] hash) { }

	public virtual byte[] GenerateSignature() { }

	public virtual string get_AlgorithmName() { }

	public virtual void Init(bool forSigning, ICipherParameters parameters) { }

	public virtual void Reset() { }

	public virtual void Update(byte input) { }

	public virtual bool VerifySignature(byte[] signature) { }

}
