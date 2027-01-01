namespace BestHTTP.ServerSentEvents;

public delegate OnErrorDelegate
{

	public OnErrorDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(EventSource eventSource, string error, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(EventSource eventSource, string error) { }

}
