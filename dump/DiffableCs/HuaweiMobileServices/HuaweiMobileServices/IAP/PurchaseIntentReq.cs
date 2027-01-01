namespace HuaweiMobileServices.IAP;

public class PurchaseIntentReq : JavaObjectWrapper
{

	public virtual string DeveloperPayload
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	public virtual PriceType PriceType
	{
		 get { } //Length: 158
		 set { } //Length: 229
	}

	public virtual string ProductId
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	public virtual string ReservedInfor
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	public string SignatureAlgorithm
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	public PurchaseIntentReq() { }

	public virtual string get_DeveloperPayload() { }

	public virtual PriceType get_PriceType() { }

	public virtual string get_ProductId() { }

	public virtual string get_ReservedInfor() { }

	public string get_SignatureAlgorithm() { }

	public virtual void set_DeveloperPayload(string value) { }

	public virtual void set_PriceType(PriceType value) { }

	public virtual void set_ProductId(string value) { }

	public virtual void set_ReservedInfor(string value) { }

	public void set_SignatureAlgorithm(string value) { }

}
