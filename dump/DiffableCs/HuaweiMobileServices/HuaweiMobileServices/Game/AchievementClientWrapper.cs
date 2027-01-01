namespace HuaweiMobileServices.Game;

internal class AchievementClientWrapper : JavaObjectWrapper, IAchievementsClient
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public TaskCompletionSource<int> task; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal void <ShowAchievementListAsync>b__0() { }

	}


	public AchievementClientWrapper(AndroidJavaObject javaObject) { }

	public ITask<IList<Achievement>> GetAchievementList(bool paramBoolean) { }

	public void Grow(string paramString, int paramInt) { }

	public ITask<bool> GrowWithResult(string paramString, int paramInt) { }

	public void MakeSteps(string paramString, int paramInt) { }

	public ITask<bool> MakeStepsWithResult(string paramString, int paramInt) { }

	public void Reach(string paramString) { }

	public ITask<Void> ReachWithResult(string paramString) { }

	public void ShowAchievementList(Action onSuccess, Action<HMSException> onFailure) { }

	public Task ShowAchievementListAsync() { }

	public void Visualize(string paramString) { }

	public ITask<Void> VisualizeWithResult(string paramString) { }

}
