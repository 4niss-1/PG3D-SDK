namespace HuaweiMobileServices.Game;

internal class GamePlayerStatisticsClientWrapper : JavaObjectWrapper, IGamePlayerStatisticsClient
{

	public GamePlayerStatisticsClientWrapper(AndroidJavaObject javaObject) { }

	public ITask<GamePlayerStatistics> GetGamePlayerStatistics(bool paramBoolean) { }

}
