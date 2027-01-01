namespace Org.BouncyCastle.Crypto.Digests;

public class MD4Digest : GeneralDigest
{
	private const int DigestLength; //Field offset: 0x0
	private const int S32; //Field offset: 0x0
	private const int S31; //Field offset: 0x0
	private const int S24; //Field offset: 0x0
	private const int S23; //Field offset: 0x0
	private const int S22; //Field offset: 0x0
	private const int S21; //Field offset: 0x0
	private const int S14; //Field offset: 0x0
	private const int S33; //Field offset: 0x0
	private const int S13; //Field offset: 0x0
	private const int S11; //Field offset: 0x0
	private const int S12; //Field offset: 0x0
	private const int S34; //Field offset: 0x0
	private int H1; //Field offset: 0x28
	private int H2; //Field offset: 0x2C
	private int H3; //Field offset: 0x30
	private int H4; //Field offset: 0x34
	private int[] X; //Field offset: 0x38
	private int xOff; //Field offset: 0x40

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public MD4Digest() { }

	public MD4Digest(MD4Digest t) { }

	public override IMemoable Copy() { }

	private void CopyIn(MD4Digest t) { }

	public override int DoFinal(byte[] output, int outOff) { }

	private int F(int u, int v, int w) { }

	private int G(int u, int v, int w) { }

	public override string get_AlgorithmName() { }

	public override int GetDigestSize() { }

	private int H(int u, int v, int w) { }

	internal override void ProcessBlock() { }

	internal override void ProcessLength(long bitLength) { }

	internal override void ProcessWord(byte[] input, int inOff) { }

	public override void Reset() { }

	public override void Reset(IMemoable other) { }

	private int RotateLeft(int x, int n) { }

	private void UnpackWord(int word, byte[] outBytes, int outOff) { }

}
