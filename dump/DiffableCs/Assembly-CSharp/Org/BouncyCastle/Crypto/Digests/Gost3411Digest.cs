namespace Org.BouncyCastle.Crypto.Digests;

public class Gost3411Digest : IDigest, IMemoable
{
	private const int DIGEST_LENGTH; //Field offset: 0x0
	private static readonly byte[] C2; //Field offset: 0x0
	private byte[] H; //Field offset: 0x10
	private byte[] L; //Field offset: 0x18
	private byte[] M; //Field offset: 0x20
	private byte[] Sum; //Field offset: 0x28
	private byte[][] C; //Field offset: 0x30
	private byte[] xBuf; //Field offset: 0x38
	private int xBufOff; //Field offset: 0x40
	private ulong byteCount; //Field offset: 0x48
	private readonly IBlockCipher cipher; //Field offset: 0x50
	private byte[] sBox; //Field offset: 0x58
	private byte[] K; //Field offset: 0x60
	private byte[] a; //Field offset: 0x68
	internal short[] wS; //Field offset: 0x70
	internal short[] w_S; //Field offset: 0x78
	internal byte[] S; //Field offset: 0x80
	internal byte[] U; //Field offset: 0x88
	internal byte[] V; //Field offset: 0x90
	internal byte[] W; //Field offset: 0x98

	public string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static Gost3411Digest() { }

	public Gost3411Digest() { }

	public Gost3411Digest(byte[] sBoxParam) { }

	public Gost3411Digest(Gost3411Digest t) { }

	private byte[] A(byte[] input) { }

	public void BlockUpdate(byte[] input, int inOff, int length) { }

	public IMemoable Copy() { }

	private static void cpyBytesToShort(byte[] S, short[] wS) { }

	private static void cpyShortToBytes(short[] wS, byte[] S) { }

	public int DoFinal(byte[] output, int outOff) { }

	private void E(byte[] key, byte[] s, int sOff, byte[] input, int inOff) { }

	private void finish() { }

	private void fw(byte[] input) { }

	public string get_AlgorithmName() { }

	public int GetByteLength() { }

	public int GetDigestSize() { }

	private static byte[][] MakeC() { }

	private byte[] P(byte[] input) { }

	private void processBlock(byte[] input, int inOff) { }

	public void Reset(IMemoable other) { }

	public void Reset() { }

	private void sumByteArray(byte[] input) { }

	public void Update(byte input) { }

}
