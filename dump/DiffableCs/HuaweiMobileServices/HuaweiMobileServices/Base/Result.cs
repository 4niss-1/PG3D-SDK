namespace HuaweiMobileServices.Base;

public abstract class Result : JavaObjectWrapper
{

	public virtual Status Status
	{
		 get { } //Length: 103
	}

	public Result(AndroidJavaObject javaObject) { }

	public virtual Status get_Status() { }

}
