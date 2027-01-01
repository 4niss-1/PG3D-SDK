namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class GooglePlayStore : InternalStore, IGooglePlayStore, IStore
{
	private readonly IGooglePlayStoreConnectionService m_ConnectionService; //Field offset: 0x60
	private readonly IGooglePlayStoreFetchProductsService m_FetchProductsService; //Field offset: 0x68
	private readonly IGooglePlayStorePurchaseService m_StorePurchaseService; //Field offset: 0x70
	private readonly IGooglePlayStoreFetchPurchasesService m_PlayStoreFetchPurchasesService; //Field offset: 0x78
	private readonly IGooglePlayStoreCheckEntitlementService m_CheckEntitlementsService; //Field offset: 0x80
	private readonly IGooglePlayStoreFinishTransactionService m_FinishTransactionService; //Field offset: 0x88
	private readonly IGooglePlayStoreChangeSubscriptionService m_ChangeSubscriptionService; //Field offset: 0x90
	private readonly IGooglePurchaseCallback m_GooglePurchaseCallback; //Field offset: 0x98
	private readonly ICartValidator m_CartValidator; //Field offset: 0xA0
	internal IBillingClient m_BillingClient; //Field offset: 0xA8

	[Preserve]
	internal GooglePlayStore(IGooglePlayStoreFetchProductsService fetchProductsService, IGooglePlayStorePurchaseService storePurchaseService, IGooglePlayStoreFetchPurchasesService playStoreFetchPurchasesService, IGooglePlayStoreFinishTransactionService transactionService, IGooglePlayStoreChangeSubscriptionService changeSubscriptionService, IGooglePlayStoreCheckEntitlementService checkEntitlementsService, IGooglePurchaseCallback googlePurchaseCallback, ICartValidator cartValidator, IGooglePlayStoreConnectionService connectionService, IBillingClient billingClient) { }

	public override void CheckEntitlement(ProductDefinition product) { }

	public override void Connect() { }

	public override void FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	public override void FetchPurchases() { }

	private void FetchPurchasesInternal() { }

	public override void FinishTransaction(PendingOrder pendingOrder) { }

	public override void Purchase(ICart cart) { }

	public void SetChangeSubscriptionCallback(IGooglePlayChangeSubscriptionCallback changeSubscriptionCallback) { }

	public override void SetEntitlementCheckCallback(IStoreCheckEntitlementCallback entitlementCallback) { }

	public override void SetProductsCallback(IStoreProductsCallback productsCallback) { }

	public override void SetPurchaseCallback(IStorePurchaseCallback purchaseCallback) { }

	public override void SetPurchaseConfirmCallback(IStorePurchaseConfirmCallback confirmCallback) { }

	public override void SetPurchaseFetchCallback(IStorePurchaseFetchCallback fetchPurchaseCallback) { }

	public override void SetStoreConnectionCallback(IStoreConnectCallback storeConnectCallback) { }

}
