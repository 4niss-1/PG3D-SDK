namespace UnityEngine.Purchasing.PaymentProviderService;

internal interface IPaymentProviderService
{

	public Task<ValueTuple<List<string>, bool>> GetEligiblePaymentProviders() { }

	public Task<List<OrderData>> GetEntitledOrders() { }

	public Task<OrderData> GetOrder(string orderId) { }

	public Task<OrderData> GetUrl(string catalogListingId, string displayName, string locale, string currencyCode, string country, PlayerIdentity playerIdentity, string paymentProviderOverride, string customReferenceId, IReadOnlyDictionary<string, string> customMetadata, DeviceInfo deviceInfo, IReadOnlyList<PaymentProviderToken> paymentProviderTokens = null) { }

	public Task<string> RegisterLinkOutSession(PlayerIdentity playerIdentity, DeviceInfo deviceInfo = null) { }

	public Task<OrderData> UpdateOrder(string orderId, UpdateOrderStatus status) { }

}
