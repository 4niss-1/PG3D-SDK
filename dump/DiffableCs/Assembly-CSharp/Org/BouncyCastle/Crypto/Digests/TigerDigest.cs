namespace Org.BouncyCastle.Crypto.Digests;

public class TigerDigest : IDigest, IMemoable
{
	private const int MyByteLength; //Field offset: 0x0
	private static readonly long[] t1; //Field offset: 0x0
	private const int DigestLength; //Field offset: 0x0
	private static readonly long[] t2; //Field offset: 0x8
	private static readonly long[] t3; //Field offset: 0x10
	private static readonly long[] t4; //Field offset: 0x18
	private long a; //Field offset: 0x10
	private long b; //Field offset: 0x18
	private long c; //Field offset: 0x20
	private long byteCount; //Field offset: 0x28
	private byte[] Buffer; //Field offset: 0x30
	private int bOff; //Field offset: 0x38
	private long[] x; //Field offset: 0x40
	private int xOff; //Field offset: 0x48

	public string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static TigerDigest() { }

	public TigerDigest() { }

	public TigerDigest(TigerDigest t) { }

	public void BlockUpdate(byte[] input, int inOff, int length) { }

	public IMemoable Copy() { }

	public int DoFinal(byte[] output, int outOff) { }

	private void Finish() { }

	public string get_AlgorithmName() { }

	public int GetByteLength() { }

	public int GetDigestSize() { }

	private void KeySchedule() { }

	private void ProcessBlock() { }

	private void ProcessLength(long bitLength) { }

	private void ProcessWord(byte[] b, int off) { }

	public void Reset() { }

	public void Reset(IMemoable other) { }

	private void RoundABC(long x, long mul) { }

	private void RoundBCA(long x, long mul) { }

	private void RoundCAB(long x, long mul) { }

	private void UnpackWord(long r, byte[] output, int outOff) { }

	public void Update(byte input) { }

}
