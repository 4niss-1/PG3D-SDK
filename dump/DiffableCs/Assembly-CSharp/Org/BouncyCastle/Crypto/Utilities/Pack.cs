namespace Org.BouncyCastle.Crypto.Utilities;

internal sealed class Pack
{

	private Pack() { }

	internal static ushort BE_To_UInt16(byte[] bs) { }

	internal static ushort BE_To_UInt16(byte[] bs, int off) { }

	internal static void BE_To_UInt32(byte[] bs, int off, uint[] ns) { }

	internal static uint BE_To_UInt32(byte[] bs, int off) { }

	internal static uint BE_To_UInt32(byte[] bs) { }

	internal static void BE_To_UInt64(byte[] bs, int off, ulong[] ns) { }

	internal static ulong BE_To_UInt64(byte[] bs) { }

	internal static ulong BE_To_UInt64(byte[] bs, int off) { }

	internal static ushort LE_To_UInt16(byte[] bs, int off) { }

	internal static ushort LE_To_UInt16(byte[] bs) { }

	internal static uint[] LE_To_UInt32(byte[] bs, int off, int count) { }

	internal static void LE_To_UInt32(byte[] bs, int bOff, uint[] ns, int nOff, int count) { }

	internal static void LE_To_UInt32(byte[] bs, int off, uint[] ns) { }

	internal static uint LE_To_UInt32(byte[] bs, int off) { }

	internal static uint LE_To_UInt32(byte[] bs) { }

	internal static ulong LE_To_UInt64(byte[] bs) { }

	internal static ulong LE_To_UInt64(byte[] bs, int off) { }

	internal static void UInt16_To_BE(ushort n, byte[] bs, int off) { }

	internal static void UInt16_To_BE(ushort n, byte[] bs) { }

	internal static void UInt16_To_LE(ushort n, byte[] bs) { }

	internal static void UInt16_To_LE(ushort n, byte[] bs, int off) { }

	internal static void UInt32_To_BE(uint n, byte[] bs, int off) { }

	internal static void UInt32_To_BE(uint n, byte[] bs) { }

	internal static byte[] UInt32_To_BE(uint n) { }

	internal static void UInt32_To_BE(uint[] ns, byte[] bs, int off) { }

	internal static byte[] UInt32_To_BE(uint[] ns) { }

	internal static void UInt32_To_LE(uint n, byte[] bs) { }

	internal static void UInt32_To_LE(uint n, byte[] bs, int off) { }

	internal static void UInt32_To_LE(uint[] ns, byte[] bs, int off) { }

	internal static byte[] UInt32_To_LE(uint n) { }

	internal static byte[] UInt32_To_LE(uint[] ns) { }

	internal static void UInt64_To_BE(ulong[] ns, byte[] bs, int off) { }

	internal static void UInt64_To_BE(ulong n, byte[] bs) { }

	internal static byte[] UInt64_To_BE(ulong n) { }

	internal static void UInt64_To_BE(ulong n, byte[] bs, int off) { }

	internal static byte[] UInt64_To_BE(ulong[] ns) { }

	internal static byte[] UInt64_To_LE(ulong n) { }

	internal static void UInt64_To_LE(ulong n, byte[] bs) { }

	internal static void UInt64_To_LE(ulong n, byte[] bs, int off) { }

}
