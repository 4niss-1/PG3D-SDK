namespace Org.BouncyCastle.Utilities;

public abstract class Arrays
{

	protected Arrays() { }

	public static int[] Append(int[] a, int b) { }

	public static short[] Append(short[] a, short b) { }

	public static byte[] Append(byte[] a, byte b) { }

	public static bool AreEqual(uint[] a, uint[] b) { }

	public static bool AreEqual(bool[] a, bool[] b) { }

	public static bool AreEqual(char[] a, char[] b) { }

	public static bool AreEqual(byte[] a, byte[] b) { }

	public static bool AreEqual(int[] a, int[] b) { }

	[Obsolete("Use 'AreEqual' method instead")]
	public static bool AreSame(byte[] a, byte[] b) { }

	public static ulong[] Clone(ulong[] data) { }

	public static ulong[] Clone(ulong[] data, ulong[] existing) { }

	public static long[] Clone(long[] data) { }

	internal static uint[] Clone(uint[] data) { }

	public static int[] Clone(int[] data) { }

	public static byte[] Clone(byte[] data, byte[] existing) { }

	public static byte[] Clone(byte[] data) { }

	public static int[] Concatenate(int[] a, int[] b) { }

	public static byte[] Concatenate(byte[] a, byte[] b) { }

	public static byte[] ConcatenateAll(byte[][] vs) { }

	public static bool ConstantTimeAreEqual(byte[] a, byte[] b) { }

	public static bool Contains(short[] a, short n) { }

	public static bool Contains(byte[] a, byte n) { }

	public static bool Contains(int[] a, int n) { }

	public static BigInteger[] CopyOf(BigInteger[] data, int newLength) { }

	public static long[] CopyOf(long[] data, int newLength) { }

	public static int[] CopyOf(int[] data, int newLength) { }

	public static char[] CopyOf(char[] data, int newLength) { }

	public static byte[] CopyOf(byte[] data, int newLength) { }

	public static BigInteger[] CopyOfRange(BigInteger[] data, int from, int to) { }

	public static long[] CopyOfRange(long[] data, int from, int to) { }

	public static int[] CopyOfRange(int[] data, int from, int to) { }

	public static byte[] CopyOfRange(byte[] data, int from, int to) { }

	public static void Fill(byte[] buf, byte b) { }

	public static int GetHashCode(byte[] data) { }

	public static int GetHashCode(uint[] data, int off, int len) { }

	public static int GetHashCode(uint[] data) { }

	public static int GetHashCode(int[] data, int off, int len) { }

	public static int GetHashCode(ulong[] data) { }

	public static int GetHashCode(int[] data) { }

	public static int GetHashCode(byte[] data, int off, int len) { }

	public static int GetHashCode(ulong[] data, int off, int len) { }

	private static int GetLength(int from, int to) { }

	private static bool HaveSameContents(int[] a, int[] b) { }

	private static bool HaveSameContents(byte[] a, byte[] b) { }

	private static bool HaveSameContents(char[] a, char[] b) { }

	private static bool HaveSameContents(bool[] a, bool[] b) { }

	private static bool HaveSameContents(uint[] a, uint[] b) { }

	public static byte[] Prepend(byte[] a, byte b) { }

	public static short[] Prepend(short[] a, short b) { }

	public static int[] Prepend(int[] a, int b) { }

	public static int[] Reverse(int[] a) { }

	public static byte[] Reverse(byte[] a) { }

	public static string ToString(object[] a) { }

}
