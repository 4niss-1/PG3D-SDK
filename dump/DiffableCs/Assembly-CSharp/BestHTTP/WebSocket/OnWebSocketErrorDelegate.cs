namespace BestHTTP.WebSocket;

public delegate OnWebSocketErrorDelegate
{

	public OnWebSocketErrorDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(WebSocket webSocket, Exception ex, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(WebSocket webSocket, Exception ex) { }

}
