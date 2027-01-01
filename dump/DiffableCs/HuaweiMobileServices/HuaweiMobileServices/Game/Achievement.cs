namespace HuaweiMobileServices.Game;

public class Achievement : JavaObjectWrapper
{
	public const int STATE_REACHED; //Field offset: 0x0
	public const int STATE_VISUALIZED; //Field offset: 0x0
	public const int STATE_UN_DISPLAY; //Field offset: 0x0
	public const int TYPE_NORMAL; //Field offset: 0x0
	public const int TYPE_GROW_ABLE; //Field offset: 0x0

	public virtual int AllSteps
	{
		 get { } //Length: 103
	}

	public virtual string DescInfo
	{
		 get { } //Length: 87
	}

	public virtual string DisplayName
	{
		 get { } //Length: 87
	}

	public virtual Player GamePlayer
	{
		 get { } //Length: 103
	}

	public virtual string Id
	{
		 get { } //Length: 87
	}

	public virtual string LocaleAllSteps
	{
		 get { } //Length: 87
	}

	public virtual string LocaleReachedSteps
	{
		 get { } //Length: 87
	}

	public virtual int ReachedSteps
	{
		 get { } //Length: 103
	}

	public virtual string ReachedThumbnailUri
	{
		 get { } //Length: 87
	}

	public virtual long RecentUpdateTime
	{
		 get { } //Length: 103
	}

	public virtual int State
	{
		 get { } //Length: 103
	}

	public virtual int Type
	{
		 get { } //Length: 103
	}

	public virtual string VisualizedThumbnailUri
	{
		 get { } //Length: 87
	}

	public Achievement(AndroidJavaObject javaObject) { }

	public virtual int get_AllSteps() { }

	public virtual string get_DescInfo() { }

	public virtual string get_DisplayName() { }

	public virtual Player get_GamePlayer() { }

	public virtual string get_Id() { }

	public virtual string get_LocaleAllSteps() { }

	public virtual string get_LocaleReachedSteps() { }

	public virtual int get_ReachedSteps() { }

	public virtual string get_ReachedThumbnailUri() { }

	public virtual long get_RecentUpdateTime() { }

	public virtual int get_State() { }

	public virtual int get_Type() { }

	public virtual string get_VisualizedThumbnailUri() { }

}
