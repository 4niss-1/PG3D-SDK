namespace HuaweiMobileServices.IAP;

public class StartIapActivityReq : JavaObjectWrapper
{
	public static int TYPE_SUBSCRIBE_MANAGER_ACTIVITY; //Field offset: 0x0
	public static int TYPE_SUBSCRIBE_EDIT_ACTIVITY; //Field offset: 0x4

	public virtual string SubscribeProductId
	{
		 get { } //Length: 87
		 set { } //Length: 242
	}

	public virtual int Type
	{
		 get { } //Length: 103
		 set { } //Length: 220
	}

	private static StartIapActivityReq() { }

	public StartIapActivityReq() { }

	public virtual string get_SubscribeProductId() { }

	public virtual int get_Type() { }

	public virtual void set_SubscribeProductId(string value) { }

	public virtual void set_Type(int value) { }

}
