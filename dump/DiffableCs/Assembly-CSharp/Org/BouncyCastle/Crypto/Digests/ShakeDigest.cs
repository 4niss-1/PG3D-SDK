namespace Org.BouncyCastle.Crypto.Digests;

public class ShakeDigest : KeccakDigest, IXof, IDigest
{

	public override string AlgorithmName
	{
		 get { } //Length: 71
	}

	public ShakeDigest() { }

	public ShakeDigest(int bitLength) { }

	public ShakeDigest(ShakeDigest source) { }

	private static int CheckBitLength(int bitLength) { }

	public override IMemoable Copy() { }

	public override int DoFinal(byte[] output, int outOff) { }

	public virtual int DoFinal(byte[] output, int outOff, int outLen) { }

	protected override int DoFinal(byte[] output, int outOff, byte partialByte, int partialBits) { }

	protected virtual int DoFinal(byte[] output, int outOff, int outLen, byte partialByte, int partialBits) { }

	public virtual int DoOutput(byte[] output, int outOff, int outLen) { }

	public override string get_AlgorithmName() { }

}
