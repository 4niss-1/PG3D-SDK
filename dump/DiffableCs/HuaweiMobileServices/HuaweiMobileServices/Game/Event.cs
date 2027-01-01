namespace HuaweiMobileServices.Game;

public class Event : JavaObjectWrapper
{

	public virtual string Description
	{
		 get { } //Length: 87
	}

	public virtual string EventId
	{
		 get { } //Length: 87
	}

	public virtual Player GamePlayer
	{
		 get { } //Length: 166
	}

	public virtual string LocaleValue
	{
		 get { } //Length: 87
	}

	public virtual string Name
	{
		 get { } //Length: 87
	}

	public virtual string ThumbnailUri
	{
		 get { } //Length: 87
	}

	public virtual long Value
	{
		 get { } //Length: 103
	}

	public virtual bool Visible
	{
		 get { } //Length: 103
	}

	public Event(AndroidJavaObject javaObject) { }

	public virtual string get_Description() { }

	public virtual string get_EventId() { }

	public virtual Player get_GamePlayer() { }

	public virtual string get_LocaleValue() { }

	public virtual string get_Name() { }

	public virtual string get_ThumbnailUri() { }

	public virtual long get_Value() { }

	public virtual bool get_Visible() { }

}
