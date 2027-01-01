namespace System.Net.Http;

public class HttpMessageInvoker : IDisposable
{
	private protected HttpMessageHandler handler; //Field offset: 0x10
	private readonly bool disposeHandler; //Field offset: 0x18

	public HttpMessageInvoker(HttpMessageHandler handler, bool disposeHandler) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public virtual Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) { }

}
