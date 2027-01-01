namespace Org.BouncyCastle.Crypto.Signers;

public class GenericSigner : ISigner
{
	private readonly IAsymmetricBlockCipher engine; //Field offset: 0x10
	private readonly IDigest digest; //Field offset: 0x18
	private bool forSigning; //Field offset: 0x20

	public virtual string AlgorithmName
	{
		 get { } //Length: 341
	}

	public GenericSigner(IAsymmetricBlockCipher engine, IDigest digest) { }

	public virtual void BlockUpdate(byte[] input, int inOff, int length) { }

	public virtual byte[] GenerateSignature() { }

	public virtual string get_AlgorithmName() { }

	public virtual void Init(bool forSigning, ICipherParameters parameters) { }

	public virtual void Reset() { }

	public virtual void Update(byte input) { }

	public virtual bool VerifySignature(byte[] signature) { }

}
