namespace HuaweiMobileServices.IAP;

public class PurchaseResultInfo : JavaObjectWrapper
{

	public virtual string ErrMsg
	{
		 get { } //Length: 87
	}

	public virtual string InAppDataSignature
	{
		 get { } //Length: 87
	}

	public virtual InAppPurchaseData InAppPurchaseData
	{
		 get { } //Length: 144
	}

	public virtual string InAppPurchaseDataRawJSON
	{
		 get { } //Length: 87
	}

	public virtual int ReturnCode
	{
		 get { } //Length: 103
	}

	public PurchaseResultInfo(AndroidJavaObject javaObject) { }

	public virtual string get_ErrMsg() { }

	public virtual string get_InAppDataSignature() { }

	public virtual InAppPurchaseData get_InAppPurchaseData() { }

	public virtual string get_InAppPurchaseDataRawJSON() { }

	public virtual int get_ReturnCode() { }

}
