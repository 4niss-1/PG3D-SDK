namespace HuaweiMobileServices.IAP;

public class PurchaseIntentResult : Result
{

	public virtual string ErrMsg
	{
		 get { } //Length: 87
	}

	public virtual string PaymentData
	{
		 get { } //Length: 87
	}

	public virtual string PaymentSignature
	{
		 get { } //Length: 87
	}

	public virtual int ReturnCode
	{
		 get { } //Length: 103
	}

	public PurchaseIntentResult(AndroidJavaObject javaObject) { }

	public virtual string get_ErrMsg() { }

	public virtual string get_PaymentData() { }

	public virtual string get_PaymentSignature() { }

	public virtual int get_ReturnCode() { }

}
