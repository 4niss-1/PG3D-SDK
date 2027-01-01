//Type is in global namespace

public class AGSSocialLeaderboard : ILeaderboard
{
	private readonly AGSLeaderboard leaderboard; //Field offset: 0x10
	public long localPlayerScore; //Field offset: 0x18
	public int localPlayerRank; //Field offset: 0x20
	private TimeScope _timeScope; //Field offset: 0x24
	[CompilerGenerated]
	private string <id>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private UserScope <userScope>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Range <range>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private IScore[] <scores>k__BackingField; //Field offset: 0x40

	public string id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool loading
	{
		 get { } //Length: 48
	}

	public IScore localUserScore
	{
		 get { } //Length: 401
	}

	public uint maxRange
	{
		 get { } //Length: 86
	}

	public Range range
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public IScore[] scores
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TimeScope timeScope
	{
		 get { } //Length: 4
		 set { } //Length: 716
	}

	public string title
	{
		 get { } //Length: 19
	}

	public UserScope userScope
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AGSSocialLeaderboard(AGSLeaderboard leaderboard) { }

	public AGSSocialLeaderboard() { }

	[CompilerGenerated]
	public string get_id() { }

	public bool get_loading() { }

	public IScore get_localUserScore() { }

	public uint get_maxRange() { }

	[CompilerGenerated]
	public Range get_range() { }

	[CompilerGenerated]
	public IScore[] get_scores() { }

	public TimeScope get_timeScope() { }

	public string get_title() { }

	[CompilerGenerated]
	public UserScope get_userScope() { }

	public void LoadScores(Action<bool> callback) { }

	public bool ScoresAvailable() { }

	[CompilerGenerated]
	public void set_id(string value) { }

	[CompilerGenerated]
	public void set_range(Range value) { }

	[CompilerGenerated]
	public void set_scores(IScore[] value) { }

	public void set_timeScope(TimeScope value) { }

	[CompilerGenerated]
	public void set_userScope(UserScope value) { }

	public void SetUserFilter(string[] userIDs) { }

}
