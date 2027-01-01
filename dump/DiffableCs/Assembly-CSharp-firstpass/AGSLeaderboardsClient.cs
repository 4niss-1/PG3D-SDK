//Type is in global namespace

[Obfuscation(Exclude = True)]
public class AGSLeaderboardsClient : MonoBehaviour
{
	[CompilerGenerated]
	private static Action<AGSSubmitScoreResponse> SubmitScoreCompleted; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<AGSRequestLeaderboardsResponse> RequestLeaderboardsCompleted; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<AGSRequestScoreResponse> RequestLocalPlayerScoreCompleted; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<AGSRequestScoreForPlayerResponse> RequestScoreForPlayerCompleted; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<AGSRequestScoresResponse> RequestScoresCompleted; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<AGSRequestPercentilesResponse> RequestPercentileRanksCompleted; //Field offset: 0x28
	[CompilerGenerated]
	private static Action<AGSRequestPercentilesForPlayerResponse> RequestPercentileRanksForPlayerCompleted; //Field offset: 0x30
	[CompilerGenerated]
	private static Action<string, string> SubmitScoreFailedEvent; //Field offset: 0x38
	[CompilerGenerated]
	private static Action<string> SubmitScoreSucceededEvent; //Field offset: 0x40
	[CompilerGenerated]
	private static Action<string> RequestLeaderboardsFailedEvent; //Field offset: 0x48
	[CompilerGenerated]
	private static Action<List<AGSLeaderboard>> RequestLeaderboardsSucceededEvent; //Field offset: 0x50
	[CompilerGenerated]
	private static Action<string, string> RequestLocalPlayerScoreFailedEvent; //Field offset: 0x58
	[CompilerGenerated]
	private static Action<string, int, long> RequestLocalPlayerScoreSucceededEvent; //Field offset: 0x60
	[CompilerGenerated]
	private static Action<string, string> RequestPercentileRanksFailedEvent; //Field offset: 0x68
	[CompilerGenerated]
	private static Action<AGSLeaderboard, List<AGSLeaderboardPercentile>, int> RequestPercentileRanksSucceededEvent; //Field offset: 0x70

