namespace Org.BouncyCastle.Math.EC;

internal class LongArray
{
	private static readonly ushort[] INTERLEAVE2_TABLE; //Field offset: 0x0
	private const string ZEROES; //Field offset: 0x0
	private static readonly int[] INTERLEAVE3_TABLE; //Field offset: 0x8
	private static readonly int[] INTERLEAVE4_TABLE; //Field offset: 0x10
	private static readonly int[] INTERLEAVE5_TABLE; //Field offset: 0x18
	private static readonly long[] INTERLEAVE7_TABLE; //Field offset: 0x20
	internal static readonly byte[] BitLengths; //Field offset: 0x28
	private long[] m_ints; //Field offset: 0x10

	public int Length
	{
		 get { } //Length: 26
	}

	private static LongArray() { }

	public LongArray(BigInteger bigInt) { }

	public LongArray(int intLen) { }

	public LongArray(long[] ints) { }

	public LongArray(long[] ints, int off, int len) { }

	private static void Add(long[] x, int xOff, long[] y, int yOff, int count) { }

	private static void Add(long[] x, int xOff, long[] y, int yOff, long[] z, int zOff, int count) { }

	private static void AddBoth(long[] x, int xOff, long[] y1, int y1Off, long[] y2, int y2Off, int count) { }

	public LongArray AddOne() { }

	private void AddShiftedByBitsSafe(LongArray other, int otherDegree, int bits) { }

	public void AddShiftedByWords(LongArray other, int words) { }

	private static long AddShiftedDown(long[] x, int xOff, long[] y, int yOff, int count, int shift) { }

	private static long AddShiftedUp(long[] x, int xOff, long[] y, int yOff, int count, int shift) { }

	private static int BitLength(long w) { }

	public LongArray Copy() { }

	public int Degree() { }

	private int DegreeFrom(int limit) { }

	private static void Distribute(long[] x, int src, int dst1, int dst2, int count) { }

	public virtual bool Equals(LongArray other) { }

	public override bool Equals(object obj) { }

	private static void FlipBit(long[] buf, int off, int n) { }

	private static void FlipVector(long[] x, int xOff, long[] y, int yOff, int yLen, int bits) { }

	private static void FlipWord(long[] buf, int off, int bit, long word) { }

	public int get_Length() { }

	public override int GetHashCode() { }

	public int GetUsedLength() { }

	public int GetUsedLengthFrom(int from) { }

	private static void Interleave(long[] x, int xOff, long[] z, int zOff, int count, int width) { }

	private static long Interleave2_32to64(int x) { }

	private static long Interleave2_n(long x, int rounds) { }

	private static void Interleave2_n(long[] x, int xOff, long[] z, int zOff, int count, int rounds) { }

	private static long Interleave3(long x) { }

	private static void Interleave3(long[] x, int xOff, long[] z, int zOff, int count) { }

	private static long Interleave3_13to65(int x) { }

	private static long Interleave3_21to63(int x) { }

	private static long Interleave4_16to64(int x) { }

	private static long Interleave5(long x) { }

	private static void Interleave5(long[] x, int xOff, long[] z, int zOff, int count) { }

	private static long Interleave7(long x) { }

	private static void Interleave7(long[] x, int xOff, long[] z, int zOff, int count) { }

	public bool IsOne() { }

	public bool IsZero() { }

	public LongArray ModInverse(int m, int[] ks) { }

	public LongArray ModMultiply(LongArray other, int m, int[] ks) { }

	public LongArray ModMultiplyAlt(LongArray other, int m, int[] ks) { }

	public LongArray ModMultiplyLD(LongArray other, int m, int[] ks) { }

	public LongArray ModReduce(int m, int[] ks) { }

	public LongArray ModSquare(int m, int[] ks) { }

	public LongArray ModSquareN(int n, int m, int[] ks) { }

	public LongArray Multiply(LongArray other, int m, int[] ks) { }

	private static void MultiplyWord(long a, long[] b, int bLen, long[] c, int cOff) { }

	public void Reduce(int m, int[] ks) { }

	private static void ReduceBit(long[] buf, int off, int bit, int m, int[] ks) { }

	private static void ReduceBitWise(long[] buf, int off, int BitLength, int m, int[] ks) { }

	private static int ReduceInPlace(long[] buf, int off, int len, int m, int[] ks) { }

	private static LongArray ReduceResult(long[] buf, int off, int len, int m, int[] ks) { }

	private static void ReduceVectorWise(long[] buf, int off, int len, int words, int m, int[] ks) { }

	private static void ReduceWord(long[] buf, int off, int bit, long word, int m, int[] ks) { }

	private static void ReduceWordWise(long[] buf, int off, int len, int toBit, int m, int[] ks) { }

	private long[] ResizedInts(int newLen) { }

	private static long ShiftUp(long[] x, int xOff, long[] z, int zOff, int count, int shift) { }

	private static long ShiftUp(long[] x, int xOff, int count, int shift) { }

	public LongArray Square(int m, int[] ks) { }

	private static void SquareInPlace(long[] x, int xLen, int m, int[] ks) { }

	private static bool TestBit(long[] buf, int off, int n) { }

	public bool TestBitZero() { }

	public BigInteger ToBigInteger() { }

	public override string ToString() { }

}
