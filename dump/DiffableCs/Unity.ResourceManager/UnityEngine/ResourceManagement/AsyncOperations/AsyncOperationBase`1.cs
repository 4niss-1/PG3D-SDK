namespace UnityEngine.ResourceManagement.AsyncOperations;

public abstract class AsyncOperationBase`1 : IAsyncOperation
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass60_0
	{
		public Action<AsyncOperationHandle> value; //Field offset: 0x0

		public <>c__DisplayClass60_0() { }

		internal void <add_CompletedTypeless>b__0(AsyncOperationHandle<TObject> s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass61_0
	{
		public Action<AsyncOperationHandle> value; //Field offset: 0x0

		public <>c__DisplayClass61_0() { }

		internal void <remove_CompletedTypeless>b__0(AsyncOperationHandle<TObject> s) { }

	}

	[CompilerGenerated]
	private TObject <Result>k__BackingField; //Field offset: 0x0
	private bool m_InDeferredCallbackQueue; //Field offset: 0x0
	private TaskCompletionSource<object> m_taskCompletionSourceTypeless; //Field offset: 0x0
	private TaskCompletionSource<TObject> m_taskCompletionSource; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsRunning>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Action Executed; //Field offset: 0x0
	protected internal bool HasExecuted; //Field offset: 0x0
	private Action<AsyncOperationHandle> m_dependencyCompleteAction; //Field offset: 0x0
	private Action<IAsyncOperation> m_OnDestroyAction; //Field offset: 0x0
	private DelegateList<AsyncOperationHandle<TObject>> m_CompletedActionT; //Field offset: 0x0
	private DelegateList<AsyncOperationHandle> m_DestroyedAction; //Field offset: 0x0
	internal int m_Version; //Field offset: 0x0
	internal ResourceManager m_RM; //Field offset: 0x0
	internal Exception m_Error; //Field offset: 0x0
	internal AsyncOperationStatus m_Status; //Field offset: 0x0
	private int m_referenceCount; //Field offset: 0x0
	private DelegateList<float> m_UpdateCallbacks; //Field offset: 0x0
	private Action<float> m_UpdateCallback; //Field offset: 0x0

	internal event Action<AsyncOperationHandle<TObject>> Completed
	{
		 add { } //Length: 177
		 remove { } //Length: 33
	}

	internal event Action<AsyncOperationHandle> CompletedTypeless
	{
		 add { } //Length: 384
		 remove { } //Length: 287
	}

	internal event Action<AsyncOperationHandle> Destroyed
	{
		 add { } //Length: 130
		 remove { } //Length: 79
	}

	internal event Action Executed
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	private event Action<AsyncOperationHandle> UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.CompletedTypeless
	{
		 add { } //Length: 399
		 remove { } //Length: 302
	}

	private event Action<AsyncOperationHandle> UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.Destroyed
	{
		 add { } //Length: 130
		 remove { } //Length: 79
	}

	internal bool CompletedEventHasListeners
	{
		 get { } //Length: 52
	}

	internal object Current
	{
		 get { } //Length: 3
	}

	protected virtual string DebugName
	{
		 get { } //Length: 38
	}

	internal bool DestroyedEventHasListeners
	{
		 get { } //Length: 79
	}

	internal AsyncOperationHandle<TObject> Handle
	{
		 get { } //Length: 53
	}

	internal bool IsDone
	{
		 get { } //Length: 17
	}

	public bool IsRunning
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal Action<IAsyncOperation> OnDestroy
	{
		 set { } //Length: 13
	}

	internal Exception OperationException
	{
		 get { } //Length: 5
		private set { } //Length: 351
	}

	internal float PercentComplete
	{
		 get { } //Length: 53
	}

	protected virtual float Progress
	{
		 get { } //Length: 4
	}

	protected internal int ReferenceCount
	{
		 get { } //Length: 4
	}

	public TObject Result
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 18
	}

	internal AsyncOperationStatus Status
	{
		 get { } //Length: 4
	}

	internal Task<TObject> Task
	{
		 get { } //Length: 264
	}

	private string UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.DebugName
	{
		 get { } //Length: 20
	}

	private AsyncOperationHandle UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.Handle
	{
		 get { } //Length: 159
	}

	private bool UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.IsDone
	{
		 get { } //Length: 17
	}

	private Action<IAsyncOperation> UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.OnDestroy
	{
		 set { } //Length: 13
	}

	private Exception UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.OperationException
	{
		 get { } //Length: 5
	}

	private float UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.PercentComplete
	{
		 get { } //Length: 23
	}

	private int UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.ReferenceCount
	{
		 get { } //Length: 4
	}

	private Type UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.ResultType
	{
		 get { } //Length: 60
	}

	private AsyncOperationStatus UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.Status
	{
		 get { } //Length: 4
	}

	private Task<object> UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.Task
	{
		 get { } //Length: 328
	}

	private int UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.Version
	{
		 get { } //Length: 4
	}

	internal int Version
	{
		 get { } //Length: 4
	}

	protected AsyncOperationBase`1() { }

	[CompilerGenerated]
	private void <.ctor>b__38_0(AsyncOperationHandle o) { }

	internal void add_Completed(Action<AsyncOperationHandle<TObject>> value) { }

	internal void add_CompletedTypeless(Action<AsyncOperationHandle> value) { }

	internal void add_Destroyed(Action<AsyncOperationHandle> value) { }

	[CompilerGenerated]
	internal void add_Executed(Action value) { }

	public void Complete(TObject result, bool success, Exception exception, bool releaseDependenciesOnFailure = true) { }

	public void Complete(TObject result, bool success, string errorMsg, bool releaseDependenciesOnFailure) { }

	public void Complete(TObject result, bool success, string errorMsg) { }

	protected internal void DecrementReferenceCount() { }

	protected virtual void Destroy() { }

	protected abstract void Execute() { }

	internal bool get_CompletedEventHasListeners() { }

	internal object get_Current() { }

	protected virtual string get_DebugName() { }

	internal bool get_DestroyedEventHasListeners() { }

	internal AsyncOperationHandle<TObject> get_Handle() { }

	internal bool get_IsDone() { }

	[CompilerGenerated]
	public bool get_IsRunning() { }

	internal Exception get_OperationException() { }

	internal float get_PercentComplete() { }

	protected virtual float get_Progress() { }

	protected internal int get_ReferenceCount() { }

	[CompilerGenerated]
	public TObject get_Result() { }

	internal AsyncOperationStatus get_Status() { }

	internal Task<TObject> get_Task() { }

	internal int get_Version() { }

	public virtual void GetDependencies(List<AsyncOperationHandle> dependencies) { }

	internal virtual DownloadStatus GetDownloadStatus(HashSet<object> visited) { }

	protected internal void IncrementReferenceCount() { }

	internal void InvokeCompletionEvent() { }

	internal void InvokeExecute() { }

	protected virtual bool InvokeWaitForCompletion() { }

	internal bool MoveNext() { }

	private void RegisterForDeferredCallbackEvent(bool incrementReferenceCount = true) { }

	internal virtual void ReleaseDependencies() { }

	internal void remove_Completed(Action<AsyncOperationHandle<TObject>> value) { }

	internal void remove_CompletedTypeless(Action<AsyncOperationHandle> value) { }

	internal void remove_Destroyed(Action<AsyncOperationHandle> value) { }

	[CompilerGenerated]
	internal void remove_Executed(Action value) { }

	internal void Reset() { }

	[CompilerGenerated]
	internal void set_IsRunning(bool value) { }

	internal void set_OnDestroy(Action<IAsyncOperation> value) { }

	private void set_OperationException(Exception value) { }

	[CompilerGenerated]
	public void set_Result(TObject value) { }

	internal static string ShortenPath(string p, bool keepExtension) { }

	internal void Start(ResourceManager rm, AsyncOperationHandle dependency, DelegateList<float> updateCallbacks) { }

	public override string ToString() { }

	private void UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.add_CompletedTypeless(Action<AsyncOperationHandle> value) { }

	private void UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.add_Destroyed(Action<AsyncOperationHandle> value) { }

	private void UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.DecrementReferenceCount() { }

	private string UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.get_DebugName() { }

	private AsyncOperationHandle UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.get_Handle() { }

	private bool UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.get_IsDone() { }

	private Exception UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.get_OperationException() { }

	private float UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.get_PercentComplete() { }

	private int UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.get_ReferenceCount() { }

	private Type UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.get_ResultType() { }

	private AsyncOperationStatus UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.get_Status() { }

	private Task<object> UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.get_Task() { }

	private int UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.get_Version() { }

	private void UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.GetDependencies(List<AsyncOperationHandle> deps) { }

	private DownloadStatus UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.GetDownloadStatus(HashSet<object> visited) { }

	private object UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.GetResultAsObject() { }

	private void UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.IncrementReferenceCount() { }

	private void UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.InvokeCompletionEvent() { }

	private void UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.remove_CompletedTypeless(Action<AsyncOperationHandle> value) { }

	private void UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.remove_Destroyed(Action<AsyncOperationHandle> value) { }

	private void UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.set_OnDestroy(Action<IAsyncOperation> value) { }

	private void UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation.Start(ResourceManager rm, AsyncOperationHandle dependency, DelegateList<float> updateCallbacks) { }

	private void UpdateCallback(float unscaledDeltaTime) { }

	public void WaitForCompletion() { }

}
