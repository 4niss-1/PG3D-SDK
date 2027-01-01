namespace UnityEngine.SocialPlatforms.Impl;

[Obsolete("LocalUser is deprecated and will be removed in a future release.", False)]
public class LocalUser : UserProfile, ILocalUser, IUserProfile
{
	private IUserProfile[] m_Friends; //Field offset: 0x40
	private bool m_Authenticated; //Field offset: 0x48
	private bool m_Underage; //Field offset: 0x49

	public bool authenticated
	{
		 get { } //Length: 7
	}

	public LocalUser() { }

	public void Authenticate(Action<bool> callback) { }

	public void Authenticate(Action<bool, string> callback) { }

	public bool get_authenticated() { }

	public void LoadFriends(Action<bool> callback) { }

	public void SetAuthenticated(bool value) { }

	public void SetFriends(IUserProfile[] friends) { }

	public void SetUnderage(bool value) { }

}
