namespace Org.BouncyCastle.Crypto.Signers;

public class PssSigner : ISigner
{
	public const byte TrailerImplicit; //Field offset: 0x0
	private readonly IDigest contentDigest1; //Field offset: 0x10
	private readonly IDigest contentDigest2; //Field offset: 0x18
	private readonly IDigest mgfDigest; //Field offset: 0x20
	private readonly IAsymmetricBlockCipher cipher; //Field offset: 0x28
	private SecureRandom random; //Field offset: 0x30
	private int hLen; //Field offset: 0x38
	private int mgfhLen; //Field offset: 0x3C
	private int sLen; //Field offset: 0x40
	private bool sSet; //Field offset: 0x44
	private int emBits; //Field offset: 0x48
	private byte[] salt; //Field offset: 0x50
	private byte[] mDash; //Field offset: 0x58
	private byte[] block; //Field offset: 0x60
	private byte trailer; //Field offset: 0x68

	public virtual string AlgorithmName
	{
		 get { } //Length: 100
	}

	private PssSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest1, IDigest contentDigest2, IDigest mgfDigest, int saltLen, byte[] salt, byte trailer) { }

	public PssSigner(IAsymmetricBlockCipher cipher, IDigest digest) { }

	public PssSigner(IAsymmetricBlockCipher cipher, IDigest digest, int saltLen) { }

	public PssSigner(IAsymmetricBlockCipher cipher, IDigest digest, byte[] salt) { }

	public PssSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest, IDigest mgfDigest, int saltLen) { }

	public PssSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest, IDigest mgfDigest, byte[] salt) { }

	public PssSigner(IAsymmetricBlockCipher cipher, IDigest digest, int saltLen, byte trailer) { }

	public PssSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest, IDigest mgfDigest, int saltLen, byte trailer) { }

	public virtual void BlockUpdate(byte[] input, int inOff, int length) { }

	private void ClearBlock(byte[] block) { }

	public static PssSigner CreateRawSigner(IAsymmetricBlockCipher cipher, IDigest digest) { }

	public static PssSigner CreateRawSigner(IAsymmetricBlockCipher cipher, IDigest contentDigest, IDigest mgfDigest, int saltLen, byte trailer) { }

	public virtual byte[] GenerateSignature() { }

	public virtual string get_AlgorithmName() { }

	public virtual void Init(bool forSigning, ICipherParameters parameters) { }

	private void ItoOSP(int i, byte[] sp) { }

	private byte[] MaskGeneratorFunction1(byte[] Z, int zOff, int zLen, int length) { }

	public virtual void Reset() { }

	public virtual void Update(byte input) { }

	public virtual bool VerifySignature(byte[] signature) { }

}
