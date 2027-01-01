namespace UnityEngine.ResourceManagement.AsyncOperations;

public struct AsyncOperationHandle`1 : IEnumerator, IEquatable<AsyncOperationHandle<TObject>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TObject> <>9; //Field offset: 0x0
		public static Action<AsyncOperationHandle<TObject>> <>9__20_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <ReleaseHandleOnCompletion>b__20_0(AsyncOperationHandle<TObject> op) { }

	}

	internal AsyncOperationBase<TObject> m_InternalOp; //Field offset: 0x0
	private int m_Version; //Field offset: 0x0
	private string m_LocationName; //Field offset: 0x0

	public event Action<AsyncOperationHandle<TObject>> Completed
	{
		 add { } //Length: 135
		 remove { } //Length: 135
	}

	public event Action<AsyncOperationHandle> CompletedTypeless
	{
		 add { } //Length: 138
		 remove { } //Length: 138
	}

	public event Action<AsyncOperationHandle> Destroyed
	{
		 add { } //Length: 138
		 remove { } //Length: 138
	}

	public string DebugName
	{
		 get { } //Length: 238
	}

	internal AsyncOperationBase<TObject> InternalOp
	{
		 get { } //Length: 135
	}

	public bool IsDone
	{
		 get { } //Length: 219
	}

	internal string LocationName
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public Exception OperationException
	{
		 get { } //Length: 102
	}

	public float PercentComplete
	{
		 get { } //Length: 122
	}

	internal int ReferenceCount
	{
		 get { } //Length: 101
	}

	public TObject Result
	{
		 get { } //Length: 121
	}

	public AsyncOperationStatus Status
	{
		 get { } //Length: 101
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 197
	}

	public Task<TObject> Task
	{
		 get { } //Length: 122
	}

	internal int Version
	{
		 get { } //Length: 4
	}

	internal AsyncOperationHandle`1(IAsyncOperation op, int version, string locationName) { }

	internal AsyncOperationHandle`1(AsyncOperationBase<TObject> op) { }

	internal AsyncOperationHandle`1(IAsyncOperation op, string locationName) { }

	internal AsyncOperationHandle`1(IAsyncOperation op) { }

	internal AsyncOperationHandle`1(IAsyncOperation op, int version) { }

	internal AsyncOperationHandle<TObject> Acquire() { }

	public void add_Completed(Action<AsyncOperationHandle<TObject>> value) { }

	public void add_CompletedTypeless(Action<AsyncOperationHandle> value) { }

	public void add_Destroyed(Action<AsyncOperationHandle> value) { }

	public bool Equals(AsyncOperationHandle<TObject> other) { }

	public string get_DebugName() { }

	internal AsyncOperationBase<TObject> get_InternalOp() { }

	public bool get_IsDone() { }

	internal string get_LocationName() { }

	public Exception get_OperationException() { }

	public float get_PercentComplete() { }

	internal int get_ReferenceCount() { }

	public TObject get_Result() { }

	public AsyncOperationStatus get_Status() { }

	public Task<TObject> get_Task() { }

	internal int get_Version() { }

	public void GetDependencies(List<AsyncOperationHandle> deps) { }

	public DownloadStatus GetDownloadStatus() { }

	public override int GetHashCode() { }

	internal DownloadStatus InternalGetDownloadStatus(HashSet<object> visited) { }

	public bool IsValid() { }

	public static AsyncOperationHandle op_Implicit(AsyncOperationHandle<TObject> obj) { }

	public void Release() { }

	public void ReleaseHandleOnCompletion() { }

	public void remove_Completed(Action<AsyncOperationHandle<TObject>> value) { }

	public void remove_CompletedTypeless(Action<AsyncOperationHandle> value) { }

	public void remove_Destroyed(Action<AsyncOperationHandle> value) { }

	internal void set_LocationName(string value) { }

	private object System.Collections.IEnumerator.get_Current() { }

	private bool System.Collections.IEnumerator.MoveNext() { }

	private void System.Collections.IEnumerator.Reset() { }

	public TObject WaitForCompletion() { }

}
