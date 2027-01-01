namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
public class PurchaseService : IPurchaseService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<PurchasesFetchFailureDescription> <>9__54_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <TryFetchPurchases>b__54_0(PurchasesFetchFailureDescription _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		[Nullable(0)]
		public PendingOrder order; //Field offset: 0x10

		public <>c__DisplayClass45_0() { }

		[NullableContext(0)]
		internal bool <RemovePendingOrders>b__0(PendingOrder pendingOrder) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass46_0
	{
		[Nullable(0)]
		public ICart pendingOrderItems; //Field offset: 0x10

		public <>c__DisplayClass46_0() { }

		[NullableContext(0)]
		internal bool <RemoveDeferredOrders>b__0(DeferredOrder deferredOrder) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass70_0
	{
		[Nullable(0)]
		public PurchaseService <>4__this; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public Action<bool, string> callback; //Field offset: 0x18

		public <>c__DisplayClass70_0() { }

		[NullableContext(2)]
		internal void <RestoreTransactions>b__1(bool success, string error) { }

	}

	private readonly IFetchPurchasesUseCase m_FetchPurchasesUseCase; //Field offset: 0x10
	private readonly IPurchaseUseCase m_PurchaseUseCase; //Field offset: 0x18
	private readonly IConfirmOrderUseCase m_ConfirmOrderUseCase; //Field offset: 0x20
	private readonly ICheckEntitlementUseCase m_CheckEntitlementUseCase; //Field offset: 0x28
	internal readonly IPurchaseCache m_PurchaseCache; //Field offset: 0x30
	protected readonly IStoreWrapper m_StoreWrapper; //Field offset: 0x38
	private protected readonly IAnalyticsClient m_AnalyticsClient; //Field offset: 0x40
	private bool m_ProcessFetchedPendingOrders; //Field offset: 0x48
	private bool m_IsBuiltinStore; //Field offset: 0x49
	private readonly IReadOnlyList<string> BuiltinStores; //Field offset: 0x50
	private readonly HashSet<string> m_PurchasesProcessedInSession; //Field offset: 0x58
	private bool m_AnyPurchaseStarted; //Field offset: 0x60
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<PendingOrder> OnPurchasePending; //Field offset: 0x68
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<Order> OnPurchaseConfirmed; //Field offset: 0x70
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<FailedOrder> OnPurchaseFailed; //Field offset: 0x78
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<DeferredOrder> OnPurchaseDeferred; //Field offset: 0x80
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<Orders> OnPurchasesFetched; //Field offset: 0x88
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<PurchasesFetchFailureDescription> OnPurchasesFetchFailed; //Field offset: 0x90

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<Order> OnPurchaseConfirmed
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<DeferredOrder> OnPurchaseDeferred
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<FailedOrder> OnPurchaseFailed
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<PendingOrder> OnPurchasePending
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<Orders> OnPurchasesFetched
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<PurchasesFetchFailureDescription> OnPurchasesFetchFailed
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	[Nullable(2)]
	public IAppleStoreExtendedPurchaseService Apple
	{
		[NullableContext(2)]
		 get { } //Length: 57
	}

	[Nullable(2)]
	public IGooglePlayStoreExtendedPurchaseService Google
	{
		[NullableContext(2)]
		 get { } //Length: 57
	}

	internal PurchaseService(IFetchPurchasesUseCase fetchPurchasesUseCase, IPurchaseUseCase purchaseUseCase, IConfirmOrderUseCase confirmOrderUseCase, ICheckEntitlementUseCase checkEntitlementUseCase, IStoreWrapper storeWrapper, IAnalyticsClient analyticsClient) { }

	[CompilerGenerated]
	private void <ConfirmPurchase>b__49_0(PendingOrder pendingOrder, Order resultOrder) { }

	[CompilerGenerated]
	public void add_OnPurchaseConfirmed(Action<Order> value) { }

	[CompilerGenerated]
	public void add_OnPurchaseDeferred(Action<DeferredOrder> value) { }

	[CompilerGenerated]
	public void add_OnPurchaseFailed(Action<FailedOrder> value) { }

	[CompilerGenerated]
	public void add_OnPurchasePending(Action<PendingOrder> value) { }

	[CompilerGenerated]
	public void add_OnPurchasesFetched(Action<Orders> value) { }

	[CompilerGenerated]
	public void add_OnPurchasesFetchFailed(Action<PurchasesFetchFailureDescription> value) { }

	public void ConfirmPurchase(PendingOrder order) { }

	private FailedOrder ConfirmPurchaseValidations(PendingOrder order) { }

	public void FetchPurchases() { }

	[NullableContext(2)]
	public IAppleStoreExtendedPurchaseService get_Apple() { }

	[NullableContext(2)]
	public IGooglePlayStoreExtendedPurchaseService get_Google() { }

	public ReadOnlyObservableCollection<Order> GetPurchases() { }

	internal bool IsStoreConnected() { }

	private void OnConfirmFailed(FailedOrder failedOrder) { }

	private void OnConfirmSucceeded(PendingOrder pendingOrder, ConfirmedOrder confirmedOrder) { }

	private void OnFetchFailure(PurchasesFetchFailureDescription fetchFailed) { }

	private void OnFetchSuccess(Orders fetchedPurchases) { }

	internal void OnFetchSuccessProcessAndCache(Orders fetchedPurchases) { }

	private void ProcessPendingOrder(PendingOrder fetchedPurchase) { }

	public void Purchase(ICart cart) { }

	private void PurchaseDeferred(DeferredOrder order) { }

	internal void PurchaseFailed(FailedOrder order) { }

	internal void PurchaseSucceeded(PendingOrder order) { }

	[CompilerGenerated]
	public void remove_OnPurchaseConfirmed(Action<Order> value) { }

	[CompilerGenerated]
	public void remove_OnPurchaseDeferred(Action<DeferredOrder> value) { }

	[CompilerGenerated]
	public void remove_OnPurchaseFailed(Action<FailedOrder> value) { }

	[CompilerGenerated]
	public void remove_OnPurchasePending(Action<PendingOrder> value) { }

	[CompilerGenerated]
	public void remove_OnPurchasesFetched(Action<Orders> value) { }

	[CompilerGenerated]
	public void remove_OnPurchasesFetchFailed(Action<PurchasesFetchFailureDescription> value) { }

	private void RemoveDeferredOrders(PendingOrder pendingOrder) { }

	private void RemovePendingOrders(PendingOrder order) { }

	[NullableContext(2)]
	public void RestoreTransactions(Action<bool, string> callback) { }

	[NullableContext(2)]
	protected virtual void RestoreTransactionsInternal(Action<bool, string> callback) { }

	private protected virtual void SendPurchaseFailedEvent(FailedOrder order) { }

	private protected virtual void SendPurchaseFulfilledEvent(ConfirmedOrder order) { }

	private protected virtual void SendPurchaseIntentStartEvent(ICart cart) { }

	private protected virtual void SendPurchasePaidEvent(PendingOrder order) { }

	private bool ShouldRouteFetchedPurchasesToOnPurchasePending(string transactionId) { }

	private bool ShouldSkipProcessingPendingOrder(PendingOrder order) { }

	private bool ShouldUseFetchedPendingPurchaseReroute() { }

	internal void TryFetchPurchases(Action<Orders> successCallback, Action<PurchasesFetchFailureDescription> failureCallback) { }

	private bool WasPurchaseAlreadyProcessed(string transactionId) { }

}
