namespace BestHTTP.WebSocket;

public delegate OnWebSocketBinaryDelegate
{

	public OnWebSocketBinaryDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(WebSocket webSocket, byte[] data, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(WebSocket webSocket, byte[] data) { }

}
