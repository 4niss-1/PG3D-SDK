namespace BestHTTP.Decompression.Zlib;

internal sealed class StaticTree
{
	internal static readonly short[] lengthAndLiteralsTreeCodes; //Field offset: 0x0
	internal static readonly short[] distTreeCodes; //Field offset: 0x8
	internal static readonly StaticTree Literals; //Field offset: 0x10
	internal static readonly StaticTree Distances; //Field offset: 0x18
	internal static readonly StaticTree BitLengths; //Field offset: 0x20
	internal short[] treeCodes; //Field offset: 0x10
	internal int[] extraBits; //Field offset: 0x18
	internal int extraBase; //Field offset: 0x20
	internal int elems; //Field offset: 0x24
	internal int maxLength; //Field offset: 0x28

	private static StaticTree() { }

	private StaticTree(short[] treeCodes, int[] extraBits, int extraBase, int elems, int maxLength) { }

}
