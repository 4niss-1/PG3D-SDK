namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
internal struct Memory
{
	[GenerateTestsForBurstCompatibility]
	internal struct Unmanaged
	{
		[GenerateTestsForBurstCompatibility]
		internal struct Array
		{

			private static void* CustomResize(void* oldPointer, long oldCount, long newCount, AllocatorHandle allocator, long size, int align) { }

			private static bool IsCustom(AllocatorHandle allocator) { }

			internal static void* Resize(void* oldPointer, long oldCount, long newCount, AllocatorHandle allocator, long size, int align) { }

			[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
			internal static T* Resize(T* oldPointer, long oldCount, long newCount, AllocatorHandle allocator) { }

		}


		internal static void* Allocate(long size, int align, AllocatorHandle allocator) { }

		internal static void Free(void* pointer, AllocatorHandle allocator) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		internal static void Free(T* pointer, AllocatorHandle allocator) { }

	}


}
