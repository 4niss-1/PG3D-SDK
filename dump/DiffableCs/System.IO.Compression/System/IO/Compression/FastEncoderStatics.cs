namespace System.IO.Compression;

internal static class FastEncoderStatics
{
	internal static readonly byte[] FastEncoderTreeStructureData; //Field offset: 0x0
	internal const int BFinalNoCompressionHeaderBitCount; //Field offset: 0x0
	internal const uint BFinalNoCompressionHeader; //Field offset: 0x0
	internal const int NoCompressionHeaderBitCount; //Field offset: 0x0
	internal const uint NoCompressionHeader; //Field offset: 0x0
	internal const int FastEncoderPostTreeBitCount; //Field offset: 0x0
	internal const uint FastEncoderPostTreeBitBuf; //Field offset: 0x0
	internal const int NumDistBaseCodes; //Field offset: 0x0
	internal const int NumLengthBaseCodes; //Field offset: 0x0
	internal const int NumChars; //Field offset: 0x0
	internal const int MaxCodeLen; //Field offset: 0x0
	internal static readonly byte[] BFinalFastEncoderTreeStructureData; //Field offset: 0x8
	internal static readonly uint[] FastEncoderLiteralCodeInfo; //Field offset: 0x10
	internal static readonly uint[] FastEncoderDistanceCodeInfo; //Field offset: 0x18
	internal static readonly uint[] BitMask; //Field offset: 0x20
	internal static readonly byte[] ExtraLengthBits; //Field offset: 0x28
	internal static readonly byte[] ExtraDistanceBits; //Field offset: 0x30
	private static readonly byte[] s_distLookup; //Field offset: 0x38

	private static FastEncoderStatics() { }

	public static uint BitReverse(uint code, int length) { }

	private static byte[] CreateDistanceLookup() { }

	internal static int GetSlot(int pos) { }

}
