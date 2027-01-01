//Type is in global namespace

public class AGSSocialLocalUser : AGSSocialUser, ILocalUser, IUserProfile
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Action<bool, string> callback; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal void <Authenticate>b__0(bool success) { }

	}

	public static AGSPlayer player; //Field offset: 0x0
	public static List<AGSSocialUser> friendList; //Field offset: 0x8

	public bool authenticated
	{
		 get { } //Length: 60
	}

	public IUserProfile[] friends
	{
		 get { } //Length: 112
	}

	public override string id
	{
		 get { } //Length: 92
	}

	public bool underage
	{
		 get { } //Length: 86
	}

	private static AGSSocialLocalUser() { }

	public AGSSocialLocalUser() { }

	public void Authenticate(Action<bool> callback) { }

	public void Authenticate(Action<bool, string> callback) { }

	public bool get_authenticated() { }

	public IUserProfile[] get_friends() { }

	public override string get_id() { }

	public bool get_underage() { }

	public void LoadFriends(Action<bool> callback) { }

}
