namespace UnityEngine.ResourceManagement.AsyncOperations;

internal class GroupOperation : ICachable
{
	[Flags]
	public enum GroupOperationSettings
	{
		None = 0,
		ReleaseDependenciesOnFailure = 1,
		AllowFailedDependencies = 2,
	}

	private const int k_MaxDisplayedLocationLength; //Field offset: 0x0
	private const int k_MaxDebugNameLength; //Field offset: 0x0
	private Action<AsyncOperationHandle> m_InternalOnComplete; //Field offset: 0x98
	private int m_LoadedCount; //Field offset: 0xA0
	private GroupOperationSettings m_Settings; //Field offset: 0xA4
	private string debugName; //Field offset: 0xA8
	[CompilerGenerated]
	private IOperationCacheKey <UnityEngine.ResourceManagement.AsyncOperations.ICachable.Key>k__BackingField; //Field offset: 0xB0
	private HashSet<string> m_CachedDependencyLocations; //Field offset: 0xB8

	protected override string DebugName
	{
		 get { } //Length: 741
	}

	protected override float Progress
	{
		 get { } //Length: 827
	}

	private IOperationCacheKey UnityEngine.ResourceManagement.AsyncOperations.ICachable.Key
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public GroupOperation() { }

	private void CompleteIfDependenciesComplete() { }

	private bool DependenciesAreUnchanged(List<AsyncOperationHandle> deps) { }

	protected override void Destroy() { }

	protected override void Execute() { }

	protected override string get_DebugName() { }

	protected override float get_Progress() { }

	public override void GetDependencies(List<AsyncOperationHandle> deps) { }

	internal IList<AsyncOperationHandle> GetDependentOps() { }

	internal override DownloadStatus GetDownloadStatus(HashSet<object> visited) { }

	public void Init(List<AsyncOperationHandle> operations, GroupOperationSettings settings) { }

	public void Init(List<AsyncOperationHandle> operations, bool releaseDependenciesOnFailure = true, bool allowFailedDependencies = false) { }

	protected override bool InvokeWaitForCompletion() { }

	private void OnOperationCompleted(AsyncOperationHandle op) { }

	internal override void ReleaseDependencies() { }

	[CompilerGenerated]
	private IOperationCacheKey UnityEngine.ResourceManagement.AsyncOperations.ICachable.get_Key() { }

	[CompilerGenerated]
	private void UnityEngine.ResourceManagement.AsyncOperations.ICachable.set_Key(IOperationCacheKey value) { }

}
