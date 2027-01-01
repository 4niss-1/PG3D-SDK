namespace BestHTTP.WebSocket;

public delegate OnWebSocketErrorDescriptionDelegate
{

	public OnWebSocketErrorDescriptionDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(WebSocket webSocket, string reason, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(WebSocket webSocket, string reason) { }

}
