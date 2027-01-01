namespace UnityEngine.Rendering.RenderGraphModule;

internal abstract class RenderGraphResourcePool`1 : IRenderGraphResourcePool
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<Type> <>9; //Field offset: 0x0
		public static Comparison<ResourceLogInfo<Type>> <>9__15_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <LogResources>b__15_0(ResourceLogInfo<Type> a, ResourceLogInfo<Type> b) { }

	}

	private struct ResourceLogInfo
	{
		public string name; //Field offset: 0x0
		public long size; //Field offset: 0x0

	}

	private const int kStaleResourceLifetime; //Field offset: 0x0
	private static List<int> s_ToRemoveList; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"resource", "frameIndex"})]
	protected Dictionary<int, SortedList<int, ValueTuple<Type, int>>> m_ResourcePool; //Field offset: 0x0
	private List<ValueTuple<int, Type>> m_FrameAllocatedResources; //Field offset: 0x0

	private static RenderGraphResourcePool`1() { }

	protected RenderGraphResourcePool`1() { }

	public override void CheckFrameAllocation(bool onException, int frameIndex) { }

	public override void Cleanup() { }

	public float GetMemorySizeInMB() { }

	public int GetNumResourcesAvailable() { }

	protected abstract string GetResourceName(in Type res) { }

	protected abstract long GetResourceSize(in Type res) { }

	protected abstract string GetResourceTypeName() { }

	protected abstract int GetSortIndex(Type res) { }

	public override void LogResources(RenderGraphLogger logger) { }

	public override void PurgeUnusedResources(int currentFrameIndex) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public void RegisterFrameAllocation(int hash, Type value) { }

	protected abstract void ReleaseInternalResource(Type res) { }

	public void ReleaseResource(int hash, Type resource, int currentFrameIndex) { }

	public bool TryGetResource(int hashCode, out Type resource) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public void UnregisterFrameAllocation(int hash, Type value) { }

}
