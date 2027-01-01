namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
public class StoreController : IStoreService, IProductService, IPurchaseService
{
	[Nullable(1)]
	private IStoreService m_StoreService; //Field offset: 0x10
	[Nullable(1)]
	private IProductService m_ProductService; //Field offset: 0x18
	[Nullable(1)]
	private IPurchaseService m_PurchaseService; //Field offset: 0x20

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public event Action<List<Product>> OnProductsFetched
	{
		 add { } //Length: 88
		 remove { } //Length: 88
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<ProductFetchFailed> OnProductsFetchFailed
	{
		 add { } //Length: 88
		 remove { } //Length: 88
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<Order> OnPurchaseConfirmed
	{
		 add { } //Length: 88
		 remove { } //Length: 88
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<DeferredOrder> OnPurchaseDeferred
	{
		 add { } //Length: 88
		 remove { } //Length: 88
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<FailedOrder> OnPurchaseFailed
	{
		 add { } //Length: 88
		 remove { } //Length: 88
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<PendingOrder> OnPurchasePending
	{
		 add { } //Length: 88
		 remove { } //Length: 88
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<Orders> OnPurchasesFetched
	{
		 add { } //Length: 88
		 remove { } //Length: 88
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<PurchasesFetchFailureDescription> OnPurchasesFetchFailed
	{
		 add { } //Length: 88
		 remove { } //Length: 88
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<StoreConnectionFailureDescription> OnStoreDisconnected
	{
		 add { } //Length: 88
		 remove { } //Length: 88
	}

	public IAppleStoreExtendedProductService AppleStoreExtendedProductService
	{
		 get { } //Length: 70
	}

	public IAppleStoreExtendedPurchaseService AppleStoreExtendedPurchaseService
	{
		 get { } //Length: 70
	}

	public IAppleStoreExtendedService AppleStoreExtendedService
	{
		 get { } //Length: 70
	}

	public IGooglePlayStoreExtendedPurchaseService GooglePlayStoreExtendedPurchaseService
	{
		 get { } //Length: 73
	}

	private IAppleStoreExtendedProductService UnityEngine.Purchasing.IProductService.Apple
	{
		 get { } //Length: 70
	}

	private IAppleStoreExtendedPurchaseService UnityEngine.Purchasing.IPurchaseService.Apple
	{
		 get { } //Length: 70
	}

	private IGooglePlayStoreExtendedPurchaseService UnityEngine.Purchasing.IPurchaseService.Google
	{
		 get { } //Length: 73
	}

	private IAppleStoreExtendedService UnityEngine.Purchasing.IStoreService.Apple
	{
		 get { } //Length: 70
	}

	public StoreController(string storeName = null) { }

	public void add_OnProductsFetched(Action<List<Product>> value) { }

	public void add_OnProductsFetchFailed(Action<ProductFetchFailed> value) { }

	public void add_OnPurchaseConfirmed(Action<Order> value) { }

	public void add_OnPurchaseDeferred(Action<DeferredOrder> value) { }

	public void add_OnPurchaseFailed(Action<FailedOrder> value) { }

	public void add_OnPurchasePending(Action<PendingOrder> value) { }

	public void add_OnPurchasesFetched(Action<Orders> value) { }

	public void add_OnPurchasesFetchFailed(Action<PurchasesFetchFailureDescription> value) { }

	public void add_OnStoreDisconnected(Action<StoreConnectionFailureDescription> value) { }

	[NullableContext(1)]
	public void ConfirmPurchase(PendingOrder order) { }

	[NullableContext(1)]
	public Task Connect() { }

	[NullableContext(1)]
	public void FetchProducts(List<ProductDefinition> productDefinitions, IRetryPolicy retryPolicy = null) { }

	public void FetchPurchases() { }

	public IAppleStoreExtendedProductService get_AppleStoreExtendedProductService() { }

	public IAppleStoreExtendedPurchaseService get_AppleStoreExtendedPurchaseService() { }

	public IAppleStoreExtendedService get_AppleStoreExtendedService() { }

	public IGooglePlayStoreExtendedPurchaseService get_GooglePlayStoreExtendedPurchaseService() { }

	public ConnectionState GetConnectionState() { }

	[NullableContext(1)]
	public ReadOnlyObservableCollection<Product> GetProducts() { }

	[NullableContext(1)]
	public ReadOnlyObservableCollection<Order> GetPurchases() { }

	[NullableContext(1)]
	public void Purchase(ICart cart) { }

	public void remove_OnProductsFetched(Action<List<Product>> value) { }

	public void remove_OnProductsFetchFailed(Action<ProductFetchFailed> value) { }

	public void remove_OnPurchaseConfirmed(Action<Order> value) { }

	public void remove_OnPurchaseDeferred(Action<DeferredOrder> value) { }

	public void remove_OnPurchaseFailed(Action<FailedOrder> value) { }

	public void remove_OnPurchasePending(Action<PendingOrder> value) { }

	public void remove_OnPurchasesFetched(Action<Orders> value) { }

	public void remove_OnPurchasesFetchFailed(Action<PurchasesFetchFailureDescription> value) { }

	public void remove_OnStoreDisconnected(Action<StoreConnectionFailureDescription> value) { }

	public void RestoreTransactions(Action<bool, string> callback) { }

	private IAppleStoreExtendedProductService UnityEngine.Purchasing.IProductService.get_Apple() { }

	private IAppleStoreExtendedPurchaseService UnityEngine.Purchasing.IPurchaseService.get_Apple() { }

	private IGooglePlayStoreExtendedPurchaseService UnityEngine.Purchasing.IPurchaseService.get_Google() { }

	private IAppleStoreExtendedService UnityEngine.Purchasing.IStoreService.get_Apple() { }

}
