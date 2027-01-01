namespace BestHTTP.WebSocket;

public delegate OnWebSocketIncompleteFrameDelegate
{

	public OnWebSocketIncompleteFrameDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(WebSocket webSocket, WebSocketFrameReader frame, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(WebSocket webSocket, WebSocketFrameReader frame) { }

}
