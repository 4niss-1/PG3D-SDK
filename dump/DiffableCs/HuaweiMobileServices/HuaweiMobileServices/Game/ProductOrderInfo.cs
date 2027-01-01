namespace HuaweiMobileServices.Game;

public class ProductOrderInfo : JavaObjectWrapper
{

	public virtual string OrderId
	{
		 get { } //Length: 87
	}

	public virtual string ProductNo
	{
		 get { } //Length: 87
	}

	public virtual string Sign
	{
		 get { } //Length: 87
	}

	public virtual string TradeId
	{
		 get { } //Length: 87
	}

	public ProductOrderInfo(AndroidJavaObject javaObject) { }

	public virtual string get_OrderId() { }

	public virtual string get_ProductNo() { }

	public virtual string get_Sign() { }

	public virtual string get_TradeId() { }

}
