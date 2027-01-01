namespace UnityEngine.Purchasing;

[NullableContext(1)]
internal interface IRetryRequest
{

	public Task<bool> Invoke() { }

	public Task<bool> Retry(IRetryableRequestFailureDescription requestFailureDescription) { }

}
