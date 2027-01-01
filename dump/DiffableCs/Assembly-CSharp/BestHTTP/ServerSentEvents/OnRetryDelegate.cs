namespace BestHTTP.ServerSentEvents;

public delegate OnRetryDelegate
{

	public OnRetryDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(EventSource eventSource, AsyncCallback callback, object object) { }

	public virtual bool EndInvoke(IAsyncResult result) { }

	public virtual bool Invoke(EventSource eventSource) { }

}
