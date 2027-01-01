namespace Org.BouncyCastle.Crypto.Digests;

public class Sha256Digest : GeneralDigest
{
	private const int DigestLength; //Field offset: 0x0
	private static readonly uint[] K; //Field offset: 0x0
	private uint H1; //Field offset: 0x28
	private uint H2; //Field offset: 0x2C
	private uint H3; //Field offset: 0x30
	private uint H4; //Field offset: 0x34
	private uint H5; //Field offset: 0x38
	private uint H6; //Field offset: 0x3C
	private uint H7; //Field offset: 0x40
	private uint H8; //Field offset: 0x44
	private uint[] X; //Field offset: 0x48
	private int xOff; //Field offset: 0x50

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static Sha256Digest() { }

	public Sha256Digest() { }

	public Sha256Digest(Sha256Digest t) { }

	public override IMemoable Copy() { }

	private void CopyIn(Sha256Digest t) { }

	public override int DoFinal(byte[] output, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetDigestSize() { }

	private void initHs() { }

	internal override void ProcessBlock() { }

	internal override void ProcessLength(long bitLength) { }

	internal override void ProcessWord(byte[] input, int inOff) { }

	public override void Reset(IMemoable other) { }

	public override void Reset() { }

	private static uint Sum0Maj(uint x, uint y, uint z) { }

	private static uint Sum1Ch(uint x, uint y, uint z) { }

	private static uint Theta0(uint x) { }

	private static uint Theta1(uint x) { }

}
