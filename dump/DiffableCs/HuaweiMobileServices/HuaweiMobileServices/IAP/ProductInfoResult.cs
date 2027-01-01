namespace HuaweiMobileServices.IAP;

public class ProductInfoResult : JavaObjectWrapper
{

	public virtual string ErrMsg
	{
		 get { } //Length: 87
	}

	public virtual IList<ProductInfo> ProductInfoList
	{
		 get { } //Length: 166
	}

	public virtual int ReturnCode
	{
		 get { } //Length: 103
	}

	public ProductInfoResult(AndroidJavaObject javaObject) { }

	public virtual string get_ErrMsg() { }

	public virtual IList<ProductInfo> get_ProductInfoList() { }

	public virtual int get_ReturnCode() { }

}
