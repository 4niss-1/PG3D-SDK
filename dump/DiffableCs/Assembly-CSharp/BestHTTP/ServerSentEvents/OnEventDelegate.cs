namespace BestHTTP.ServerSentEvents;

public delegate OnEventDelegate
{

	public OnEventDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(EventSource eventSource, Message message, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(EventSource eventSource, Message message) { }

}
