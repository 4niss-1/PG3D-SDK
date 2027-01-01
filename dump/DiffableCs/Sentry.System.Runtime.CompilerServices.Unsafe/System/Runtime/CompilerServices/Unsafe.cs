namespace System.Runtime.CompilerServices;

internal static class Unsafe
{

	[NonVersionable]
	public static T Add(ref T source, nint elementOffset) { }

	[NonVersionable]
	public static T AddByteOffset(ref T source, nint byteOffset) { }

	[NonVersionable]
	public static TTo As(ref TFrom source) { }

	[NonVersionable]
	public static void* AsPointer(ref T value) { }

	[NonVersionable]
	public static T ReadUnaligned(ref byte source) { }

	[NonVersionable]
	public static int SizeOf() { }

	[NonVersionable]
	public static void WriteUnaligned(ref byte destination, T value) { }

}
