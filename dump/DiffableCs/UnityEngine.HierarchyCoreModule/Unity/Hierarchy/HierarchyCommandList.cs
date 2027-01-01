namespace Unity.Hierarchy;

[NativeHeader("Modules/HierarchyCore/Public/HierarchyCommandList.h")]
[NativeHeader("Modules/HierarchyCore/HierarchyCommandListBindings.h")]
[RequiredByNativeCode]
public sealed class HierarchyCommandList : IDisposable
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToUnmanaged(HierarchyCommandList cmdList) { }

	}

	private nint m_Ptr; //Field offset: 0x10
	private readonly bool m_IsOwner; //Field offset: 0x18

	private HierarchyCommandList(nint nativePtr) { }

	[RequiredByNativeCode]
	private static nint CreateCommandList(nint nativePtr) { }

	[FreeFunction("HierarchyCommandListBindings::Destroy", IsThreadSafe = True)]
	private static void Destroy(nint nativePtr) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	protected override void Finalize() { }

	internal static HierarchyCommandList FromIntPtr(nint handlePtr) { }

}
