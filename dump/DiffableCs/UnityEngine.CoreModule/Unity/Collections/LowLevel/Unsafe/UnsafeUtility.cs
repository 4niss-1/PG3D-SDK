namespace Unity.Collections.LowLevel.Unsafe;

[NativeHeader("Runtime/Export/Unsafe/UnsafeUtility.bindings.h")]
[StaticAccessor("UnsafeUtility", StaticAccessorType::DoubleColon (2))]
public static class UnsafeUtility
{
	private struct AlignOfHelper`1
	{
		public byte dummy; //Field offset: 0x0
		public T data; //Field offset: 0x0

	}


	public static void* AddressOf(ref T output) { }

	public static int AlignOf() { }

	public static T ArrayElementAsRef(void* ptr, int index) { }

	internal static T As(object from) { }

	public static T As(ref U from) { }

	public static T AsRef(void* ptr) { }

	public static void CopyPtrToStructure(void* ptr, out T output) { }

	public static bool EnumEquals(T lhs, T rhs) { }

	public static int EnumToInt(T enumValue) { }

	[ThreadSafe(ThrowsException = True)]
	public static void Free(void* memory, Allocator allocator) { }

	public static void Free(void* memory, MemoryLabel label) { }

	[ThreadSafe(ThrowsException = True)]
	public static void FreeTracked(void* memory, Allocator allocator) { }

	internal static string GetReasonForArrayNonBlittable(Array arr) { }

	internal static string GetReasonForGenericListNonBlittable() { }

	private static string GetReasonForTypeNonBlittableImpl(Type t, string name) { }

	private static void InternalCopyPtrToStructure(void* ptr, out T output) { }

	private static void InternalEnumToInt(ref T enumValue, ref int intValue) { }

	internal static bool IsArrayBlittable(Array arr) { }

	public static bool IsBlittable() { }

	[ThreadSafe]
	public static bool IsBlittable(Type type) { }

	private static bool IsBlittableValueType(Type t) { }

	internal static bool IsGenericListBlittable() { }

	[BurstAuthorizedExternalMethod]
	[ThreadSafe(ThrowsException = False)]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.AIModule"})]
	internal static int LeakErase(nint handle, LeakCategory category) { }

	[BurstAuthorizedExternalMethod]
	[ThreadSafe(ThrowsException = False)]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.AIModule"})]
	internal static int LeakRecord(nint handle, LeakCategory category, int callstacksToSkip) { }

	public static void* Malloc(long size, int alignment, Allocator allocator) { }

	[ThreadSafe(ThrowsException = True)]
	private static void* Malloc(long size, int alignment, Allocator allocator, nint label) { }

	public static void* Malloc(long size, int alignment, MemoryLabel label) { }

	public static void* MallocTracked(long size, int alignment, Allocator allocator, int callstacksToSkip) { }

	[ThreadSafe(ThrowsException = True)]
	internal static void* MallocTracked(long size, int alignment, Allocator allocator, int callstacksToSkip, nint label) { }

	public static void MemClear(void* destination, long size) { }

	[ThreadSafe(ThrowsException = True)]
	public static int MemCmp(void* ptr1, void* ptr2, long size) { }

	[ThreadSafe(ThrowsException = True)]
	public static void MemCpy(void* destination, void* source, long size) { }

	[ThreadSafe(ThrowsException = True)]
	public static void MemCpyStride(void* destination, int destinationStride, void* source, int sourceStride, int elementSize, int count) { }

	[ThreadSafe(ThrowsException = True)]
	public static void MemMove(void* destination, void* source, long size) { }

	[ThreadSafe(ThrowsException = True)]
	public static void MemSet(void* destination, byte value, long size) { }

	public static T ReadArrayElement(void* source, int index) { }

	public static T ReadArrayElementWithStride(void* source, int index, int stride) { }

	public static int SizeOf() { }

	[ThreadSafe]
	public static int SizeOf(Type type) { }

	public static void WriteArrayElement(void* destination, int index, T value) { }

	public static void WriteArrayElementWithStride(void* destination, int index, int stride, T value) { }

}
