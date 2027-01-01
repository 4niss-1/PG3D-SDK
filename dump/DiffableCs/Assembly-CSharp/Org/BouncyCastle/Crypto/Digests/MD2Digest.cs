namespace Org.BouncyCastle.Crypto.Digests;

public class MD2Digest : IDigest, IMemoable
{
	private const int DigestLength; //Field offset: 0x0
	private const int BYTE_LENGTH; //Field offset: 0x0
	private static readonly byte[] S; //Field offset: 0x0
	private byte[] X; //Field offset: 0x10
	private int xOff; //Field offset: 0x18
	private byte[] M; //Field offset: 0x20
	private int mOff; //Field offset: 0x28
	private byte[] C; //Field offset: 0x30
	private int COff; //Field offset: 0x38

	public string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static MD2Digest() { }

	public MD2Digest() { }

	public MD2Digest(MD2Digest t) { }

	public void BlockUpdate(byte[] input, int inOff, int length) { }

	public IMemoable Copy() { }

	private void CopyIn(MD2Digest t) { }

	public int DoFinal(byte[] output, int outOff) { }

	public string get_AlgorithmName() { }

	public int GetByteLength() { }

	public int GetDigestSize() { }

	internal void ProcessBlock(byte[] m) { }

	internal void ProcessChecksum(byte[] m) { }

	public void Reset() { }

	public void Reset(IMemoable other) { }

	public void Update(byte input) { }

}
