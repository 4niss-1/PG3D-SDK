namespace System.Reflection.Internal;

internal static class ImmutableByteArrayInterop
{
	private struct ByteArrayUnion
	{
		internal byte[] UnderlyingArray; //Field offset: 0x0
		internal ImmutableArray<byte> ImmutableArray; //Field offset: 0x0

	}


	internal static ImmutableArray<byte> DangerousCreateFromUnderlyingArray(ref byte[] array) { }

}
