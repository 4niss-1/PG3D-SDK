namespace Org.BouncyCastle.Crypto.Digests;

public class Sha1Digest : GeneralDigest
{
	private const int DigestLength; //Field offset: 0x0
	private const uint Y1; //Field offset: 0x0
	private const uint Y2; //Field offset: 0x0
	private const uint Y3; //Field offset: 0x0
	private const uint Y4; //Field offset: 0x0
	private uint H1; //Field offset: 0x28
	private uint H2; //Field offset: 0x2C
	private uint H3; //Field offset: 0x30
	private uint H4; //Field offset: 0x34
	private uint H5; //Field offset: 0x38
	private uint[] X; //Field offset: 0x40
	private int xOff; //Field offset: 0x48

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public Sha1Digest() { }

	public Sha1Digest(Sha1Digest t) { }

	public override IMemoable Copy() { }

	private void CopyIn(Sha1Digest t) { }

	public override int DoFinal(byte[] output, int outOff) { }

	private static uint F(uint u, uint v, uint w) { }

	private static uint G(uint u, uint v, uint w) { }

	public override string get_AlgorithmName() { }

	public override int GetDigestSize() { }

	private static uint H(uint u, uint v, uint w) { }

	internal override void ProcessBlock() { }

	internal override void ProcessLength(long bitLength) { }

	internal override void ProcessWord(byte[] input, int inOff) { }

	public override void Reset() { }

	public override void Reset(IMemoable other) { }

}
