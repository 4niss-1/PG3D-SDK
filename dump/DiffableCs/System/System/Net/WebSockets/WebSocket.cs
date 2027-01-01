namespace System.Net.WebSockets;

public abstract class WebSocket : IDisposable
{

	public static TimeSpan DefaultKeepAliveInterval
	{
		 get { } //Length: 72
	}

	protected WebSocket() { }

	public abstract void Abort() { }

	public abstract Task CloseOutputAsync(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public static WebSocket CreateClientWebSocket(Stream innerStream, string subProtocol, int receiveBufferSize, int sendBufferSize, TimeSpan keepAliveInterval, bool useZeroMaskingKey, ArraySegment<byte> internalBuffer) { }

	public abstract void Dispose() { }

	public static TimeSpan get_DefaultKeepAliveInterval() { }

	public abstract Task<WebSocketReceiveResult> ReceiveAsync(ArraySegment<byte> buffer, CancellationToken cancellationToken) { }

	public abstract Task SendAsync(ArraySegment<byte> buffer, WebSocketMessageType messageType, bool endOfMessage, CancellationToken cancellationToken) { }

}
