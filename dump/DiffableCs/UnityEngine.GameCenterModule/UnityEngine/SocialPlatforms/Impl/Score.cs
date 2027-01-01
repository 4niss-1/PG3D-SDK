namespace UnityEngine.SocialPlatforms.Impl;

[Obsolete("Score is deprecated and will be removed in a future release.", False)]
public class Score : IScore
{
	private DateTime m_Date; //Field offset: 0x10
	private string m_FormattedValue; //Field offset: 0x18
	private string m_UserID; //Field offset: 0x20
	private int m_Rank; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <leaderboardID>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private long <value>k__BackingField; //Field offset: 0x38

	public string leaderboardID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string userID
	{
		 get { } //Length: 7
	}

	public long value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Score(string leaderboardID, long value) { }

	public Score(string leaderboardID, long value, string userID, DateTime date, string formattedValue, int rank) { }

	[CompilerGenerated]
	public string get_leaderboardID() { }

	public string get_userID() { }

	[CompilerGenerated]
	public long get_value() { }

	[CompilerGenerated]
	public void set_leaderboardID(string value) { }

	[CompilerGenerated]
	public void set_value(long value) { }

	public void SetRank(int rank) { }

	public override string ToString() { }

}
