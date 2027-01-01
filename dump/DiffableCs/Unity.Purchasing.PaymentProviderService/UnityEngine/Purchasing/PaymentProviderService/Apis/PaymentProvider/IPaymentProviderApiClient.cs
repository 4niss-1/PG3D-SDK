namespace UnityEngine.Purchasing.PaymentProviderService.Apis.PaymentProvider;

internal interface IPaymentProviderApiClient
{

	public Task<Response<OrderResponse>> GetOrderAsync(GetOrderRequest request, Configuration operationConfiguration = null) { }

	public Task<Response<OrderResponse>> InitiatePaymentProviderOrderAsync(InitiatePaymentProviderOrderRequest request, Configuration operationConfiguration = null) { }

	public Task<Response<List<OrderResponse>>> ListEntitledAsync(ListEntitledRequest request, Configuration operationConfiguration = null) { }

	public Task<Response<PaymentProvidersResponse>> ListPaymentProvidersAsync(ListPaymentProvidersRequest request, Configuration operationConfiguration = null) { }

	public Task<Response<LinkOutSessionRegisterResponse>> RegisterLinkOutSessionAsync(RegisterLinkOutSessionRequest request, Configuration operationConfiguration = null) { }

	public Task<Response<OrderResponse>> UpdateOrderAsync(UpdateOrderRequest request, Configuration operationConfiguration = null) { }

}
