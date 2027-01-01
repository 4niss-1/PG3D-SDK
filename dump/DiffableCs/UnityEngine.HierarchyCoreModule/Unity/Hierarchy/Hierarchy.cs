namespace Unity.Hierarchy;

[NativeHeader("Modules/HierarchyCore/Public/HierarchyNodeTypeHandlerBase.h")]
[NativeHeader("Modules/HierarchyCore/Public/Hierarchy.h")]
[NativeHeader("Modules/HierarchyCore/HierarchyBindings.h")]
[RequiredByNativeCode]
public sealed class Hierarchy : IDisposable
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToUnmanaged(Hierarchy hierarchy) { }

	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.HierarchyModule"})]
	internal delegate HandlerCreatedEventHandler
	{

		public HandlerCreatedEventHandler(object object, nint method) { }

		public virtual void Invoke(HierarchyNodeTypeHandlerBase handler) { }

	}

	private nint m_Ptr; //Field offset: 0x10
	private readonly nint m_RootPtr; //Field offset: 0x18
	private readonly nint m_VersionPtr; //Field offset: 0x20
	private readonly bool m_IsOwner; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private HandlerCreatedEventHandler HandlerCreated; //Field offset: 0x30

	public bool IsCreated
	{
		 get { } //Length: 9
	}

	[IsReadOnly]
	public HierarchyNode Root
	{
		 get { } //Length: 13
	}

	public bool UpdateNeeded
	{
		[NativeMethod("UpdateNeeded", IsThreadSafe = True)]
		 get { } //Length: 81
	}

	internal int Version
	{
		 get { } //Length: 22
	}

	private Hierarchy(nint nativePtr, nint rootPtr, nint versionPtr) { }

	public Hierarchy() { }

	public HierarchyNode Add(in HierarchyNode parent) { }

	[FreeFunction("HierarchyBindings::AddNode", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	private HierarchyNode AddNode(in HierarchyNode parent) { }

	private static void AddNode_Injected(nint _unity_self, in HierarchyNode parent, out HierarchyNode ret) { }

	[FreeFunction("HierarchyBindings::Create", IsThreadSafe = True)]
	private static nint Create(nint handlePtr, out nint rootPtr, out nint versionPtr) { }

	[RequiredByNativeCode]
	private static nint CreateHierarchy(nint nativePtr, nint rootPtr, nint versionPtr) { }

	[FreeFunction("HierarchyBindings::Destroy", IsThreadSafe = True)]
	private static void Destroy(nint nativePtr) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	public HierarchyNodeChildren EnumerateChildren(in HierarchyNode node) { }

	[FreeFunction("HierarchyBindings::EnumerateChildrenPtr", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	private nint EnumerateChildrenPtr(in HierarchyNode node) { }

	private static nint EnumerateChildrenPtr_Injected(nint _unity_self, in HierarchyNode node) { }

	public HierarchyNodeTypeHandlerBaseEnumerable EnumerateNodeTypeHandlersBase() { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public bool Exists(in HierarchyNode node) { }

	private static bool Exists_Injected(nint _unity_self, in HierarchyNode node) { }

	protected override void Finalize() { }

	internal static Hierarchy FromIntPtr(nint handlePtr) { }

	public bool get_IsCreated() { }

	public HierarchyNode get_Root() { }

	[NativeMethod("UpdateNeeded", IsThreadSafe = True)]
	public bool get_UpdateNeeded() { }

	private static bool get_UpdateNeeded_Injected(nint _unity_self) { }

	internal int get_Version() { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public HierarchyNode[] GetChildren(in HierarchyNode node) { }

	private static void GetChildren_Injected(nint _unity_self, in HierarchyNode node, out BlittableArrayWrapper ret) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public int GetChildrenCount(in HierarchyNode node) { }

	private static int GetChildrenCount_Injected(nint _unity_self, in HierarchyNode node) { }

	[FreeFunction("HierarchyBindings::GetNodeTypeHandlersBaseCount", HasExplicitThis = True, IsThreadSafe = True)]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.HierarchyModule"})]
	internal int GetNodeTypeHandlersBaseCount() { }

	private static int GetNodeTypeHandlersBaseCount_Injected(nint _unity_self) { }

	[FreeFunction("HierarchyBindings::GetNodeTypeHandlersBaseSpan", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.HierarchyModule"})]
	internal int GetNodeTypeHandlersBaseSpan(Span<nint> outHandlers) { }

	private static int GetNodeTypeHandlersBaseSpan_Injected(nint _unity_self, ref ManagedSpanWrapper outHandlers) { }

	[FreeFunction("HierarchyBindings::GetOrCreateProperty", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	private HierarchyPropertyId GetOrCreateProperty(string name, in HierarchyPropertyDescriptor descriptor) { }

	private static void GetOrCreateProperty_Injected(nint _unity_self, ref ManagedSpanWrapper name, in HierarchyPropertyDescriptor descriptor, out HierarchyPropertyId ret) { }

	public HierarchyPropertyUnmanaged<T> GetOrCreatePropertyUnmanaged(string name, HierarchyPropertyStorageType type = 1) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public HierarchyNode GetParent(in HierarchyNode node) { }

	private static void GetParent_Injected(nint _unity_self, in HierarchyNode node, out HierarchyNode ret) { }

	[FreeFunction("HierarchyBindings::GetPropertyRaw", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	internal void* GetPropertyRaw(in HierarchyPropertyId property, in HierarchyNode node, out int size) { }

	private static void* GetPropertyRaw_Injected(nint _unity_self, in HierarchyPropertyId property, in HierarchyNode node, out int size) { }

	[RequiredByNativeCode]
	private static void InvokeHandlerCreated(nint hierarchyPtr, nint handlerPtr) { }

	[FreeFunction("HierarchyBindings::SetNodeParent", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	private void SetNodeParent(in HierarchyNode node, in HierarchyNode parent) { }

	private static void SetNodeParent_Injected(nint _unity_self, in HierarchyNode node, in HierarchyNode parent) { }

	public void SetParent(in HierarchyNode node, in HierarchyNode parent) { }

	[FreeFunction("HierarchyBindings::SetPropertyRaw", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	internal void SetPropertyRaw(in HierarchyPropertyId property, in HierarchyNode node, void* ptr, int size) { }

	private static void SetPropertyRaw_Injected(nint _unity_self, in HierarchyPropertyId property, in HierarchyNode node, void* ptr, int size) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public void SetSortIndex(in HierarchyNode node, int sortIndex) { }

	private static void SetSortIndex_Injected(nint _unity_self, in HierarchyNode node, int sortIndex) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	public void SortChildren(in HierarchyNode node) { }

	private static void SortChildren_Injected(nint _unity_self, in HierarchyNode node) { }

	[NativeMethod(IsThreadSafe = True)]
	public void Update() { }

	private static void Update_Injected(nint _unity_self) { }

}
