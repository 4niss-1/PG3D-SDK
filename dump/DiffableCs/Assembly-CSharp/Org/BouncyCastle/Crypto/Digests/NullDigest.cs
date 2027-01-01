namespace Org.BouncyCastle.Crypto.Digests;

public class NullDigest : IDigest
{
	private readonly MemoryStream bOut; //Field offset: 0x10

	public string AlgorithmName
	{
		 get { } //Length: 44
	}

	public NullDigest() { }

	public void BlockUpdate(byte[] inBytes, int inOff, int len) { }

	public int DoFinal(byte[] outBytes, int outOff) { }

	public string get_AlgorithmName() { }

	public int GetByteLength() { }

	public int GetDigestSize() { }

	public void Reset() { }

	public void Update(byte b) { }

}
