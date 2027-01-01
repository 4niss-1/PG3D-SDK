namespace Org.BouncyCastle.Crypto.Digests;

public sealed class WhirlpoolDigest : IDigest, IMemoable
{
	private const int BYTE_LENGTH; //Field offset: 0x0
	private const int DIGEST_LENGTH_BYTES; //Field offset: 0x0
	private const int ROUNDS; //Field offset: 0x0
	private const int REDUCTION_POLYNOMIAL; //Field offset: 0x0
	private static readonly int[] SBOX; //Field offset: 0x0
	private const int BITCOUNT_ARRAY_SIZE; //Field offset: 0x0
	private static readonly long[] C0; //Field offset: 0x8
	private static readonly long[] C1; //Field offset: 0x10
	private static readonly long[] C2; //Field offset: 0x18
	private static readonly long[] C3; //Field offset: 0x20
	private static readonly long[] C4; //Field offset: 0x28
	private static readonly long[] C5; //Field offset: 0x30
	private static readonly long[] C6; //Field offset: 0x38
	private static readonly long[] C7; //Field offset: 0x40
	private static readonly short[] EIGHT; //Field offset: 0x48
	private readonly long[] _rc; //Field offset: 0x10
	private byte[] _buffer; //Field offset: 0x18
	private int _bufferPos; //Field offset: 0x20
	private short[] _bitCount; //Field offset: 0x28
	private long[] _hash; //Field offset: 0x30
	private long[] _K; //Field offset: 0x38
	private long[] _L; //Field offset: 0x40
	private long[] _block; //Field offset: 0x48
	private long[] _state; //Field offset: 0x50

	public string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static WhirlpoolDigest() { }

	public WhirlpoolDigest() { }

	public WhirlpoolDigest(WhirlpoolDigest originalDigest) { }

	public void BlockUpdate(byte[] input, int inOff, int length) { }

	private static long bytesToLongFromBuffer(byte[] buffer, int startPos) { }

	private static void convertLongToByteArray(long inputLong, byte[] outputArray, int offSet) { }

	public IMemoable Copy() { }

	private byte[] copyBitLength() { }

	public int DoFinal(byte[] output, int outOff) { }

	private void finish() { }

	public string get_AlgorithmName() { }

	public int GetByteLength() { }

	public int GetDigestSize() { }

	private void increment() { }

	private static int maskWithReductionPolynomial(int input) { }

	private static long packIntoLong(int b7, int b6, int b5, int b4, int b3, int b2, int b1, int b0) { }

	private void processBlock() { }

	private void processFilledBuffer() { }

	public void Reset() { }

	public void Reset(IMemoable other) { }

	public void Update(byte input) { }

}
