namespace UnityEngine;

internal static class SpookyHash
{
	private struct U
	{
		public byte* p8; //Field offset: 0x0
		public uint* p32; //Field offset: 0x0
		public ulong* p64; //Field offset: 0x0
		public ulong i; //Field offset: 0x0

		public U(ushort* p8) { }

	}


	private static void End(ulong* data, ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3, ref ulong h4, ref ulong h5, ref ulong h6, ref ulong h7, ref ulong h8, ref ulong h9, ref ulong h10, ref ulong h11) { }

	private static void EndPartial(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3, ref ulong h4, ref ulong h5, ref ulong h6, ref ulong h7, ref ulong h8, ref ulong h9, ref ulong h10, ref ulong h11) { }

	public static void Hash(void* message, ulong length, ulong* hash1, ulong* hash2) { }

	private static void Mix(ulong* data, ref ulong s0, ref ulong s1, ref ulong s2, ref ulong s3, ref ulong s4, ref ulong s5, ref ulong s6, ref ulong s7, ref ulong s8, ref ulong s9, ref ulong s10, ref ulong s11) { }

	private static void Rot64(ref ulong x, int k) { }

	private static void Short(void* message, ulong length, ulong* hash1, ulong* hash2) { }

	private static void ShortEnd(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3) { }

	private static void ShortMix(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3) { }

}
