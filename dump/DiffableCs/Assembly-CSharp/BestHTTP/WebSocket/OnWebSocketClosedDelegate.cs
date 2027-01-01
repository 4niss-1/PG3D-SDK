namespace BestHTTP.WebSocket;

public delegate OnWebSocketClosedDelegate
{

	public OnWebSocketClosedDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(WebSocket webSocket, ushort code, string message, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(WebSocket webSocket, ushort code, string message) { }

}
