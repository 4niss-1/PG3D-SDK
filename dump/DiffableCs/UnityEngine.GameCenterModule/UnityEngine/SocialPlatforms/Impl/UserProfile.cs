namespace UnityEngine.SocialPlatforms.Impl;

[Obsolete("UserProfile is deprecated and will be removed in a future release.", False)]
public class UserProfile : IUserProfile
{
	protected string m_UserName; //Field offset: 0x10
	protected string m_ID; //Field offset: 0x18
	private string m_legacyID; //Field offset: 0x20
	protected bool m_IsFriend; //Field offset: 0x28
	protected UserState m_State; //Field offset: 0x2C
	protected Texture2D m_Image; //Field offset: 0x30
	private string m_gameID; //Field offset: 0x38

	public string id
	{
		 get { } //Length: 7
	}

	public bool isFriend
	{
		 get { } //Length: 7
	}

	public UserState state
	{
		 get { } //Length: 88
	}

	public string userName
	{
		 get { } //Length: 7
	}

	public UserProfile() { }

	public UserProfile(string name, string id, bool friend, UserState state, Texture2D image) { }

	public UserProfile(string name, string teamId, string gameId, bool friend, UserState state, Texture2D image) { }

	public string get_id() { }

	public bool get_isFriend() { }

	public UserState get_state() { }

	public string get_userName() { }

	public void SetImage(Texture2D image) { }

	public void SetUserID(string id) { }

	public void SetUserName(string name) { }

	public override string ToString() { }

}
