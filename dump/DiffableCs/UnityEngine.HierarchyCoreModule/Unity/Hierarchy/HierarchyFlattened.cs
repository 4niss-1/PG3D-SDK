namespace Unity.Hierarchy;

[DefaultMember("Item")]
[NativeHeader("Modules/HierarchyCore/HierarchyFlattenedBindings.h")]
[NativeHeader("Modules/HierarchyCore/Public/HierarchyFlattened.h")]
[RequiredByNativeCode]
public sealed class HierarchyFlattened : IDisposable
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToUnmanaged(HierarchyFlattened hierarchyFlattened) { }

	}

	public struct Enumerator
	{
		private readonly HierarchyFlattened m_HierarchyFlattened; //Field offset: 0x0
		private readonly ReadOnlyNativeVector<HierarchyFlattenedNode> m_FlattenedNodes; //Field offset: 0x8
		private readonly int m_Version; //Field offset: 0x18
		private int m_Index; //Field offset: 0x1C

		[IsReadOnly]
		public HierarchyFlattenedNode Current
		{
			 get { } //Length: 155
		}

		internal Enumerator(HierarchyFlattened hierarchyFlattened) { }

		public HierarchyFlattenedNode get_Current() { }

		public bool MoveNext() { }

	}

	private nint m_Ptr; //Field offset: 0x10
	internal readonly Hierarchy m_Hierarchy; //Field offset: 0x18
	private ReadOnlyNativeVector<HierarchyFlattenedNode> m_FlattenedNodes; //Field offset: 0x20
	private int m_Version; //Field offset: 0x30
	private readonly bool m_IsOwner; //Field offset: 0x34

	public bool IsCreated
	{
		 get { } //Length: 9
	}

	[IsReadOnly]
	public HierarchyFlattenedNode Item
	{
		 get { } //Length: 71
	}

	public bool UpdateNeeded
	{
		[NativeMethod("UpdateNeeded", IsThreadSafe = True)]
		 get { } //Length: 81
	}

	internal int Version
	{
		 get { } //Length: 4
	}

	public HierarchyFlattened(Hierarchy hierarchy) { }

	private HierarchyFlattened(nint nativePtr, Hierarchy hierarchy, nint flattenedNodesPtr, int flattenedNodesCount, int version) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public bool Contains(in HierarchyNode node) { }

	private static bool Contains_Injected(nint _unity_self, in HierarchyNode node) { }

	[FreeFunction("HierarchyFlattenedBindings::Create", IsThreadSafe = True)]
	private static nint Create(nint handlePtr, Hierarchy hierarchy, out nint nodesPtr, out int nodesCount, out int version) { }

	private static nint Create_Injected(nint handlePtr, nint hierarchy, out nint nodesPtr, out int nodesCount, out int version) { }

	[RequiredByNativeCode]
	private static nint CreateHierarchyFlattened(nint nativePtr, nint hierarchyPtr, nint flattenedNodesPtr, int flattenedNodesCount, int version) { }

	[FreeFunction("HierarchyFlattenedBindings::Destroy", IsThreadSafe = True)]
	private static void Destroy(nint nativePtr) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	public HierarchyFlattenedChildrenEnumerable EnumerateChildren(in HierarchyNode node) { }

	protected override void Finalize() { }

	internal static HierarchyFlattened FromIntPtr(nint handlePtr) { }

	public bool get_IsCreated() { }

	public HierarchyFlattenedNode get_Item(int index) { }

	[NativeMethod("UpdateNeeded", IsThreadSafe = True)]
	public bool get_UpdateNeeded() { }

	private static bool get_UpdateNeeded_Injected(nint _unity_self) { }

	internal int get_Version() { }

	public Enumerator GetEnumerator() { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public int IndexOf(in HierarchyNode node) { }

	private static int IndexOf_Injected(nint _unity_self, in HierarchyNode node) { }

	[NativeMethod(IsThreadSafe = True)]
	public void Update() { }

	private static void Update_Injected(nint _unity_self) { }

	[RequiredByNativeCode]
	private static void UpdateHierarchyFlattened(nint handlePtr, nint flattenedNodesPtr, int flattenedNodesCount, int version) { }

}
