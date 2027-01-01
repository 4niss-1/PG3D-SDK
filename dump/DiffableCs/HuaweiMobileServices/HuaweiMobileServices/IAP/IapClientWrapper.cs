namespace HuaweiMobileServices.IAP;

internal class IapClientWrapper : JavaObjectWrapper, IIapClient
{

	public ITask<EnvReadyResult> EnvReady
	{
		 get { } //Length: 176
	}

	public ITask<IsSandboxActivatedResult> SandboxActivated
	{
		 get { } //Length: 345
	}

	public IapClientWrapper(AndroidJavaObject iapClientJava) { }

	public ITask<ConsumeOwnedPurchaseResult> ConsumeOwnedPurchase(ConsumeOwnedPurchaseReq consumeOwnedPurchaseReq) { }

	public ITask<PurchaseIntentResult> CreatePurchaseIntent(PurchaseIntentReq purchaseIntentReq) { }

	public ITask<PurchaseIntentResult> CreatePurchaseIntentWithPrice(PurchaseIntentWithPriceReq purchaseIntentWithPriceReq) { }

	public void EnablePendingPurchase() { }

	public ITask<EnvReadyResult> get_EnvReady() { }

	public ITask<IsSandboxActivatedResult> get_SandboxActivated() { }

	public ITask<OwnedPurchasesResult> ObtainOwnedPurchaseRecord(OwnedPurchasesReq ownedPurchasesReq) { }

	public ITask<OwnedPurchasesResult> ObtainOwnedPurchases(OwnedPurchasesReq ownedPurchasesReq) { }

	public ITask<ProductInfoResult> ObtainProductInfo(ProductInfoReq productInfoReq) { }

	public PurchaseResultInfo ParsePurchaseResultInfoFromIntent(AndroidIntent paramIntent) { }

	public ITask<StartIapActivityResult> StartIapActivity(StartIapActivityReq startIapActivityReq) { }

}
