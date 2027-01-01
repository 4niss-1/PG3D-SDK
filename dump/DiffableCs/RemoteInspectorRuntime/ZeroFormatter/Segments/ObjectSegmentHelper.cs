namespace ZeroFormatter.Segments;

internal static class ObjectSegmentHelper
{

	public static byte[] CreateExtraFixedBytes(int binaryLastIndex, int schemaLastIndex, int[] elementSizes) { }

	public static T DeserializeSegment(ArraySegment<byte> originalBytes, int index, int lastIndex, DirtyTracker tracker) { }

	public static int DirectCopyAll(ArraySegment<byte> originalBytes, ref byte[] targetBytes, int targetOffset) { }

	public static int GetByteSize(ArraySegment<byte> originalBytes) { }

	public static Exception GetException1(string msgFormat, object o) { }

	private static int GetExtraBytesOffset(byte[] extraBytes, int binaryLastIndex, int index) { }

	public static T GetFixedProperty(ArraySegment<byte> bytes, int index, int lastIndex, byte[] extraBytes, DirtyTracker tracker) { }

	public static int GetOffset(ArraySegment<byte> originalBytes, int index, int lastIndex, DirtyTracker tracker) { }

	public static ArraySegment<byte> GetSegment(ArraySegment<byte> originalBytes, int index, int lastIndex, DirtyTracker tracker) { }

	public static int SerializeCacheSegment(ref byte[] targetBytes, int startOffset, int offset, int index, ref CacheSegment<TTypeResolver, T> segment) { }

	public static int SerializeFixedLength(ref byte[] targetBytes, int startOffset, int offset, int index, int lastIndex, ArraySegment<byte> originalBytes, byte[] extraBytes, DirtyTracker tracker) { }

	public static int SerializeFromFormatter(ref byte[] bytes, int startOffset, int offset, int index, T value) { }

	public static int SerializeSegment(ref byte[] targetBytes, int startOffset, int offset, int index, T segment) { }

	public static void SetFixedProperty(ArraySegment<byte> bytes, int index, int lastIndex, byte[] extraBytes, T value, DirtyTracker tracker) { }

	public static int WriteSize(ref byte[] targetBytes, int startOffset, int lastOffset, int lastIndex) { }

}
