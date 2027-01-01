namespace UnityEngine.ResourceManagement;

internal class ChainOperationTypelessDepedency`1
{
	private AsyncOperationHandle m_DepOp; //Field offset: 0x0
	private AsyncOperationHandle<TObject> m_WrappedOp; //Field offset: 0x0
	private DownloadStatus m_depStatus; //Field offset: 0x0
	private DownloadStatus m_wrapStatus; //Field offset: 0x0
	private Func<AsyncOperationHandle, AsyncOperationHandle<TObject>> m_Callback; //Field offset: 0x0
	private Action<AsyncOperationHandle<TObject>> m_CachedOnWrappedCompleted; //Field offset: 0x0
	private bool m_ReleaseDependenciesOnFailure; //Field offset: 0x0

	protected override string DebugName
	{
		 get { } //Length: 197
	}

	protected override float Progress
	{
		 get { } //Length: 365
	}

	internal AsyncOperationHandle<TObject> WrappedOp
	{
		 get { } //Length: 27
	}

	public ChainOperationTypelessDepedency`1() { }

	protected override void Destroy() { }

	protected override void Execute() { }

	protected override string get_DebugName() { }

	protected override float get_Progress() { }

	internal AsyncOperationHandle<TObject> get_WrappedOp() { }

	public override void GetDependencies(List<AsyncOperationHandle> deps) { }

	internal override DownloadStatus GetDownloadStatus(HashSet<object> visited) { }

	public void Init(AsyncOperationHandle dependentOp, Func<AsyncOperationHandle, AsyncOperationHandle<TObject>> callback, bool releaseDependenciesOnFailure) { }

	protected override bool InvokeWaitForCompletion() { }

	private void OnWrappedCompleted(AsyncOperationHandle<TObject> x) { }

	private void RefreshDownloadStatus(HashSet<object> visited = null) { }

	internal override void ReleaseDependencies() { }

}
