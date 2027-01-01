namespace UnityEngine.Purchasing.LiveContentAdapterService;

internal interface ILiveContentAdapterServiceExceptionMapper
{

	public Task<T> InvokeAndMapServiceExceptions(Func<Task<T>> caller) { }

}
