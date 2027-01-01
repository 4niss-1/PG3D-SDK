namespace PuppeteerSharp.Transport;

internal delegate WebSocketFactory
{

	public WebSocketFactory(object object, nint method) { }

	public virtual Task<WebSocket> Invoke(Uri url, IConnectionOptions options, CancellationToken cancellationToken) { }

}
