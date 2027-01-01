namespace HuaweiMobileServices.IAP;

public class PurchaseIntentWithPriceReq : JavaObjectWrapper
{
	private static readonly string CLASS_NAME; //Field offset: 0x0
	private static AndroidJavaClass javaClass; //Field offset: 0x8

	public virtual string Amount
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	public virtual string Country
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	public virtual string Currency
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	public string DeveloperPayload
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

	public virtual string ProductName
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	public virtual string ReservedInfor
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	public virtual string SdkChannel
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	public virtual string ServiceCatalog
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	private static PurchaseIntentWithPriceReq() { }

	public PurchaseIntentWithPriceReq() { }

	public virtual string get_Amount() { }

	public virtual string get_Country() { }

	public virtual string get_Currency() { }

	public string get_DeveloperPayload() { }

	public virtual PriceType get_PriceType() { }

	public virtual string get_ProductId() { }

	public virtual string get_ProductName() { }

	public virtual string get_ReservedInfor() { }

	public virtual string get_SdkChannel() { }

	public virtual string get_ServiceCatalog() { }

	public virtual void set_Amount(string value) { }

	public virtual void set_Country(string value) { }

	public virtual void set_Currency(string value) { }

	public void set_DeveloperPayload(string value) { }

	public virtual void set_PriceType(PriceType value) { }

	public virtual void set_ProductId(string value) { }

	public virtual void set_ProductName(string value) { }

	public virtual void set_ReservedInfor(string value) { }

	public virtual void set_SdkChannel(string value) { }

	public virtual void set_ServiceCatalog(string value) { }

}
