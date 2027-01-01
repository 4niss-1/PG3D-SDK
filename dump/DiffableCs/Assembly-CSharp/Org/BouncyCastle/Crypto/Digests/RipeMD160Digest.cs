namespace Org.BouncyCastle.Crypto.Digests;

public class RipeMD160Digest : GeneralDigest
{
	private const int DigestLength; //Field offset: 0x0
	private int H0; //Field offset: 0x28
	private int H1; //Field offset: 0x2C
	private int H2; //Field offset: 0x30
	private int H3; //Field offset: 0x34
	private int H4; //Field offset: 0x38
	private int[] X; //Field offset: 0x40
	private int xOff; //Field offset: 0x48

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public RipeMD160Digest() { }

	public RipeMD160Digest(RipeMD160Digest t) { }

	public override IMemoable Copy() { }

	private void CopyIn(RipeMD160Digest t) { }

	public override int DoFinal(byte[] output, int outOff) { }

	private int F1(int x, int y, int z) { }

	private int F2(int x, int y, int z) { }

	private int F3(int x, int y, int z) { }

	private int F4(int x, int y, int z) { }

	private int F5(int x, int y, int z) { }

	public override string get_AlgorithmName() { }

	public override int GetDigestSize() { }

	internal override void ProcessBlock() { }

	internal override void ProcessLength(long bitLength) { }

	internal override void ProcessWord(byte[] input, int inOff) { }

	public override void Reset() { }

	public override void Reset(IMemoable other) { }

	private int RL(int x, int n) { }

	private void UnpackWord(int word, byte[] outBytes, int outOff) { }

}
