namespace HuaweiMobileServices.Game;

public class PlayerExtraInfo : JavaObjectWrapper
{

	public virtual bool IsAdult
	{
		 get { } //Length: 103
	}

	public virtual bool IsRealName
	{
		 get { } //Length: 103
	}

	public virtual string OpenId
	{
		 get { } //Length: 87
	}

	public virtual int PlayerDuration
	{
		 get { } //Length: 103
	}

	public virtual string PlayerId
	{
		 get { } //Length: 87
	}

	public PlayerExtraInfo(AndroidJavaObject javaObject) { }

	public PlayerExtraInfo(string json) { }

	public virtual bool get_IsAdult() { }

	public virtual bool get_IsRealName() { }

	public virtual string get_OpenId() { }

	public virtual int get_PlayerDuration() { }

	public virtual string get_PlayerId() { }

}
