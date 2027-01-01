//Type is in global namespace

public class GameCircleSocial : ISocialPlatform
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public Action<bool, string> callback; //Field offset: 0x10

		public <>c__DisplayClass25_0() { }

		internal void <Authenticate>b__0(bool success) { }

	}

	private static GameCircleSocial socialInstance; //Field offset: 0x0
	private AGSSocialLocalUser gameCircleLocalUser; //Field offset: 0x10
	private int requestID; //Field offset: 0x18
	private Action<bool> authenticationCallback; //Field offset: 0x20
	private Dictionary<int, Action<bool>> simpleCallbacks; //Field offset: 0x28
	private Dictionary<int, Action<IAchievementDescription[]>> loadAchievementDescriptionsCallbacks; //Field offset: 0x30
	private Dictionary<int, Action<IAchievement[]>> loadAchievementsCallbacks; //Field offset: 0x38
	private Dictionary<int, AGSSocialLeaderboard> leaderboardForRequest; //Field offset: 0x40
	private Dictionary<int, Action<IScore[]>> loadScoresCallbacks; //Field offset: 0x48

	public static GameCircleSocial Instance
	{
		 get { } //Length: 78
	}

	public ILocalUser localUser
	{
		 get { } //Length: 5
	}

	private static GameCircleSocial() { }

	private GameCircleSocial() { }

	public void Authenticate(ILocalUser user, Action<bool, string> callback) { }

	public void Authenticate(ILocalUser user, Action<bool> callback) { }

	public IAchievement CreateAchievement() { }

	public ILeaderboard CreateLeaderboard() { }

	private LeaderboardScope fromTimeScope(TimeScope scope) { }

	public static GameCircleSocial get_Instance() { }

	public ILocalUser get_localUser() { }

	public bool GetLoading(ILeaderboard board) { }

	public void LoadAchievementDescriptions(Action<IAchievementDescription[]> callback) { }

	public void LoadAchievements(Action<IAchievement[]> callback) { }

	public void LoadFriends(ILocalUser user, Action<bool> callback) { }

	public void LoadScores(ILeaderboard board, Action<bool> callback) { }

	public void LoadScores(string leaderboardID, Action<IScore[]> callback) { }

	public void LoadUsers(string[] userIDs, Action<IUserProfile[]> callback) { }

	private void OnRequestAchievementsCompleted(AGSRequestAchievementsResponse response) { }

	private void OnRequestBatchFriendsCompleted(AGSRequestBatchFriendsResponse response) { }

	private void OnRequestFriendIdsCompleted(AGSRequestFriendIdsResponse response) { }

	private void OnRequestLocalPlayerScoreCompleted(AGSRequestScoreResponse response) { }

	private void OnRequestPlayerCompleted(AGSRequestPlayerResponse response) { }

	private void OnRequestScoresCompleted(AGSRequestScoresResponse response) { }

	private void OnServiceNotReady(string error) { }

	private void OnServiceReady() { }

	private void OnSubmitScoreCompleted(AGSSubmitScoreResponse response) { }

	private void OnUpdateAchievementCompleted(AGSUpdateAchievementResponse response) { }

	public void ReportProgress(string achievementID, double progress, Action<bool> callback) { }

	public void ReportScore(long score, string board, Action<bool> callback) { }

	public void RequestFriends(Action<bool> callback) { }

	public void RequestLocalPlayer(Action<bool> callback) { }

	public void RequestLocalUserScore(AGSSocialLeaderboard leaderboard) { }

	public void RequestScores(AGSSocialLeaderboard leaderboard, Action<bool> callback) { }

	public void ShowAchievementsUI() { }

	public void ShowLeaderboardUI() { }

}
