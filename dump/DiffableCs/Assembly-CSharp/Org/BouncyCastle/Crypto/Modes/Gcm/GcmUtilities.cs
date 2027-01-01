namespace Org.BouncyCastle.Crypto.Modes.Gcm;

internal abstract class GcmUtilities
{
	private const uint E1; //Field offset: 0x0
	private const ulong E1L; //Field offset: 0x0
	private static readonly uint[] LOOKUP; //Field offset: 0x0

	private static GcmUtilities() { }

	protected GcmUtilities() { }

	internal static byte[] AsBytes(uint[] x) { }

	internal static void AsBytes(uint[] x, byte[] z) { }

	internal static byte[] AsBytes(ulong[] x) { }

	internal static void AsBytes(ulong[] x, byte[] z) { }

	internal static uint[] AsUints(byte[] bs) { }

	internal static void AsUints(byte[] bs, uint[] output) { }

	public static void AsUlongs(byte[] x, ulong[] z) { }

	internal static ulong[] AsUlongs(byte[] x) { }

	private static uint[] GenerateLookup() { }

	internal static void Multiply(byte[] x, byte[] y) { }

	internal static void Multiply(uint[] x, uint[] y) { }

	internal static void Multiply(ulong[] x, ulong[] y) { }

	internal static void MultiplyP(uint[] x) { }

	internal static void MultiplyP(uint[] x, uint[] z) { }

	internal static void MultiplyP8(uint[] x) { }

	internal static void MultiplyP8(uint[] x, uint[] y) { }

	internal static byte[] OneAsBytes() { }

	internal static uint[] OneAsUints() { }

	internal static ulong[] OneAsUlongs() { }

	internal static uint ShiftRight(uint[] x, uint[] z) { }

	internal static uint ShiftRight(uint[] x) { }

	internal static uint ShiftRightN(uint[] x, int n, uint[] z) { }

	internal static uint ShiftRightN(uint[] x, int n) { }

	internal static void Xor(byte[] x, byte[] y) { }

	internal static void Xor(byte[] x, byte[] y, int yOff, int yLen) { }

	internal static void Xor(byte[] x, byte[] y, byte[] z) { }

	internal static void Xor(uint[] x, uint[] y) { }

	internal static void Xor(uint[] x, uint[] y, uint[] z) { }

	internal static void Xor(ulong[] x, ulong[] y) { }

	internal static void Xor(ulong[] x, ulong[] y, ulong[] z) { }

}
