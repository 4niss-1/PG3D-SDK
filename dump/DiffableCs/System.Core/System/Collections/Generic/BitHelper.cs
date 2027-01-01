namespace System.Collections.Generic;

internal sealed class BitHelper
{
	private readonly int _length; //Field offset: 0x10
	private readonly int* _arrayPtr; //Field offset: 0x18
	private readonly int[] _array; //Field offset: 0x20
	private readonly bool _useStackAlloc; //Field offset: 0x28

	internal BitHelper(int* bitArrayPtr, int length) { }

	internal BitHelper(int[] bitArray, int length) { }

	internal bool IsMarked(int bitPosition) { }

	internal void MarkBit(int bitPosition) { }

	internal static int ToIntArrayLength(int n) { }

}
