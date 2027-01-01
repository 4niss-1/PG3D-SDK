namespace System.Threading.Tasks;

internal static class TaskToApm
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public AsyncCallback callback; //Field offset: 0x10
		public IAsyncResult asyncResult; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal void <InvokeCallbackWhenTaskCompletes>b__0() { }

	}

	private sealed class TaskWrapperAsyncResult : IAsyncResult
	{
		internal readonly Task Task; //Field offset: 0x10
		private readonly object _state; //Field offset: 0x18
		private readonly bool _completedSynchronously; //Field offset: 0x20

		private object System.IAsyncResult.AsyncState
		{
			 get { } //Length: 5
		}

		private WaitHandle System.IAsyncResult.AsyncWaitHandle
		{
			 get { } //Length: 188
		}

		private bool System.IAsyncResult.CompletedSynchronously
		{
			 get { } //Length: 5
		}

		private bool System.IAsyncResult.IsCompleted
		{
			 get { } //Length: 29
		}

		internal TaskWrapperAsyncResult(Task task, object state, bool completedSynchronously) { }

		private object System.IAsyncResult.get_AsyncState() { }

		private WaitHandle System.IAsyncResult.get_AsyncWaitHandle() { }

		private bool System.IAsyncResult.get_CompletedSynchronously() { }

		private bool System.IAsyncResult.get_IsCompleted() { }

	}


	public static IAsyncResult Begin(Task task, AsyncCallback callback, object state) { }

	public static void End(IAsyncResult asyncResult) { }

	public static TResult End(IAsyncResult asyncResult) { }

	private static void InvokeCallbackWhenTaskCompletes(Task antecedent, AsyncCallback callback, IAsyncResult asyncResult) { }

}
