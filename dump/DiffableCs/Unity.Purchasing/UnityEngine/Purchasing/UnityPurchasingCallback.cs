namespace UnityEngine.Purchasing;

internal delegate UnityPurchasingCallback
{

	public UnityPurchasingCallback(object object, nint method) { }

	public virtual void Invoke(nint subjectPtr, nint payloadPtr, int entitlementStatus) { }

}
