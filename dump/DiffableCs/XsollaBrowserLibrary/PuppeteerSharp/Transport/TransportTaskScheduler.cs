namespace PuppeteerSharp.Transport;

internal delegate TransportTaskScheduler
{

	public TransportTaskScheduler(object object, nint method) { }

	public virtual void Invoke(Func<CancellationToken, Task> taskFactory, CancellationToken cancellationToken) { }

}
