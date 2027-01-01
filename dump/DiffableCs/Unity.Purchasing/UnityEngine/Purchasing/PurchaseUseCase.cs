namespace UnityEngine.Purchasing;

internal class PurchaseUseCase : IPurchaseUseCase, IStorePurchaseCallback
{
	[CompilerGenerated]
	private readonly IStore <m_Store>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Action<PendingOrder> OnPurchaseSuccess; //Field offset: 0x18
	[CompilerGenerated]
	private Action<FailedOrder> OnPurchaseFail; //Field offset: 0x20
	[CompilerGenerated]
	private Action<DeferredOrder> OnPurchaseDefer; //Field offset: 0x28

	public event Action<DeferredOrder> OnPurchaseDefer
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<FailedOrder> OnPurchaseFail
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<PendingOrder> OnPurchaseSuccess
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	protected IStore m_Store
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal PurchaseUseCase(IStore storeResponsible) { }

	[CompilerGenerated]
	public void add_OnPurchaseDefer(Action<DeferredOrder> value) { }

	[CompilerGenerated]
	public void add_OnPurchaseFail(Action<FailedOrder> value) { }

	[CompilerGenerated]
	public void add_OnPurchaseSuccess(Action<PendingOrder> value) { }

	[CompilerGenerated]
	protected IStore get_m_Store() { }

	public void OnPurchaseDeferred(DeferredOrder deferredOrder) { }

	public void OnPurchaseFailed(FailedOrder failedOrder) { }

	public void OnPurchaseSucceeded(PendingOrder order) { }

	public void Purchase(ICart cart) { }

	[CompilerGenerated]
	public void remove_OnPurchaseDefer(Action<DeferredOrder> value) { }

	[CompilerGenerated]
	public void remove_OnPurchaseFail(Action<FailedOrder> value) { }

	[CompilerGenerated]
	public void remove_OnPurchaseSuccess(Action<PendingOrder> value) { }

}
