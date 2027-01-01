//Type is in global namespace

public class AGSSocialUser : IUserProfile
{
	private AGSPlayer player; //Field offset: 0x10

	public virtual string id
	{
		 get { } //Length: 27
	}

	public Texture2D image
	{
		 get { } //Length: 86
	}

	public bool isFriend
	{
		 get { } //Length: 434
	}

	public UserState state
	{
		 get { } //Length: 89
	}

	public string userName
	{
		 get { } //Length: 27
	}

	public AGSSocialUser() { }

	public AGSSocialUser(AGSPlayer player) { }

	public virtual string get_id() { }

	public Texture2D get_image() { }

	public bool get_isFriend() { }

	public UserState get_state() { }

	public string get_userName() { }

}
