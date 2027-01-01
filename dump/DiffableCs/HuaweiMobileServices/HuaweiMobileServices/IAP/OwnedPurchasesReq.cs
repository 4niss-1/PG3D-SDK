namespace HuaweiMobileServices.IAP;

public class OwnedPurchasesReq : JavaObjectWrapper
{

	public virtual string ContinuationToken
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	public virtual PriceType PriceType
	{
		 get { } //Length: 158
		 set { } //Length: 229
	}

	public string SignatureAlgorithm
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	public OwnedPurchasesReq() { }

	public virtual string get_ContinuationToken() { }

	public virtual PriceType get_PriceType() { }

	public string get_SignatureAlgorithm() { }

	public virtual void set_ContinuationToken(string value) { }

	public virtual void set_PriceType(PriceType value) { }

	public void set_SignatureAlgorithm(string value) { }

}
