namespace UnityEngine.Rendering;

public interface ICameraHistoryReadAccess
{
	public delegate HistoryRequestDelegate
	{

		public HistoryRequestDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(IPerFrameHistoryAccessTracker historyAccess, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(IPerFrameHistoryAccessTracker historyAccess) { }

	}


	public event HistoryRequestDelegate OnGatherHistoryRequests
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnGatherHistoryRequests(HistoryRequestDelegate value) { }

	public Type GetHistoryForRead() { }

	[CompilerGenerated]
	public void remove_OnGatherHistoryRequests(HistoryRequestDelegate value) { }

}
