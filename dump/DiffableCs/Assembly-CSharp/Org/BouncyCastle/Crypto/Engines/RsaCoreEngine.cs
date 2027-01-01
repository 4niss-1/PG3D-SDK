namespace Org.BouncyCastle.Crypto.Engines;

internal class RsaCoreEngine
{
	private RsaKeyParameters key; //Field offset: 0x10
	private bool forEncryption; //Field offset: 0x18
	private int bitSize; //Field offset: 0x1C

	public RsaCoreEngine() { }

	public virtual BigInteger ConvertInput(byte[] inBuf, int inOff, int inLen) { }

	public virtual byte[] ConvertOutput(BigInteger result) { }

	public virtual int GetInputBlockSize() { }

	public virtual int GetOutputBlockSize() { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	public virtual BigInteger ProcessBlock(BigInteger input) { }

}
