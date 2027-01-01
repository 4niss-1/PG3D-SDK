namespace UnityEngine.ResourceManagement;

internal class ChainOperation`2
{
	private AsyncOperationHandle<TObjectDependency> m_DepOp; //Field offset: 0x0
	private AsyncOperationHandle<TObject> m_WrappedOp; //Field offset: 0x0
	private DownloadStatus m_depStatus; //Field offset: 0x0
	private DownloadStatus m_wrapStatus; //Field offset: 0x0
	private Func<AsyncOperationHandle<TObjectDependency>, AsyncOperationHandle<TObject>> m_Callback; //Field offset: 0x0
	private Action<AsyncOperationHandle<TObject>> m_CachedOnWrappedCompleted; //Field offset: 0x0
	private bool m_ReleaseDependenciesOnFailure; //Field offset: 0x0

	protected override string DebugName
	{
		 get { } //Length: 475
	}

	protected override float Progress
	{
		 get { } //Length: 397
	}

	public ChainOperation`2() { }

	protected override void Destroy() { }

	protected override void Execute() { }

	protected override string get_DebugName() { }

	protected override float get_Progress() { }

	public override void GetDependencies(List<AsyncOperationHandle> deps) { }

	internal override DownloadStatus GetDownloadStatus(HashSet<object> visited) { }

	public void Init(AsyncOperationHandle<TObjectDependency> dependentOp, Func<AsyncOperationHandle<TObjectDependency>, AsyncOperationHandle<TObject>> callback, bool releaseDependenciesOnFailure) { }

	protected override bool InvokeWaitForCompletion() { }

	private void OnWrappedCompleted(AsyncOperationHandle<TObject> x) { }

	private void RefreshDownloadStatus(HashSet<object> visited = null) { }

	internal override void ReleaseDependencies() { }

}
