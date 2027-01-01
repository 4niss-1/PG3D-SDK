namespace System.Net;

internal class LazyAsyncResult : IAsyncResult
{
	private class ThreadContext
	{
		internal int m_NestedIOCount; //Field offset: 0x10

		public ThreadContext() { }

	}

	[ThreadStatic]
	private static ThreadContext t_ThreadContext; //Field offset: 0x80000000
	private object m_AsyncObject; //Field offset: 0x10
	private object m_AsyncState; //Field offset: 0x18
	private AsyncCallback m_AsyncCallback; //Field offset: 0x20
	private object m_Result; //Field offset: 0x28
	private int m_IntCompleted; //Field offset: 0x30
	private bool m_EndCalled; //Field offset: 0x34
	private bool m_UserEvent; //Field offset: 0x35
	private object m_Event; //Field offset: 0x38

	protected AsyncCallback AsyncCallback
	{
		 get { } //Length: 5
	}

	internal object AsyncObject
	{
		 get { } //Length: 5
	}

	public object AsyncState
	{
		 get { } //Length: 5
	}

	public WaitHandle AsyncWaitHandle
	{
		 get { } //Length: 183
	}

	public bool CompletedSynchronously
	{
		 get { } //Length: 41
	}

	private static ThreadContext CurrentThreadContext
	{
		 get { } //Length: 145
	}

	internal bool EndCalled
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	internal bool InternalPeekCompleted
	{
		 get { } //Length: 11
	}

	public bool IsCompleted
	{
		 get { } //Length: 44
	}

	internal LazyAsyncResult(object myObject, object myState, AsyncCallback myCallBack) { }

	protected virtual void Cleanup() { }

	protected virtual void Complete(nint userToken) { }

	protected AsyncCallback get_AsyncCallback() { }

	internal object get_AsyncObject() { }

	public object get_AsyncState() { }

	public WaitHandle get_AsyncWaitHandle() { }

	public bool get_CompletedSynchronously() { }

	private static ThreadContext get_CurrentThreadContext() { }

	internal bool get_EndCalled() { }

	internal bool get_InternalPeekCompleted() { }

	public bool get_IsCompleted() { }

	internal object InternalWaitForCompletion() { }

	internal void InvokeCallback(object result) { }

	internal void InvokeCallback() { }

	private bool LazilyCreateEvent(out ManualResetEvent waitHandle) { }

	protected void ProtectedInvokeCallback(object result, nint userToken) { }

	internal void set_EndCalled(bool value) { }

	private object WaitForCompletion(bool snap) { }

	private void WorkerThreadComplete(object state) { }

}
