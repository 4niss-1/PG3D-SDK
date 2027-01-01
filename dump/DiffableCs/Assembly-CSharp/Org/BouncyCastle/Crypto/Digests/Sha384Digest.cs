namespace Org.BouncyCastle.Crypto.Digests;

public class Sha384Digest : LongDigest
{
	private const int DigestLength; //Field offset: 0x0

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public Sha384Digest() { }

	public Sha384Digest(Sha384Digest t) { }

	public override IMemoable Copy() { }

	public override int DoFinal(byte[] output, int outOff) { }

	public override string get_AlgorithmName() { }

	public override int GetDigestSize() { }

	public override void Reset() { }

	public override void Reset(IMemoable other) { }

}
