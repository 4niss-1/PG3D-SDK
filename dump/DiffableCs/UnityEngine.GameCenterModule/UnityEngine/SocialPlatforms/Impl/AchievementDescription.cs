namespace UnityEngine.SocialPlatforms.Impl;

[Obsolete("AchievementDescription is deprecated and will be removed in a future release.", False)]
public class AchievementDescription : IAchievementDescription
{
	private string m_Title; //Field offset: 0x10
	private Texture2D m_Image; //Field offset: 0x18
	private string m_AchievedDescription; //Field offset: 0x20
	private string m_UnachievedDescription; //Field offset: 0x28
	private bool m_Hidden; //Field offset: 0x30
	private int m_Points; //Field offset: 0x34
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <id>k__BackingField; //Field offset: 0x38

	public string achievedDescription
	{
		 get { } //Length: 7
	}

	public bool hidden
	{
		 get { } //Length: 7
	}

	public string id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int points
	{
		 get { } //Length: 6
	}

	public string title
	{
		 get { } //Length: 7
	}

	public string unachievedDescription
	{
		 get { } //Length: 7
	}

	public AchievementDescription(string id, string title, Texture2D image, string achievedDescription, string unachievedDescription, bool hidden, int points) { }

	public string get_achievedDescription() { }

	public bool get_hidden() { }

	[CompilerGenerated]
	public string get_id() { }

	public int get_points() { }

	public string get_title() { }

	public string get_unachievedDescription() { }

	[CompilerGenerated]
	public void set_id(string value) { }

	public override string ToString() { }

}
