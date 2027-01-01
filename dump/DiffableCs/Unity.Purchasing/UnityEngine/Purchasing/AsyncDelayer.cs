namespace UnityEngine.Purchasing;

internal class AsyncDelayer : IAsyncDelayer
{

	public AsyncDelayer() { }

	[NullableContext(1)]
	public Task Delay(int delayMilliseconds) { }

}
