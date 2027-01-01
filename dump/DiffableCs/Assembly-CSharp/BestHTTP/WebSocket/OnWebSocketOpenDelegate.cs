namespace BestHTTP.WebSocket;

public delegate OnWebSocketOpenDelegate
{

	public OnWebSocketOpenDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(WebSocket webSocket, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(WebSocket webSocket) { }

}
