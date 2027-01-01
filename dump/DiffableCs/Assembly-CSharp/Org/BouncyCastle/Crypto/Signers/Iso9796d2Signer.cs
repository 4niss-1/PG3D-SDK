namespace Org.BouncyCastle.Crypto.Signers;

public class Iso9796d2Signer : ISignerWithRecovery, ISigner
{
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerImplicit; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerRipeMD160; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerRipeMD128; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerSha1; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerSha256; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerSha512; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerSha384; //Field offset: 0x0
	[Obsolete("Use 'IsoTrailers' instead")]
	public const int TrailerWhirlpool; //Field offset: 0x0
	private IDigest digest; //Field offset: 0x10
	private IAsymmetricBlockCipher cipher; //Field offset: 0x18
	private int trailer; //Field offset: 0x20
	private int keyBits; //Field offset: 0x24
	private byte[] block; //Field offset: 0x28
	private byte[] mBuf; //Field offset: 0x30
	private int messageLength; //Field offset: 0x38
	private bool fullMessage; //Field offset: 0x3C
	private byte[] recoveredMessage; //Field offset: 0x40
	private byte[] preSig; //Field offset: 0x48
	private byte[] preBlock; //Field offset: 0x50

	public virtual string AlgorithmName
	{
		 get { } //Length: 100
	}

	public Iso9796d2Signer(IAsymmetricBlockCipher cipher, IDigest digest, bool isImplicit) { }

	public Iso9796d2Signer(IAsymmetricBlockCipher cipher, IDigest digest) { }

	public virtual void BlockUpdate(byte[] input, int inOff, int length) { }

	private void ClearBlock(byte[] block) { }

	public virtual byte[] GenerateSignature() { }

	public virtual string get_AlgorithmName() { }

	public byte[] GetRecoveredMessage() { }

	public virtual bool HasFullMessage() { }

	public virtual void Init(bool forSigning, ICipherParameters parameters) { }

	private bool IsSameAs(byte[] a, byte[] b) { }

	public virtual void Reset() { }

	private bool ReturnFalse(byte[] block) { }

	public virtual void Update(byte input) { }

	public virtual void UpdateWithRecoveredMessage(byte[] signature) { }

	public virtual bool VerifySignature(byte[] signature) { }

}
