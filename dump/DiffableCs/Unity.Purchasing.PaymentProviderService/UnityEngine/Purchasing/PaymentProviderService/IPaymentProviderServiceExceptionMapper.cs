namespace UnityEngine.Purchasing.PaymentProviderService;

internal interface IPaymentProviderServiceExceptionMapper
{

	public Task<T> InvokeAndMapServiceExceptions(Func<Task<T>> caller) { }

}
