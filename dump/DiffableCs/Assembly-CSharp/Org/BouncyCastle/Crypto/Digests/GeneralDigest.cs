namespace Org.BouncyCastle.Crypto.Digests;

public abstract class GeneralDigest : IDigest, IMemoable
{
	private const int BYTE_LENGTH; //Field offset: 0x0
	private byte[] xBuf; //Field offset: 0x10
	private int xBufOff; //Field offset: 0x18
	private long byteCount; //Field offset: 0x20

	public abstract string AlgorithmName
	{
		 get { } //Length: 0
	}

	internal GeneralDigest() { }

	internal GeneralDigest(GeneralDigest t) { }

	public void BlockUpdate(byte[] input, int inOff, int length) { }

	public abstract IMemoable Copy() { }

	protected void CopyIn(GeneralDigest t) { }

	public abstract int DoFinal(byte[] output, int outOff) { }

	public void Finish() { }

	public abstract string get_AlgorithmName() { }

	public int GetByteLength() { }

	public abstract int GetDigestSize() { }

	internal abstract void ProcessBlock() { }

	internal abstract void ProcessLength(long bitLength) { }

	internal abstract void ProcessWord(byte[] input, int inOff) { }

	public virtual void Reset() { }

	public abstract void Reset(IMemoable t) { }

	public void Update(byte input) { }

}
