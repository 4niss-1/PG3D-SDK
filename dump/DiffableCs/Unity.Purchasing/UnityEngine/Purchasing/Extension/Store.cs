namespace UnityEngine.Purchasing.Extension;

[Nullable(0)]
[NullableContext(1)]
public abstract class Store : IStore
{
	[Nullable(2)]
	protected IStoreProductsCallback ProductsCallback; //Field offset: 0x10
	[Nullable(2)]
	protected IStorePurchaseFetchCallback PurchaseFetchCallback; //Field offset: 0x18
	[Nullable(2)]
	protected IStorePurchaseCallback PurchaseCallback; //Field offset: 0x20
	[Nullable(2)]
	protected IStorePurchaseConfirmCallback ConfirmCallback; //Field offset: 0x28
	[Nullable(2)]
	protected IStoreCheckEntitlementCallback EntitlementCallback; //Field offset: 0x30
	[Nullable(2)]
	protected IStoreConnectCallback ConnectCallback; //Field offset: 0x38
	[Nullable(2)]
	protected IOnEntitlementRevokedCallback EntitlementRevokedCallback; //Field offset: 0x40
	internal IProductCache ProductCache; //Field offset: 0x48
	internal IPurchaseCache PurchaseCache; //Field offset: 0x50

	protected IReadOnlyProductCache ReadOnlyProductCache
	{
		 get { } //Length: 5
	}

	protected Store() { }

	public abstract void CheckEntitlement(ProductDefinition product) { }

	public abstract void Connect() { }

	public abstract void FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	public abstract void FetchPurchases() { }

	public abstract void FinishTransaction(PendingOrder pendingOrder) { }

	protected IReadOnlyProductCache get_ReadOnlyProductCache() { }

	public abstract void Purchase(ICart cart) { }

	public virtual void SetEntitlementCheckCallback(IStoreCheckEntitlementCallback entitlementCallback) { }

	public virtual void SetOnRevokedEntitlementCallback(IOnEntitlementRevokedCallback entitlementRevokedCallback) { }

	public virtual void SetProductsCallback(IStoreProductsCallback productsCallback) { }

	public virtual void SetPurchaseCallback(IStorePurchaseCallback purchaseCallback) { }

	public virtual void SetPurchaseConfirmCallback(IStorePurchaseConfirmCallback confirmCallback) { }

	public virtual void SetPurchaseFetchCallback(IStorePurchaseFetchCallback fetchPurchaseCallback) { }

	public virtual void SetStoreConnectionCallback(IStoreConnectCallback storeConnectCallback) { }

}
