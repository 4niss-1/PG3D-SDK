namespace UnityEngine.InputSystem.Utilities;

internal static class MemoryHelpers
{
	public struct BitRegion
	{
		public uint bitOffset; //Field offset: 0x0
		public uint sizeInBits; //Field offset: 0x4

		public bool isEmpty
		{
			 get { } //Length: 8
		}

		public BitRegion(uint bitOffset, uint sizeInBits) { }

		public BitRegion(uint byteOffset, uint bitOffset, uint sizeInBits) { }

		public bool get_isEmpty() { }

		public BitRegion Overlap(BitRegion other) { }

	}


	public static uint AlignNatural(uint offset, uint sizeInBytes) { }

	public static bool Compare(void* ptr1, void* ptr2, BitRegion region) { }

	public static uint ComputeFollowingByteOffset(uint byteOffset, uint sizeInBits) { }

	public static bool MemCmpBitRegion(void* ptr1, void* ptr2, uint bitOffset, uint bitCount, void* mask = null) { }

	public static void MemCpyBitRegion(void* destination, void* source, uint bitOffset, uint bitCount) { }

	public static void MemCpyMasked(void* destination, void* source, int numBytes, void* mask) { }

	public static void MemSet(void* destination, int numBytes, byte value) { }

	public static int ReadExcessKMultipleBitsAsInt(void* ptr, uint bitOffset, uint bitCount) { }

	public static float ReadMultipleBitsAsNormalizedUInt(void* ptr, uint bitOffset, uint bitCount) { }

	public static uint ReadMultipleBitsAsUInt(void* ptr, uint bitOffset, uint bitCount) { }

	public static bool ReadSingleBit(void* ptr, uint bitOffset) { }

	public static int ReadTwosComplementMultipleBitsAsInt(void* ptr, uint bitOffset, uint bitCount) { }

	public static void SetBitsInBuffer(void* buffer, int byteOffset, int bitOffset, int sizeInBits, bool value) { }

	public static void Swap(ref TValue a, ref TValue b) { }

	public static void WriteIntAsExcessKMultipleBits(void* ptr, uint bitOffset, uint bitCount, int value) { }

	public static void WriteIntAsTwosComplementMultipleBits(void* ptr, uint bitOffset, uint bitCount, int value) { }

	public static void WriteNormalizedUIntAsMultipleBits(void* ptr, uint bitOffset, uint bitCount, float value) { }

	public static void WriteSingleBit(void* ptr, uint bitOffset, bool value) { }

	public static void WriteUIntAsMultipleBits(void* ptr, uint bitOffset, uint bitCount, uint value) { }

}
