namespace UnityEngine.Purchasing;

internal class iOSStoreBindings : INativeAppleStore, INativeStore
{

	public bool canMakePayments
	{
		 get { } //Length: 62
	}

	public iOSStoreBindings() { }

	public void AddTransactionObserver() { }

	public string AppReceipt() { }

	public bool CheckEntitlement(string productJSON) { }

	public void Connect() { }

	public void DeallocateMemory(nint pointer) { }

	public string FetchAdvertisingIdentifier() { }

	public void FetchExistingPurchases() { }

	public string FetchNativeDeviceInfo() { }

	public void FetchProducts(string json) { }

	public void FetchStorefront() { }

	public string FetchVendorIdentifier() { }

	public void FinishTransaction(string productJSON, string transactionID) { }

	public bool get_canMakePayments() { }

	public void InterceptPromotionalPurchases() { }

	public void Purchase(string productJSON, string developerPayload) { }

	public void RefreshAppReceipt() { }

	public void RestoreTransactions() { }

	public void SetUnityPurchasingCallback(UnityPurchasingCallback AsyncCallback) { }

	public void Sk1SetUnityPurchasingCallback(Sk1UnityPurchasingCallback asyncCallback) { }

	public void TransactionObserved(string transactionId, string productId, string productJsonRepresentation, double transactionUnixTime, string transactionJsonRepresentation, string signatureJws) { }

}
