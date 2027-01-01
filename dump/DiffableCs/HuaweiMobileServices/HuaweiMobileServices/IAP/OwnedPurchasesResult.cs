namespace HuaweiMobileServices.IAP;

public class OwnedPurchasesResult : JavaObjectWrapper
{

	public virtual string ContinuationToken
	{
		 get { } //Length: 87
	}

	public virtual string ErrMsg
	{
		 get { } //Length: 87
	}

	public virtual IList<InAppPurchaseData> InAppPurchaseDataList
	{
		 get { } //Length: 1021
	}

	public virtual IList<string> InAppPurchaseDataListRawJSON
	{
		 get { } //Length: 149
	}

	public virtual IList<string> InAppSignature
	{
		 get { } //Length: 149
	}

	public virtual IList<string> ItemList
	{
		 get { } //Length: 149
	}

	public virtual IList<string> PlacedInappPurchaseDataList
	{
		 get { } //Length: 149
	}

	public virtual IList<string> PlacedInappSignatureList
	{
		 get { } //Length: 149
	}

	public virtual int ReturnCode
	{
		 get { } //Length: 103
	}

	public OwnedPurchasesResult(AndroidJavaObject javaObject) { }

	public virtual string get_ContinuationToken() { }

	public virtual string get_ErrMsg() { }

	public virtual IList<InAppPurchaseData> get_InAppPurchaseDataList() { }

	public virtual IList<string> get_InAppPurchaseDataListRawJSON() { }

	public virtual IList<string> get_InAppSignature() { }

	public virtual IList<string> get_ItemList() { }

	public virtual IList<string> get_PlacedInappPurchaseDataList() { }

	public virtual IList<string> get_PlacedInappSignatureList() { }

	public virtual int get_ReturnCode() { }

}
