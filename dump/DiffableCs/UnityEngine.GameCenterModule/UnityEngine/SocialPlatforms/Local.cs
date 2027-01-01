namespace UnityEngine.SocialPlatforms;

[Obsolete("Local is deprecated and will be removed in a future release.", False)]
public class Local : ISocialPlatform
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Score> <>9__20_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <SortScores>b__20_0(Score s1, Score s2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Action<bool, string> callback; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal void <UnityEngine.SocialPlatforms.ISocialPlatform.Authenticate>b__0(bool success) { }

	}

	private static LocalUser m_LocalUser; //Field offset: 0x0
	private List<UserProfile> m_Friends; //Field offset: 0x10
	private List<UserProfile> m_Users; //Field offset: 0x18
	private List<AchievementDescription> m_AchievementDescriptions; //Field offset: 0x20
	private List<Achievement> m_Achievements; //Field offset: 0x28
	private List<Leaderboard> m_Leaderboards; //Field offset: 0x30
	private Texture2D m_DefaultTexture; //Field offset: 0x38

	public ILocalUser localUser
	{
		 get { } //Length: 432
	}

	public Local() { }

	private Texture2D CreateDummyTexture(int width, int height) { }

	public ILocalUser get_localUser() { }

	private void PopulateStaticData() { }

	public void ReportProgress(string id, double progress, Action<bool> callback) { }

	public void ReportScore(long score, string board, Action<bool> callback) { }

	private void SetLocalPlayerScore(Leaderboard board) { }

	public void ShowAchievementsUI() { }

	public void ShowLeaderboardUI() { }

	private void SortScores(Leaderboard board) { }

	private void UnityEngine.SocialPlatforms.ISocialPlatform.Authenticate(ILocalUser user, Action<bool> callback) { }

	private void UnityEngine.SocialPlatforms.ISocialPlatform.Authenticate(ILocalUser user, Action<bool, string> callback) { }

	private bool UnityEngine.SocialPlatforms.ISocialPlatform.GetLoading(ILeaderboard board) { }

	private void UnityEngine.SocialPlatforms.ISocialPlatform.LoadFriends(ILocalUser user, Action<bool> callback) { }

	private void UnityEngine.SocialPlatforms.ISocialPlatform.LoadScores(ILeaderboard board, Action<bool> callback) { }

	private bool VerifyUser() { }

}
