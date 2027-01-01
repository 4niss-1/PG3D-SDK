namespace UnityEngine.Purchasing.Services;

[Nullable(0)]
[NullableContext(1)]
internal class AppleStoreExtendedPurchaseService : PurchaseService, IAppleStoreExtendedPurchaseService
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		[Nullable(0)]
		public string productId; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		[NullableContext(0)]
		internal bool <DoesOrderContainAnyRevokedProductIds>b__0(CartItem cartItem) { }

	}

	private readonly IAppReceiptUseCase m_AppReceiptUseCase; //Field offset: 0x98
	private readonly IContinuePromotionalPurchasesUseCase m_ContinuePromotionalPurchasesUseCase; //Field offset: 0xA0
	private readonly IPresentCodeRedemptionSheetUseCase m_PresentCodeRedemptionSheetUseCase; //Field offset: 0xA8
	private readonly IRestoreTransactionsUseCase m_RestoreTransactionsUseCase; //Field offset: 0xB0
	private readonly ISetPromotionalPurchaseInterceptorCallbackUseCase m_SetPromotionalPurchaseInterceptorCallbackUseCase; //Field offset: 0xB8
	private readonly ISimulateAskToBuyUseCase m_SimulateAskToBuyUseCase; //Field offset: 0xC0
	private readonly IOnEntitlementRevokedUseCase m_OnEntitlementRevokedUseCase; //Field offset: 0xC8
	private readonly IRefreshAppReceiptUseCase m_RefreshAppReceiptUseCase; //Field offset: 0xD0
	private readonly IPurchaseEventEmitter m_PurchaseEvent; //Field offset: 0xD8

	[Nullable(2)]
	public string appReceipt
	{
		[NullableContext(2)]
		 get { } //Length: 73
	}

	[Preserve]
	internal AppleStoreExtendedPurchaseService(IAppReceiptUseCase appReceiptUseCase, IContinuePromotionalPurchasesUseCase continuePromotionalPurchasesUseCase, IPresentCodeRedemptionSheetUseCase presentCodeRedemptionSheetUseCase, IRestoreTransactionsUseCase restoreTransactionsUseCase, ISetPromotionalPurchaseInterceptorCallbackUseCase setPromotionalPurchaseInterceptorCallbackUseCase, ISimulateAskToBuyUseCase simulateAskToBuyUseCase, IFetchPurchasesUseCase fetchPurchasesUseCase, IPurchaseUseCase purchaseUseCase, IConfirmOrderUseCase confirmOrderUseCase, ICheckEntitlementUseCase checkEntitlementUseCase, IOnEntitlementRevokedUseCase onEntitlementRevokedUseCase, IAppleStoreCallbacks appleStoreCallbacks, IStoreWrapper storeWrapper, IAnalyticsClient analyticsClient, IRefreshAppReceiptUseCase refreshAppReceiptUseCase, IPurchaseEventEmitter purchaseEvent) { }

	private static ApplePurchaseFulfilledPayload BuildApplePayload(Order order) { }

	private static bool DoesOrderContainAnyRevokedProductIds(string productId, Order order) { }

	[NullableContext(2)]
	public string get_appReceipt() { }

	private void OnEntitlementRevokedUseCaseOnOnEntitlementRevoked(string productId) { }

	private void OnExpiredPurchaseFinished(PendingOrder pendingOrder, ConfirmedOrder confirmedOrder) { }

	public void RefreshAppReceipt(Action<string> successCallback, Action<string> errorCallback) { }

	[NullableContext(2)]
	protected override void RestoreTransactionsInternal(Action<bool, string> callback) { }

	private protected override void SendPurchaseFailedEvent(FailedOrder order) { }

	private protected override void SendPurchaseFulfilledEvent(ConfirmedOrder order) { }

	private protected override void SendPurchaseIntentStartEvent(ICart cart) { }

	private protected override void SendPurchasePaidEvent(PendingOrder order) { }

}
