namespace BestHTTP.WebSocket;

public delegate OnWebSocketMessageDelegate
{

	public OnWebSocketMessageDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(WebSocket webSocket, string message, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(WebSocket webSocket, string message) { }

}
