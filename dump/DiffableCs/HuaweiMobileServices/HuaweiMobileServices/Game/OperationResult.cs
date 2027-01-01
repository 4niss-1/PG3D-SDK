namespace HuaweiMobileServices.Game;

public class OperationResult : JavaObjectWrapper
{

	public virtual Archive Archive
	{
		 get { } //Length: 103
	}

	public virtual Difference Difference
	{
		 get { } //Length: 103
	}

	public virtual bool Different
	{
		 get { } //Length: 103
	}

	public OperationResult(AndroidJavaObject javaObject) { }

	public virtual Archive get_Archive() { }

	public virtual Difference get_Difference() { }

	public virtual bool get_Different() { }

}
