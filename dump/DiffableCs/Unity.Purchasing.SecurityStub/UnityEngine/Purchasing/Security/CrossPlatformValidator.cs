namespace UnityEngine.Purchasing.Security;

public class CrossPlatformValidator
{

	public CrossPlatformValidator(byte[] googlePublicKey, byte[] appleRootCert, string appBundleId) { }

	public IPurchaseReceipt[] Validate(string unityIAPReceipt) { }

}
