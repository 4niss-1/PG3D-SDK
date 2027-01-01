namespace BestHTTP.ServerSentEvents;

public delegate OnStateChangedDelegate
{

	public OnStateChangedDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(EventSource eventSource, States oldState, States newState, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(EventSource eventSource, States oldState, States newState) { }

}
