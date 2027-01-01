namespace PuppeteerSharp.Transport;

internal delegate TransportFactory
{

	public TransportFactory(object object, nint method) { }

	public virtual Task<IConnectionTransport> Invoke(Uri url, IConnectionOptions options, CancellationToken cancellationToken) { }

}
