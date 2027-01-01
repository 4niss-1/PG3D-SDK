namespace Org.BouncyCastle.Crypto.Digests;

public class Sha3Digest : KeccakDigest
{

	public override string AlgorithmName
	{
		 get { } //Length: 71
	}

	public Sha3Digest() { }

	public Sha3Digest(int bitLength) { }

	public Sha3Digest(Sha3Digest source) { }

	private static int CheckBitLength(int bitLength) { }

	public override IMemoable Copy() { }

	public override int DoFinal(byte[] output, int outOff) { }

	protected override int DoFinal(byte[] output, int outOff, byte partialByte, int partialBits) { }

	public override string get_AlgorithmName() { }

}
