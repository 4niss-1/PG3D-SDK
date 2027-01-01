namespace UnityEngine.Bindings;

[NativeHeader("Runtime/Scripting/Marshalling/BindingsAllocator.h")]
[StaticAccessor("Marshalling::BindingsAllocator", StaticAccessorType::DoubleColon (2))]
[VisibleToOtherModules]
internal static class BindingsAllocator
{
	private struct NativeOwnedMemory
	{
		public void* data; //Field offset: 0x0

	}


	[ThreadSafe]
	public static void Free(void* ptr) { }

	[ThreadSafe]
	public static void FreeNativeOwnedMemory(void* ptr) { }

	public static void* GetNativeOwnedDataPointer(void* ptr) { }

}
