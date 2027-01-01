namespace UnityEngine.Purchasing.Stores.Android.GooglePlay.AAR.Models;

internal sealed class BillingClient : BillingClientBase, IBillingClient, IBillingClientBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public string type; //Field offset: 0x10

		public <>c__DisplayClass32_0() { }

		internal AndroidJavaObject <QueryProductDetailsParamsProductList>b__0(string product) { }

	}

	private static AndroidJavaClass s_PendingPurchasesParamsClass; //Field offset: 0x0
	private static AndroidJavaClass s_QueryPurchasesParamsClass; //Field offset: 0x8
	private static AndroidJavaClass s_AndroidQueryProductDetailsParamsClassName; //Field offset: 0x10
	private static AndroidJavaClass s_AndroidProductClassName; //Field offset: 0x18
	private static AndroidJavaClass s_ProductDetailsParamsClass; //Field offset: 0x20
	private static AndroidJavaClass s_BillingFlowParamsClass; //Field offset: 0x28
	private static AndroidJavaClass s_SubscriptionUpdateParamsClass; //Field offset: 0x30
	private static AndroidJavaClass s_ConsumeParamsClass; //Field offset: 0x38
	private static AndroidJavaClass s_AcknowledgePurchaseParamsClass; //Field offset: 0x40
	private static AndroidJavaClass s_GetBillingConfigParamsClass; //Field offset: 0x48

	[Preserve]
	internal BillingClient(IGooglePurchasesUpdatedListener googlePurchasesUpdatedListener, IUtil util, ITelemetryDiagnostics telemetryDiagnostics) { }

	public void AcknowledgePurchase(string purchaseToken, Action<IGoogleBillingResult> onAcknowledge) { }

	private static AndroidJavaObject BuildSubscriptionUpdateParams(string oldPurchaseToken, GooglePlayReplacementMode replacementMode) { }

	public void ConsumeAsync(string purchaseToken, Action<IGoogleBillingResult> onConsume) { }

	private static AndroidJavaClass GetAcknowledgePurchaseParamsClass() { }

	public void GetBillingConfigAsync(Action<IGoogleBillingResult, string> onBillingConfigResponse) { }

	private static AndroidJavaClass GetBillingConfigParamsClass() { }

	private static AndroidJavaClass GetBillingFlowParamClass() { }

	private static AndroidJavaClass GetConsumeParamsClass() { }

	private static AndroidJavaClass GetPendingPurchasesParamsClass() { }

	private static AndroidJavaClass GetProductDetailsParamsClass() { }

	private static AndroidJavaClass GetProductParamsClass() { }

	private static AndroidJavaClass GetQueryProductDetailsParamsParamsClass() { }

	private static AndroidJavaClass GetQueryPurchasesParamsClass() { }

	private static AndroidJavaClass GetSubscriptionUpdateParamClass() { }

	public AndroidJavaObject LaunchBillingFlow(AndroidJavaObject productDetails, string oldPurchaseToken, Nullable<GooglePlayReplacementMode> replacementMode) { }

	private AndroidJavaObject MakeBillingFlowParams(AndroidJavaObject productDetailsParamsList, string oldPurchaseToken, Nullable<GooglePlayReplacementMode> replacementMode) { }

	private static AndroidJavaObject PendingPurchasesParams() { }

	public void QueryProductDetailsAsync(List<string> products, string type, Action<IGoogleBillingResult, List<AndroidJavaObject>> onProductDetailsResponseAction) { }

	private static AndroidJavaObject QueryProductDetailsParams(List<string> products, string type) { }

	private static AndroidJavaObject QueryProductDetailsParamsProduct(string type, string product) { }

	private static AndroidJavaObject QueryProductDetailsParamsProductList(List<string> products, string type) { }

	public void QueryPurchasesAsync(string productType, Action<IGoogleBillingResult, IEnumerable<AndroidJavaObject>> onQueryPurchasesResponse) { }

	private static AndroidJavaObject QueryPurchasesParams(string productType) { }

	private AndroidJavaObject SetObfuscatedAccountIdIfNeeded(AndroidJavaObject billingFlowParams) { }

	private AndroidJavaObject SetObfuscatedProfileIdIfNeeded(AndroidJavaObject billingFlowParams) { }

}
