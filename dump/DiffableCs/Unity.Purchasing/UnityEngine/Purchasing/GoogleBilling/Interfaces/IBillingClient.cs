namespace UnityEngine.Purchasing.GoogleBilling.Interfaces;

internal interface IBillingClient : IBillingClientBase
{

	public void AcknowledgePurchase(string purchaseToken, Action<IGoogleBillingResult> onAcknowledge) { }

	public void ConsumeAsync(string purchaseToken, Action<IGoogleBillingResult> onConsume) { }

	public void GetBillingConfigAsync(Action<IGoogleBillingResult, string> onBillingConfigResponse) { }

	public AndroidJavaObject LaunchBillingFlow(AndroidJavaObject productDetails, string oldPurchaseToken, Nullable<GooglePlayReplacementMode> replacementMode) { }

	public void QueryProductDetailsAsync(List<string> skus, string type, Action<IGoogleBillingResult, List<AndroidJavaObject>> onProductDetailsResponseAction) { }

	public void QueryPurchasesAsync(string skuType, Action<IGoogleBillingResult, IEnumerable<AndroidJavaObject>> onQueryPurchasesResponse) { }

}
