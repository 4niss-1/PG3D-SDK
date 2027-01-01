namespace HuaweiMobileServices.Id;

public class HmsInstanceId : JavaObjectWrapper
{
	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0

	public virtual ITask<AAIDResult> AAID
	{
		 get { } //Length: 103
	}

	public virtual long CreationTime
	{
		 get { } //Length: 103
	}

	public virtual string Id
	{
		 get { } //Length: 87
	}

	private static HmsInstanceId() { }

	public HmsInstanceId(AndroidJavaObject javaObject) { }

	public virtual void DeleteAAID() { }

	public virtual void DeleteToken(string paramString1, string paramString2) { }

	public virtual void DeleteToken(string subjectId) { }

	public virtual ITask<AAIDResult> get_AAID() { }

	public virtual long get_CreationTime() { }

	public virtual string get_Id() { }

	public static HmsInstanceId GetInstance() { }

	public virtual string GetToken(string paramString1, string paramString2) { }

}
