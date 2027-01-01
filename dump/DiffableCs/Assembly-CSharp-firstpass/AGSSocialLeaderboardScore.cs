//Type is in global namespace

public class AGSSocialLeaderboardScore : IScore
{
	private readonly AGSScore score; //Field offset: 0x10
	[CompilerGenerated]
	private string <leaderboardID>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <value>k__BackingField; //Field offset: 0x20

	public DateTime date
	{
		 get { } //Length: 138
	}

	public string formattedValue
	{
		 get { } //Length: 19
	}

	public string leaderboardID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int rank
	{
		 get { } //Length: 18
	}

	public string userID
	{
		 get { } //Length: 45
	}

	public long value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public AGSSocialLeaderboardScore(AGSScore score, AGSLeaderboard leaderboard) { }

	public AGSSocialLeaderboardScore() { }

	public DateTime get_date() { }

	public string get_formattedValue() { }

	[CompilerGenerated]
	public string get_leaderboardID() { }

	public int get_rank() { }

	public string get_userID() { }

	[CompilerGenerated]
	public long get_value() { }

	public void ReportScore(Action<bool> callback) { }

	[CompilerGenerated]
	public void set_leaderboardID(string value) { }

	[CompilerGenerated]
	public void set_value(long value) { }

}
