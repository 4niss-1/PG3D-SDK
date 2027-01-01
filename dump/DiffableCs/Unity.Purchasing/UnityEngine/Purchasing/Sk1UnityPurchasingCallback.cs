namespace UnityEngine.Purchasing;

internal delegate Sk1UnityPurchasingCallback
{

	public Sk1UnityPurchasingCallback(object object, nint method) { }

	public virtual void Invoke(string subject, string payload, string receipt, string transactionId, string originalTransactionId, bool isRestored) { }

}
