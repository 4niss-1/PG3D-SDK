namespace UnityEngine.ResourceManagement.AsyncOperations;

[Preserve]
internal class ProviderOperation`1 : IGenericProviderOperation, ICachable
{
	private const float k_OperationWaitingToCompletePercentComplete; //Field offset: 0x0
	internal const string kInvalidHandleMsg; //Field offset: 0x0
	private bool m_ReleaseDependenciesOnFailure; //Field offset: 0x0
	private Func<float> m_GetProgressCallback; //Field offset: 0x0
	private Func<DownloadStatus> m_GetDownloadProgressCallback; //Field offset: 0x0
	private Func<bool> m_WaitForCompletionCallback; //Field offset: 0x0
	private bool m_ProviderCompletedCalled; //Field offset: 0x0
	private DownloadStatus m_DownloadStatus; //Field offset: 0x0
	private IResourceProvider m_Provider; //Field offset: 0x0
	internal AsyncOperationHandle<IList<AsyncOperationHandle>> m_DepOp; //Field offset: 0x0
	private IResourceLocation m_Location; //Field offset: 0x0
	private int m_ProvideHandleVersion; //Field offset: 0x0
	private bool m_NeedsRelease; //Field offset: 0x0
	[CompilerGenerated]
	private IOperationCacheKey <UnityEngine.ResourceManagement.AsyncOperations.ICachable.Key>k__BackingField; //Field offset: 0x0
	private ResourceManager m_ResourceManager; //Field offset: 0x0

	protected override string DebugName
	{
		 get { } //Length: 273
	}

	public int DependencyCount
	{
		 get { } //Length: 167
	}

	public IResourceLocation Location
	{
		 get { } //Length: 8
	}

	protected override float Progress
	{
		 get { } //Length: 730
	}

	public int ProvideHandleVersion
	{
		 get { } //Length: 7
	}

	public Type RequestedType
	{
		 get { } //Length: 57
	}

	private IOperationCacheKey UnityEngine.ResourceManagement.AsyncOperations.ICachable.Key
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public ProviderOperation`1() { }

	protected override void Destroy() { }

	protected override void Execute() { }

	protected override string get_DebugName() { }

	public int get_DependencyCount() { }

	public IResourceLocation get_Location() { }

	protected override float get_Progress() { }

	public int get_ProvideHandleVersion() { }

	public Type get_RequestedType() { }

	public override void GetDependencies(List<AsyncOperationHandle> deps) { }

	public void GetDependencies(IList<object> dstList) { }

	public TDepObject GetDependency(int index) { }

	internal override DownloadStatus GetDownloadStatus(HashSet<object> visited) { }

	public void Init(ResourceManager rm, IResourceProvider provider, IResourceLocation location, AsyncOperationHandle<IList<AsyncOperationHandle>> depOp, bool releaseDependenciesOnFailure) { }

	public void Init(ResourceManager rm, IResourceProvider provider, IResourceLocation location, AsyncOperationHandle<IList<AsyncOperationHandle>> depOp) { }

	protected override bool InvokeWaitForCompletion() { }

	public void ProviderCompleted(T result, bool status, Exception e) { }

	internal override void ReleaseDependencies() { }

	public void SetDownloadProgressCallback(Func<DownloadStatus> callback) { }

	public void SetProgressCallback(Func<float> callback) { }

	public void SetWaitForCompletionCallback(Func<bool> callback) { }

	[CompilerGenerated]
	private IOperationCacheKey UnityEngine.ResourceManagement.AsyncOperations.ICachable.get_Key() { }

	[CompilerGenerated]
	private void UnityEngine.ResourceManagement.AsyncOperations.ICachable.set_Key(IOperationCacheKey value) { }

	private bool WaitForCompletionHandler() { }

}