	public static event Action<AGSRequestLeaderboardsResponse> RequestLeaderboardsCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("RequestLeaderboardsFailedEvent is deprecated. Use RequestLeaderboardsCompleted instead.")]
	public static event Action<string> RequestLeaderboardsFailedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("RequestLeaderboardsSucceededEvent is deprecated. Use RequestLeaderboardsCompleted instead.")]
	public static event Action<List<AGSLeaderboard>> RequestLeaderboardsSucceededEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSRequestScoreResponse> RequestLocalPlayerScoreCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("RequestLocalPlayerScoreFailedEvent is deprecated. Use RequestLocalPlayerScoreCompleted instead.")]
	public static event Action<string, string> RequestLocalPlayerScoreFailedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("RequestLocalPlayerScoreSucceededEvent is deprecated. Use RequestLocalPlayerScoreCompleted instead.")]
	public static event Action<string, int, long> RequestLocalPlayerScoreSucceededEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSRequestPercentilesResponse> RequestPercentileRanksCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("RequestPercentileRanksFailedEvent is deprecated. Use RequestPercentileRanksCompleted instead.")]
	public static event Action<string, string> RequestPercentileRanksFailedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSRequestPercentilesForPlayerResponse> RequestPercentileRanksForPlayerCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("RequestPercentileRanksSucceededEvent is deprecated. Use RequestPercentileRanksCompleted instead.")]
	public static event Action<AGSLeaderboard, List<AGSLeaderboardPercentile>, int> RequestPercentileRanksSucceededEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSRequestScoreForPlayerResponse> RequestScoreForPlayerCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSRequestScoresResponse> RequestScoresCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<AGSSubmitScoreResponse> SubmitScoreCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 257
		[CompilerGenerated]
		 remove { } //Length: 257
	}

	[Obsolete("SubmitScoreFailedEvent is deprecated. Use SubmitScoreCompleted instead.")]
	public static event Action<string, string> SubmitScoreFailedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	[Obsolete("SubmitScoreSucceededEvent is deprecated. Use SubmitScoreCompleted instead.")]
	public static event Action<string> SubmitScoreSucceededEvent
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	private static AGSLeaderboardsClient() { }

	public AGSLeaderboardsClient() { }

	[CompilerGenerated]
	public static void add_RequestLeaderboardsCompleted(Action<AGSRequestLeaderboardsResponse> value) { }

	[CompilerGenerated]
	public static void add_RequestLeaderboardsFailedEvent(Action<string> value) { }

	[CompilerGenerated]
	public static void add_RequestLeaderboardsSucceededEvent(Action<List<AGSLeaderboard>> value) { }

	[CompilerGenerated]
	public static void add_RequestLocalPlayerScoreCompleted(Action<AGSRequestScoreResponse> value) { }

	[CompilerGenerated]
	public static void add_RequestLocalPlayerScoreFailedEvent(Action<string, string> value) { }

	[CompilerGenerated]
	public static void add_RequestLocalPlayerScoreSucceededEvent(Action<string, int, long> value) { }

	[CompilerGenerated]
	public static void add_RequestPercentileRanksCompleted(Action<AGSRequestPercentilesResponse> value) { }

	[CompilerGenerated]
	public static void add_RequestPercentileRanksFailedEvent(Action<string, string> value) { }

	[CompilerGenerated]
	public static void add_RequestPercentileRanksForPlayerCompleted(Action<AGSRequestPercentilesForPlayerResponse> value) { }

	[CompilerGenerated]
	public static void add_RequestPercentileRanksSucceededEvent(Action<AGSLeaderboard, List<AGSLeaderboardPercentile>, int> value) { }

	[CompilerGenerated]
	public static void add_RequestScoreForPlayerCompleted(Action<AGSRequestScoreForPlayerResponse> value) { }

	[CompilerGenerated]
	public static void add_RequestScoresCompleted(Action<AGSRequestScoresResponse> value) { }

	[CompilerGenerated]
	public static void add_SubmitScoreCompleted(Action<AGSSubmitScoreResponse> value) { }

	[CompilerGenerated]
	public static void add_SubmitScoreFailedEvent(Action<string, string> value) { }

	[CompilerGenerated]
	public static void add_SubmitScoreSucceededEvent(Action<string> value) { }

	[CompilerGenerated]
	public static void remove_RequestLeaderboardsCompleted(Action<AGSRequestLeaderboardsResponse> value) { }

	[CompilerGenerated]
	public static void remove_RequestLeaderboardsFailedEvent(Action<string> value) { }

	[CompilerGenerated]
	public static void remove_RequestLeaderboardsSucceededEvent(Action<List<AGSLeaderboard>> value) { }

	[CompilerGenerated]
	public static void remove_RequestLocalPlayerScoreCompleted(Action<AGSRequestScoreResponse> value) { }

	[CompilerGenerated]
	public static void remove_RequestLocalPlayerScoreFailedEvent(Action<string, string> value) { }

	[CompilerGenerated]
	public static void remove_RequestLocalPlayerScoreSucceededEvent(Action<string, int, long> value) { }

	[CompilerGenerated]
	public static void remove_RequestPercentileRanksCompleted(Action<AGSRequestPercentilesResponse> value) { }

	[CompilerGenerated]
	public static void remove_RequestPercentileRanksFailedEvent(Action<string, string> value) { }

	[CompilerGenerated]
	public static void remove_RequestPercentileRanksForPlayerCompleted(Action<AGSRequestPercentilesForPlayerResponse> value) { }

	[CompilerGenerated]
	public static void remove_RequestPercentileRanksSucceededEvent(Action<AGSLeaderboard, List<AGSLeaderboardPercentile>, int> value) { }

	[CompilerGenerated]
	public static void remove_RequestScoreForPlayerCompleted(Action<AGSRequestScoreForPlayerResponse> value) { }

	[CompilerGenerated]
	public static void remove_RequestScoresCompleted(Action<AGSRequestScoresResponse> value) { }

	[CompilerGenerated]
	public static void remove_SubmitScoreCompleted(Action<AGSSubmitScoreResponse> value) { }

	[CompilerGenerated]
	public static void remove_SubmitScoreFailedEvent(Action<string, string> value) { }

	[CompilerGenerated]
	public static void remove_SubmitScoreSucceededEvent(Action<string> value) { }

	public static void RequestLeaderboards(int userData = 0) { }

	public static void RequestLeaderboardsFailed(string json) { }

	public static void RequestLeaderboardsSucceeded(string json) { }

	public static void RequestLocalPlayerScore(string leaderboardId, LeaderboardScope scope, int userData = 0) { }

	public static void RequestLocalPlayerScoreFailed(string json) { }

	public static void RequestLocalPlayerScoreSucceeded(string json) { }

	public static void RequestPercentileRanks(string leaderboardId, LeaderboardScope scope, int userData = 0) { }

	public static void RequestPercentileRanksFailed(string json) { }

	public static void RequestPercentileRanksForPlayer(string leaderboardId, string playerId, LeaderboardScope scope, int userData = 0) { }

	public static void RequestPercentileRanksForPlayerComplete(string json) { }

	public static void RequestPercentileRanksSucceeded(string json) { }

	public static void RequestScoreForPlayer(string leaderboardId, string playerId, LeaderboardScope scope, int userData = 0) { }

	public static void RequestScoreForPlayerComplete(string json) { }

	public static void RequestScores(string leaderboardId, LeaderboardScope scope, int userData = 0) { }

	public static void RequestScoresFailed(string json) { }

	public static void RequestScoresSucceeded(string json) { }

	public static void ShowLeaderboardsOverlay() { }

	public static void SubmitScore(string leaderboardId, long score, int userData = 0) { }

	public static void SubmitScoreFailed(string json) { }

	public static void SubmitScoreSucceeded(string json) { }

}
