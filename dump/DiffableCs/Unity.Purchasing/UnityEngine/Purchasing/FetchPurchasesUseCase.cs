namespace UnityEngine.Purchasing;

internal class FetchPurchasesUseCase : IFetchPurchasesUseCase, IStorePurchaseFetchCallback
{
	private readonly IStore m_Store; //Field offset: 0x10
	[CompilerGenerated]
	private Action<Orders> FetchSuccessAction; //Field offset: 0x18
	[CompilerGenerated]
	private Action<PurchasesFetchFailureDescription> FetchFailureAction; //Field offset: 0x20

	[Preserve]
	internal FetchPurchasesUseCase(IStore storeResponsible) { }

	public void FetchPurchases(Action<Orders> fetchSuccessAction, Action<PurchasesFetchFailureDescription> fetchFailureAction) { }

	public void OnAllPurchasesRetrieved(IReadOnlyList<Order> orders) { }

	public void OnPurchasesRetrievalFailed(PurchasesFetchFailureDescription failureReason) { }

}
