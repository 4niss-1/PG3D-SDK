namespace BestHTTP.ServerSentEvents;

public delegate OnGeneralEventDelegate
{

	public OnGeneralEventDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(EventSource eventSource, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(EventSource eventSource) { }

}
