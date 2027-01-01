namespace HuaweiMobileServices.IAP;

public class ProductInfoReq : JavaObjectWrapper
{

	public virtual PriceType PriceType
	{
		 get { } //Length: 158
		 set { } //Length: 229
	}

	public virtual IList<string> ProductIds
	{
		 get { } //Length: 149
		 set { } //Length: 242
	}

	public ProductInfoReq() { }

	public virtual PriceType get_PriceType() { }

	public virtual IList<string> get_ProductIds() { }

	public virtual void set_PriceType(PriceType value) { }

	public virtual void set_ProductIds(IList<string> value) { }

}
