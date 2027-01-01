namespace Org.BouncyCastle.Crypto.Engines;

public class RsaBlindedEngine : IAsymmetricBlockCipher
{
	private readonly RsaCoreEngine core; //Field offset: 0x10
	private RsaKeyParameters key; //Field offset: 0x18
	private SecureRandom random; //Field offset: 0x20

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	public RsaBlindedEngine() { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetInputBlockSize() { }

	public virtual int GetOutputBlockSize() { }

	public virtual void Init(bool forEncryption, ICipherParameters param) { }

	public virtual byte[] ProcessBlock(byte[] inBuf, int inOff, int inLen) { }

}
