namespace UnityEngine.Purchasing;

internal class GooglePurchasesUpdatedListener : AndroidJavaProxy, IGooglePurchasesUpdatedListener
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public GooglePurchasesUpdatedListener <>4__this; //Field offset: 0x10
		public AndroidJavaObject billingResult; //Field offset: 0x18
		public AndroidJavaObject javaPurchasesList; //Field offset: 0x20

		public <>c__DisplayClass7_0() { }

		internal void <onPurchasesUpdated>b__0() { }

	}

	[CompilerGenerated]
	private Action<IGoogleBillingResult, List<IGooglePurchase>> OnPurchaseUpdated; //Field offset: 0x20
	private readonly IGooglePurchaseBuilder m_PurchaseBuilder; //Field offset: 0x28
	private readonly IUtil m_Util; //Field offset: 0x30

	public event Action<IGoogleBillingResult, List<IGooglePurchase>> OnPurchaseUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	[CompilerGenerated]
	public void add_OnPurchaseUpdated(Action<IGoogleBillingResult, List<IGooglePurchase>> value) { }

	private void HandlePurchasesUpdated(AndroidJavaObject billingResult, AndroidJavaObject javaPurchasesList) { }

	[Preserve]
	public void onPurchasesUpdated(AndroidJavaObject billingResult, AndroidJavaObject javaPurchasesList) { }

	[CompilerGenerated]
	public void remove_OnPurchaseUpdated(Action<IGoogleBillingResult, List<IGooglePurchase>> value) { }

}
